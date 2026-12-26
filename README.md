# UserHub

A .NET 10 User Management System with authentication, email confirmation, user status management, and database-level unique email constraints.

## Links
- **Live Demo:** https://userhub-web-tnf1.onrender.com/
- **Video Walkthrough:** https://drive.google.com/file/d/18LSI74t_TcP6Wo0fLmxyxTWA_L_7A9F4/view

## Key Features
- User registration with email confirmation (**Resend HTTPS API**)
- Secure login & real-time session invalidation when blocked (`ActiveUserMiddleware` + `SecurityStampValidator`)
- User management table: select individual or all users, block, unblock, and delete
- Auto-redirect to login when all users (including current user) are blocked
- Storage-level unique email enforcement via PostgreSQL unique indices (`EmailIndex`, `IX_AspNetUsers_Email_Unique`) with `23505` error handling

## Tech Stack
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core & PostgreSQL
- ASP.NET Core Identity
- Resend API (HTTPS email delivery)
- Docker & Render