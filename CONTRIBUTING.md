# Contributing to Temple Booking System

Thank you for your interest in contributing to the Temple Booking System! We welcome contributions from the community and are pleased to have you join us.

## 🤝 How to Contribute

### Reporting Issues

1. **Check existing issues** first to avoid duplicates
2. **Use the issue template** when creating new issues
3. **Provide detailed information** including:
   - Steps to reproduce the issue
   - Expected vs actual behavior
   - Environment details (OS, .NET version, browser)
   - Screenshots or error messages if applicable

### Suggesting Features

1. **Open a feature request** issue
2. **Describe the feature** in detail
3. **Explain the use case** and benefits
4. **Consider the impact** on existing functionality

### Code Contributions

#### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or VS Code
- Git
- Basic knowledge of C#, Blazor, and Entity Framework

#### Development Setup

1. **Fork the repository**
2. **Clone your fork**:
   ```bash
   git clone https://github.com/your-username/temple-booking-system.git
   cd temple-booking-system
   ```
3. **Create a feature branch**:
   ```bash
   git checkout -b feature/your-feature-name
   ```
4. **Install dependencies**:
   ```bash
   dotnet restore
   ```
5. **Build the project**:
   ```bash
   dotnet build
   ```

#### Making Changes

1. **Follow the coding standards** (see below)
2. **Write tests** for new functionality
3. **Update documentation** if needed
4. **Test your changes** thoroughly
5. **Commit your changes**:
   ```bash
   git add .
   git commit -m "feat: add new feature description"
   ```

#### Submitting Changes

1. **Push to your fork**:
   ```bash
   git push origin feature/your-feature-name
   ```
2. **Create a Pull Request**
3. **Fill out the PR template**
4. **Wait for review** and address feedback

## 📝 Coding Standards

### C# Code Style

- Use **PascalCase** for public members
- Use **camelCase** for private fields and local variables
- Use **meaningful names** for variables and methods
- Add **XML documentation** for public APIs
- Follow **SOLID principles**

### File Organization

- **Controllers**: Place in `/Controllers` directory
- **DTOs**: Place in `/DTOs` directory
- **Entities**: Place in `/Core/Entities` directory
- **Services**: Place in `/Services` directory
- **Components**: Place in `/Components` directory

### Database Changes

- **Create migrations** for schema changes
- **Use descriptive migration names**
- **Test migrations** on clean database
- **Update seed data** if necessary

### API Guidelines

- **Use RESTful conventions**
- **Return appropriate HTTP status codes**
- **Include proper error handling**
- **Add Swagger documentation**
- **Validate input parameters**

### UI Guidelines

- **Use MudBlazor components** consistently
- **Follow Material Design principles**
- **Ensure responsive design**
- **Add proper accessibility attributes**
- **Test on multiple browsers**

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test src/TempleBooking.Tests
```

### Writing Tests

- **Unit tests** for business logic
- **Integration tests** for API endpoints
- **UI tests** for critical user flows
- **Database tests** for data access layer

### Test Guidelines

- **Use descriptive test names**
- **Follow AAA pattern** (Arrange, Act, Assert)
- **Mock external dependencies**
- **Test edge cases** and error conditions

## 📋 Pull Request Guidelines

### PR Requirements

- [ ] **Descriptive title** and description
- [ ] **Link to related issue** (if applicable)
- [ ] **Tests added/updated** for changes
- [ ] **Documentation updated** (if needed)
- [ ] **No merge conflicts**
- [ ] **All checks passing**

### PR Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
- [ ] Unit tests pass
- [ ] Integration tests pass
- [ ] Manual testing completed

## Checklist
- [ ] Code follows style guidelines
- [ ] Self-review completed
- [ ] Documentation updated
- [ ] No new warnings introduced
```

## 🔍 Code Review Process

1. **Automated checks** must pass
2. **At least one reviewer** approval required
3. **Address feedback** promptly
4. **Squash commits** before merging (if requested)
5. **Delete feature branch** after merge

## 🚀 Release Process

### Version Numbering

We follow [Semantic Versioning](https://semver.org/):
- **MAJOR**: Breaking changes
- **MINOR**: New features (backward compatible)
- **PATCH**: Bug fixes (backward compatible)

### Release Steps

1. **Update version numbers**
2. **Update CHANGELOG.md**
3. **Create release tag**
4. **Deploy to staging**
5. **Test thoroughly**
6. **Deploy to production**

## 📞 Getting Help

- **GitHub Issues**: For bugs and feature requests
- **Discussions**: For questions and general discussion
- **Email**: For security issues or private matters

## 🏆 Recognition

Contributors will be recognized in:
- **README.md** contributors section
- **Release notes** for significant contributions
- **GitHub contributors** page

Thank you for contributing to the Temple Booking System! 🙏