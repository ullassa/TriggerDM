# TriggerDM - Developer Quick Reference

## 🚀 Quick Commands

### Docker
```bash
# Start all services
docker-compose up -d

# Stop services
docker-compose down

# View logs
docker-compose logs -f backend
docker-compose logs -f frontend

# Rebuild after changes
docker-compose up -d --build

# Remove volumes
docker-compose down -v
```

### Backend (.NET)
```bash
# Build project
dotnet build

# Run API
dotnet run -p TriggerDM.API

# Run with watch
dotnet watch run -p TriggerDM.API

# Database migration
dotnet ef migrations add MigrationName -p TriggerDM.Persistence -s TriggerDM.API

# Apply migrations
dotnet ef database update -p TriggerDM.Persistence -s TriggerDM.API

# Seed data
dotnet run --project TriggerDM.API -- --seed

# Run tests
dotnet test

# Clean cache
dotnet clean
dotnet build
```

### Frontend (Angular)
```bash
# Install dependencies
npm install

# Start dev server
npm start

# Build for production
npm run build

# Run tests
npm test

# Generate component
ng generate component features/my-component

# Generate service
ng generate service core/services/my-service
```

---

## 📁 Project Structure

### Backend
```
backend/
├── TriggerDM.API/           # Controllers & startup
│   ├── Controllers/
│   ├── Middleware/
│   ├── Program.cs
│   └── appsettings.json
├── TriggerDM.Core/          # Entities & interfaces
│   ├── Entities/
│   ├── DTOs/
│   ├── Exceptions/
│   └── Interfaces/
├── TriggerDM.Infrastructure/ # Services
│   ├── Services/
│   └── Mapping/
└── TriggerDM.Persistence/   # Data access
    ├── Data/
    ├── Repositories/
    └── Migrations/
```

### Frontend
```
frontend/src/
├── app/
│   ├── core/               # Services & models
│   │   ├── services/
│   │   └── models/
│   ├── shared/             # Reusable components
│   │   ├── interceptors/
│   │   ├── guards/
│   │   └── components/
│   └── features/           # Feature modules
│       ├── auth/
│       ├── automations/
│       ├── dashboard/
│       └── billing/
├── environments/
├── index.html
├── main.ts
└── styles.css
```

---

## 🔑 Key Files

### Backend Configuration
- `appsettings.json` - Production config
- `appsettings.Development.json` - Dev config
- `Program.cs` - DI & startup setup

### Frontend Configuration
- `environment.ts` - Dev API URL
- `environment.prod.ts` - Production API URL
- `angular.json` - Build config
- `tsconfig.json` - TypeScript config

### Docker
- `docker-compose.yml` - Main orchestration
- `Dockerfile.backend` - Backend image
- `Dockerfile.frontend` - Frontend image
- `nginx.conf` - Reverse proxy config

---

## 🔗 API Base URLs

### Development
```
Frontend: http://localhost:4200
Backend:  http://localhost:5001/api/v1
Swagger:  http://localhost:5001/swagger
Database: localhost:5432
```

### Production
```
Frontend: https://triggerdm.app
Backend:  https://api.triggerdm.app/api/v1
```

---

## 🔐 Authentication Flow

1. **Register**
   ```bash
   POST /api/v1/auth/register
   Body: { email, password, firstName, lastName }
   ```

2. **Login**
   ```bash
   POST /api/v1/auth/login
   Body: { email, password }
   Response: { accessToken, refreshToken, user }
   ```

3. **Use Token**
   ```bash
   Authorization: Bearer {accessToken}
   ```

4. **Refresh Token** (when expired)
   ```bash
   POST /api/v1/auth/refresh
   Body: { refreshToken }
   ```

---

## 📡 Main API Endpoints

### Authentication
```
POST   /auth/register
POST   /auth/login
POST   /auth/refresh
```

### Automations
```
POST   /automations
GET    /automations
GET    /automations/{id}
PUT    /automations/{id}
PATCH  /automations/{id}/toggle
DELETE /automations/{id}
```

### Dashboard & Analytics
```
GET    /dashboard/stats
GET    /dmlogs
GET    /dmlogs/automation/{automationId}
```

### Billing
```
GET    /billing/subscriptions
POST   /billing/initiate
POST   /billing/verify
```

### Webhooks
```
GET    /webhooks/instagram    (verification)
POST   /webhooks/instagram    (events)
```

---

## 🗄️ Database Entities

### Main Tables
- `users` - User accounts
- `instagram_accounts` - Connected IG accounts
- `automations` - Automation configs
- `automation_keywords` - Trigger keywords
- `dm_logs` - DM history
- `subscriptions` - Plans
- `payments` - Payment records
- `webhook_events` - Webhook logs
- `usage_tracking` - Monthly usage

### Query Examples
```sql
-- Get user automations
SELECT * FROM automations WHERE user_id = '{userId}';

-- Get DM logs for automation
SELECT * FROM dm_logs WHERE automation_id = '{automationId}' ORDER BY sent_at DESC;

-- Count DMs sent this month
SELECT COUNT(*) FROM dm_logs 
WHERE user_id = '{userId}' AND sent_at >= date_trunc('month', CURRENT_DATE);

-- Check webhook events
SELECT * FROM webhook_events ORDER BY created_at DESC LIMIT 10;
```

---

## 🛠️ Common Tasks

### Add New API Endpoint

1. **Create DTO** in `Core/DTOs/`
2. **Add Controller method** in `API/Controllers/`
3. **Add Service method** in `Infrastructure/Services/`
4. **Add Repository method** if needed in `Persistence/Repositories/`
5. **Test with Swagger**

### Add New Component (Angular)

```bash
ng generate component features/my-feature
```

Then:
1. Update component TypeScript
2. Add HTML template
3. Add styling
4. Import in routing

### Add Database Migration

```bash
# Create migration
dotnet ef migrations add MigrationName -p TriggerDM.Persistence -s TriggerDM.API

# Apply migration
dotnet ef database update -p TriggerDM.Persistence -s TriggerDM.API
```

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

### E2E Tests
```bash
cd frontend
npm run e2e
```

---

## 📊 Monitoring & Logs

### Backend Logs
```bash
# Real-time logs
docker-compose logs -f backend

# Filter by level
grep "ERROR" logs/triggerdm-*.txt

# View Serilog structured logs
tail -f logs/triggerdm-*.txt
```

### Database
```bash
# Connect to PostgreSQL
docker exec -it triggerdm_postgres psql -U postgres -d triggerdm

# Useful queries
\dt                    # List tables
\d tablename          # Describe table
SELECT * FROM users;  # Query data
```

---

## 🚢 Deployment Checklist

- [ ] All environment variables configured
- [ ] Database migrations applied
- [ ] SSL/TLS certificates installed
- [ ] API keys set (Instagram, Razorpay)
- [ ] Webhook URLs configured
- [ ] Backup strategy in place
- [ ] Monitoring setup
- [ ] CI/CD pipeline configured
- [ ] Security headers enabled
- [ ] CORS properly configured

---

## 🐛 Debugging Tips

### Frontend
1. Open DevTools (F12)
2. Check Network tab for API calls
3. Check Console for errors
4. Check Application tab for localStorage tokens

### Backend
1. Check Swagger docs at /swagger
2. Set breakpoints in Visual Studio
3. Check Serilog logs
4. Use `dotnet watch run` for hot reload

### Database
```bash
# Connect and check
psql -U postgres -d TriggerDM

# Check connections
SELECT * FROM pg_stat_activity;

# Kill long-running query
SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE duration > interval '5 minutes';
```

---

## 🔑 Environment Variables

### Required for Production
```
ConnectionString=...
Jwt__SecretKey=...
Jwt__ExpirationMinutes=...
Instagram__AppId=...
Instagram__AppSecret=...
Razorpay__KeyId=...
Razorpay__KeySecret=...
Webhooks__Secret=...
ASPNETCORE_ENVIRONMENT=Production
```

### Optional
```
ASPNETCORE_URLS=
LOG_LEVEL=
CACHE_ENABLED=
RATE_LIMIT_ENABLED=
```

---

## 📚 Useful Resources

- [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [PostgreSQL Docs](https://www.postgresql.org/docs/)
- [Docker Documentation](https://docs.docker.com/)
- [Meta Graph API](https://developers.facebook.com/docs/graph-api)
- [Razorpay Docs](https://razorpay.com/docs/)

---

## 💡 Pro Tips

1. Use `dotnet watch run` for hot reload during development
2. Use Swagger UI to test endpoints
3. Use Angular DevTools Chrome extension
4. Keep Docker images small using multi-stage builds
5. Use `.env` files for local configuration
6. Always validate input on both client & server
7. Use database indexes for performance
8. Monitor API response times in production
9. Set up alerts for errors
10. Test webhook integration with ngrok locally

---

## 🆘 Quick Troubleshooting

| Problem | Solution |
|---------|----------|
| Port already in use | `lsof -i :5001` then kill process |
| Database won't connect | Check connection string in appsettings |
| JWT token expired | Use refresh endpoint to get new token |
| CORS error | Check CORS policy in Program.cs |
| npm dependencies | `rm -rf node_modules && npm install` |
| Build fails | `dotnet clean && dotnet build` |
| Migrations fail | Check SQL syntax and database state |

---

Last updated: 2024
For more info: See README.md, API_DOCUMENTATION.md, ARCHITECTURE.md
