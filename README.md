# Festival Fusion - Festival Management Platform

A comprehensive festival management platform built with ASP.NET Core and Angular, designed to streamline festival organization, artist bookings, venue management, and sponsor coordination for creating unforgettable festival experiences.

```
   ______         __  _              __   ______           _           
  / ____/__  _____/ /_(_)   _____   / /  / ____/_  _______(_)___  ____ 
 / /_  / _ \/ ___/ __/ / | / / _ \ / /  / /_  / / / / ___/ / __ \/ __ \
/ __/ /  __(__  ) /_/ /| |/ / /_| / /  / __/ / /_/ (__  ) / /_/ / / / /
/_/    \___/____/\__/_/ |___/\___/_/  /_/    \__,_/____/_/\____/_/ /_/ 
                                                                        
              Your All-in-One Festival Management Platform
    ASP.NET Core 8.0 • Angular 17 • SQL Server • JWT Auth • RESTful API
```

## 🚀 Quick Start

### 1. Prerequisites

* .NET 8.0 SDK or later
* Node.js 18+ and npm
* SQL Server (Express or higher)
* Visual Studio 2022 or VS Code
* Git
* Angular CLI (`npm install -g @angular/cli`)

### 2. Clone & Configure

```bash
# Clone the repository
git clone https://github.com/EugeneMilford/Festival_Fusion.git
cd Festival_Fusion

# Update connection string in appsettings.json (API project)
# Navigate to FestivalFusion.API/appsettings.json
# Edit "FestivalConnectionString" to point to your SQL Server
```

### 3. Initialize Database

```bash
# Navigate to API project
cd FestivalFusion.API

# Apply database migrations
dotnet ef database update

# This creates the database schema and seeds:
# - Default user roles (Reader, Writer, Editor, Moderator)
# - Authentication tables (AspNetUsers, AspNetRoles)
# - Festival management tables
# - Initial demo data
```

### 4. Run the Application

```bash
# Terminal 1 - Run the API Backend
cd FestivalFusion.API
dotnet run
# API runs at: https://localhost:7164
# Swagger UI: https://localhost:7164/swagger

# Terminal 2 - Run the Angular UI
cd FestivalFusionUI
npm install
ng serve
# UI runs at: http://localhost:4200
```

**Access the application:**
- **Festival Fusion UI:** http://localhost:4200
- **API Documentation:** https://localhost:7164/swagger

---

## 📋 Overview

### Core Features

* ✅ **Festival Management** — Create, track, and manage festivals with complete details including themes, dates, and sponsors
* ✅ **Artist Profiles** — Comprehensive artist database with genres, countries, bios, and performance history
* ✅ **Venue Directory** — Manage festival venues with capacity, location, and facility information
* ✅ **Sponsor Management** — Track sponsors with contact details, partnerships, and contribution history
* ✅ **Blog System** — Share festival news, updates, and stories with featured articles
* ✅ **Contact System** — Built-in contact form for inquiries and customer support
* ✅ **JWT Authentication** — Secure token-based authentication with role-based access control
* ✅ **Responsive Design** — Mobile-ready interface built with Bootstrap and Angular Material
* ✅ **RESTful API** — Complete REST API with Swagger documentation

---

## 👥 User Roles & Permissions

### 📖 Reader — View-Only Access

**Permissions:**
* ✅ View all festivals, artists, venues, and sponsors
* ✅ Read blog posts and articles
* ✅ Browse festival information
* ✅ Access public content
* ❌ Cannot create, edit, or delete content

**Use Case:** Festival-goers, general public browsing events

---

### ✍️ Writer — Content Creation Access

**Permissions:**
* ✅ All Reader permissions
* ✅ Create new festivals, artists, venues, and sponsors
* ✅ Write and publish blog posts
* ✅ Submit content for review
* ❌ Cannot edit or delete existing content (except own drafts)
* ❌ Cannot modify published content

**Use Case:** Content creators, festival coordinators, marketing team

---

### ✏️ Editor — Full Content Management

**Permissions:**
* ✅ All Writer permissions
* ✅ Edit festivals, artists, venues, and sponsors
* ✅ Update blog posts and articles
* ✅ Modify existing content
* ✅ Review and approve submissions
* ❌ Cannot permanently delete records

**Use Case:** Content managers, senior coordinators, editorial team

---

### 👑 Moderator — Complete System Control

**Permissions:**
* ✅ All Editor permissions
* ✅ Delete festivals, artists, venues, and sponsors
* ✅ Remove inappropriate content
* ✅ Manage user roles and permissions
* ✅ Full database access
* ✅ System configuration

**Use Case:** System administrators, platform owners

---

## 💼 Platform Features

### Festival Management

```
Festival Properties:
├─> Festival Name & Description
├─> Featured Image URL
├─> Theme & Category
├─> Start & End Dates
├─> Sponsor Information
└─> Related Artists & Venues

Operations:
├─> Create new festivals
├─> Update festival details
├─> Delete festivals (Moderator only)
├─> Search & filter festivals
└─> View festival history
```

### Artist Management

```
Artist Properties:
├─> Artist Name & Bio
├─> Profile Image
├─> Genre & Music Style
├─> Country of Origin
└─> Performance History

Operations:
├─> Add new artists
├─> Update artist profiles
├─> Delete artists (Moderator only)
├─> Browse by genre/country
└─> Track festival appearances
```

### Venue Management

```
Venue Properties:
├─> Venue Name & Address
├─> Capacity & Facilities
├─> Venue Image
└─> Location Details

Operations:
├─> Register new venues
├─> Update venue information
├─> Delete venues (Moderator only)
└─> Search by capacity/location
```

### Blog & Content System

```
Blog Features:
├─> Title, Content, Category
├─> Featured Image
├─> Author Attribution
├─> Publish/Update Dates
├─> Published/Draft Status
└─> Featured Articles

Operations:
├─> Create blog posts (Writer+)
├─> Edit articles (Editor+)
├─> Delete posts (Moderator only)
├─> Feature important content
└─> Categorize articles
```

---

## 🛠️ Technology Stack

### Frontend (Angular)

| Technology | Version | Purpose |
|------------|---------|---------|
| **Angular** | 17.x | Frontend framework |
| **TypeScript** | 5.3+ | Primary language |
| **Bootstrap** | 5.3.6 | Responsive UI framework |
| **Bootstrap Icons** | 1.11.3 | Icon library |
| **RxJS** | 7.8+ | Reactive programming |
| **Angular Router** | 17.x | Navigation & routing |
| **HttpClient** | 17.x | API communication |

### Backend (ASP.NET Core)

| Technology | Version | Purpose |
|------------|---------|---------|
| **ASP.NET Core Web API** | 8.0 | RESTful API framework |
| **Entity Framework Core** | 8.0 | ORM for database operations |
| **ASP.NET Core Identity** | 8.0 | Authentication & user management |
| **SQL Server** | Latest | Primary database |
| **JWT Bearer Authentication** | 8.0 | Token-based security |
| **Swashbuckle** | Latest | API documentation (Swagger) |
| **Serilog** | Latest | Structured logging |

### Testing

| Tool | Version | Purpose |
|------|---------|---------|
| **xUnit** | Latest | Unit testing framework |
| **Moq** | Latest | Mocking library |

---

## 📁 Project Structure

```
Festival_Fusion/
├── FestivalFusion.API/              # Backend REST API
│   ├── Controllers/
│   │   ├── AuthController.cs        # User registration & login
│   │   ├── FestivalController.cs    # Festival CRUD operations
│   │   ├── ArtistController.cs      # Artist management
│   │   ├── VenueController.cs       # Venue operations
│   │   ├── SponsorController.cs     # Sponsor management
│   │   ├── BlogsController.cs       # Blog & content management
│   │   └── ContactController.cs     # Contact form handling
│   ├── Data/
│   │   ├── FestivalContext.cs       # Main database context
│   │   └── AuthDbContext.cs         # Authentication context
│   ├── Models/
│   │   ├── Domain/                  # Domain entities
│   │   │   ├── Festival.cs
│   │   │   ├── Artist.cs
│   │   │   ├── Venue.cs
│   │   │   ├── Sponsor.cs
│   │   │   ├── Blog.cs
│   │   │   └── Contact.cs
│   │   └── DTO/                     # Data transfer objects
│   │       ├── FestivalDto.cs
│   │       ├── ArtistDto.cs
│   │       ├── VenueDto.cs
│   │       ├── LoginRequestDto.cs
│   │       └── RegisterRequestDto.cs
│   ├── Repositories/
│   │   ├── Interface/               # Repository contracts
│   │   └── Implementation/          # Repository implementations
│   ├── Migrations/                  # EF Core migrations
│   ├── Program.cs                   # API entry point
│   └── appsettings.json             # API configuration
│
├── FestivalFusionUI/                # Angular Frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/
│   │   │   │   ├── components/
│   │   │   │   │   ├── navbar/      # Navigation component
│   │   │   │   │   ├── footer/      # Footer component
│   │   │   │   │   └── home/        # Landing page
│   │   │   │   ├── features/
│   │   │   │   │   ├── festival/    # Festival management
│   │   │   │   │   │   ├── festival-list/
│   │   │   │   │   │   ├── add-festival/
│   │   │   │   │   │   ├── edit-festival/
│   │   │   │   │   │   ├── models/  # TypeScript interfaces
│   │   │   │   │   │   └── services/
│   │   │   │   │   ├── artist/      # Artist management
│   │   │   │   │   ├── venue/       # Venue management
│   │   │   │   │   ├── sponsor/     # Sponsor management
│   │   │   │   │   ├── blog/        # Blog system
│   │   │   │   │   ├── contact/     # Contact form
│   │   │   │   │   └── about/       # About page
│   │   │   │   └── auth/            # Authentication
│   │   │   │       ├── login/
│   │   │   │       ├── register/
│   │   │   │       └── services/
│   │   │   └── app-routing.module.ts
│   │   ├── assets/                  # Images and static files
│   │   ├── environments/            # Environment configs
│   │   ├── index.html               # Main HTML
│   │   └── styles.css               # Global styles
│   ├── angular.json                 # Angular configuration
│   ├── package.json                 # npm dependencies
│   └── tsconfig.json                # TypeScript config
│
├── FestivalFusion.Tests/            # Unit & Integration Tests
│   ├── FestivalTests.cs
│   ├── ArtistTests.cs
│   └── VenueTests.cs
│
└── FestivalFusion.sln               # Solution file
```

---

## 🗄️ Database Schema

### Core Tables

```sql
-- Authentication
AspNetUsers              -- User accounts
AspNetRoles              -- User roles (Reader, Writer, Editor, Moderator)
AspNetUserRoles          -- User-role assignments
AspNetUserClaims         -- User claims
AspNetRoleClaims         -- Role claims

-- Festival Management
Festivals                -- Festival records
Artists                  -- Artist profiles
Venues                   -- Venue information
Sponsors                 -- Sponsor details
Blogs                    -- Blog posts and articles
Contacts                 -- Contact form submissions
```

### Entity Relationships

```
Festival
├── FestivalId (PK)
├── FestivalName
├── FestivalImageUrl
├── FestivalDescription
├── Theme
├── StartDate
├── EndDate
└── Sponsor

Artist
├── ArtistId (PK)
├── Name
├── ArtistImageUrl
├── Genre
├── Country
└── Bio

Venue
├── VenueId (PK)
├── Name
├── VenueImageUrl
├── Address
└── Capacity

Sponsor
├── SponsorId (PK)
├── Name
├── ContactEmail
├── Phone
└── Website

Blog
├── BlogId (PK)
├── Title
├── Content
├── Category
├── FeaturedImageUrl
├── Author
├── PublishedDate
��── UpdatedDate
├── IsPublished
└── IsFeatured

Contact
├── ContactId (PK)
├── Name
├── Surname
├── PhoneNumber
└── Message
```

---

## 🔐 Authentication & Security

### JWT Token-Based Authentication

Festival Fusion uses **JWT (JSON Web Token)** for secure, stateless authentication:

```json
{
  "email": "user@festivalfusion.com",
  "roles": ["Writer", "Editor"],
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "exp": 1735689600
}
```

**Security Features:**
* 🔒 **Password Requirements** — Configurable complexity rules
* 🎫 **JWT Tokens** — Secure API authentication
* ⏰ **Token Expiration** — Configurable token lifetime
* 🚫 **Role-Based Authorization** — Granular access control
* 🔐 **HTTPS Enforced** — All traffic encrypted
* 📝 **Audit Logging** — Activity tracking with Serilog
* 🛡️ **CORS Configuration** — Restricted cross-origin requests

---

## 🌐 API Endpoints

### Authentication (`/api/auth`)

```
POST   /api/auth/register          - Register new user
POST   /api/auth/login             - Login and receive JWT token
```

### Festivals (`/api/festival`)

```
GET    /api/festival               - Get all festivals [Auth]
GET    /api/festival/{id}          - Get festival by ID [Auth]
POST   /api/festival               - Create festival [Writer+]
PUT    /api/festival/{id}          - Update festival [Editor+]
DELETE /api/festival/{id}          - Delete festival [Moderator]
```

### Artists (`/api/artist`)

```
GET    /api/artist                 - Get all artists [Auth]
GET    /api/artist/{id}            - Get artist by ID [Auth]
POST   /api/artist                 - Add artist [Writer+]
PUT    /api/artist/{id}            - Update artist [Editor+]
DELETE /api/artist/{id}            - Delete artist [Moderator]
```

### Venues (`/api/venue`)

```
GET    /api/venue                  - Get all venues [Auth]
GET    /api/venue/{id}             - Get venue by ID [Auth]
POST   /api/venue                  - Add venue [Writer+]
PUT    /api/venue/{id}             - Update venue [Editor+]
DELETE /api/venue/{id}             - Delete venue [Moderator]
```

### Sponsors (`/api/sponsor`)

```
GET    /api/sponsor                - Get all sponsors [Auth]
GET    /api/sponsor/{id}           - Get sponsor by ID [Auth]
POST   /api/sponsor                - Add sponsor [Writer+]
PUT    /api/sponsor/{id}           - Update sponsor [Editor+]
DELETE /api/sponsor/{id}           - Delete sponsor [Moderator]
```

### Blogs (`/api/blogs`)

```
GET    /api/blogs                  - Get all blog posts [Auth]
GET    /api/blogs/{id}             - Get blog by ID [Auth]
POST   /api/blogs                  - Create blog post [Writer+]
PUT    /api/blogs/{id}             - Update blog post [Editor+]
DELETE /api/blogs/{id}             - Delete blog post [Moderator]
```

### Contact (`/api/contact`)

```
GET    /api/contact                - Get all contact messages [Auth]
POST   /api/contact                - Submit contact form [Auth]
DELETE /api/contact/{id}           - Delete contact message [Moderator]
```

---

## 🚀 Deployment

### API Deployment

```bash
cd FestivalFusion.API

# Publish for production
dotnet publish -c Release -o ./publish

# Update appsettings.Production.json
# - Set production connection string
# - Configure JWT Issuer and Key
# - Enable HTTPS redirection

# Deploy to:
# - Azure App Service
# - IIS
# - Docker
# - AWS Elastic Beanstalk
```

### UI Deployment

```bash
cd FestivalFusionUI

# Build for production
ng build --configuration production

# Output in dist/festival-fusion-ui/
# Deploy to:
# - Azure Static Web Apps
# - AWS S3 + CloudFront
# - Netlify
# - Vercel
```

### Database Migration

```bash
# Generate SQL script for production
cd FestivalFusion.API
dotnet ef migrations script -o ./migration.sql

# Apply to production database
# - Use SQL Server Management Studio
# - Or Azure SQL Database portal
```

---

## 🧪 Development Commands

### API Commands

```bash
# Build project
dotnet build

# Run API
dotnet run
# API: https://localhost:7164
# Swagger: https://localhost:7164/swagger

# Watch mode (auto-reload)
dotnet watch run

# Database migrations
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet ef database drop --force
dotnet ef migrations list

# Run tests
cd FestivalFusion.Tests
dotnet test
```

### UI Commands

```bash
# Install dependencies
npm install

# Run development server
ng serve
# UI: http://localhost:4200

# Build for production
ng build --prod

# Run tests
ng test

# Run linting
ng lint
```

---

## 🐛 Troubleshooting

### Issue: API Connection Failed

**Symptoms:** UI shows "Unable to connect to API"

**Solutions:**
1. Verify API is running: https://localhost:7164/swagger
2. Check `apiBaseUrl` in `environment.ts`
3. Ensure CORS is configured properly in API
4. Check browser console for CORS errors

### Issue: Database Connection Failed

**Symptoms:** API crashes with `SqlException`

**Solutions:**
1. Verify SQL Server is running
2. Check connection string in `appsettings.json`
3. Ensure database exists: `dotnet ef database update`
4. Test connection with SQL Server Management Studio

### Issue: JWT Token Invalid

**Symptoms:** API returns 401 Unauthorized

**Solutions:**
1. Clear browser localStorage and re-login
2. Check token expiration settings
3. Verify JWT Key and Issuer match between API settings
4. Inspect token at https://jwt.io

### Issue: Angular Build Errors

**Symptoms:** `ng build` fails

**Solutions:**
1. Delete `node_modules` and run `npm install`
2. Clear Angular cache: `ng cache clean`
3. Check for TypeScript version compatibility
4. Verify `@angular/cli` is installed globally

---

## 📄 License

This project is licensed under the **MIT License** - see the LICENSE file for details.
