# Paisa Tracker Deployment Guide

This project is designed for split deployment:
- **Frontend**: [Vercel](https://vercel.com/) (Static hosting) - config: [vercel.json](vercel.json)
- **Backend**: [Render](https://render.com/) (Web service) - config: [render.yaml](render.yaml)

## Required API Keys & Env Vars
Set these in your hosting environment (Render's Dashboard -> Environment):

- `GEMINI_API_KEY`: Required for AI chatbot functionality.
- `JWT_SECRET`: Generate a strong, unique secret key for JWT token signing.
- `FRONTEND_ORIGIN`: Set this to your production Vercel URL (e.g., `https://your-app.vercel.app`) to enable CORS for the backend.

The database is SQLite (`/data/expenses.db`). On Render, ensure persistent storage is configured if necessary, though this setup uses the default path `/opt/render/project/src/data/expenses.db`.
