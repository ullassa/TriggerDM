# TriggerDM - Documentation Index

Welcome to TriggerDM! This is your complete guide to the project structure and how to get started.

## 📋 Quick Navigation

| Document | Purpose | Read Time |
|----------|---------|-----------|
| [README.md](README.md) | Project overview & quick start | 10 min |
| [docs/API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md) | API endpoint reference | 15 min |
| [docs/SETUP.md](docs/SETUP.md) | Detailed setup instructions | 20 min |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | System design & data flow | 15 min |
| [DEVELOPER_REFERENCE.md](DEVELOPER_REFERENCE.md) | Quick reference guide | 5 min |
| [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) | Complete project summary | 10 min |
| [CONTRIBUTING.md](CONTRIBUTING.md) | How to contribute | 5 min |

---

## 🚀 Getting Started (Choose One)

### I want to run it immediately (5 minutes)
→ Follow **[Quick Start in README](README.md#-quick-start)**

### I want to understand the system first
→ Read **[ARCHITECTURE.md](docs/ARCHITECTURE.md)**

### I'm a developer setting up local environment
→ Follow **[SETUP.md - Local Development](docs/SETUP.md#option-2-local-development-setup)**

### I want to understand all the API endpoints
→ Read **[API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md)**

### I need quick reference during development
→ Use **[DEVELOPER_REFERENCE.md](DEVELOPER_REFERENCE.md)**

---

## 📂 Project Structure Overview

```
TriggerDM/
│
├── 📖 Documentation (START HERE)
│   ├── README.md                    ← Main documentation
│   ├── PROJECT_SUMMARY.md           ← Complete project overview
│   ├── DEVELOPER_REFERENCE.md       ← Quick reference for devs
│   ├── CONTRIBUTING.md              ← How to contribute
│   ├── LICENSE                      ← MIT License
│   └── docs/
│       ├── API_DOCUMENTATION.md     ← All API endpoints
│       ├── SETUP.md                 ← Detailed setup guide
│       └── ARCHITECTURE.md          ← System design
│
├── 🔧 Backend (ASP.NET Core 8)
│   └── backend/
│       ├── TriggerDM.API/           ← Controllers & startup
│       ├── TriggerDM.Core/          ← Entities & interfaces
│       ├── TriggerDM.Infrastructure/← Services & integrations
│       └── TriggerDM.Persistence/   ← Database context & repos
│
├── 🎨 Frontend (Angular 19)
│   └── frontend/
│       ├── src/app/
│       │   ├── core/                ← Services & models
│       │   ├── shared/              ← Reusable components
│       │   └── features/            ← Feature modules
│       └── angular.json
│
├── 🐳 Docker & Deployment
│   ├── docker/
│   │   ├── Dockerfile.backend
│   │   ├── Dockerfile.frontend
│   │   ├── docker-compose.yml
│   │   └── nginx.conf
│   └── .gitignore
│
└── ⚙️ Configuration
    ├── appsettings.json
    ├── environment.ts
    └── environment.prod.ts
```

---

## 🎯 What This Project Does

TriggerDM is a **Micro SaaS application** that:

1. **Detects Instagram Comments** - Uses Meta webhooks to detect comments with specific keywords
2. **Matches Keywords** - Compares comment text against user-defined trigger keywords
3. **Sends Auto-Replies** - Automatically sends personalized DMs to commenters
4. **Tracks Analytics** - Shows success rates and performance metrics
5. **Manages Subscriptions** - Handles billing via Razorpay with usage limits

**Example**: User sets up keyword "link" → Someone comments "link" on their Instagram post → TriggerDM automatically sends them a DM with a personalized message and CTA link.

---

## 💡 Key Technologies

### Backend
- **Language**: C# (.NET 8)
- **Architecture**: Clean Architecture with 4 layers
- **Database**: PostgreSQL 15 + Entity Framework Core
- **API**: RESTful with JWT authentication
- **External APIs**: Meta Graph API, Razorpay

### Frontend
- **Framework**: Angular 19 (standalone components)
- **Language**: TypeScript
- **Styling**: TailwindCSS
- **Charts**: Chart.js via ng2-charts
- **State**: RxJS BehaviorSubjects

### DevOps
- **Containerization**: Docker
- **Orchestration**: Docker Compose
- **Reverse Proxy**: Nginx
- **Database**: PostgreSQL 15

---

## 📚 Documentation Overview

### README.md
**Best for**: Quick overview and first-time setup
- What is TriggerDM?
- Quick start with Docker
- Key features list
- Basic architecture diagram
- Troubleshooting

### API_DOCUMENTATION.md
**Best for**: API developers and integration
- All 20+ endpoints documented
- Request/response examples
- Authentication details
- Error codes
- Rate limiting
- Pagination

### SETUP.md
**Best for**: Setting up development environment
- Prerequisites
- Environment configuration
- Docker setup
- Local development setup
- Meta OAuth setup
- Razorpay configuration
- Webhook testing
- Troubleshooting

### ARCHITECTURE.md
**Best for**: Understanding system design
- System architecture diagrams
- Clean architecture layers
- Data flow diagrams
- Database schema
- API structure
- Scaling considerations

### DEVELOPER_REFERENCE.md
**Best for**: Quick reference during development
- Common commands
- API base URLs
- Project structure
- Key files
- Quick tasks
- Troubleshooting table

### PROJECT_SUMMARY.md
**Best for**: Complete project overview
- What's included
- Features implemented
- Code statistics
- How to get started
- Production-ready features
- Best practices implemented

---

## 🔐 Security & Authentication

### User Registration & Login
1. User registers with email/password
2. Password is hashed with BCrypt
3. User logs in, receives JWT tokens
4. Access token (1 hour) for API calls
5. Refresh token for getting new access token

### API Authentication
- All protected endpoints require Authorization header
- Format: `Authorization: Bearer {accessToken}`
- JWT validated with HS256 algorithm

### Webhook Security
- Meta webhooks include HMAC-SHA256 signature
- Signature verified before processing events
- Webhook secret stored securely

---

## 🚀 Deployment Options

### Option 1: Docker (Recommended)
```bash
docker-compose -f docker/docker-compose.yml up -d
```
- Easiest setup
- All dependencies included
- Single command deployment

### Option 2: Local Development
```bash
cd backend && dotnet run
cd frontend && npm start
```
- Full development experience
- Hot reload support
- Direct code debugging

### Option 3: Cloud Deployment
- Kubernetes manifests (in progress)
- AWS ECS/Fargate ready
- Azure App Service compatible
- GCP Cloud Run ready

---

## 📊 API Endpoints Summary

### Authentication (3 endpoints)
- `POST /auth/register` - Create account
- `POST /auth/login` - Login & get tokens
- `POST /auth/refresh` - Refresh access token

### Automations (6 endpoints)
- `POST /automations` - Create automation
- `GET /automations` - List all automations
- `GET /automations/{id}` - Get specific automation
- `PUT /automations/{id}` - Update automation
- `PATCH /automations/{id}/toggle` - Enable/disable
- `DELETE /automations/{id}` - Delete automation

### Dashboard (1 endpoint)
- `GET /dashboard/stats` - Get dashboard statistics

### DM Logs (2 endpoints)
- `GET /dmlogs` - List all DM logs
- `GET /dmlogs/automation/{id}` - Get logs for specific automation

### Billing (3 endpoints)
- `GET /billing/subscriptions` - List plans
- `POST /billing/initiate` - Start payment
- `POST /billing/verify` - Verify payment

### Webhooks (2 endpoints)
- `GET /webhooks/instagram` - Webhook verification
- `POST /webhooks/instagram` - Receive webhook events

**Total: 20+ fully documented endpoints**

---

## 🧪 Testing

### Backend Tests
```bash
cd backend
dotnet test
```

### Frontend Tests
```bash
cd frontend
npm test
```

### Manual API Testing
Use Swagger UI at: `http://localhost:5001/swagger`

---

## 🆘 Common Questions

### Q: How do I set up Instagram OAuth?
**A**: See [SETUP.md - Meta/Instagram OAuth Setup](docs/SETUP.md#metainstagram-oauth-setup)

### Q: How do I configure Razorpay for payments?
**A**: See [SETUP.md - Razorpay Setup](docs/SETUP.md#razorpay-setup)

### Q: What are the API rate limits?
**A**: 100 req/min for authenticated, 20 req/min for public (see [API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md#rate-limiting))

### Q: How do I add a new API endpoint?
**A**: See [DEVELOPER_REFERENCE.md - Add New API Endpoint](DEVELOPER_REFERENCE.md#add-new-api-endpoint)

### Q: How do I test webhooks locally?
**A**: See [SETUP.md - Test Webhook Locally](docs/SETUP.md#test-webhook-locally)

### Q: What's the database schema?
**A**: See [ARCHITECTURE.md - Database Schema](docs/ARCHITECTURE.md#database-schema)

---

## 🤝 Contributing

Want to contribute? See [CONTRIBUTING.md](CONTRIBUTING.md) for:
- How to set up development environment
- Code style guidelines
- Commit message format
- Pull request process
- Issue reporting

---

## 📜 License

This project is licensed under the MIT License - see [LICENSE](LICENSE) file.

---

## ✨ Ready to Get Started?

**Choose based on your role:**

- 👤 **Product Manager/Stakeholder** → Read [README.md](README.md)
- 🛠️ **Backend Developer** → Read [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) then [docs/SETUP.md](docs/SETUP.md)
- 🎨 **Frontend Developer** → Read [README.md](README.md) then [docs/SETUP.md](docs/SETUP.md)
- 🚀 **DevOps Engineer** → Read [docs/SETUP.md](docs/SETUP.md) and [docker-compose.yml](docker/docker-compose.yml)
- 📚 **API Developer** → Read [docs/API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md)
- 🔍 **System Architect** → Read [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

---

## 🚀 Quick Start

```bash
# 1. Clone the project
git clone https://github.com/triggerdm/triggerdm.git
cd TriggerDM

# 2. Start with Docker (simplest)
docker-compose -f docker/docker-compose.yml up -d

# 3. Access the application
# Frontend: http://localhost:4200
# Backend: http://localhost:5001/api/v1
# Swagger: http://localhost:5001/swagger
```

For detailed instructions, see [SETUP.md](docs/SETUP.md)

---

**Last Updated**: May 2024  
**Version**: 1.0.0 (Production Ready)  
**Status**: ✅ Ready to Deploy

For questions or issues, see [CONTRIBUTING.md](CONTRIBUTING.md) or open a GitHub issue.
