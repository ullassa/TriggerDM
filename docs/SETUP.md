# Setup Guide - TriggerDM

## Prerequisites

Before setting up TriggerDM, ensure you have:

- **Docker & Docker Compose** (Recommended)
- **Git**
- Node.js 20+ (for local frontend development)
- .NET 8 SDK (for local backend development)
- PostgreSQL 15 (if not using Docker)
- Visual Studio Code or JetBrains Rider

## Initial Setup

### 1. Clone Repository

```bash
git clone https://github.com/TriggerDM/TriggerDM.git
cd TriggerDM
```

### 2. Environment Configuration

#### Backend Configuration

Create `backend/TriggerDM.API/appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=triggerdm;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "SecretKey": "your-32-char-secret-key-here-min",
    "Issuer": "TriggerDM",
    "Audience": "TriggerDM-Users",
    "ExpirationMinutes": 60
  },
  "Instagram": {
    "AppId": "your-instagram-app-id",
    "AppSecret": "your-instagram-app-secret",
    "RedirectUri": "https://localhost:7001/api/v1/instagram/callback"
  },
  "Razorpay": {
    "KeyId": "your-razorpay-key-id",
    "KeySecret": "your-razorpay-key-secret"
  },
  "Webhooks": {
    "Secret": "your-webhook-secret-key",
    "VerifyToken": "your-verify-token-123"
  }
}
```

#### Frontend Configuration

Frontend uses `src/environments/environment.ts` for configuration:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5001/api/v1'
};
```

## Setup Options

### Option 1: Docker Setup (Recommended)

#### Start Services

```bash
cd docker
docker-compose up -d
```

This will start:
- PostgreSQL database
- Backend API (port 5001)
- Frontend app (port 4200)

#### Access Applications

- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:5001/api/v1
- **Swagger Docs**: http://localhost:5001/swagger

#### Database Migration

Migrations run automatically on app startup. If needed manually:

```bash
cd backend
dotnet ef database update -p TriggerDM.Persistence -s TriggerDM.API
```

#### Seed Data

To add demo data:

```bash
cd backend/TriggerDM.API
dotnet run -- --seed
```

---

### Option 2: Local Development Setup

#### Backend Setup

1. **Install Dependencies**
   ```bash
   cd backend
   dotnet restore
   ```

2. **Database Setup**
   ```bash
   # Ensure PostgreSQL is running on localhost:5432
   
   # Create database (if not exists)
   createdb triggerdm
   
   # Apply migrations
   dotnet ef database update -p TriggerDM.Persistence -s TriggerDM.API
   ```

3. **Run Backend**
   ```bash
   cd TriggerDM.API
   dotnet run
   ```
   
   Backend will be available at `https://localhost:7001` or `http://localhost:5001`

#### Frontend Setup

1. **Install Dependencies**
   ```bash
   cd frontend
   npm install
   ```

2. **Start Development Server**
   ```bash
   npm start
   ```
   
   Frontend will be available at `http://localhost:4200`

---

## Meta/Instagram OAuth Setup

### Create Instagram App

1. Go to [Facebook Developers](https://developers.facebook.com/)
2. Create a new app or use existing one
3. Add Instagram Basic Display product
4. Configure OAuth Redirect URIs:
   - Development: `http://localhost:4200/auth/callback`
   - Production: `https://yourdomain.com/auth/callback`

### Configure App IDs

Update in your environment config:

```json
{
  "Instagram": {
    "AppId": "your-app-id",
    "AppSecret": "your-app-secret",
    "RedirectUri": "http://localhost:4200/auth/callback"
  }
}
```

---

## Razorpay Setup

### Create Razorpay Account

1. Sign up at [Razorpay](https://razorpay.com)
2. Get API keys from dashboard
3. Copy Key ID and Key Secret

### Configure Keys

Update in environment config:

```json
{
  "Razorpay": {
    "KeyId": "rzp_test_xxxxx",
    "KeySecret": "xxxxxxxxxxxx"
  }
}
```

---

## Webhook Configuration

### Update Webhook URL in Meta App

1. Go to App Dashboard → Instagram → Webhooks
2. Set Callback URL: `https://yourdomain.com/api/v1/webhooks/instagram`
3. Set Verify Token: Match `Webhooks:VerifyToken` in config
4. Subscribe to comment events

### Test Webhook Locally

Use ngrok to expose local server:

```bash
ngrok http 5001
```

Then update webhook URL to: `https://your-ngrok-url/api/v1/webhooks/instagram`

---

## Testing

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

---

## Troubleshooting

### Database Connection Issues

**Error**: "Could not connect to server"

**Solution**:
```bash
# Ensure PostgreSQL is running
# For Docker:
docker-compose up -d postgres

# Check connection string
# Default: Host=localhost;Port=5432;Database=TriggerDM;Username=postgres;Password=postgres
```

### Port Already in Use

**Error**: "Port 5001 is already in use"

**Solution**:
```bash
# Find and kill process
lsof -i :5001
kill -9 <PID>

# Or use different port:
dotnet run -- --urls=http://localhost:5002
```

### npm Install Issues

**Error**: "Module not found"

**Solution**:
```bash
cd frontend
rm -rf node_modules package-lock.json
npm install
```

### JWT Token Issues

**Error**: "Invalid token"

**Solution**:
- Ensure `Jwt:SecretKey` is consistent across API restarts
- Check token expiration time
- Verify Authorization header format: `Bearer {token}`

---

## Useful Commands

### Backend

```bash
# Watch for changes and rebuild
dotnet watch run -p TriggerDM.API

# View logs
tail -f logs/TriggerDM-*.txt

# Database migrations
dotnet ef migrations add MigrationName -p TriggerDM.Persistence -s TriggerDM.API
dotnet ef database update -p TriggerDM.Persistence -s TriggerDM.API
```

### Frontend

```bash
# Development with hot reload
npm start

# Build for production
npm run build

# Run tests
npm test

# Run linting
ng lint
```

### Docker

```bash
# View logs
docker-compose logs -f

# Stop services
docker-compose down

# Rebuild after code changes
docker-compose up -d --build

# Access database
docker exec -it TriggerDM_postgres psql -U postgres -d TriggerDM
```

---

## Production Deployment

### Pre-deployment Checklist

- [ ] Update all environment variables
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Use strong `Jwt:SecretKey`
- [ ] Configure SSL/TLS certificates
- [ ] Set up database backups
- [ ] Configure monitoring/logging
- [ ] Review security settings

### Build for Production

```bash
# Backend
dotnet publish -c Release

# Frontend
npm run build -- --configuration production
```

### Deploy with Docker

```bash
docker-compose -f docker/docker-compose.prod.yml up -d
```

---

## Next Steps

1. Read [API Documentation](../docs/API_DOCUMENTATION.md)
2. Explore [README.md](../README.md)
3. Check out example requests in docs
4. Join community discussions

Need help? Check GitHub Issues or contact support@triggerdm.app
