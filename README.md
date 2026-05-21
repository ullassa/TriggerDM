# TriggerDM - Instagram Comment Automation SaaS

![TriggerDM](docs/logo.png)

TriggerDM is a production-ready Micro SaaS application that automates Instagram comment replies. When users comment specific keywords on your Instagram posts/reels, the system automatically sends personalized DM replies with optional CTAs.

## 🎯 Key Features

### Core Automation
- **Keyword-based Triggers**: Set up multiple keywords that trigger automatic DM responses
- **Smart Matching**: Case-insensitive or case-sensitive keyword matching options
- **Instant DM Responses**: Automatically send DMs within seconds of comment detection
- **Multi-Account Support**: Manage multiple Instagram accounts
- **Automation Templates**: Pre-built templates for common use cases

### Analytics & Monitoring
- **Real-time Dashboard**: Live stats on DMs sent, success rates, and performance
- **DM Logs**: Complete history of all sent and failed messages
- **Performance Analytics**: Track which automations perform best
- **Success Rate Tracking**: Monitor automation effectiveness
- **Usage Tracking**: Monitor your monthly DM usage

### Subscription & Billing
- **Razorpay Integration**: Secure payment processing
- **Flexible Plans**: Different tiers based on DM volume and automations
- **Usage Limits**: Control based on subscription tier
- **Payment History**: Complete billing records

### Security & Reliability
- **JWT Authentication**: Secure token-based authentication
- **Webhook Verification**: Validate all incoming Meta webhooks
- **Token Refresh**: Automatic Instagram token refresh handling
- **Retry Logic**: Failed messages are retried automatically
- **Error Logging**: Comprehensive error tracking and logging

## 🏗️ Architecture

### Tech Stack

**Frontend:**
- Angular 19 (Standalone Components)
- TypeScript
- TailwindCSS
- RxJS
- Chart.js for analytics

**Backend:**
- ASP.NET Core 8 Web API
- Entity Framework Core 8
- PostgreSQL 15
- Serilog logging
- Clean Architecture pattern

**DevOps:**
- Docker & Docker Compose
- PostgreSQL 15
- Nginx reverse proxy

## 📁 Project Structure

```
TriggerDM/
├── backend/
│   ├── TriggerDM.API/           # REST API layer
│   ├── TriggerDM.Core/          # Business entities & interfaces
│   ├── TriggerDM.Infrastructure/ # Services & external integrations
│   └── TriggerDM.Persistence/   # Database context & repositories
├── frontend/
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/           # Core services & models
│   │   │   ├── shared/         # Shared components & services
│   │   │   └── features/       # Feature modules
│   │   └── environments/       # Environment configs
│   └── angular.json
├── docker/
│   ├── Dockerfile.backend
│   ├── Dockerfile.frontend
│   ├── docker-compose.yml
│   └── nginx.conf
└── docs/
    └── API_DOCUMENTATION.md
```

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- Node.js 20+ (for local frontend development)
- .NET 8 SDK (for local backend development)
- PostgreSQL 15

### Using Docker (Recommended)

```bash
# Navigate to project root
cd TriggerDM

# Start all services
docker-compose -f docker/docker-compose.yml up -d

# Services will be available at:
# Frontend: http://localhost:4200
# Backend API: http://localhost:5001/api/v1
# PostgreSQL: localhost:5432
```

### Local Development Setup

#### Backend Setup
```bash
cd backend

# Restore NuGet packages
dotnet restore

# Update database
dotnet ef database update -p TriggerDM.Persistence -s TriggerDM.API

# Run backend
dotnet run --project TriggerDM.API/TriggerDM.API.csproj
```

#### Frontend Setup
```bash
cd frontend

# Install dependencies
npm install

# Start development server
npm start

# Frontend will be available at http://localhost:4200
```

## 📚 API Documentation

### Authentication Endpoints

#### Register
```
POST /api/v1/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123",
  "firstName": "John",
  "lastName": "Doe"
}

Response: 201 Created
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "id": "guid",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

#### Login
```
POST /api/v1/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123"
}

Response: 200 OK
{
  "success": true,
  "message": "Login successful",
  "accessToken": "jwt_token_here",
  "refreshToken": "refresh_token_here",
  "user": {
    "id": "guid",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

### Automation Endpoints

#### Create Automation
```
POST /api/v1/automations
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "instagramAccountId": "guid",
  "name": "Lead Capture",
  "description": "Capture leads from link comments",
  "autoReplyMessage": "Hey! Thanks for your interest. Check your DMs for the link!",
  "optionalLink": "https://example.com",
  "keywords": ["link", "guide", "ebook"],
  "useAIOptimization": false
}

Response: 201 Created
```

#### Get Automations
```
GET /api/v1/automations
Authorization: Bearer {accessToken}

Response: 200 OK
{
  "success": true,
  "data": [
    {
      "id": "guid",
      "name": "Lead Capture",
      "isActive": true,
      "triggerCount": 150,
      "successCount": 145,
      "failureCount": 5,
      "successRate": 96.7,
      "keywords": ["link", "guide"],
      ...
    }
  ]
}
```

### Webhook Endpoints

#### Webhook Verification (GET)
```
GET /api/v1/webhooks/instagram
  ?mode=subscribe
  &challenge=challenge_string
  &verify_token=your_verify_token

Response: 200 OK
{
  challenge_string
}
```

#### Webhook Event (POST)
```
POST /api/v1/webhooks/instagram
X-Hub-Signature-256: sha256=signature
Content-Type: application/json

{
  "entry": [{
    "messaging": [{
      "sender": {
        "id": "instagram_user_id",
        "username": "instagram_username"
      },
      "message": {
        "text": "link"
      }
    }]
  }]
}

Response: 200 OK
{
  "success": true,
  "message": "Webhook processed"
}
```

## 🔐 Environment Configuration

Create `.env` file in backend:

```env
# Database
ConnectionString=Host=localhost;Port=5432;Database=triggerdm;Username=postgres;Password=postgres

# JWT
Jwt__SecretKey=your-super-secret-key-min-32-chars
Jwt__Issuer=TriggerDM
Jwt__Audience=TriggerDM-Users
Jwt__ExpirationMinutes=60

# Instagram/Meta
Instagram__AppId=your_instagram_app_id
Instagram__AppSecret=your_instagram_app_secret
Instagram__RedirectUri=https://localhost:7001/api/v1/instagram/callback

# Razorpay
Razorpay__KeyId=your_razorpay_key_id
Razorpay__KeySecret=your_razorpay_key_secret

# Webhooks
Webhooks__Secret=your_webhook_secret
Webhooks__VerifyToken=your_webhook_verify_token
```

## 📋 Database Schema

### Key Tables

- **Users**: User accounts and authentication
- **InstagramAccounts**: Connected Instagram business accounts
- **Automations**: Automation configurations
- **AutomationKeywords**: Keywords that trigger automations
- **DmLogs**: History of all DM activities
- **WebhookEvents**: Incoming webhook events from Meta
- **UsageTracking**: Monthly usage statistics per user
- **Subscriptions**: Available subscription plans
- **Payments**: Payment records

## 🔄 Workflow

1. **User Registration** → Create account with email/password
2. **Instagram Connection** → Connect Instagram Business account via OAuth
3. **Automation Setup** → Define keywords and auto-reply messages
4. **Comment Detection** → Meta webhook sends comment event
5. **Keyword Matching** → System matches comment against automation keywords
6. **DM Sending** → Auto DM sent to commenter
7. **Logging & Analytics** → Activity logged and statistics updated

## 🛡️ Security Features

- **JWT Authentication**: Stateless token-based authentication
- **HTTPS Only**: All communications encrypted
- **Webhook Signature Verification**: Validates Meta webhook authenticity
- **Rate Limiting**: Prevents API abuse
- **Input Validation**: FluentValidation for all DTOs
- **SQL Injection Protection**: Parameterized queries via EF Core
- **CORS Configuration**: Restricted to trusted origins
- **Error Handling**: Sensitive info never exposed in error messages

## 📈 Scaling Considerations

- **Database**: PostgreSQL with connection pooling
- **Caching**: Redis support for future scaling
- **Background Jobs**: Queue-based retry system
- **API Versioning**: Support for v1, v2, etc.
- **Microservices Ready**: Clean architecture allows easy separation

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

## 📊 Monitoring & Logging

- **Serilog**: Comprehensive logging to console and file
- **Application Insights**: Ready for Azure integration
- **Error Tracking**: All errors logged with context
- **Performance Metrics**: Track API response times

## 🚢 Deployment

### Docker Deployment
```bash
# Build images
docker-compose -f docker/docker-compose.yml build

# Push to registry
docker tag TriggerDM-backend your-registry/triggerdm-backend:latest
docker push your-registry/triggerdm-backend:latest

# Deploy
kubectl apply -f k8s/
```

### Environment-based Configuration
The app automatically selects configuration based on environment:
- Development: Local database, detailed logging
- Production: Remote database, optimized logging

## 🤝 Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📧 Support

For issues and questions:
- GitHub Issues: https://github.com/triggerdm/triggerdm/issues
- Email: support@triggerdm.app

## 🗺️ Roadmap

- [ ] AI-powered DM suggestions
- [ ] Team accounts & collaboration
- [ ] CSV lead export
- [ ] Scheduled DM campaigns
- [ ] Advanced analytics dashboard
- [ ] Mobile app (React Native)
- [ ] API for third-party integrations

---

Built with ❤️ by the TriggerDM team
# TriggerDM
