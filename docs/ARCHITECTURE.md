# TriggerDM - Architecture Overview

## 🏗️ System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                    Client Layer (Angular 19)                    │
├─────────────────────────────────────────────────────────────────┤
│ Standalone Components | RxJS | Material | TailwindCSS | Chart.js │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                  HTTP Interceptor & JWT Auth                    │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│        ASP.NET Core 8 Web API (Clean Architecture)              │
├─────────────────────────────────────────────────────────────────┤
│ • Controllers (REST Endpoints)                                   │
│ • Middleware (Exception Handling, Auth)                          │
│ • Filters & Extensions                                           │
└─────────────────────────────────────────────────────────────────┘
                                │
                    ┌───────────┼───────────┐
                    ▼           ▼           ▼
    ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
    │  Core Layer      │ │ Infrastructure   │ │  Persistence     │
    │ (Interfaces)     │ │ (Services)       │ │  (EF Core)       │
    ├──────────────────┤ ├──────────────────┤ ├──────────────────┤
    │ • Entities       │ │ • AuthService    │ │ • DbContext      │
    │ • DTOs           │ │ • AutomationSvc  │ │ • Repositories   │
    │ • Exceptions     │ │ • InstagramSvc   │ │ • Migrations     │
    │ • Interfaces     │ │ • WebhookSvc     │ │ • Configurations │
    │                  │ │ • PaymentSvc     │ │                  │
    │                  │ │ • MappingProfile │ │                  │
    └──────────────────┘ └──────────────────┘ └──────────────────┘
                                │
                                ▼
                    ┌──────────────────────┐
                    │    PostgreSQL 15     │
                    │    (PostgreSQL)      │
                    │                      │
                    │ • User Tables        │
                    │ • Automation Tables  │
                    │ • Logs & Analytics   │
                    │ • Subscriptions      │
                    └──────────────────────┘
                                │
                ┌───────────────┼───────────────┐
                ▼               ▼               ▼
        ┌──────────────────┐ ┌──────────────────┐
        │  Meta/Instagram  │ │    Razorpay      │
        │   Graph API      │ │    Payment       │
        │                  │ │   Gateway        │
        │ • Comment Events │ │ • Verify Payments│
        │ • Send DMs       │ │ • Create Orders  │
        │ • Token Refresh  │ │ • Process        │
        └──────────────────┘ └──────────────────┘
```

## Clean Architecture Layers

### 1. Presentation Layer (Frontend)
- **Angular 19 Standalone Components**
- Lazy-loaded modules for feature separation
- Reactive forms with RxJS
- Material UI + TailwindCSS
- JWT interceptor for auth
- Guard-based route protection

### 2. API Layer (Controllers)
- RESTful endpoints
- Request/Response DTOs
- Swagger documentation
- Input validation
- Exception middleware
- CORS handling

### 3. Business Logic Layer (Services)
- Authentication & Authorization
- Automation management
- Webhook processing
- DM sending logic
- Payment processing
- Analytics calculations

### 4. Data Access Layer (Repositories)
- Entity Framework Core
- Generic repository pattern
- Transaction management
- Query optimization

### 5. Database Layer
- PostgreSQL 15
- Optimized indexes
- Relationship constraints
- Migration versioning

## Data Flow

### 1. User Registration/Login Flow
```
User Input
    ↓
Angular Component
    ↓
HTTP POST /auth/register
    ↓
JWT Interceptor adds headers
    ↓
AuthController.Register()
    ↓
AuthService (Business Logic)
    ↓
UserRepository.CreateAsync()
    ↓
EF Core saves to PostgreSQL
    ↓
Response: User + Tokens
    ↓
Angular stores tokens in localStorage
    ↓
Redirect to Dashboard
```

### 2. Create Automation Flow
```
User fills form
    ↓
Angular Component
    ↓
HTTP POST /automations
    ↓
JWT Interceptor adds Authorization header
    ↓
AutomationsController.CreateAutomation()
    ↓
AutomationService validates & creates
    ↓
AutomationRepository saves to DB
    ↓
Keywords saved to automation_keywords table
    ↓
Response: Created Automation
    ↓
Angular adds to automations list
    ↓
Toast notification: "Success"
```

### 3. Webhook Processing Flow
```
Instagram Comment on Post/Reel
    ↓
Meta detects comment
    ↓
POST /webhooks/instagram (webhook event)
    ↓
WebhooksController verifies signature
    ↓
WebhookService.ProcessCommentWebhookAsync()
    ↓
Extract keywords from comment
    ↓
Query matching automations
    ↓
For each matched automation:
    ↓
    InstagramService.SendDmAsync()
    ↓
    Meta Graph API sends DM
    ↓
    DmLogRepository logs result
    ↓
    Update automation stats
    ↓
Return 200 OK to Meta
```

### 4. Payment Flow
```
User selects plan
    ↓
Click "Choose Plan"
    ↓
HTTP POST /billing/initiate
    ↓
PaymentService creates Razorpay order
    ↓
Response: OrderId, Amount, Currency
    ↓
Razorpay SDK initiates checkout
    ↓
User completes payment
    ↓
Razorpay callback with payment details
    ↓
HTTP POST /billing/verify
    ↓
PaymentService verifies signature
    ↓
Update user subscription
    ↓
Response: Payment successful
    ↓
Dashboard reflects new limits
```

## Database Schema

### Core Tables

```
users
├── id (PK)
├── email (UNIQUE)
├── password_hash
├── first_name
├── last_name
├── profile_image_url
├── is_email_verified
├── is_active
├── subscription_id (FK)
└── timestamps

instagram_accounts
├── id (PK)
├── user_id (FK)
├── instagram_user_id (UNIQUE)
├── username
├── display_name
├── access_token
├── refresh_token
├── token_expires_at
├── followers_count
├── is_active
└── timestamps

automations
├── id (PK)
├── user_id (FK)
├── instagram_account_id (FK)
├── name
├── description
├── auto_reply_message
├── optional_link
├── is_active
├── trigger_count
├── success_count
├── failure_count
└── timestamps

automation_keywords
├── id (PK)
├── automation_id (FK)
├── keyword
├── case_sensitive
├── match_count
└── created_at

dm_logs
├── id (PK)
├── user_id (FK)
├── automation_id (FK)
├── insta_user_id_from
├── insta_username_from
├── message_sent
├── is_success
├── error_message
├── retry_count
└── sent_at

subscriptions
├── id (PK)
├── plan_name (UNIQUE)
├── max_dms_per_month
├── max_automations
├── price_in_paise
└── razorpay_plan_id

payments
├── id (PK)
├── subscription_id (FK)
├── user_id (FK)
├── razorpay_order_id (UNIQUE)
├── razorpay_payment_id
├── amount_in_paise
├── currency
├── status
└── timestamps
```

## API Endpoints Structure

```
/api/v1/
├── /auth
│   ├── POST /register
│   ├── POST /login
│   └── POST /refresh
├── /automations
│   ├── POST / (create)
│   ├── GET / (list)
│   ├── GET /{id}
│   ├── PUT /{id}
│   ├── PATCH /{id}/toggle
│   └── DELETE /{id}
├── /dashboard
│   └── GET /stats
├── /dmlogs
│   ├── GET / (list all)
│   └── GET /automation/{automationId}
├── /billing
│   ├── GET /subscriptions
│   ├── POST /initiate
│   └── POST /verify
└── /webhooks
    ├── GET /instagram (verification)
    └── POST /instagram (events)
```

## Security Architecture

### Authentication
- JWT tokens with 1-hour expiration
- Refresh tokens for token renewal
- Bearer token in Authorization header
- Secure password hashing with BCrypt

### Authorization
- Route guards on protected endpoints
- User ID validation on sensitive operations
- Role-based access control ready

### Data Security
- Parameterized queries (EF Core prevents SQL injection)
- Input validation on all DTOs (FluentValidation)
- Sensitive data never exposed in error messages
- HTTPS enforced in production

### Webhook Security
- HMAC-SHA256 signature verification
- Webhook token validation
- Payload authenticity check

## Scalability Considerations

### Current Design
- Stateless API (horizontal scalable)
- Database connection pooling
- Async/await for non-blocking operations
- Clean dependency injection

### Future Enhancements
- Redis caching for session data
- Message queue for webhook processing
- Microservices separation
- API versioning support

## Monitoring & Logging

### Logging
- Serilog to console and files
- Structured logging with context
- Log levels: Information, Warning, Error
- Daily log rotation

### Metrics to Track
- API response times
- Error rates
- DM success rates
- Webhook processing latency
- Database query performance

## Deployment Architecture

### Docker Compose
```
docker-compose.yml
├── postgres (PostgreSQL 15)
├── backend (ASP.NET Core API)
└── frontend (Nginx + Angular)
```

### Environment Variables
- `ASPNETCORE_ENVIRONMENT`: Production/Development
- Database connection strings
- JWT secret keys
- External API credentials
- Webhook secrets

## Development Workflow

### Local Development
1. Frontend (Angular) on port 4200
2. Backend (ASP.NET) on port 5001
3. PostgreSQL on port 5432
4. Hot reload enabled

### Build Process
1. Frontend: Angular build → dist/TriggerDM
2. Backend: .NET publish → Release build
3. Docker build for containerization

### CI/CD Ready
- Docker images
- Environment-based configs
- Automated migrations
- Health checks

## Performance Optimization

### Frontend
- Lazy loading routes
- OnPush change detection
- Unsubscribe from RxJS on destroy
- Image optimization
- Minification & bundling

### Backend
- Database indexing
- Query optimization
- Caching strategy
- Async operations
- Connection pooling

### Database
- Indexes on frequently queried columns
- Composite indexes for joins
- Query plan analysis
- Regular maintenance

This architecture is designed to be:
- **Scalable**: Horizontal scaling ready
- **Maintainable**: Clean separation of concerns
- **Secure**: Multiple layers of security
- **Testable**: Mockable dependencies
- **Extensible**: Ready for new features
