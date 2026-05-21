# API Documentation - TriggerDM

## Base URL
- Development: `http://localhost:5001/api/v1`
- Production: `https://api.triggerdm.app/api/v1`

## Authentication

All endpoints (except `/auth/register`, `/auth/login`, `/billing/subscriptions`, and webhook verification) require JWT authentication.

### Headers
```
Authorization: Bearer {accessToken}
Content-Type: application/json
```

---

## Authentication API

### Register User
Create a new user account.

**Endpoint:** `POST /auth/register`

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "SecurePassword123",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response:** `201 Created`
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

---

### Login
Authenticate user and receive tokens.

**Endpoint:** `POST /auth/login`

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "SecurePassword123"
}
```

**Response:** `200 OK`
```json
{
  "success": true,
  "message": "Login successful",
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

---

### Refresh Token
Get a new access token using refresh token.

**Endpoint:** `POST /auth/refresh`

**Request Body:**
```json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

**Response:** `200 OK`
```json
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

---

## Automations API

### Create Automation
Create a new comment automation.

**Endpoint:** `POST /automations`

**Request Body:**
```json
{
  "instagramAccountId": "550e8400-e29b-41d4-a716-446655440000",
  "name": "Lead Capture",
  "description": "Automatically capture leads from link comments",
  "autoReplyMessage": "Hey! Thanks for your interest. Check your DMs for the exclusive link!",
  "optionalLink": "https://example.com/offer",
  "keywords": ["link", "guide", "ebook"],
  "useAIOptimization": false
}
```

**Response:** `201 Created`
```json
{
  "success": true,
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440001",
    "name": "Lead Capture",
    "description": "Automatically capture leads from link comments",
    "autoReplyMessage": "Hey! Thanks for your interest. Check your DMs for the exclusive link!",
    "optionalLink": "https://example.com/offer",
    "isActive": true,
    "triggerCount": 0,
    "successCount": 0,
    "failureCount": 0,
    "successRate": 0,
    "keywords": ["link", "guide", "ebook"],
    "createdAt": "2024-05-20T10:30:00Z"
  }
}
```

---

### Get All Automations
Retrieve all automations for the current user.

**Endpoint:** `GET /automations`

**Response:** `200 OK`
```json
{
  "success": true,
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440001",
      "name": "Lead Capture",
      "description": "Automatically capture leads from link comments",
      "autoReplyMessage": "Hey! Thanks for your interest. Check your DMs for the exclusive link!",
      "optionalLink": "https://example.com/offer",
      "isActive": true,
      "triggerCount": 150,
      "successCount": 145,
      "failureCount": 5,
      "successRate": 96.67,
      "keywords": ["link", "guide", "ebook"],
      "createdAt": "2024-05-20T10:30:00Z",
      "updatedAt": "2024-05-21T15:45:00Z"
    }
  ]
}
```

---

### Get Automation by ID
Retrieve a specific automation.

**Endpoint:** `GET /automations/{id}`

**Response:** `200 OK`
```json
{
  "success": true,
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440001",
    "name": "Lead Capture",
    "description": "Automatically capture leads from link comments",
    "autoReplyMessage": "Hey! Thanks for your interest. Check your DMs for the exclusive link!",
    "optionalLink": "https://example.com/offer",
    "isActive": true,
    "triggerCount": 150,
    "successCount": 145,
    "failureCount": 5,
    "successRate": 96.67,
    "keywords": ["link", "guide", "ebook"],
    "createdAt": "2024-05-20T10:30:00Z",
    "updatedAt": "2024-05-21T15:45:00Z"
  }
}
```

---

### Update Automation
Update an existing automation.

**Endpoint:** `PUT /automations/{id}`

**Request Body:**
```json
{
  "name": "Lead Capture - Updated",
  "description": "Updated description",
  "autoReplyMessage": "Updated message",
  "optionalLink": "https://example.com/new-link",
  "keywords": ["link", "guide"],
  "isActive": true
}
```

**Response:** `200 OK`
```json
{
  "success": true,
  "data": { /* Updated automation object */ }
}
```

---

### Toggle Automation Active Status
Enable or disable an automation.

**Endpoint:** `PATCH /automations/{id}/toggle`

**Response:** `200 OK`
```json
{
  "success": true,
  "message": "Automation is now active"
}
```

---

### Delete Automation
Delete an automation.

**Endpoint:** `DELETE /automations/{id}`

**Response:** `200 OK`
```json
{
  "success": true,
  "message": "Automation deleted"
}
```

---

## Dashboard API

### Get Dashboard Statistics
Retrieve dashboard stats including charts and top performing automations.

**Endpoint:** `GET /dashboard/stats`

**Response:** `200 OK`
```json
{
  "success": true,
  "data": {
    "totalDmsSent": 1250,
    "activeAutomations": 5,
    "connectedAccounts": 2,
    "averageSuccessRate": 95.8,
    "dmsSentThisMonth": 450,
    "dmsLimitThisMonth": 1000,
    "dmsPerDay": [
      { "label": "May 14", "value": 45 },
      { "label": "May 15", "value": 62 },
      { "label": "May 16", "value": 58 }
    ],
    "topAutomations": [
      {
        "name": "Lead Capture",
        "successCount": 145,
        "failureCount": 5,
        "successRate": 96.67
      }
    ]
  }
}
```

---

## DM Logs API

### Get All DM Logs
Retrieve paginated DM logs for the user.

**Endpoint:** `GET /dmlogs`

**Query Parameters:**
- `pageNumber` (int, default: 1)
- `pageSize` (int, default: 20)

**Response:** `200 OK`
```json
{
  "success": true,
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440002",
      "instaUsernameFrom": "instagram_user123",
      "messageSent": "Hey! Thanks for your interest. Check your DMs for the link!",
      "isSuccess": true,
      "errorMessage": null,
      "automationName": "Lead Capture",
      "sentAt": "2024-05-21T14:30:00Z"
    }
  ]
}
```

---

### Get Automation DM Logs
Retrieve DM logs for a specific automation.

**Endpoint:** `GET /dmlogs/automation/{automationId}`

**Query Parameters:**
- `pageNumber` (int, default: 1)
- `pageSize` (int, default: 20)

**Response:** `200 OK`
```json
{
  "success": true,
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440002",
      "instaUsernameFrom": "instagram_user123",
      "messageSent": "Hey! Thanks for your interest. Check your DMs for the link!",
      "isSuccess": true,
      "errorMessage": null,
      "automationName": "Lead Capture",
      "sentAt": "2024-05-21T14:30:00Z"
    }
  ]
}
```

---

## Billing API

### Get All Subscriptions
Retrieve all available subscription plans.

**Endpoint:** `GET /billing/subscriptions`

**Response:** `200 OK`
```json
{
  "success": true,
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440003",
      "planName": "Starter",
      "maxDmsPerMonth": 500,
      "maxAutomations": 3,
      "priceInPaise": 29900
    },
    {
      "id": "550e8400-e29b-41d4-a716-446655440004",
      "planName": "Pro",
      "maxDmsPerMonth": 5000,
      "maxAutomations": 20,
      "priceInPaise": 99900
    }
  ]
}
```

---

### Initiate Payment
Create a Razorpay order for subscription.

**Endpoint:** `POST /billing/initiate`

**Request Body:**
```json
{
  "subscriptionId": "550e8400-e29b-41d4-a716-446655440003"
}
```

**Response:** `200 OK`
```json
{
  "success": true,
  "data": {
    "orderId": "order_1234567890",
    "amount": "29900",
    "currency": "INR"
  }
}
```

---

### Verify Payment
Verify Razorpay payment signature.

**Endpoint:** `POST /billing/verify`

**Request Body:**
```json
{
  "razorpayOrderId": "order_1234567890",
  "razorpayPaymentId": "pay_1234567890",
  "razorpaySignature": "signature_hash"
}
```

**Response:** `200 OK`
```json
{
  "success": true,
  "message": "Payment verified successfully"
}
```

---

## Webhooks API

### Verify Webhook (GET)
Meta calls this endpoint to verify the webhook.

**Endpoint:** `GET /webhooks/instagram`

**Query Parameters:**
- `mode`: "subscribe"
- `challenge`: Challenge string from Meta
- `verify_token`: Your verification token

**Response:** `200 OK`
```
{
challenge_value}
```

---

### Webhook Events (POST)
Meta sends comment events to this endpoint.

**Endpoint:** `POST /webhooks/instagram`

**Headers:**
- `X-Hub-Signature-256`: HMAC SHA256 signature

**Request Body:**
```json
{
  "entry": [{
    "id": "entry_id",
    "time": 1621600000,
    "messaging": [{
      "sender": {
        "id": "1234567890",
        "username": "instagram_user"
      },
      "recipient": {
        "id": "business_account_id"
      },
      "timestamp": 1621600000,
      "message": {
        "mid": "mid_123",
        "text": "link"
      }
    }]
  }]
}
```

**Response:** `200 OK`
```json
{
  "success": true,
  "message": "Webhook processed"
}
```

---

## Error Responses

### 400 Bad Request
```json
{
  "success": false,
  "message": "Invalid request parameters",
  "errors": {
    "email": ["Email is required"],
    "password": ["Password must be at least 8 characters"]
  }
}
```

### 401 Unauthorized
```json
{
  "success": false,
  "message": "Invalid credentials or expired token"
}
```

### 403 Forbidden
```json
{
  "success": false,
  "message": "You do not have permission to access this resource"
}
```

### 404 Not Found
```json
{
  "success": false,
  "message": "Resource not found"
}
```

### 500 Internal Server Error
```json
{
  "success": false,
  "message": "An unexpected error occurred"
}
```

---

## Rate Limiting

API endpoints are rate-limited:
- 100 requests per minute for authenticated endpoints
- 20 requests per minute for public endpoints

**Rate Limit Headers:**
- `X-RateLimit-Limit`: Total requests allowed
- `X-RateLimit-Remaining`: Remaining requests
- `X-RateLimit-Reset`: Time when limit resets (Unix timestamp)

---

## Pagination

List endpoints support pagination via query parameters:
- `pageNumber`: Page number (1-based, default: 1)
- `pageSize`: Items per page (max: 100, default: 20)

**Example:**
```
GET /dmlogs?pageNumber=2&pageSize=50
```

---

## Versioning

The API uses URL-based versioning. Current version: `v1`

Future versions will be available at `/api/v2`, `/api/v3`, etc.

---

For more information, visit https://triggerdm.app/docs
