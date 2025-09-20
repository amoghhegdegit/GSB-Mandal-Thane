# Temple Booking System - Demo Login Credentials

This document contains demo login credentials for testing different user roles and functionalities in the Temple Booking System.

## 🔐 Demo User Accounts

### 1. Administrator Account
- **Email**: `admin@templebooking.com`
- **Password**: `Admin@123`
- **Role**: Admin
- **Permissions**: 
  - Full system access
  - User management (create, update, delete users)
  - Role assignment
  - System statistics and analytics
  - All booking and service management
  - Blog post moderation

### 2. Moderator Account
- **Email**: `moderator@templebooking.com`
- **Password**: `Moderator@123`
- **Role**: Moderator
- **Permissions**:
  - User management (view, update users)
  - System statistics viewing
  - Blog post moderation
  - Service management
  - Booking oversight

### 3. Regular User Accounts

#### Primary User Account
- **Email**: `user@templebooking.com`
- **Password**: `User@123`
- **Role**: User
- **Permissions**:
  - Create and manage own bookings
  - View temple services
  - Create and manage blog posts
  - Comment on blog posts
  - Update own profile

#### Additional User Account 1
- **Email**: `john.doe@example.com`
- **Password**: `John@123`
- **Role**: User
- **Name**: John Doe

#### Additional User Account 2
- **Email**: `jane.smith@example.com`
- **Password**: `Jane@123`
- **Role**: User
- **Name**: Jane Smith

## 🚀 How to Use Demo Accounts

### 1. Access the Application
- **Frontend (Blazor Web App)**: http://localhost:50745
- **API Backend**: http://localhost:5002
- **API Documentation (Swagger)**: http://localhost:5002/swagger

### 2. Login Process
1. Navigate to the login page on the web application
2. Enter the email and password from the credentials above
3. Click "Login" to authenticate

### 3. Testing Different Roles

#### As Administrator:
- Test user management features
- View system statistics
- Manage all bookings and services
- Moderate blog posts and comments

#### As Moderator:
- Test limited administrative features
- View user statistics
- Moderate content

#### As Regular User:
- Create temple service bookings
- Write and manage blog posts
- Comment on other posts
- Update personal profile

## 🔧 API Testing

You can also test the API directly using tools like Postman or curl:

### Login Endpoint
```
POST http://localhost:5002/api/auth/login
Content-Type: application/json

{
  "email": "admin@templebooking.com",
  "password": "Admin@123"
}
```

### Using the JWT Token
After successful login, use the returned JWT token in the Authorization header:
```
Authorization: Bearer <your-jwt-token>
```

## 📝 Features to Test

### For All Users:
- [ ] User registration and login
- [ ] Profile management
- [ ] Password reset functionality

### For Regular Users:
- [ ] Browse temple services
- [ ] Create service bookings
- [ ] View booking history
- [ ] Create blog posts
- [ ] Comment on blog posts
- [ ] Vote on posts and comments

### For Moderators:
- [ ] View user statistics
- [ ] Moderate blog posts
- [ ] Manage service bookings

### For Administrators:
- [ ] Complete user management
- [ ] Role assignment
- [ ] System analytics
- [ ] Content moderation
- [ ] Service management

## 🔄 Resetting Demo Data

If you need to reset the demo data:
1. Stop the API application
2. Delete the SQLite database files (`TempleBookingDb.db`, `TempleBookingDb_Dev.db`)
3. Restart the API application
4. The seeding process will recreate all demo users automatically

## 🛡️ Security Notes

- These are demo credentials for development/testing purposes only
- Never use these credentials in a production environment
- All demo users have confirmed email addresses for testing convenience
- Passwords follow the application's security policy requirements

## 📞 Support

If you encounter any issues with the demo accounts or need additional test scenarios, please check the application logs or create additional test users through the registration process.