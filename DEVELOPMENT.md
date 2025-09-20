# Development Guide

This guide provides detailed instructions for setting up and developing the Temple Booking System.

## 🛠️ Development Environment Setup

### Required Software

1. **Visual Studio 2022** (Recommended)
   - Download from: https://visualstudio.microsoft.com/
   - Workloads to install:
     - ASP.NET and web development
     - .NET desktop development

2. **Alternative: Visual Studio Code**
   - Download from: https://code.visualstudio.com/
   - Required extensions:
     - C# for Visual Studio Code
     - .NET Install Tool
     - Blazor WASM Debugging

3. **.NET 8 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Verify installation: `dotnet --version`

### Project Setup

1. **Clone and Navigate**
   ```bash
   git clone <repository-url>
   cd temple-booking-system/src/TempleBooking.Web
   ```

2. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

3. **Verify Setup**
   ```bash
   dotnet build
   dotnet run
   ```

## 🏗️ Architecture Overview

### Project Structure
```
TempleBooking.Web/
├── Components/
│   ├── Layout/                 # Layout components
│   │   ├── MainLayout.razor    # Main application layout
│   │   ├── NavMenu.razor       # Navigation menu
│   │   └── _Layout.cshtml      # HTML layout template
│   └── Pages/                  # Page components
│       ├── Home.razor          # Homepage
│       ├── Services.razor      # Services listing
│       ├── Blog.razor          # Blog listing
│       ├── BlogPost.razor      # Individual blog post
│       ├── Contact.razor       # Contact form
│       ├── Login.razor         # User login
│       ├── Register.razor      # User registration
│       └── BookService.razor   # Service booking
├── Services/                   # Application services
├── Models/                     # Data models and DTOs
├── wwwroot/                    # Static files
├── Program.cs                  # Application entry point
└── App.razor                   # Root component
```

### Key Technologies

- **Blazor Server**: Server-side rendering with SignalR
- **MudBlazor**: Material Design component library
- **ASP.NET Core**: Web framework and hosting
- **Entity Framework Core**: Data access (when implemented)

## 🧩 Component Development

### Creating New Pages

1. **Create the Razor Component**
   ```razor
   @page "/new-page"
   @using TempleBooking.Web.Models

   <PageTitle>New Page</PageTitle>

   <MudContainer MaxWidth="MaxWidth.Large">
       <MudText Typo="Typo.h3" GutterBottom="true">New Page</MudText>
       <!-- Your content here -->
   </MudContainer>

   @code {
       // Component logic here
   }
   ```

2. **Add Navigation Link**
   Update `Components/Layout/NavMenu.razor`:
   ```razor
   <MudNavLink Href="/new-page" Icon="@Icons.Material.Filled.NewReleases">
       New Page
   </MudNavLink>
   ```

### Component Best Practices

1. **Use MudBlazor Components**
   ```razor
   <!-- Good -->
   <MudButton Variant="Variant.Filled" Color="Color.Primary">
       Click Me
   </MudButton>

   <!-- Avoid plain HTML when MudBlazor equivalent exists -->
   <button class="btn btn-primary">Click Me</button>
   ```

2. **Implement Proper Error Handling**
   ```razor
   @code {
       private bool _loading = false;
       private string _errorMessage = "";

       private async Task HandleSubmit()
       {
           try
           {
               _loading = true;
               _errorMessage = "";
               // Your logic here
           }
           catch (Exception ex)
           {
               _errorMessage = ex.Message;
           }
           finally
           {
               _loading = false;
           }
       }
   }
   ```

3. **Use Proper Data Binding**
   ```razor
   <MudTextField @bind-Value="model.Name" 
                 Label="Name" 
                 Required="true"
                 RequiredError="Name is required" />
   ```

## 🎨 Styling Guidelines

### MudBlazor Theme
The application uses MudBlazor's default theme with customizations:

```razor
<MudThemeProvider />
<MudDialogProvider />
<MudSnackbarProvider />
```

### Custom CSS
Add custom styles in `wwwroot/css/site.css`:

```css
.custom-class {
    /* Your styles */
}
```

### Responsive Design
Use MudBlazor's responsive utilities:

```razor
<MudGrid>
    <MudItem xs="12" sm="6" md="4">
        <!-- Content -->
    </MudItem>
</MudGrid>
```

## 🔧 Configuration

### Development Settings
`appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.AspNetCore.SignalR": "Debug"
    }
  }
}
```

### Environment Variables
Set in `launchSettings.json`:
```json
{
  "environmentVariables": {
    "ASPNETCORE_ENVIRONMENT": "Development"
  }
}
```

## 🧪 Testing

### Running the Application
```bash
# Development mode
dotnet run

# Watch mode (auto-reload)
dotnet watch run

# Specific environment
dotnet run --environment Development
```

### Testing Checklist
- [ ] All pages load without errors
- [ ] Navigation works correctly
- [ ] Forms validate properly
- [ ] Responsive design works on different screen sizes
- [ ] No console errors in browser

## 🐛 Debugging

### Common Issues

1. **Build Errors**
   ```bash
   # Clean and rebuild
   dotnet clean
   dotnet build
   ```

2. **Missing Dependencies**
   ```bash
   # Restore packages
   dotnet restore
   ```

3. **Port Conflicts**
   - Check `launchSettings.json` for port configuration
   - Use different port: `dotnet run --urls "http://localhost:5001"`

### Debugging Tools

1. **Visual Studio Debugger**
   - Set breakpoints in `.razor` files
   - Use F5 to start debugging

2. **Browser Developer Tools**
   - Check console for JavaScript errors
   - Inspect network requests
   - Use Blazor debugging extensions

3. **Logging**
   ```csharp
   @inject ILogger<ComponentName> Logger

   @code {
       protected override void OnInitialized()
       {
           Logger.LogInformation("Component initialized");
       }
   }
   ```

## 📦 Package Management

### Adding New Packages
```bash
dotnet add package PackageName
```

### Current Dependencies
- `Microsoft.AspNetCore.App` (Framework)
- `MudBlazor` (UI Components)
- `Microsoft.AspNetCore.Authentication` (Auth)

## 🚀 Deployment

### Development Deployment
```bash
# Build for release
dotnet build -c Release

# Publish application
dotnet publish -c Release -o ./publish

# Run published app
cd publish
dotnet TempleBooking.Web.dll
```

### Production Considerations
- Configure HTTPS
- Set up proper logging
- Configure database connections
- Optimize for performance

## 📝 Code Standards

### Naming Conventions
- **Components**: PascalCase (`BookService.razor`)
- **Methods**: PascalCase (`HandleSubmit()`)
- **Fields**: camelCase with underscore (`_isLoading`)
- **Properties**: PascalCase (`IsVisible`)

### File Organization
- One component per file
- Group related components in folders
- Keep components focused and small

### Documentation
- Add XML comments for public methods
- Document complex business logic
- Keep README files updated

## 🔄 Version Control

### Git Workflow
1. Create feature branch: `git checkout -b feature/new-feature`
2. Make changes and commit: `git commit -m "Add new feature"`
3. Push branch: `git push origin feature/new-feature`
4. Create pull request

### Commit Messages
- Use present tense: "Add feature" not "Added feature"
- Be descriptive but concise
- Reference issues when applicable

## 📞 Getting Help

### Resources
- [Blazor Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor/)
- [MudBlazor Documentation](https://mudblazor.com/)
- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)

### Common Commands
```bash
# Check .NET version
dotnet --version

# List installed SDKs
dotnet --list-sdks

# Create new component
dotnet new razorcomponent -n ComponentName

# Add package
dotnet add package PackageName

# Remove package
dotnet remove package PackageName
```

---

Happy coding! 🎉