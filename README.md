# Temple Booking System 🏛️

A comprehensive web application for managing temple services, bookings, and religious ceremonies. Built with .NET 8, featuring both Blazor Server web interface and RESTful API with dual database support.

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Blazor](https://img.shields.io/badge/Blazor-Server-purple)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-orange)
![License](https://img.shields.io/badge/License-MIT-green)

## 🏛️ Features

### Core Functionality
- **Service Management**: Browse and book various temple services
- **User Authentication**: Secure JWT-based authentication with Identity framework
- **Booking System**: Schedule appointments for religious ceremonies
- **Blog Platform**: Read articles about temple activities and spiritual content
- **Contact System**: Get in touch with temple administration
- **Responsive Design**: Works seamlessly on desktop and mobile devices
- **Dual Database Support**: Primary SQLite database with secondary SQL Server for audit logs

### Technical Features
- **Modern UI**: Built with MudBlazor for beautiful, Material Design components
- **Real-time Updates**: Blazor Server for interactive user experience
- **RESTful API**: Comprehensive API with Swagger documentation
- **Form Validation**: Comprehensive client and server-side validation
- **Session Management**: Secure user session handling with JWT tokens
- **Multi-Database Architecture**: SQLite for main data, SQL Server for audit logs and system configuration
- **Clean Architecture**: Separation of concerns with Core, Infrastructure, and Presentation layers

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd temple-booking-system
   ```

2. **Restore dependencies for the entire solution**
   ```bash
   dotnet restore
   ```

3. **Build the entire solution**
   ```bash
   dotnet build
   ```

### Running the Application

#### Option 1: Run API and Web separately (Recommended for development)

**Start the API Server:**
```bash
cd src/TempleBooking.API
dotnet run
```
The API will be available at:
- HTTPS: `https://localhost:50742`
- HTTP: `http://localhost:50744`
- Swagger UI: `https://localhost:50742/swagger`

**Start the Web Application:**
```bash
cd src/TempleBooking.Web
dotnet run
```
The web application will be available at `http://localhost:5000`

#### Option 2: Run Web Application only
```bash
cd src/TempleBooking.Web
dotnet run
```
Navigate to `http://localhost:5000` to access the application.

## 📁 Project Structure

```
temple-booking-system/
├── src/
│   ├── TempleBooking.API/              # RESTful API Layer
│   │   ├── Controllers/                # API Controllers
│   │   │   ├── AuthController.cs       # Authentication endpoints
│   │   │   ├── BookingsController.cs   # Booking management
│   │   │   ├── BlogController.cs       # Blog management
│   │   │   ├── ServicesController.cs   # Service management
│   │   │   └── SecondaryDbController.cs # Secondary database operations
│   │   ├── DTOs/                       # Data Transfer Objects
│   │   ├── Program.cs                  # API startup configuration
│   │   └── appsettings.json           # API configuration
│   │
│   ├── TempleBooking.Core/             # Domain Layer
│   │   └── Entities/                   # Domain entities
│   │       ├── ApplicationUser.cs      # User entity
│   │       ├── Booking.cs             # Booking entity
│   │       ├── Service.cs             # Service entity
│   │       └── BlogPost.cs            # Blog post entity
│   │
│   ├── TempleBooking.Infrastructure/   # Data Access Layer
│   │   └── Data/                       # Database contexts
│   │       ├── ApplicationDbContext.cs # Primary database context
│   │       └── SecondaryDbContext.cs   # Secondary database context
│   │
│   └── TempleBooking.Web/              # Presentation Layer (Blazor Server)
│       ├── Components/
│       │   ├── Layout/                 # Layout components
│       │   └── Pages/                  # Page components
│       ├── Services/                   # Application services
│       └── wwwroot/                    # Static files
│
├── backend/                            # Legacy backend files
├── frontend/                           # Legacy frontend files
├── TempleBooking.sln                   # Solution file
└── README.md
```

## 🛠️ Technology Stack

### Frontend
- **Blazor Server**: Interactive web UI framework
- **MudBlazor**: Material Design component library
- **HTML5 & CSS3**: Modern web standards
- **JavaScript**: Client-side interactivity

### Backend
- **.NET 8**: Latest .NET framework
- **ASP.NET Core**: Web application framework
- **ASP.NET Core Web API**: RESTful API services
- **Entity Framework Core**: Object-relational mapping
- **ASP.NET Core Identity**: User authentication and authorization
- **JWT Bearer Authentication**: Secure token-based authentication

### Database
- **SQLite**: Primary database for main application data
- **SQL Server LocalDB**: Secondary database for audit logs and system configuration
- **Entity Framework Core**: Database abstraction layer
- **Multiple DbContext Support**: Dual database architecture

### Development Tools
- **Visual Studio 2022**: Primary IDE
- **Swagger/OpenAPI**: API documentation and testing
- **Git**: Version control
- **NuGet**: Package management

### Architecture
- **Clean Architecture**: Separation of concerns
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Inversion of control
- **CORS**: Cross-origin resource sharing support

## 📋 Available Pages

### Public Pages
- **Home** (`/`): Welcome page with temple information
- **Services** (`/services`): Browse available temple services
- **Blog** (`/blog`): Read spiritual articles and temple news
- **Contact** (`/contact`): Contact form and temple information

### Authentication
- **Login** (`/login`): User authentication
- **Register** (`/register`): New user registration

### Booking System
- **Book Service** (`/book-service/{id}`): Service booking interface
- **My Bookings**: User's booking history (authenticated users)

## 🔌 API Endpoints

The API provides comprehensive endpoints for all application functionality:

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/logout` - User logout

### Services
- `GET /api/services` - Get all services
- `GET /api/services/{id}` - Get service by ID
- `POST /api/services` - Create new service (Admin)
- `PUT /api/services/{id}` - Update service (Admin)
- `DELETE /api/services/{id}` - Delete service (Admin)

### Bookings
- `GET /api/bookings` - Get user bookings
- `POST /api/bookings` - Create new booking
- `GET /api/bookings/{id}` - Get booking by ID
- `PUT /api/bookings/{id}` - Update booking
- `DELETE /api/bookings/{id}` - Cancel booking

### Blog
- `GET /api/blog` - Get all blog posts
- `GET /api/blog/{id}` - Get blog post by ID
- `POST /api/blog` - Create blog post (Admin)
- `PUT /api/blog/{id}` - Update blog post (Admin)
- `DELETE /api/blog/{id}` - Delete blog post (Admin)

### Secondary Database (Audit & Configuration)
- `GET /api/secondarydb/test-connection` - Test secondary database connection
- `GET /api/secondarydb/audit-logs` - Get audit logs
- `POST /api/secondarydb/audit-logs` - Create audit log
- `GET /api/secondarydb/system-config` - Get system configurations
- `POST /api/secondarydb/system-config` - Create/Update system configuration

## 🔧 Configuration

### Application Settings
The application uses `appsettings.json` and `appsettings.Development.json` for configuration:

#### API Configuration (`TempleBooking.API/appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=TempleBookingDb_Dev.db",
    "SecondaryConnection": "Server=(localdb)\\mssqllocaldb;Database=TempleBookingSecondary_Dev;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Key": "your-secret-key-here",
    "Issuer": "TempleBookingAPI",
    "Audience": "TempleBookingUsers",
    "ExpireMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

#### Web Configuration (`TempleBooking.Web/appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TempleBookingDb_Dev;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Database Configuration
- **Primary Database (SQLite)**: Used for main application data (users, bookings, services, blog posts)
- **Secondary Database (SQL Server)**: Used for audit logs and system configuration
- **Entity Framework Migrations**: Automatic database schema management

### Environment Variables
- `ASPNETCORE_ENVIRONMENT`: Set to `Development` for development mode
- `ASPNETCORE_URLS`: Configure listening URLs
- `JWT_SECRET_KEY`: JWT signing key for production

## 🗄️ Database Setup

### Initial Database Setup
The application uses Entity Framework Code First approach with automatic migrations.

1. **Install Entity Framework CLI tools** (if not already installed):
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Create and apply migrations** (for primary database):
   ```bash
   cd src/TempleBooking.API
   dotnet ef database update
   ```

3. **Secondary database** will be created automatically when first accessed through the API.

### Database Migrations
To create new migrations when you modify entities:

```bash
# For primary database (ApplicationDbContext)
dotnet ef migrations add MigrationName --context ApplicationDbContext

# For secondary database (SecondaryDbContext)
dotnet ef migrations add MigrationName --context SecondaryDbContext
```

## 🧪 Development

### Running in Development Mode
```bash
# Run API with development settings
cd src/TempleBooking.API
dotnet run --environment Development

# Run Web with development settings
cd src/TempleBooking.Web
dotnet run --environment Development
```

### Building for Production
```bash
# Build entire solution
dotnet build -c Release

# Publish API
cd src/TempleBooking.API
dotnet publish -c Release -o ./publish

# Publish Web
cd src/TempleBooking.Web
dotnet publish -c Release -o ./publish
```

### Testing the API
1. Start the API server
2. Navigate to `https://localhost:50742/swagger`
3. Use the Swagger UI to test endpoints
4. Test the secondary database connection via `/api/secondarydb/test-connection`

### Code Structure Guidelines
- **Controllers**: API endpoints in `/Controllers`
- **DTOs**: Data transfer objects in `/DTOs`
- **Entities**: Domain models in `/Core/Entities`
- **DbContexts**: Database contexts in `/Infrastructure/Data`
- **Components**: Reusable UI components in `/Components`
- **Pages**: Route-specific page components in `/Components/Pages`
- **Services**: Business logic and API communication in `/Services`

## 🔒 Security Features

- **JWT Authentication**: Secure token-based authentication
- **ASP.NET Core Identity**: Comprehensive user management
- **Password Hashing**: Secure password storage with bcrypt
- **Role-based Authorization**: Admin and user role separation
- **CORS Configuration**: Controlled cross-origin requests
- **Form Validation**: Client and server-side validation
- **CSRF Protection**: Anti-forgery token validation
- **Secure Headers**: Security-focused HTTP headers
- **Database Security**: Parameterized queries to prevent SQL injection

## 🎨 UI Components

The application uses MudBlazor components for a consistent, modern interface:
- **Navigation**: Responsive navigation drawer and app bar
- **Forms**: Validated input forms with error handling
- **Data Display**: Cards, tables, and lists for content presentation
- **Feedback**: Snackbars and dialogs for user notifications

## 📱 Responsive Design

The application is fully responsive and works on:
- **Desktop**: Full-featured experience
- **Tablet**: Optimized layout for medium screens
- **Mobile**: Touch-friendly interface for smartphones

## 🚀 Deployment

### Local Deployment

#### Deploy API
1. Build: `dotnet build -c Release`
2. Publish: `dotnet publish -c Release -o ./api-publish`
3. Run: `dotnet TempleBooking.API.dll`

#### Deploy Web Application
1. Build: `dotnet build -c Release`
2. Publish: `dotnet publish -c Release -o ./web-publish`
3. Run: `dotnet TempleBooking.Web.dll`

### Production Considerations

#### Database
- Configure production SQL Server connection strings
- Set up database backups
- Configure connection pooling
- Enable database logging

#### Security
- Configure HTTPS certificates
- Set strong JWT secret keys
- Enable CORS for specific domains only
- Configure secure headers

#### Performance
- Enable response compression
- Configure caching strategies
- Set up load balancing (if needed)
- Monitor application performance

#### Environment Variables
- `ASPNETCORE_ENVIRONMENT=Production`
- `JWT_SECRET_KEY`: Strong secret key for JWT signing
- `ConnectionStrings__DefaultConnection`: Production database connection
- `ConnectionStrings__SecondaryConnection`: Production secondary database connection

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/new-feature`
3. Commit changes: `git commit -am 'Add new feature'`
4. Push to branch: `git push origin feature/new-feature`
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📞 Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation

## 🔄 Version History

- **v1.0.0**: Initial release with core booking functionality
- **v1.1.0**: Added blog system and enhanced UI
- **v1.2.0**: Improved authentication and security features
- **v1.3.0**: Added RESTful API with Swagger documentation
- **v1.4.0**: Implemented dual database architecture with secondary SQL Server connection
- **v1.5.0**: Enhanced security with JWT authentication and role-based authorization

---

**Temple Booking System** - Connecting devotees with spiritual services through modern technology.