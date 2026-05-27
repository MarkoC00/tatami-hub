# Diplomski Frontend - Angular Application

A modern Angular 19+ web application built with Angular Material for managing tournaments, clubs, competitors, and registrations. The frontend is designed with a mobile-first responsive approach and integrates seamlessly with the .NET backend API.

## Features

- **Tournament Management**: Browse, view details, and visualize tournament draws
- **Club Directory**: Manage and explore sports clubs
- **Competitor Profiles**: Search and manage competitor information
- **Registration System**: Handle tournament registrations and applications
- **Responsive Design**: Mobile-first approach supporting all device sizes
- **Dark Theme**: Modern dark gray and red color scheme
- **Real-time Data**: Integrated with backend API for live data
- **Tournament Draw Visualization**: View randomized competitor groupings by category

## Quick Start

### Prerequisites
- Node.js v20+ and npm v10+
- .NET backend running at `http://localhost:57699`

### Installation

```bash
cd diplomski-frontend
npm install
npm start
```

Navigate to `http://localhost:4200/`. The app will automatically reload on code changes.

## Project Structure

```
diplomski-frontend/
├── src/
│   ├── app/
│   │   ├── core/
│   │   │   ├── models/           # Data models
│   │   │   └── services/         # API and business logic services
│   │   ├── shared/
│   │   │   └── components/       # Reusable UI components
│   │   ├── features/
│   │   │   ├── home/
│   │   │   ├── turniri/          # Tournaments
│   │   │   ├── klubovi/          # Clubs
│   │   │   ├── takmicari/        # Competitors
│   │   │   └── prijave/          # Registrations
│   │   ├── layouts/
│   │   │   └── main-layout/
│   │   └── app.routes.ts
│   ├── assets/styles/            # Global theme and utilities
│   └── styles.css
├── angular.json
├── tsconfig.json
└── package.json
```

## Available Scripts

- `npm start` - Start development server (ng serve)
- `npm run build` - Build for production
- `npm test` - Run unit tests
- `npm run lint` - Lint TypeScript files

## Backend Integration

The application connects to the backend API at `http://localhost:57699`. Key endpoints:

- `GET /turniri` - List tournaments
- `GET /turniri/{id}` - Tournament details
- `GET /turniri/{id}/izvlacenje` - Tournament draw with randomized groupings
- `GET /klubovi` - List clubs
- `GET /takmicari` - List competitors
- `GET /prijave` - List registrations

## Architecture

### Design Principles
- **Standalone Components**: All components use Angular's standalone API
- **Service-Based State**: RxJS BehaviorSubjects for simple state management
- **Feature-Based Organization**: Code organized by business domains
- **Mobile-First Responsive**: CSS Grid/Flexbox with responsive breakpoints
- **Reusable Components**: Shared UI component library

### Styling
- Global CSS variables in `src/assets/styles/theme.css`
- Component-scoped styles
- Dark theme with primary red accent (#C41E3A)

## Routing

- `/` - Home
- `/turniri` - Tournament list
- `/turniri/:id` - Tournament detail & draw
- `/klubovi` - Club list
- `/klubovi/:id` - Club detail
- `/takmicari` - Competitor list
- `/takmicari/:id` - Competitor detail
- `/prijave` - Registrations

## Troubleshooting

### Build Fails
```bash
rm -rf node_modules dist
npm install
npm run build
```

### Backend Connection Issues
- Verify backend is running on `http://localhost:57699`
- Check CORS settings in backend
- Verify API endpoints are implemented

### Module Not Found
- Check file exists and path capitalization
- Run `npm install`
- Clear Angular cache: `ng cache clean`

## Deployment

### Production Build
```bash
npm run build -- --configuration production
```

### Docker
See Dockerfile in project root for containerized deployment.

### Static Hosting
Upload contents of `dist/diplomski-frontend/` to any static host (Netlify, Vercel, GitHub Pages, etc.).

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
