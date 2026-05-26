# Birthday Reminder — Setup Guide

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) + Angular CLI (`npm install -g @angular/cli`)
- A free [SendGrid account](https://sendgrid.com/) (for email)

---

## 1. Backend — ASP.NET Core API

### Configure secrets

Open `BirthdayReminder.Api/appsettings.json` and fill in:

```json
"Jwt": {
  "Key": "your-long-random-secret-at-least-32-chars"
},
"SendGrid": {
  "ApiKey": "SG.xxxx",
  "FromEmail": "you@yourdomain.com"
},
"Notification": {
  "RecipientEmail": "you@youremail.com",
  "DaysAhead": 7
}
```

### Run the API

```bash
cd BirthdayReminder.Api

# Create the initial EF migration (first time only)
dotnet ef migrations add InitialCreate
dotnet ef database update

# Start the API
dotnet run
```

The API will be available at `http://localhost:5000`.
Swagger UI: `http://localhost:5000/swagger`
Hangfire Dashboard: `http://localhost:5000/hangfire`

---

## 2. Frontend — Angular

```bash
cd birthday-reminder-app

npm install
npm start
```

The app will open at `http://localhost:4200`.

---

## 3. How it works

| What | How |
|------|-----|
| Register / Login | Creates a JWT; all requests include it automatically |
| Add friends | Fill in name, birthday, and the money history |
| Birthday check | Hangfire runs daily at 9am; checks all friends within 7 days |
| Email notification | SendGrid sends you a nicely formatted HTML email |

---

## 4. Triggering the job manually (for testing)

Visit `http://localhost:5000/hangfire`, find the `birthday-check` recurring job, and click **Trigger now**.

---

## 5. Project structure

```
BirthdayReminder.Api/
  Controllers/       AuthController, FriendsController
  Data/              AppDbContext
  DTOs/              Request/response shapes
  Helpers/           BirthdayHelper (days-until logic)
  Jobs/              BirthdayCheckJob (Hangfire)
  Models/            AppUser, Friend
  Services/          JwtService, EmailService

birthday-reminder-app/
  src/app/
    guards/          authGuard
    interceptors/    authInterceptor (attaches JWT)
    models/          TypeScript interfaces
    pages/           login, register, dashboard, friends
    services/        AuthService, FriendsService
```
