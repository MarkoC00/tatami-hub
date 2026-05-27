# Architecture Diagram

## Application Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────┐
│                      ANGULAR FRONTEND (Port 4200)                       │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                           │
│  ┌──────────────────────────────────────────────────────────────┐       │
│  │                    BROWSER (User Interface)                   │       │
│  ├──────────────────────────────────────────────────────────────┤       │
│  │                          App Component                        │       │
│  │                                                               │       │
│  │  ┌────────────────────────────────────────────────────────┐  │       │
│  │  │          MainLayout (Navigation & Shell)              │  │       │
│  │  ├────────────────────────────────────────────────────────┤  │       │
│  │  │  ┌──────────────┐        ┌──────────────────────────┐ │  │       │
│  │  │  │   Navbar     │        │   Router Outlet          │ │  │       │
│  │  │  │ (Navigation) │        │  (Page Content)          │ │  │       │
│  │  │  └──────────────┘        │                          │ │  │       │
│  │  │                          │  ┌─────────────────────┐ │ │  │       │
│  │  │                          │  │  Feature Pages:     │ │ │  │       │
│  │  │                          │  │  • Home             │ │ │  │       │
│  │  │                          │  │  • Turniri List     │ │ │  │       │
│  │  │                          │  │  • Turnir Detail    │ │ │  │       │
│  │  │                          │  │  • Klubovi List     │ │ │  │       │
│  │  │                          │  │  • Klub Detail      │ │ │  │       │
│  │  │                          │  │  • Takmicari List   │ │ │  │       │
│  │  │                          │  │  • Takmicar Detail  │ │ │  │       │
│  │  │                          │  │  • Prijave          │ │ │  │       │
│  │  │                          │  └─────────────────────┘ │ │  │       │
│  │  │  ┌──────────────┐        │                          │ │  │       │
│  │  │  │   Footer     │        │                          │ │  │       │
│  │  │  └──────────────┘        └──────────────────────────┘ │  │       │
│  │  └────────────────────────────────────────────────────────┘  │       │
│  │                                                               │       │
│  │  ┌────────────────────────────────────────────────────────┐  │       │
│  │  │           Shared Components (Reusable)                │  │       │
│  │  ├────────────────────────────────────────────────────────┤  │       │
│  │  │  Card    │ Button   │ Alert    │ Loading  │ etc.     │  │       │
│  │  └────────────────────────────────────────────────────────┘  │       │
│  │                                                               │       │
│  └──────────────────────────────────────────────────────────────┘       │
│                                  ▲                                       │
│                                  │ HTTP Calls                            │
│                                  ▼                                       │
│  ┌──────────────────────────────────────────────────────────────┐       │
│  │                    SERVICE LAYER                             │       │
│  ├──────────────────────────────────────────────────────────────┤       │
│  │                                                               │       │
│  │  ┌─────────────────────────────────────────────────────┐    │       │
│  │  │              ApiService                            │    │       │
│  │  │  (HTTP Client - Base URL: localhost:57699)         │    │       │
│  │  └─────────────────────────────────────────────────────┘    │       │
│  │                         ▲                                    │       │
│  │          ┌──────────────┼──────────────┐                    │       │
│  │          ▼              ▼              ▼                    │       │
│  │   ┌──────────────┐ ┌─────────────┐ ┌───────────────┐      │       │
│  │   │ TurnirService│ │KlubService  │ │TakmicarService│ ...  │       │
│  │   └──────────────┘ └─────────────┘ └───────────────┘      │       │
│  │                                                               │       │
│  │  Each service:                                                │       │
│  │  • Uses ApiService for HTTP calls                            │       │
│  │  • Manages component state with BehaviorSubject             │       │
│  │  • Returns Observables for reactive updates                 │       │
│  │  • Handles errors and caching                               │       │
│  │                                                               │       │
│  └──────────────────────────────────────────────────────────────┘       │
│                                                                           │
└─────────────────────────────────────────────────────────────────────────┘
								  │ HTTP
								  │ REST
								  │
		 ┌────────────────────────▼────────────────────────┐
		 │  .NET BACKEND (Port 57699)                      │
		 ├─────────────────────────────────────────────────┤
		 │                                                  │
		 │  ┌──────────────────────────────────────────┐  │
		 │  │       API Endpoints                      │  │
		 │  ├──────────────────────────────────────────┤  │
		 │  │  GET    /turniri                         │  │
		 │  │  GET    /turniri/{id}                    │  │
		 │  │  POST   /turniri                         │  │
		 │  │  GET    /klubovi                         │  │
		 │  │  GET    /takmicari                       │  │
		 │  │  GET    /takmicari?klubId={id}          │  │
		 │  │  etc.                                    │  │
		 │  └──────────────────────────────────────────┘  │
		 │                   │                             │
		 │                   ▼                             │
		 │  ┌──────────────────────────────────────────┐  │
		 │  │  Services & Business Logic               │  │
		 │  └──────────────────────────────────────────┘  │
		 │                   │                             │
		 │                   ▼                             │
		 │  ┌──────────────────────────────────────────┐  │
		 │  │  Data Repository Layer                   │  │
		 │  └──────────────────────────────────────────┘  │
		 │                   │                             │
		 │                   ▼                             │
		 │  ┌──────────────────────────────────────────┐  │
		 │  │  Database (SQL Server)                   │  │
		 │  └──────────────────────────────────────────┘  │
		 │                                                  │
		 └─────────────────────────────────────────────────┘
```

---

## Data Flow Example: Loading Tournaments

```
User Action
	│
	├─→ Clicks "Turniri" link
	│
	▼
Router
	│
	├─→ Routes to /turniri
	│
	▼
TurniriListComponent ngOnInit()
	│
	├─→ Calls turnirService.getAllTurniri()
	│
	▼
TurnirService
	│
	├─→ Calls apiService.get<Turnir[]>('/turniri')
	│
	▼
ApiService
	│
	├─→ HTTP GET request to backend
	│
	▼
Backend (/turniri endpoint)
	│
	├─→ Query database
	│
	├─→ Map entities to DTOs
	│
	├─→ Return JSON response
	│
	▼
ApiService receives response
	│
	├─→ Returns Observable<Turnir[]>
	│
	▼
TurnirService
	│
	├─→ Updates BehaviorSubject
	│
	├─→ Emits new value
	│
	▼
TurniriListComponent
	│
	├─→ Receives Observable update
	│
	├─→ Updates component.turniri array
	│
	▼
Template
	│
	├─→ Renders list with *ngFor
	│
	▼
Browser
	│
	└─→ Displays tournaments to user
```

---

## Component Hierarchy

```
AppComponent
│
└── MainLayoutComponent
	├── NavbarComponent
	├── RouterOutlet (Dynamic page content)
	│   │
	│   ├── HomeComponent
	│   │   ├── CardComponent (multiple)
	│   │   └── LoadingComponent
	│   │
	│   ├── TurniriListComponent
	│   │   ├── CardComponent (multiple)
	│   │   ├── ButtonComponent
	│   │   └── LoadingComponent
	│   │
	│   ├── TurnirDetailComponent
	│   │   ├── CardComponent (multiple)
	│   │   ├── AlertComponent
	│   │   └── LoadingComponent
	│   │
	│   ├── KlubowiListComponent
	│   │   ├── CardComponent (multiple)
	│   │   ├── ButtonComponent
	│   │   └── LoadingComponent
	│   │
	│   ├── KlubDetailComponent
	│   │   ├── CardComponent (multiple)
	│   │   ├── AlertComponent
	│   │   └── LoadingComponent
	│   │
	│   ├── TakmicariListComponent
	│   │   ├── CardComponent (multiple)
	│   │   ├── ButtonComponent
	│   │   └── LoadingComponent
	│   │
	│   ├── TakmicarDetailComponent
	│   │   ├── CardComponent (multiple)
	│   │   ├── AlertComponent
	│   │   └── LoadingComponent
	│   │
	│   └── PrijaveListComponent
	│       ├── CardComponent
	│       └── AlertComponent
	│
	└── FooterComponent
```

---

## State Management Flow

```
┌─────────────────────────────────┐
│    Service (e.g., TurnirService)│
├─────────────────────────────────┤
│                                  │
│ Private: BehaviorSubject<T>     │
│   ├─ klubovi$ Observable        │
│   ├─ selectedKlub$ Observable   │
│   └─ loading$ Observable        │
│                                  │
│ Public Methods:                  │
│   ├─ loadAllTurniri()           │
│   ├─ getTurnirById()            │
│   ├─ createTurnir()             │
│   ├─ updateTurnir()             │
│   └─ deleteTurnir()             │
│                                  │
└─────────────────────────────────┘
		 │
		 │ subscribe()
		 ▼
┌─────────────────────────────────┐
│     Component                    │
├─────────────────────────────────┤
│                                  │
│ turniri$: Observable<Turnir[]>  │
│ loading$: Observable<boolean>   │
│ error: string                    │
│                                  │
│ ngOnInit() {                     │
│   this.turniri$ =                │
│     this.service.turniri$        │
│ }                                │
│                                  │
└─────────────────────────────────┘
		 │
		 │ async pipe
		 ▼
┌─────────────────────────────────┐
│     Template                     │
├─────────────────────────────────┤
│                                  │
│ <app-card *ngFor=               │
│   "let turnir of turniri$">     │
│   ...                            │
│ </app-card>                      │
│                                  │
└─────────────────────────────────┘
```

---

## Directory Structure

```
diplomski-frontend/
│
├── src/
│   ├── app/
│   │   ├── core/
│   │   │   ├── models/
│   │   │   │   ├── klub.model.ts
│   │   │   │   ├── takmicar.model.ts
│   │   │   │   ├── turnir.model.ts
│   │   │   │   └── turnir-takmicar.model.ts
│   │   │   └── services/
│   │   │       ├── api.service.ts
│   │   │       ├── klub.service.ts
│   │   │       ├── takmicar.service.ts
│   │   │       ├── turnir.service.ts
│   │   │       └── turnir-takmicar.service.ts
│   │   │
│   │   ├── shared/
│   │   │   └── components/
│   │   │       ├── button/
│   │   │       ├── card/
│   │   │       ├── alert/
│   │   │       ├── loading/
│   │   │       ├── navbar/
│   │   │       └── footer/
│   │   │
│   │   ├── features/
│   │   │   ├── home/
│   │   │   ├── turniri/
│   │   │   │   └── pages/
│   │   │   │       ├── turniri-list/
│   │   │   │       └── turnir-detail/
│   │   │   ├── klubovi/
│   │   │   │   └── pages/
│   │   │   │       ├── klubovi-list/
│   │   │   │       └── klub-detail/
│   │   │   ├── takmicari/
│   │   │   │   └── pages/
│   │   │   │       ├── takmicari-list/
│   │   │   │       └── takmicar-detail/
│   │   │   └── prijave/
│   │   │       └── pages/
│   │   │           └── prijave-list/
│   │   │
│   │   ├── layouts/
│   │   │   └── main-layout/
│   │   │
│   │   ├── app.routes.ts
│   │   ├── app.config.ts
│   │   └── app.ts
│   │
│   ├── assets/
│   │   └── styles/
│   │       ├── theme.css
│   │       ├── breakpoints.css
│   │       └── utilities.css
│   │
│   ├── styles.css
│   └── main.ts
│
├── dist/                          # Build output
├── node_modules/                  # Dependencies
├── angular.json
├── tsconfig.json
├── tsconfig.app.json
├── package.json
├── package-lock.json
├── README.md
├── IMPLEMENTATION_SUMMARY.md
├── SETUP_GUIDE.md
├── FRONTEND_COMPLETE.md
├── start.ps1
└── start.sh
```

---

## API Request Flow

```
Browser
   │
   └─→ ng serve (development) or dist/ (production)
	   │
	   └─→ User clicks button/navigates
		   │
		   ├─→ Component calls Service.method()
		   │
		   ├─→ Service calls ApiService.get()/post()/etc.
		   │
		   └─→ ApiService creates HttpRequest
			   │
			   └─→ GET http://localhost:57699/endpoint
				   │
				   ├─→ Backend receives request
				   │
				   ├─→ Processes request
				   │
				   ├─→ Returns JSON response
				   │
				   └─→ Browser receives response
					   │
					   └─→ Component updates data
						   │
						   └─→ Template re-renders
							   │
							   └─→ User sees update
```

---

## This architecture provides:

✅ **Separation of Concerns**: Components, Services, Models clearly separated
✅ **Reusability**: Shared components used across multiple pages
✅ **Scalability**: Easy to add new features in features/ folder
✅ **Maintainability**: Clear structure and naming conventions
✅ **Testability**: Services can be tested independently
✅ **Performance**: Lazy loading and tree shaking
✅ **Type Safety**: Full TypeScript support throughout
✅ **Reactivity**: RxJS Observables for reactive updates

