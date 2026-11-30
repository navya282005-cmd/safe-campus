# Deploying SafeCampus to a Public URL

Your project now includes a `Dockerfile` and `render.yaml` ready for cloud hosting.

## Option 1: Deploy to Render (Free Tier)
1. Create a GitHub repository and push `c:\Users\Admin\safety\SafeCampus`:
   ```powershell
   cd c:\Users\Admin\safety\SafeCampus
   git init
   git add .
   git commit -m "Initial SafeCampus app"
   git branch -M main
   git remote add origin https://github.com/<your-username>/safecampus.git
   git push -u origin main
   ```
2. Go to https://dashboard.render.com -> **New +** -> **Blueprint** (or **Web Service**).
3. Connect your GitHub repo. Render will detect `render.yaml` and `SafeCampus/Dockerfile` automatically.
4. Click **Apply** / **Create Web Service** — within a few minutes you'll get a live `https://safecampus-xxxx.onrender.com` URL.

## Option 2: Deploy to Railway
1. Push the folder to GitHub (same steps above).
2. Go to https://railway.app -> **New Project** -> **Deploy from GitHub repo**.
3. Set the **Root Directory** to `SafeCampus` so Railway uses `SafeCampus/Dockerfile`.
4. Generate a public domain under **Settings -> Networking -> Generate Domain**.

> **Note on SQLite:** SafeCampus uses local SQLite (`safecampus.db`). On free/ephemeral containers, data resets when the container restarts unless you attach a persistent disk/volume or switch to PostgreSQL/SQL Server.
