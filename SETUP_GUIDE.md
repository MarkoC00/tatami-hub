# Complete Project Setup Guide

## 🚀 Getting Started with Diplomski Project

This guide walks you through setting up both the backend (.NET) and frontend (Angular) applications for the Diplomski project.

## Prerequisites

### System Requirements
- Windows 10/11 or Linux/macOS
- Git for version control
- Visual Studio 2026 Community Edition (or compatible)
- .NET 10 SDK or later
- Node.js v20+ and npm v10+

### Verify Installations
```bash
# Check .NET version
dotnet --version

# Check Node and npm versions
node --version
npm --version
```

---

## Part 1: Backend (.NET) Setup

### 1.1 Open and Build Backend

```bash
cd C:\Users\MarkoC\source\repos\DiplomskiApi

# Open in Visual Studio
start DiplomskiApi.sln
```

Or in Visual Studio:
- File → Open → Solution
- Navigate to: `C:\Users\MarkoC\source\repos\DiplomskiApi\DiplomskiApi.sln`

### 1.2 Database Setup

1. **Create/Update Database**
   - Open Package Manager Console (View → Other Windows → Package Manager Console)
   - Run migrations:
	 ```
	 Update-Database
	 ```

2. **Seed Data** (if needed)
   - Navigate to Infrastructure project
   - Run seed commands or scripts

### 1.3 Build Backend Solution

In Visual Studio:
- Build → Build Solution (Ctrl+Shift+B)
- Or from command line:
  ```bash
  dotnet build
  ```

### 1.4 Run Backend

In Visual Studio:
- Press F5 or click Debug → Start Debugging
- Or from command line:
  ```bash
  cd Diplomski.Prezentacija
  dotnet run
  ```

**Backend will be available at**: `http://localhost:57699`

Verify the backend is running by visiting: `http://localhost:57699/turniri`

### 1.5 Key Backend Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/turniri` | List all tournaments |
| GET | `/turniri/{id}` | Get tournament by ID |
| POST | `/turniri` | Create new tournament |
| GET | `/klubovi` | List all clubs |
| GET | `/klubovi/{id}` | Get club by ID |
| GET | `/takmicari` | List all competitors |
| GET | `/takmicari/{id}` | Get competitor by ID |
| GET | `/takmicari?klubId={id}` | Get competitors by club |

---

## Part 2: Frontend (Angular) Setup

### 2.1 Navigate to Frontend Directory

```bash
cd C:\Users\MarkoC\source\repos\DiplomskiApi\diplomski-frontend
```

### 2.2 Install Dependencies

```bash
npm install
```

This installs all required npm packages including:
- Angular 19+ framework
- RxJS for reactive programming
- Angular Material (UI components)
- TypeScript
- And other dependencies

### 2.3 Configure Backend URL (if needed)

Edit: `src/app/core/services/api.service.ts`

```typescript
private apiUrl = 'http://localhost:57699';
```

Change the URL if your backend runs on a different address.

### 2.4 Start Development Server

**Option 1: Using npm**
```bash
npm start
```

**Option 2: Using PowerShell script (Windows)**
```powershell
.\start.ps1
```

**Option 3: Using npm directly**
```bash
ng serve --open
```

The frontend will automatically open at: `http://localhost:4200`

### 2.5 Verify Frontend is Working

1. Open browser to `http://localhost:4200`
2. Check if home page loads
3. Navigate to different sections:
   - Turniri (Tournaments)
   - Klubovi (Clubs)
   - Takmičari (Competitors)
   - Prijave (Registrations)
4. Verify data is loading from backend

---

## Development Workflow

### Backend Development

1. **Make changes** in Visual Studio
2. **Rebuild** (Ctrl+Shift+B)
3. **Restart** if database changes were made
4. **Test** endpoints using Postman or browser

### Frontend Development

1. **Make changes** in code editor
2. **Save** the file
3. **Hot reload** happens automatically
4. **Test** in browser at http://localhost:4200

### Typical Development Cycle

```
1. Backend running at http://localhost:57699
   ↓
2. Frontend running at http://localhost:4200
   ↓
3. Make changes to backend/frontend
   ↓
4. Test changes
   ↓
5. Commit to Git
```

---

## Troubleshooting

### Backend Issues

#### Port Already in Use
```bash
# Find process using port 57699
netstat -ano | findstr :57699

# Kill the process (replace PID with actual number)
taskkill /PID <PID> /F
```

#### Database Connection Error
- Verify connection string in `appsettings.json`
- Check SQL Server is running
- Run migrations: `dotnet ef database update`

#### Dependency Resolution Issues
```bash
dotnet clean
dotnet build
```

### Frontend Issues

#### Modules Not Found
```bash
rm -r node_modules
npm install
npm start
```

#### Port 4200 Already in Use
```bash
# Use different port
ng serve --port 4300
```

#### API Connection Failed
- Ensure backend is running on `http://localhost:57699`
- Check CORS settings in backend
- Verify firewall allows communication
- Check browser console for errors (F12)

---

## Building for Production

### Backend Build

```bash
cd Diplomski.Prezentacija
dotnet publish -c Release -o ./publish
```

Output files in: `./publish`

### Frontend Build

```bash
cd diplomski-frontend
npm run build
```

Output files in: `dist/diplomski-frontend/`

---

## Deployment

### Backend Deployment

1. Build release: `dotnet publish -c Release`
2. Deploy to Azure App Service, IIS, or Docker
3. Update database connection string
4. Update frontend API URL to point to deployed backend

### Frontend Deployment

1. Build: `npm run build`
2. Upload `dist/diplomski-frontend/` to:
   - Static hosting (Netlify, Vercel, GitHub Pages)
   - Azure Static Web Apps
   - AWS S3 + CloudFront
   - Your own web server

---

## Project Structure Overview

```
DiplomskiApi/
├── Diplomski.Domen/              # Domain/Business Logic
├── Diplomski.Aplikacija/         # Application Services
├── Diplomski.Infrastruktura/     # Data Access, Database
├── Diplomski.Prezentacija/       # API Endpoints, Configuration
├── Diplomski.Tests/              # Unit Tests
└── diplomski-frontend/           # Angular Frontend
	├── src/
	│   ├── app/
	│   │   ├── core/             # Models & Services
	│   │   ├── shared/           # Reusable Components
	│   │   └── features/         # Feature Pages
	│   ├── assets/
	│   │   └── styles/           # Global Theme
	│   └── styles.css
	├── angular.json
	├── package.json
	└── README.md
```

---

## Git Workflow

### Clone Repository
```bash
git clone https://github.com/MarkoC00/DiplomskiApi.git
cd DiplomskiApi
```

### Create Feature Branch
```bash
git checkout -b feature/your-feature-name
```

### Commit Changes
```bash
git add .
git commit -m "feat: description of changes"
git push origin feature/your-feature-name
```

### Create Pull Request
- Go to GitHub
- Create PR from your branch to `master`
- Request review from team members

---

## Testing

### Backend Unit Tests
```bash
cd Diplomski.Tests
dotnet test
```

### Frontend Unit Tests
```bash
cd diplomski-frontend
npm test
```

### End-to-End Tests (Frontend)
```bash
cd diplomski-frontend
npm run e2e
```

---

## Performance Optimization

### Backend
- Enable caching for repeated queries
- Use async/await for I/O operations
- Monitor database queries
- Implement pagination for large datasets

### Frontend
- Lazy load feature modules
- Use OnPush change detection
- Tree shake unused code
- Minify and compress bundles (done automatically in production build)

---

## Documentation

- **Backend**: Check endpoint documentation in `Diplomski.Prezentacija/Endpoints/`
- **Frontend**: See `diplomski-frontend/README.md` for detailed frontend guide
- **Architecture**: Review `IMPLEMENTATION_SUMMARY.md` in frontend folder
- **Migrations**: Database migrations in `Diplomski.Infrastruktura/Migrations/`

---

## Common Commands Reference

### Backend (.NET)
```bash
dotnet build                    # Build solution
dotnet run                      # Run project
dotnet test                     # Run tests
dotnet publish -c Release       # Build for production
dotnet ef database update       # Apply migrations
dotnet clean                    # Clean build artifacts
```

### Frontend (Angular)
```bash
npm install                     # Install dependencies
npm start                       # Start dev server
npm run build                   # Build for production
npm test                        # Run unit tests
npm run lint                    # Check code quality
ng serve --port 4300          # Use different port
```

### Git
```bash
git clone <url>                 # Clone repository
git checkout -b <branch>        # Create new branch
git add .                       # Stage changes
git commit -m "<message>"       # Commit changes
git push                        # Push to remote
git pull                        # Fetch and merge remote
```

---

## Need Help?

- **Backend Issues**: Check backend logs in Visual Studio Output window
- **Frontend Issues**: Open browser DevTools (F12) and check Console tab
- **API Connection**: Verify both backend and frontend are running
- **Database Issues**: Check SQL Server Management Studio

---

## Summary

✅ Backend: `http://localhost:57699`
✅ Frontend: `http://localhost:4200`
✅ Database: SQL Server (configured in appsettings.json)
✅ Git: https://github.com/MarkoC00/DiplomskiApi

**Ready to develop!** 🚀
