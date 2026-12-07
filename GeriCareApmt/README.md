# GERI Care – Appointment Booking Platform

A starter full-stack project for senior-friendly healthcare appointment booking.

## Stack
- Frontend: React + TypeScript + Vite + Material UI
- Backend: ASP.NET Core Web API (.NET 8) + EF Core
- Database: SQL Server (LocalDB for development)
- Authentication: ASP.NET Core Identity, authenticator-app TOTP MFA
- AI assistant: pluggable chat service (safe demo intent handler; connect Azure OpenAI before production)
- Subscription: plan catalogue and subscription API (payment gateway adapter placeholder)

## Run locally

### Prerequisites
.NET 8 SDK, Node.js 20+, SQL Server/LocalDB.

### API
```bash
cd backend/GeriCare.Api
dotnet restore
dotnet ef database update
dotnet run
```
Swagger: `https://localhost:7xxx/swagger` (use the URL printed by `dotnet run`).

### Frontend
```bash
cd frontend
npm install
cp .env.example .env
npm run dev
```
Frontend expects `VITE_API_BASE_URL=https://localhost:7001/api`; update it to the API URL printed by your local run.

## Included
- Senior-friendly landing page, doctor directory, appointment booking and appointment status
- Email/password registration and login endpoints
- MFA enrollment (authenticator TOTP) and MFA verification endpoints
- Subscription plans and member subscription page
- Chat endpoint with booking, availability and status intents
- SQL Server entities and API endpoints
- Swagger and CORS configuration

## Important production work
This is a runnable starter, not a certified clinical system. Before production:
1. Configure real email/SMS delivery, rate limiting, lockout, secure secrets and HTTPS.
2. Enforce MFA for all privileged roles; add recovery codes and audited account recovery.
3. Integrate a payment provider (Razorpay) using server-side order creation, signature verification, webhooks and idempotency.
4. Connect Azure OpenAI through a server-side service, use tool/function calling against authorized booking services, and never let the model invent availability or alter records without confirmation.
5. Add consent, privacy notices, retention controls, encryption, audit logs, backups, monitoring and applicable Indian DPDP/health-data compliance review.
6. Add integration/UI tests, accessibility testing and clinical/security review.
7. Replace demo doctor/department content with approved hospital data. Geri Care brand reference is used for layout inspiration; this project is not affiliated with or endorsed by the hospital.
