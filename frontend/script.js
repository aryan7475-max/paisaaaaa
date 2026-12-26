// ========================================
// Paisa Tracker - Main Application Script
// Full functionality: auth, expenses, AI, charts, PDF/CSV, mic, bottom nav
// ========================================

// ========================================
// State Management
// ========================================

const STATE = {
  user: null,
  theme: null,
  currentPage: 'home', // home, expenses, analytics
  expenses: [],
  aiHistory: [],
  isRecording: false,
  recognition: null,
}

// ========================================
// Initialize on DOMContentLoaded
// ========================================

document.addEventListener('DOMContentLoaded', () => {
  // Initialize theme from localStorage
  const savedTheme = localStorage.getItem('paisa-theme') || 'dark'
  STATE.theme = savedTheme
  document.body.classList.toggle('light', savedTheme === 'light')
  document.body.classList.toggle('dark', savedTheme === 'dark')
  if (typeof updateThemeIcon === 'function') {
    updateThemeIcon()
  } else {
    window.updateThemeIcon = function() {
      const icon = document.getElementById('theme-icon');
      if (icon) {
        icon.textContent = STATE.theme === 'light' ? '☀️' : '🌙';
      }
    };
    updateThemeIcon();
  }

  // Initialize bottom nav
  initBottomNav()

  // Initialize user avatar dropdown
  initUserDropdown()

  // Initialize AI microphone
  initMIC()

  // Initialize event listeners
  initEventListeners()

  // Fetch initial data
  checkAuthAndFetchData()
})

async function checkAuthAndFetchData() {
  try {
    const res = await fetch(`${window.API_BASE}/api/expenses`);
    if (res.status === 401) {
      window.location.href = 'auth/login.html';
      return;
    }
    fetchData();
  } catch (err) {
    window.location.href = 'auth/login.html';
  }
}

// ========================================
// Event Listeners
// ========================================

function initEventListeners() {
  // Theme toggle
  const themeBtn = document.getElementById('theme-toggle')
  if (themeBtn) {
    themeBtn.addEventListener('click', toggleTheme)
  }

  // Bottom nav buttons
  const navBtns = document.querySelectorAll('.nav-btn')
  navBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      const page = btn.getAttribute('data-page')
      switchPage(page)
    })
  })

  // Add expense bar
  const addExpenseBtn = document.getElementById('add-expense-btn')
  if (addExpenseBtn) {
    addExpenseBtn.addEventListener('click', openAddExpenseModal)
  }

  // Close buttons for modals
  document.querySelectorAll('.modal-close, .pdf-modal .close').forEach(btn => {
    btn.addEventListener('click', closeModals)
  })

  // Click outside to close modals
  document.querySelectorAll('.modal').forEach(modal => {
    modal.addEventListener('click', (e) => {
      if (e.target === modal) closeModals()
    })
  })

  // AI send button
  const aiSendBtn = document.querySelector('.ai-send')
  if (aiSendBtn) {
    aiSendBtn.addEventListener('click', sendAIMessage)
  }

  // AI input Enter key
  const aiInput = document.getElementById('ai-input')
  if (aiInput) {
    aiInput.addEventListener('keydown', (e) => {
      if (e.key === 'Enter') {
        sendAIMessage()
      }
    })
  }

  // PDF download
  const pdfDownloadBtn = document.getElementById('pdf-download')
  if (pdfDownloadBtn) {
    pdfDownloadBtn.addEventListener('click', generatePDF)
  }

  // CSV download
  const csvDownloadBtn = document.getElementById('csv-download')
  if (csvDownloadBtn) {
    csvDownloadBtn.addEventListener('click', generateCSV)
  }
}

// ========================================
// Theme Toggle
// ========================================

function toggleTheme() {
  if (STATE.theme === 'dark') {
    STATE.theme = 'light'
    document.body.classList.remove('dark')
    document.body.classList.add('light')
    localStorage.setItem('paisa-theme', 'light')
  } else {
    STATE.theme = 'dark'
    document.body.classList.remove('light')
    document.body.classList.add('dark')
    localStorage.setItem('paisa-theme', 'dark')
  }
  updateThemeIcon()
}

// avatar dropdown
function initUserDropdown() {
  const dropdown = document.querySelector('.user-avater-dropdown')
  if (!dropdown) return

  const btn = dropdown.querySelector('.user-avater-btn')
  const menu = dropdown.querySelector('.avater-dropdown-menu')

  if (!btn || !menu) return

  btn.addEventListener('click', () => {
    dropdown.classList.toggle('open')
  })

  // Populate user info in dropdown
  if (STATE.user) {
    const userName = STATE.user.name || 'User'
    const userEmail = STATE.user.email || ''
    const nameEl = dropdown.querySelector('.user-avater-name')
    const emailEl = dropdown.querySelector('.user-avater-email')
    if (nameEl) nameEl.textContent = userName
    if (emailEl) emailEl.textContent = userEmail
  }

  // Close when clicking elsewhere
  document.addEventListener('click', (e) => {
    if (!dropdown.contains(e.target)) {
      dropdown.classList.remove('open')
    }
  })
}

// ========================================
// Bottom Navigation
// ========================================

function initBottomNav() {
  const navBtns = document.querySelectorAll('.nav-btn')
  const pageContents = document.querySelectorAll('.page-content')

  // Set initial active state
  const initialPage = location.hash.slice(1) || 'home'
  switchPage(initialPage)

  // ... bottom nav init handled by switchPage
}

function switchPage(page) {
  STATE.currentPage = page

  // Update nav buttons
  const navBtns = document.querySelectorAll('.nav-btn')
  navBtns.forEach(btn => {
    btn.classList.toggle('active', btn.getAttribute('data-page') === page)
  })

  // Show/hide page contents
  const pageContents = document.querySelectorAll('.page-content')
  pageContents.forEach(content => {
    content.classList.toggle('active', content.id === `${page}-page`)
  })

  // Update hash for shareability
  // location.hash = page
}

// ========================================
// Data Fetching
// ========================================

async function fetchData() {
  try {
    // Fetch expenses from backend
    const resp = await fetch(`${window.API_BASE}/api/expenses`)
    if (!resp.ok) throw new Error('Failed to fetch expenses')
    STATE.expenses = await resp.json()
    renderExpenses()
    renderSummary()
    renderCharts()
  } catch (err) {
    console.error('Error fetching data:', err)
    showSnackbar('Error loading data')
  }

  // Fetch AI history
  fetch(`${window.API_BASE}/api/ai/history`)
    .then(res => res.json())
    .then(data => {
      STATE.aiHistory = data || []
      renderAIHistory()
    })
    .catch(err => console.error('AI history error:', err))
}

// ========================================
// Render Expenses
// ========================================

function renderExpenses() {
  const container = document.getElementById('expense-list')
  if (!container) return

  if (STATE.expenses.length === 0) {
    container.innerHTML = '<tr><td colspan="6" style="padding: 20px; text-align: center; color: var(--text-secondary-dark);">No expenses yet. Add your first expense!</td></tr>'
    return
  }

  let html = ''
  STATE.expenses.forEach((exp, i) => {
    const date = new Date(exp.date).toLocaleDateString('en-IN', {
      day: 'numeric', month: 'short', year: 'numeric'
    })
    const payment = exp.payment_method || 'UPI'
    const categoryClass = `chip-${exp.category || 'general'}`
    const amountFormatted = formatINR(exp.amount)

    html += `
      <tr>
        <td>${exp.description || '—'}</td>
        <td>${date}</td>
        <td><span class="chip ${categoryClass}">${exp.category || 'General'}</span></td>
        <td class="amount">${amountFormatted}</td>
        <td>${payment}</td>
        <td>
          <button class="btn-icon delete-expense" data-id="${exp.id}" title="Delete">×</button>
        </td>
      </tr>
    `
  })

  container.innerHTML = html

  // Add delete listeners
  document.querySelectorAll('.delete-expense').forEach(btn => {
    btn.addEventListener('click', () => {
      const id = btn.getAttribute('data-id')
      deleteExpense(id)
    })
  })
}

function renderSummary() {
  const total = STATE.expenses.reduce((sum, exp) => sum + exp.amount, 0)
  const count = STATE.expenses.length

  // Calculate remaining allowance (assume ₹50,000 monthly)
  const allowance = 5000000 // 50000 in paise
  const remaining = allowance - total

  const summaryContainer = document.getElementById('summary-cards')
  if (!summaryContainer) return

  summaryContainer.innerHTML = `
    <div class="summary-card">
      <div class="label">Total Spent</div>
      <div class="value indian">₹${formatLargeNumber(total / 100)}</div>
    </div>
    <div class="summary-card">
      <div class="label">Remaining</div>
      <div class="value indian">₹${formatLargeNumber(remaining / 100)}</div>
    </div>
    <div class="summary-card">
      <div class="label">Expenses</div>
      <div class="value">${count}</div>
    </div>
  `
}

function formatINR(paise) {
  const rupees = paise / 100
  return rupees.toLocaleString('en-IN')
}

function formatLargeNumber(rupees) {
  return rupees.toLocaleString('en-IN')
}

// ========================================
// Render Charts (Chart.js)
// ========================================

function renderCharts() {
  // Daily expenses chart - simple bar chart
  const ctx = document.getElementById('daily-chart')
  if (!ctx) return

  // Group expenses by day
  const dayMap = {}
  STATE.expenses.forEach(exp => {
    const day = new Date(exp.date).toLocaleDateString('en-IN', { day: 'numeric' })
    if (!dayMap[day]) dayMap[day] = 0
    dayMap[day] += exp.amount
  })

  const days = Object.keys(dayMap).sort()
  const amounts = days.map(d => dayMap[d])

  new Chart(ctx, {
    type: 'bar',
    data: {
      labels: days,
      datasets: [{
        label: 'Expense (₹)',
        data: amounts,
        backgroundColor: 'rgba(16, 185, 129, 0.6)',
        borderColor: 'rgba(16, 185, 129, 1)',
        borderWidth: 1
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: { display: false },
        tooltip: {
          callbacks: {
            label: function(context) {
              return `₹${context.formattedValue.toLocaleString('en-IN')}`
            }
          }
        }
      },
      scales: {
        y: {
          beginAtZero: true,
          ticks: {
            callback: function(value) {
              return `₹${value.toLocaleString('en-IN')}`
            }
          }
        }
      }
    }
  })
}

// ========================================
// AI Chat
// ========================================

function initMIC() {
  // Check if Web Speech API is supported
  const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition
  const SpeechSynthesis = window.SpeechSynthesis

  if (!SpeechRecognition) {
    showSnackbar('Speech recognition not supported in this browser')
    return
  }

  STATE.recognition = new SpeechRecognition()
  STATE.recognition.continuous = false
  STATE.recognition.interimResults = true
  STATE.recognition.lang = 'en-IN'

  const micBtn = document.querySelector('.mic-btn')
  if (!micBtn) return

  micBtn.addEventListener('click', toggleRecording)

  // On result handling
  STATE.recognition.onresult = (event) => {
    const transcript = event.results[event.results.length - 1][0].transcript
    const interim = event.results[event.results.length - 1][0].isInterim

    // Add interim transcript
    const transcriptDiv = document.getElementById('transcript')
    if (interim && transcriptDiv) {
      transcriptDiv.textContent = `Listening: ${transcript}`
    }

    // If final result, send to AI
    if (!interim) {
      document.getElementById('ai-input').value = transcript
      sendAIMessage()
      // Reset mic
      STATE.isRecording = false
      updateMicButton(false)
    }
  }

  STATE.recognition.onerror = (event) => {
    console.error('Speech recognition error:', event.error)
    showSnackbar('Speech recognition error: ' + event.error)
    STATE.isRecording = false
    updateMicButton(false)
  }
}

function toggleRecording() {
  if (!STATE.recognition) return

  if (!STATE.isRecording) {
    STATE.isRecording = true
    updateMicButton(true)
    STATE.recognition.start()
    showSnackbar('Listening...')
  } else {
    STATE.recognition.stop()
    STATE.isRecording = false
    updateMicButton(false)
  }
}

function updateMicButton(isRecording) {
  const micBtn = document.querySelector('.mic-btn')
  if (!micBtn) return

  if (isRecording) {
    micBtn.classList.add('active')
    micBtn.textContent = 'Listening...'
  } else {
    micBtn.classList.remove('active')
    micBtn.textContent = 'Mic'
  }
}

async function sendAIMessage() {
  const aiInput = document.getElementById('ai-input')
  if (!aiInput) return

  const text = aiInput.value.trim()
  if (!text) return

  // Add user message to chat
  addAIMessage(text, 'user')
  aiInput.value = ''

  // Show typing indicator
  showTypingIndicator()

  // Call AI endpoint
  try {
    const resp = await fetch(`${window.API_BASE}/api/ai/chat`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ message: text })
    })

    const data = await resp.json()

    if (!resp.ok) {
      throw new Error(data.error || 'AI service error')
    }

    // Add AI response
    addAIMessage(data.response || 'Sorry, I could not process that.', 'ai')

    // Save to history
    saveAIHistory(text, data.response, 'ai')

  } catch (err) {
    console.error('AI chat error:', err)

    // Fallback: rule-based response
    const fallback = getRuleBasedResponse(text)
    addAIMessage(fallback, 'ai')
    showSnackbar('Using rule-based fallback (no API key)')
  } finally {
    hideTypingIndicator()
  }
}

function addAIMessage(text, sender) {
  const messagesContainer = document.getElementById('ai-messages')
  if (!messagesContainer) return

  const msgDiv = document.createElement('div')
  msgDiv.className = `message ${sender}`
  msgDiv.textContent = text

  messagesContainer.appendChild(msgDiv)
  messagesContainer.scrollTop = messagesContainer.scrollHeight
}

function showTypingIndicator() {
  const messagesContainer = document.getElementById('ai-messages')
  if (!messagesContainer) return

  const indicator = document.getElementById('typing-indicator')
  if (!indicator) {
    const div = document.createElement('div')
    div.id = 'typing-indicator'
    div.className = 'message ai'
    div.innerHTML = ' typing...'
    messagesContainer.appendChild(div)
    messagesContainer.scrollTop = messagesContainer.scrollHeight
  }
}

function hideTypingIndicator() {
  const indicator = document.getElementById('typing-indicator')
  if (indicator) {
    indicator.remove()
  }
}

function saveAIHistory(userMsg, aiResponse, sender) {
  fetch(`${window.API_BASE}/api/ai/history`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message: userMsg, response: aiResponse })
  }).catch(err => console.error('Failed to save history'))
}

function renderAIHistory() {
  const container = document.getElementById('ai-history-list')
  if (!container) return

  if (STATE.aiHistory.length === 0) {
    container.innerHTML = '<p style="color: var(--text-secondary-dark);">No chat history yet.</p>'
    return
  }

  let html = ''
  STATE.aiHistory.slice(-10).forEach((item, i) => {
    const time = new Date().toLocaleTimeString('en-IN', { hour: '2-digit', minute: '2-digit' })
    html += `
      <div style="margin-bottom: 12px; padding: 8px; background: var(--chip-dark-bg); border-radius: 8px;">
        <div style="font-size: 11px; color: var(--text-secondary-dark); margin-bottom: 4px;">${time}</div>
        <div style="font-size: 13px;"><strong>${item.sender === 'user' ? 'You' : 'AI'}:</strong> ${item.message}</div>
      </div>
    `
  })

  container.innerHTML = html
}

// ========================================
// Rule-based AI Fallback
// ========================================

function getRuleBasedResponse(message) {
  const lower = message.toLowerCase()

  // Budget/remaining questions
  if (lower.includes('remaining') || lower.includes('budget')) {
    const total = STATE.expenses.reduce((s, e) => s + e.amount, 0)
    const allowance = 5000000
    const remaining = allowance - total
    return `You have ₹${(remaining / 100).toLocaleString('en-IN')} remaining from your ₹50,000 monthly allowance.`
  }

  // Total spent
  if (lower.includes('total') || lower.includes('spent')) {
    const total = STATE.expenses.reduce((s, e) => s + e.amount, 0)
    return `You have spent ₹${(total / 100).toLocaleString('en-IN')} across ${STATE.expenses.length} expenses.`
  }

  // Top expenses
  if (lower.includes('top') || lower.includes('highest')) {
    const sorted = [...STATE.expenses].sort((a, b) => b.amount - a.amount)
    if (sorted.length > 0) {
      const top = sorted[0]
      return `Your highest expense is ₹${(top.amount / 100).toLocaleString('en-IN')} for "${top.description || '—'}" ${new Date(top.date).toLocaleDateString()}.`
    }
    return 'No expenses yet.'
  }

  // Category breakdown
  if (lower.includes('category')) {
    const categories = {}
    STATE.expenses.forEach(exp => {
      const cat = exp.category || 'General'
      categories[cat] = (categories[cat] || 0) + exp.amount
    }
    )
    const total = STATE.expenses.reduce((s, e) => s + e.amount, 0)
    if (Object.keys(categories).length > 0) {
      const topCat = Object.entries(categories).sort((a, b) => b[1] - a[1])[0]
      const percentage = ((topCat[1] / total) * 100).toFixed(1)
      return `Your top category is "${topCat[0]}" with ₹${(topCat[1] / 100).toLocaleString('en-IN')} (${percentage}% of total).`
    }
    return 'No categories yet.'
  }

  // Default friendly response
  return 'I understand you\'re asking about your expenses. Try asking about your remaining budget, total spent, top expenses, or category breakdown!'
}

// ========================================
// Expense CRUD
// ========================================

async function deleteExpense(id) {
  if (!confirm('Delete this expense?')) return

  try {
    const resp = await fetch(`${window.API_BASE}/api/expenses/${id}`, { method: 'DELETE' })
    if (!resp.ok) throw new Error('Failed to delete')

    // Remove from local state
    STATE.expenses = STATE.expenses.filter(exp => exp.id !== id)
    renderExpenses()
    renderSummary()
    renderCharts()
    showSnackbar('Expense deleted')
  } catch (err) {
    console.error('Delete error:', err)
    showSnackbar('Failed to delete expense')
  }
}

async function openAddExpenseModal() {
  // Show the add expense bar model
  const modal = document.getElementById('add-expense-modal')
  if (modal) {
    modal.classList.add('active')
    document.body.style.overflow = 'hidden'
  }
}

function closeAddExpenseModal() {
  const modal = document.getElementById('add-expense-modal')
  if (modal) {
    modal.classList.remove('active')
    document.body.style.overflow = ''
  }
}

async function submitExpenseForm() {
  const description = document.getElementById('expense-description').value.trim()
  const amount = parseInt(document.getElementById('expense-amount').value) || 0
  const category = document.getElementById('expense-category').value || 'general'
  const date = document.getElementById('expense-date').value || new Date().toISOString().split('T')[0]
  const paymentMethod = document.getElementById('expense-payment').value || 'UPI'

  if (!description) {
    showSnackbar('Please enter a description')
    return
  }

  if (amount <= 0) {
    showSnackbar('Please enter a valid amount')
    return
  }

  const expenseData = { description, amount, category, date, payment_method: paymentMethod }

  try {
    const resp = await fetch(`${window.API_BASE}/api/expenses`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(expenseData)
    })

    if (!resp.ok) throw new Error('Failed to add expense')

    // Add to state and re-render
    const newExpense = await resp.json()
    STATE.expenses.push(newExpense)
    renderExpenses()
    renderSummary()
    renderCharts()

    // Hide modal
    closeAddExpenseModal()
    showSnackbar('Expense added successfully')
  } catch (err) {
    console.error('Add expense error:', err)
    showSnackbar('Failed to add expense')
  }
}

// ========================================
// PDF Generation
// ========================================

function generatePDF() {
  const { jsPDF } = window.jspdf
  const doc = new jsPDF()

  // ---- Header: App logo/name ----
  // We'll use a simple text header since we don't have an SVG logo
  doc.setFillColor(10, 11, 26) // dark bg
  doc.setTextColor(248, 249, 255) // white text
  doc.setFontSize(20)
  doc.setFont('helvetica', 'bold')
  doc.text('Paisa Tracker', 14, 20)

  // Subtitle
  doc.setFontSize(10)
  doc.setFont('helvetica', 'normal')
  doc.text('Monthly Expense & Allowance Tracker', 14, 30)

  // User details block
  doc.setTextColor(248, 249, 255)
  doc.setFontSize(10)
  doc.setFont('helvetica', 'normal')
  const userName = STATE.user ? STATE.user.name : 'User'
  const theme = STATE.theme || 'dark'
  doc.text(`User: ${userName}`, 14, 40)
  doc.text(`Theme: ${theme.charAt(0).toUpperCase() + theme.slice(1)} mode`, 14, 50)

  // Summary totals
  const total = STATE.expenses.reduce((s, e) => s + e.amount, 0)
  const allowance = 5000000
  const remaining = allowance - total

  doc.setFillColor(16, 185, 129)
  doc.setTextColor(0, 0, 0)
  doc.setFontSize(12)
  doc.setFont('helvetica', 'bold')
  doc.rect(14, 58, 190, 12, 'F')
  doc.setTextColor(0, 0, 0)
  doc.text(`Total Spent: ₹${(total / 100).toLocaleString('en-IN')}`, 16, 63)

  doc.setFontSize(12)
  doc.text(`Remaining: ₹${(remaining / 100).toLocaleString('en-IN')}`, 16, 73)

  doc.text(`Monthly Allowance: ₹${(allowance / 100).toLocaleString('en-IN')}`, 16, 83)

  // Category breakdown
  const categories = {}
  STATE.expenses.forEach(exp => {
    const cat = exp.category || 'General'
    categories[cat] = (categories[cat] || 0) + exp.amount
  })

  let y = 98
  doc.setFontSize(10)
  doc.setFont('helvetica', 'normal')
  doc.setTextColor(0, 0, 0)

  if (Object.keys(categories).length > 0) {
    const sorted = Object.entries(categories).sort((a, b) => b[1] - a[1])
    for (let i = 0; i < Math.min(sorted.length, 5); i++) {
      const [cat, amt] = sorted[i]
      doc.text(`• ${cat}: ₹${(amt / 100).toLocaleString('en-IN')}`, 16, y)
      y += 6
    }
  } else {
    doc.text('No category data available', 16, y)
  }

  // Expense table
  y += 12
  doc.setFontSize(8)
  const columns = ['#', 'Description', 'Amount', 'Date', 'Category', 'Payment']
  const rows = STATE.expenses.map((exp, i) => [
    i + 1,
    exp.description || '—',
    `₹${(exp.amount / 100).toLocaleString('en-IN')}`,
    new Date(exp.date).toLocaleDateString('en-IN'),
    exp.category || '—',
    exp.payment_method || '—'
  ])

  // Table header
  doc.setFillColor(10, 11, 26)
  doc.setTextColor(248, 249, 255)
  doc.setFontSize(7)
  doc.setFont('helvetica', 'bold')
  let x = 14
  for (let j = 0; j < columns.length; j++) {
    doc.text(columns[j], x, y)
    x += 32 // approximate column width
  }

  // Table rows
  doc.setTextColor(248, 249, 255)
  doc.setFont('helvetica', 'normal')
  y += 6
  for (let i = 0; i < rows.length; i++) {
    const row = rows[i]
    x = 14
    for (let j = 0; j < row.length; j++) {
      doc.text(String(row[j]), x, y)
      x += 32
    }
    y += 5
    if (y > 270) {
      doc.addPage()
      y = 20
    }
  }

  // Save PDF
  doc.save('paisa-tracker-report.pdf')
}

// ========================================
// CSV Export
// ========================================

function generateCSV() {
  if (STATE.expenses.length === 0) {
    showSnackbar('No expenses to export')
    return
  }

  let csv = 'Description,Amount (₹),Date,Category,Payment Method\n'
  STATE.expenses.forEach(exp => {
    const amountInRupees = (exp.amount / 100).toLocaleString('en-IN')
    const date = new Date(exp.date).toLocaleDateString('en-IN')
    const desc = `"${exp.description || '—'}"`
    const cat = exp.category || 'General'
    const pay = exp.payment_method || '—'
    csv += `${desc},${amountInRupees},${date},${cat},${pay}\n`
  })

  // Trigger download
  const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' })
  const link = document.createElement('a')
  link.setAttribute('href', URL.createObjectURL(blob))
  link.setAttribute('download', `paisa-expenses-${new Date().toLocaleDateString()}.csv`)
  link.click()

  showSnackbar('CSV exported successfully')
}

// ========================================
// Snackbar
// ========================================

function showSnackbar(message) {
  const existing = document.querySelector('.snackbar')
  if (existing) existing.remove()

  const snackbar = document.createElement('div')
  snackbar.className = 'snackbar'
  snackbar.textContent = message
  document.body.appendChild(snackbar)

  // Show
  setTimeout(() => snackbar.classList.add('show'), 100)
  setTimeout(() => {
    snackbar.classList.remove('show')
    setTimeout(() => snackbar.remove(), 300)
  }, 3000)
}

// ========================================
// Export API helpers (for reference)
// These would be on the backend, but we reference them
// ========================================

// API endpoints used:
// GET    /api/expenses           - list all expenses
// POST   /api/expenses           - add new expense
// DELETE /api/expenses/:id       - delete expense
// GET    /api/summary            - monthly/today summary
// GET    /api/ai/chat            - AI chat (Gemini + fallback)
// POST   /api/ai/chat            - AI chat (POST)
// GET    /api/ai/history         - get chat history
// POST   /api/ai/history         - add to chat history
// GET    /api/recurring-bills    - list recurring bills
// POST   /api/recurring-bills    - add recurring bill
// PDF    /api/export/pdf         - server-side PDF (optional)
// CSV    client-side generation  - already implemented above