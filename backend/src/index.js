require('dotenv').config();

const express = require('express');
const helmet = require('helmet');
const cors = require('cors');
const rateLimit = require('express-rate-limit');
const sqlite3 = require('sqlite3');
const { open } = require('sqlite');
const fs = require('fs');
const path = require('path');
const jwt = require('jsonwebtoken');
const bcrypt = require('bcrypt');
const cookieParser = require('cookie-parser');

const app = express();
const PORT = process.env.PORT || 3000;

// Security middleware
app.use(helmet());
app.use(express.json());
app.use(cookieParser());

// CORS configuration - strict allowlist for Vercel + localhost
const allowedOrigins = (process.env.FRONTEND_ORIGIN || 'http://localhost:3000')
  .split(',')
  .map((o) => o.trim())
  .filter(Boolean);
app.use(cors({
  origin: (origin, callback) => {
    if (!origin || allowedOrigins.indexOf(origin) !== -1) {
      callback(null, true);
    } else {
      callback(new Error('Not allowed by CORS'));
    }
  },
  credentials: true,
  methods: ['GET', 'POST', 'PUT', 'DELETE', 'OPTIONS'],
  allowedHeaders: ['Content-Type', 'Authorization']
}));

// Rate limiting
app.use(rateLimit({ windowMs: 15 * 60 * 1000, max: 100 }));

// In-memory user store (will be replaced by DB)
let users = [];
let sessions = [];

// Initialize SQLite database
let db;

async function initDB() {
  const rawDbPath = process.env.DB_PATH || 'data/expenses.db';
  const dbPath = path.isAbsolute(rawDbPath)
    ? rawDbPath
    : path.resolve(__dirname, '../../', rawDbPath);

  // Ensure database directory exists
  const dbDir = path.dirname(dbPath);
  console.log(`Attempting to ensure DB directory exists: ${dbDir}`);
  if (!fs.existsSync(dbDir)) {
    try {
      console.log(`Creating database directory: ${dbDir}`);
      fs.mkdirSync(dbDir, { recursive: true });
      console.log(`Successfully created directory: ${dbDir}`);
    } catch (mkdirErr) {
      console.error(`FAILED to create directory ${dbDir}:`, mkdirErr);
      process.exit(1);
    }
  } else {
    console.log(`Directory already exists: ${dbDir}`);
  }

  try {
    db = await open({
      filename: dbPath,
      driver: sqlite3.Database
    });

    await db.exec(`
      PRAGMA journal_mode = WAL;
      PRAGMA foreign_keys = ON;

      -- Users table
      CREATE TABLE IF NOT EXISTS users (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        name TEXT NOT NULL,
        email TEXT UNIQUE NOT NULL,
        password TEXT NOT NULL,
        allowance_mode TEXT NOT NULL DEFAULT 'Salary',
        allowance_paise INTEGER NOT NULL DEFAULT 0,
        session_version INTEGER NOT NULL DEFAULT 1,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
      );

      -- Sessions table
      CREATE TABLE IF NOT EXISTS sessions (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        user_id INTEGER NOT NULL,
        token TEXT UNIQUE NOT NULL,
        version INTEGER NOT NULL DEFAULT 1,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (user_id) REFERENCES users(id)
      );

      -- Expenses table
      CREATE TABLE IF NOT EXISTS expenses (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        user_id INTEGER NOT NULL,
        amount_paise INTEGER NOT NULL,
        category TEXT NOT NULL DEFAULT 'Other',
        payment_mode TEXT NOT NULL DEFAULT 'Cash',
        date TEXT NOT NULL,
        note TEXT,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (user_id) REFERENCES users(id)
      );

      -- AI chat history table
      CREATE TABLE IF NOT EXISTS ai_history (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        user_id INTEGER NOT NULL,
        role TEXT NOT NULL,
        content TEXT NOT NULL,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (user_id) REFERENCES users(id)
      );

      -- Recurring bills table
      CREATE TABLE IF NOT EXISTS recurring_bills (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        user_id INTEGER NOT NULL,
        name TEXT NOT NULL,
        amount_paise INTEGER NOT NULL,
        category TEXT NOT NULL DEFAULT 'Other',
        day_of_month INTEGER,
        is_paid INTEGER NOT NULL DEFAULT 0,
        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (user_id) REFERENCES users(id)
      );
    `);

    console.log('Database initialized successfully');
  } catch (err) {
    console.error('Database initialization error:', err);
    process.exit(1);
  }
}

// Auth middleware to verify JWT token from cookie
function authMiddleware(req, res, next) {
  const token = req.cookies?.token;
  if (!token) {
    return res.status(401).json({ error: 'Unauthorized - no token' });
  }

  try {
    const decoded = jwt.verify(token, process.env.JWT_SECRET || 'default-secret-key');
    req.userId = decoded.userId;
    next();
  } catch (err) {
    return res.status(401).json({ error: 'Unauthorized - invalid token' });
  }
}

// Health check
app.get('/api/health', (req, res) => {
  res.json({ status: 'ok', timestamp: new Date().toISOString() });
});

// ---- Auth Routes ----

// Signup
app.post('/api/auth/signup', async (req, res) => {
  const { name, email, password, allowanceMode } = req.body;

  if (!email || !password) {
    return res.status(400).json({ error: 'Email and password are required' });
  }

  if (password.length < 8) {
    return res.status(400).json({ error: 'Password must be at least 8 characters' });
  }

  const normalizedEmail = email.toLowerCase().trim();

  try {
    // Check if user already exists
    const existingUser = await db.get('SELECT id FROM users WHERE email = ?', [normalizedEmail]);
    if (existingUser) {
      return res.status(409).json({ error: 'Email already registered' });
    }

    // Hash password
    const saltRounds = Number(process.env.BCRYPT_COST) || 12;
    const hashedPassword = await bcrypt.hash(password, saltRounds);

    // Default allowance mode
    const mode = allowanceMode || 'Salary';

    // Insert user
    const result = await db.run(
      'INSERT INTO users (name, email, password, allowance_mode, allowance_paise) VALUES (?, ?, ?, ?, ?)',
      [name || '', normalizedEmail, hashedPassword, mode, 0]
    );

    // Create default session
    const token = jwt.sign({ userId: result.lastID }, process.env.JWT_SECRET || 'default-secret-key', {
      expiresIn: '7d'
    });

    await db.run(
      'INSERT INTO sessions (user_id, token, version) VALUES (?, ?, 1)',
      [result.lastID, token]
    );

    // Set httpOnly cookie
    res.cookie('token', token, {
      httpOnly: true,
      secure: process.env.NODE_ENV === 'production',
      sameSite: 'lax',
      maxAge: 7 * 24 * 60 * 60 * 1000
    });

    res.status(201).json({
      userId: result.lastID,
      name: name || '',
      email: normalizedEmail,
      allowanceMode: mode,
      balance: { allowance: 0, spent: 0, remaining: 0, dailySafe: 0 }
    });
  } catch (err) {
    console.error('Signup error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Login
app.post('/api/auth/login', async (req, res) => {
  const { email, password } = req.body;

  if (!email || !password) {
    return res.status(400).json({ error: 'Email and password are required' });
  }

  const normalizedEmail = email.toLowerCase().trim();

  try {
    const user = await db.get('SELECT * FROM users WHERE email = ?', [normalizedEmail]);
    if (!user) {
      return res.status(401).json({ error: 'Invalid credentials' });
    }

    const validPassword = await bcrypt.compare(password, user.password);
    if (!validPassword) {
      return res.status(401).json({ error: 'Invalid credentials' });
    }

    // Bump session version (logout all devices)
    const newVersion = user.session_version + 1 || 1;

    await db.run('UPDATE users SET session_version = ? WHERE id = ?', [newVersion, user.id]);

    const token = jwt.sign({ userId: user.id }, process.env.JWT_SECRET || 'default-secret-key', {
      expiresIn: '7d'
    });

    await db.run(
      'INSERT INTO sessions (user_id, token, version) VALUES (?, ?, ?)',
      [user.id, token, newVersion]
    );

    // Set httpOnly cookie
    res.cookie('token', token, {
      httpOnly: true,
      secure: process.env.NODE_ENV === 'production',
      sameSite: 'lax',
      maxAge: 7 * 24 * 60 * 60 * 1000
    });

    res.json({
      userId: user.id,
      name: user.name,
      email: user.email,
      allowanceMode: user.allowance_mode,
      allowance_paise: user.allowance_paise,
      balance: { allowance: user.allowance_paise, spent: 0, remaining: user.allowance_paise, dailySafe: 0 }
    });
  } catch (err) {
    console.error('Login error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Logout
app.post('/api/auth/logout', authMiddleware, async (req, res) => {
  try {
    await db.run('DELETE FROM sessions WHERE user_id = ? AND token = ?', [req.userId, req.cookies.token]);
    res.clearCookie('token');
    res.json({ success: true });
  } catch (err) {
    console.error('Logout error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Change password
app.post('/api/auth/change-password', authMiddleware, async (req, res) => {
  const { currentPassword, newPassword } = req.body;

  if (!currentPassword || !newPassword) {
    return res.status(400).json({ error: 'Current and new passwords are required' });
  }

  if (newPassword.length < 8) {
    return res.status(400).json({ error: 'New password must be at least 8 characters' });
  }

  try {
    const user = await db.get('SELECT * FROM users WHERE id = ?', [req.userId]);
    if (!user) {
      return res.status(404).json({ error: 'User not found' });
    }

    const validPassword = await bcrypt.compare(currentPassword, user.password);
    if (!validPassword) {
      return res.status(401).json({ error: 'Current password is incorrect' });
    }

    const saltRounds = Number(process.env.BCRYPT_COST) || 12;
    const hashedNewPassword = await bcrypt.hash(newPassword, saltRounds);

    await db.run(
      'UPDATE users SET password = ? WHERE id = ?',
      [hashedNewPassword, req.userId]
    );

    res.json({ success: true });
  } catch (err) {
    console.error('Change password error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Delete account
app.delete('/api/auth/delete', authMiddleware, async (req, res) => {
  try {
    // Delete user's expenses, AI history, recurring bills
    await db.run('DELETE FROM expenses WHERE user_id = ?', [req.userId]);
    await db.run('DELETE FROM ai_history WHERE user_id = ?', [req.userId]);
    await db.run('DELETE FROM recurring_bills WHERE user_id = ?', [req.userId]);
    await db.run('DELETE FROM sessions WHERE user_id = ?', [req.userId]);
    await db.run('DELETE FROM users WHERE id = ?', [req.userId]);

    res.clearCookie('token');
    res.json({ success: true });
  } catch (err) {
    console.error('Delete account error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// ---- Expense Routes ----

// Get all expenses
app.get('/api/expenses', authMiddleware, async (req, res) => {
  try {
    const expenses = await db.all(
      'SELECT * FROM expenses WHERE user_id = ? ORDER BY date DESC, created_at DESC',
      [req.userId]
    );
    res.json(expenses);
  } catch (err) {
    console.error('Get expenses error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Add expense
app.post('/api/expenses', authMiddleware, async (req, res) => {
  const { amount, category, paymentMode, date, note } = req.body;

  if (!amount || category === undefined) {
    return res.status(400).json({ error: 'Amount and category are required' });
  }

  try {
    const amountPaise = Math.abs(Math.round(parseFloat(amount) * 100));
    const cat = category || 'Other';
    const pm = paymentMode || 'Cash';
    const expDate = date || new Date().toISOString().split('T')[0];

    const result = await db.run(
      'INSERT INTO expenses (user_id, amount_paise, category, payment_mode, date, note) VALUES (?, ?, ?, ?, ?, ?)',
      [req.userId, amountPaise, cat, pm, expDate, note || null]
    );

    res.status(201).json({ id: result.lastID, ...req.body, amount_paise: amountPaise });
  } catch (err) {
    console.error('Add expense error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Edit expense
app.put('/api/expenses/:id', authMiddleware, async (req, res) => {
  const { id } = req.params;
  const { amount, category, paymentMode, date, note } = req.body;

  try {
    const expId = parseInt(id, 10);
    const updateFields = [];
    const updateValues = [];

    if (amount !== undefined) {
      updateFields.push('amount_paise = ?');
      updateValues.push(Math.abs(Math.round(parseFloat(amount) * 100)));
    }
    if (category !== undefined) {
      updateFields.push('category = ?');
      updateValues.push(category || 'Other');
    }
    if (paymentMode !== undefined) {
      updateFields.push('payment_mode = ?');
      updateValues.push(paymentMode || 'Cash');
    }
    if (date !== undefined) {
      updateFields.push('date = ?');
      updateValues.push(date);
    }
    if (note !== undefined) {
      updateFields.push('note = ?');
      updateValues.push(note || null);
    }

    if (updateFields.length === 0) {
      return res.status(400).json({ error: 'No fields to update' });
    }

    updateValues.push(expId);

    const result = await db.run(
      `UPDATE expenses SET ${updateFields.join(', ')} WHERE id = ?`,
      updateValues
    );

    if (result.changes === 0) {
      return res.status(404).json({ error: 'Expense not found' });
    }

    res.json({ success: true });
  } catch (err) {
    console.error('Edit expense error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Delete expense
app.delete('/api/expenses/:id', authMiddleware, async (req, res) => {
  const { id } = req.params;

  try {
    const expId = parseInt(id, 10);
    const result = await db.run('DELETE FROM expenses WHERE id = ? AND user_id = ?', [expId, req.userId]);

    if (result.changes === 0) {
      return res.status(404).json({ error: 'Expense not found' });
    }

    res.json({ success: true });
  } catch (err) {
    console.error('Delete expense error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// ---- Summary & Balance Routes ----

// Get monthly summary
app.get('/api/summary/monthly', authMiddleware, async (req, res) => {
  const { month, year } = req.query;
  const targetMonth = month ? parseInt(month, 10) : null;
  const targetYear = year ? parseInt(year, 10) : null;

  try {
    let whereClause = 'user_id = ?';
    let values = [req.userId];

    if (targetMonth !== null && targetYear !== null) {
      whereClause += ' AND strftime("%m", date) = ? AND strftime("%Y", date) = ?';
      values.push(`${targetMonth.padStart(2, '0')}`, `${targetYear}`);
    }

    const expenses = await db.all(
      `SELECT * FROM expenses WHERE ${whereClause} ORDER BY date DESC`,
      values
    );

    const totalSpent = expenses.reduce((sum, exp) => sum + exp.amount_paise, 0);

    // Get total allowance
    const user = await db.get('SELECT allowance_paise, allowance_mode FROM users WHERE id = ?', [req.userId]);
    const totalAllowance = user ? user.allowance_paise : 0;
    const remaining = totalAllowance - totalSpent;

    // Daily safe-to-spend (assuming 30-day month)
    const daysInMonth = targetYear && targetMonth ? new Date(targetYear, targetMonth + 1, 0).getDate() : 30;
    const dailySafe = remaining / Math.max(daysInMonth, 1);

    // Top category
    const categoryTotals = {};
    expenses.forEach(exp => {
      categoryTotals[exp.category] = (categoryTotals[exp.category] || 0) + exp.amount_paise;
    });
    let topCategory = 'None';
    let topCategoryAmount = 0;
    for (const [cat, total] of Object.entries(categoryTotals)) {
      if (total > topCategoryAmount) {
        topCategoryAmount = total;
        topCategory = cat;
      }
    }

    res.json({
      totalAllowance: totalAllowance,
      totalSpent,
      remainingBalance: remaining,
      dailySafeToSpend: Math.round(dailySafe),
      topCategory,
      expenseCount: expenses.length,
      expenses
    });
  } catch (err) {
    console.error('Monthly summary error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Get today's total
app.get('/api/summary/today', authMiddleware, async (req, res) => {
  try {
    const today = new Date().toISOString().split('T')[0];
    const expenses = await db.all(
      'SELECT * FROM expenses WHERE user_id = ? AND date = ?',
      [req.userId, today]
    );

    const totalSpent = expenses.reduce((sum, exp) => sum + exp.amount_paise, 0);

    const user = await db.get('SELECT allowance_paise, allowance_mode FROM users WHERE id = ?', [req.userId]);
    const totalAllowance = user ? user.allowance_paise : 0;
    const remaining = totalAllowance - totalSpent;
    const daysInMonth = new Date().getDate();
    const dailySafe = remaining / daysInMonth;

    res.json({
      totalAllowance,
      totalSpentToday: totalSpent,
      remainingBalance: remaining,
      dailySafeToSpend: Math.round(dailySafe),
      expenseCount: expenses.length,
      expenses
    });
  } catch (err) {
    console.error('Today summary error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// ---- AI Chat Routes ----

// Get AI chat history
app.get('/api/ai/history', authMiddleware, async (req, res) => {
  try {
    const messages = await db.all(
      'SELECT role, content FROM ai_history WHERE user_id = ? ORDER BY created_at ASC',
      [req.userId]
    );
    res.json(messages);
  } catch (err) {
    console.error('Get AI history error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Clear AI chat history
app.delete('/api/ai/history', authMiddleware, async (req, res) => {
  try {
    await db.run('DELETE FROM ai_history WHERE user_id = ?', [req.userId]);
    res.json({ success: true });
  } catch (err) {
    console.error('Clear AI history error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Clear single AI message
app.delete('/api/ai/history/:id', authMiddleware, async (req, res) => {
  const { id } = req.params;

  try {
    await db.run('DELETE FROM ai_history WHERE id = ? AND user_id = ?', [parseInt(id, 10), req.userId]);
    res.json({ success: true });
  } catch (err) {
    console.error('Clear single AI message error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// AI chat endpoint
app.post('/api/ai/chat', authMiddleware, async (req, res) => {
  const { message } = req.body;

  if (!message) {
    return res.status(400).json({ error: 'Message is required' });
  }

  try {
    // Get user's expense data for context
    const expenses = await db.all(
      'SELECT category, amount_paise, date, payment_mode FROM expenses WHERE user_id = ?',
      [req.userId]
    );

    const totalSpent = expenses.reduce((sum, exp) => sum + exp.amount_paise, 0);
    const user = await db.get('SELECT allowance_paise, allowance_mode, name FROM users WHERE id = ?', [req.userId]);
    const allowance = user ? user.allowance_paise : 0;
    const allowanceMode = user ? user.allowance_mode : 'Salary';

    // Categorize expenses
    const categoryTotals = {};
    const expenseByCategory = {};
    expenses.forEach(exp => {
      categoryTotals[exp.category] = (categoryTotals[exp.category] || 0) + exp.amount_paise;
      if (!expenseByCategory[exp.category]) {
        expenseByCategory[exp.category] = [];
      }
      expenseByCategory[exp.category].push({
        amount: exp.amount_paise,
        payment_mode: exp.payment_mode,
        date: exp.date
      });
    });

    // Build system prompt for finance-focused Gemini
    const systemPrompt = `You are a helpful personal finance assistant for an Indian expense tracker app. Answer NATURALLY in Hindi, English, or Hinglish as the user prefers.

    User context:
    - Name: ${user ? user.name || 'User' : 'User'}
    - Allowance mode: ${allowanceMode}
    - Monthly allowance: ₹${(allowance / 100).toLocaleString('en-IN')}
    - Total spent this period: ₹${(totalSpent / 100).toLocaleString('en-IN')}
    - Remaining balance: ₹${((allowance - totalSpent) / 100).toLocaleString('en-IN')}

    Expense data by category:
    ${Object.entries(categoryTotals).map(([cat, total]) => `- ${cat}: ₹${(total / 100).toLocaleString('en-IN')}`).join('\n')}

    Support natural language questions about:
    - Spending in specific categories (with exclusions like "except food", "other than rent")
    - Comparisons (highest/lowest spend, more/less than previous periods)
    - Remaining allowance and daily safe-to-spend
    - Bills and recurring expenses
    - Date range queries
    - Draft expense logging (e.g., "200 chai pe kharch kiye" should prompt for confirmation)

    ONLY refuse clearly off-topic questions (cricket scores, movies, general coding, news, jokes).

    If the user's question can be answered from the SQLite data above, provide accurate rupee amounts and item breakdowns. If you cannot determine the answer, say so honestly.

    Return your response in the same language the user used, or English if unclear. Include amounts in Indian format (₹1,23,456).
    `;

    const userMessage = { role: 'user', content: message };

    // Store user message in history
    await db.run(
      'INSERT INTO ai_history (user_id, role, content) VALUES (?, ?, ?)',
      [req.userId, 'user', message]
    );

    // Check if GEMINI_API_KEY is available
    const geminiApiKey = process.env.GEMINI_API_KEY;

    if (!geminiApiKey) {
      // Fallback: Parse intent from keywords and run SQLite queries
      const lowerMsg = message.toLowerCase();

      // Check for off-topic queries
      const offTopicKeywords = ['cricket', 'movie', 'film', 'game', 'news', 'joke', 'coding', 'programming', 'weather'];
      const isOffTopic = offTopicKeywords.some(kw => lowerMsg.includes(kw));

      if (isOffTopic) {
        // Store assistant response
        await db.run(
          'INSERT INTO ai_history (user_id, role, content) VALUES (?, ?, ?)',
          [req.userId, 'assistant', 'I can only help with your personal expense data. I cannot provide ' + (lowerMsg.includes('cricket') ? 'cricket scores' : lowerMsg.includes('movie') ? 'movie info' : 'general information about off-topic topics')]
        );
        return res.json({ response: 'I can only help with your personal expense data. I cannot provide ' + (lowerMsg.includes('cricket') ? 'cricket scores' : lowerMsg.includes('movie') ? 'movie info' : 'general information') + '. Please ask about your expenses, allowance, or bills.' });
      }

      // Parse natural language intent
      let response = '';

      // Check for exclusion queries
      if (lowerMsg.includes('except') || lowerMsg.includes('other than') || lowerMsg.includes('alawa') || lowerMsg.includes('khawaja')) {
        // Extract category to exclude
        let excludedCategory = 'Food';
        const catMatch = lowerMsg.match(/(food|rent|travel|bills|shopping|health|education|entertainment|other)/);
        if (catMatch) {
          excludedCategory = catMatch[1];
        }
        const remainingExpenses = expenses.filter(exp => exp.category !== excludedCategory);
        const remainingTotal = remainingExpenses.reduce((sum, exp) => sum + exp.amount_paise, 0);
        response = `Excluding ${excludedCategory}, your total spending is ₹${(remainingTotal / 100).toLocaleString('en-IN')}. `;
        if (remainingExpenses.length > 0) {
          response += `Breakdown: ${remainingExpenses.map(exp => `${exp.category}: ₹${(exp.amount_paise / 100).toLocaleString('en-IN')}`).join(', ')}`;
        }
      }
      // Check for highest/lowest spend
      else if (lowerMsg.includes('highest') || lowerMsg.includes('maximum') || lowerMsg.includes('most spend')) {
        let topCat = 'None';
        let topAmt = 0;
        for (const [cat, total] of Object.entries(categoryTotals)) {
          if (total > topAmt) {
            topAmt = total;
            topCat = cat;
          }
        }
        response = `${topCat} has the highest spending at ₹${(topAmt / 100).toLocaleString('en-IN')}.`;
      }
      // Check for remaining allowance
      else if (lowerMsg.includes('remaining') || lowerMsg.includes('save') || lowerMsg.includes('baki') || lowerMsg.includes('kharcha')) {
        const remaining = allowance - totalSpent;
        response = `Remaining balance: ₹${((allowance - totalSpent) / 100).toLocaleString('en-IN')}. Daily safe-to-spend: ₹${Math.round((allowance - totalSpent) / 30).toLocaleString('en-IN')}.`;
      }
      // Check for bills/recurring
      else if (lowerMsg.includes('bill') || lowerMsg.includes('fixed') || lowerMsg.includes('recurring')) {
        const bills = await db.all('SELECT * FROM recurring_bills WHERE user_id = ?', [req.userId]);
        if (bills.length > 0) {
          response = 'Your recurring bills:' + bills.map(b => `\n- ${b.name}: ₹${(b.amount_paise / 100).toLocaleString('en-IN')}`).join('');
        } else {
          response = 'No recurring bills tracked yet. Would you like to add some?';
        }
      }
      else {
        response = `I can help you with your expense data. I see your monthly allowance is ₹${(allowance / 100).toLocaleString('en-IN')}, with ₹${(totalSpent / 100).toLocaleString('en-IN')} spent so far. `;
        response += `Your remaining balance is ₹${((allowance - totalSpent) / 100).toLocaleString('en-IN')}, and your daily safe-to-spend is ₹${Math.round((allowance - totalSpent) / 30).toLocaleString('en-IN')}. What would you like to know?`;
      }

      // Store assistant response
      await db.run(
        'INSERT INTO ai_history (user_id, role, content) VALUES (?, ?, ?)',
        [req.userId, 'assistant', response]
      );

      return res.json({ response });
    }

    // Call Gemini API with structured context
    const fetch = require('node-fetch');
    const geminiResponse = await fetch(
      `https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=${geminiApiKey}`,
      {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          systemInstruction: { role: 'user', parts: [{ text: systemPrompt }] },
          contents: [{ role: 'user', parts: [{ text: message }] }],
          generationConfig: {
            temperature: 0.7,
            maxOutputTokens: 1024,
          }
        })
      }
    );

    const geminiData = await geminiResponse.json();

    if (geminiData.error) {
      console.error('Gemini API error:', geminiData.error);
      // Fallback to SQLite-based response
      const lowerMsg = message.toLowerCase();
      let fallback = 'I had trouble connecting to the AI service. ';
      fallback += `Your remaining balance is ₹${((allowance - totalSpent) / 100).toLocaleString('en-IN')}. `;
      fallback += `Your daily safe-to-spend is ₹${Math.round((allowance - totalSpent) / 30).toLocaleString('en-IN')}. `;
      fallback += `What would you like to know about your expenses?`;

      await db.run(
        'INSERT INTO ai_history (user_id, role, content) VALUES (?, ?, ?)',
        [req.userId, 'assistant', fallback]
      );

      return res.json({ response: fallback });
    }

    const responseText = geminiData.candidates?.[0]?.content?.parts?.[0]?.text || 'No response from AI';

    // Store assistant response
    await db.run(
      'INSERT INTO ai_history (user_id, role, content) VALUES (?, ?, ?)',
      [req.userId, 'assistant', responseText]
    );

    res.json({ response: responseText });

  } catch (err) {
    console.error('AI chat error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// ---- Recurring Bills Routes ----

// Get all recurring bills
app.get('/api/recurring-bills', authMiddleware, async (req, res) => {
  try {
    const bills = await db.all('SELECT * FROM recurring_bills WHERE user_id = ?', [req.userId]);
    res.json(bills);
  } catch (err) {
    console.error('Get recurring bills error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Add recurring bill
app.post('/api/recurring-bills', authMiddleware, async (req, res) => {
  const { name, amount, category, dayOfMonth } = req.body;

  if (!name || !amount) {
    return res.status(400).json({ error: 'Name and amount are required' });
  }

  try {
    const amountPaise = Math.abs(Math.round(parseFloat(amount) * 100));
    const cat = category || 'Other';
    const dom = dayOfMonth || 1;

    const result = await db.run(
      'INSERT INTO recurring_bills (user_id, name, amount_paise, category, day_of_month, is_paid) VALUES (?, ?, ?, ?, ?, 0)',
      [req.userId, name, amountPaise, cat, dom]
    );

    res.status(201).json({ id: result.lastID, name, amount_paise: amountPaise, category: cat, day_of_month: dom, is_paid: 0 });
  } catch (err) {
    console.error('Add recurring bill error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Mark bill as paid for this month
app.post('/api/recurring-bills/mark-paid', authMiddleware, async (req, res) => {
  const { billId } = req.body;

  if (!billId) {
    return res.status(400).json({ error: 'Bill ID is required' });
  }

  try {
    const today = new Date();
    const dayOfMonth = today.getDate();

    await db.run(
      'UPDATE recurring_bills SET is_paid = 1, day_of_month = ? WHERE id = ? AND user_id = ?',
      [dayOfMonth, parseInt(billId, 10), req.userId]
    );

    res.json({ success: true });
  } catch (err) {
    console.error('Mark bill paid error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// ---- PDF Export Routes ----

// Get expenses for PDF export (custom range)
app.get('/api/export/pdf', authMiddleware, async (req, res) => {
  const { from, to, category } = req.query;

  try {
    let whereClause = 'user_id = ?';
    let values = [req.userId];

    if (from && to) {
      whereClause += ' AND date >= ? AND date <= ?';
      values.push(from, to);
    }

    if (category && category !== 'All') {
      whereClause += ' AND category = ?';
      values.push(category);
    }

    const expenses = await db.all(
      `SELECT * FROM expenses WHERE ${whereClause} ORDER BY date ASC`,
      values
    );

    res.json({ expenses, from, to, category });
  } catch (err) {
    console.error('PDF export error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// Get CSV export
app.get('/api/export/csv', authMiddleware, async (req, res) => {
  const { from, to, category } = req.query;

  try {
    let whereClause = 'user_id = ?';
    let values = [req.userId];

    if (from && to) {
      whereClause += ' AND date >= ? AND date <= ?';
      values.push(from, to);
    }

    if (category && category !== 'All') {
      whereClause += ' AND category = ?';
      values.push(category);
    }

    const expenses = await db.all(
      `SELECT * FROM expenses WHERE ${whereClause} ORDER BY date ASC`,
      values
    );

    // Build CSV
    const headers = ['Date', 'Category', 'Amount (₹)', 'Payment Mode', 'Note'];
    const rows = expenses.map(exp => [
      exp.date,
      exp.category,
      (exp.amount_paise / 100).toLocaleString('en-IN'),
      exp.payment_mode,
      exp.note || ''
    ]);

    const csvContent = [
      headers.join(','),
      ...rows.map(row => row.map(cell => `"${cell}"`).join(','))
    ].join('\n');

    res.setHeader('Content-Type', 'text/csv; charset=utf-8');
    res.setHeader('Content-Disposition', `attachment; filename=expenses-${Date.now()}.csv`);
    res.send(csvContent);
  } catch (err) {
    console.error('CSV export error:', err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

// ---- Initialize and start server ----

async function startServer() {
  await initDB();
  await seedDefaultData();

  app.listen(PORT, () => {
    console.log(`Expense Tracker API running on port ${PORT}`);
    console.log(`Environment: ${process.env.NODE_ENV || 'development'}`);
    console.log(`Database: ${process.env.DB_PATH || require('path').resolve(__dirname, '../../data/expenses.db')}`);
  });
}

// Seed default data for testing
async function seedDefaultData() {
  const existingUser = await db.get('SELECT id FROM users LIMIT 1');
  if (!existingUser) {
    // Create a test user
    const saltRounds = 12;
    const testPassword = await bcrypt.hash('testpassword123', saltRounds);

    await db.run(
      'INSERT INTO users (name, email, password, allowance_mode, allowance_paise) VALUES (?, ?, ?, ?, ?)',
      ['Test User', 'test@example.com', testPassword, 'Salary', 5000000] // ₹50,000
    );

    // Add some sample expenses
    const today = new Date();
    const sampleExpenses = [
      { amount: 24500, category: 'Food', paymentMode: 'UPI', date: new Date(today.setDate(today.getDate() - 1)).toISOString().split('T')[0] },
      { amount: 12000, category: 'Travel', paymentMode: 'Cash', date: new Date(today.setDate(today.getDate() - 3)).toISOString().split('T')[0] },
      { amount: 8500, category: 'Shopping', paymentMode: 'Card', date: new Date(today.setDate(today.getDate() - 5)).toISOString().split('T')[0] },
      { amount: 5000, category: 'Bills', paymentMode: 'UPI', date: new Date(today.setDate(today.getDate() - 7)).toISOString().split('T')[0] },
      { amount: 3000, category: 'Entertainment', paymentMode: 'Card', date: new Date(today.setDate(today.getDate() - 10)).toISOString().split('T')[0] },
    ];

    for (const exp of sampleExpenses) {
      await db.run(
        'INSERT INTO expenses (user_id, amount_paise, category, payment_mode, date, note) VALUES (?, ?, ?, ?, ?, ?)',
        [1, exp.amount, exp.category, exp.paymentMode, exp.date, `Sample: ${exp.category}`]
      );
    }

    // Add sample recurring bills
    await db.run(
      'INSERT INTO recurring_bills (user_id, name, amount_paise, category, day_of_month, is_paid) VALUES (?, ?, ?, ?, ?, 0)',
      [1, 'Internet', 1500, 'Bills', 1]
    );
    await db.run(
      'INSERT INTO recurring_bills (user_id, name, amount_paise, category, day_of_month, is_paid) VALUES (?, ?, ?, ?, ?, 0)',
      [1, 'Phone Plan', 500, 'Bills', 15]
    );
  }
}

startServer().catch(err => {
  console.error('Failed to start server:', err);
  process.exit(1);
});