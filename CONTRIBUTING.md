# CONTRIBUTING.md

## How to Contribute

We welcome contributions to TriggerDM! Here's how you can help.

### Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/your-username/triggerdm.git`
3. Create a branch: `git checkout -b feature/your-feature-name`
4. Set up development environment: See [SETUP.md](docs/SETUP.md)

### Development Workflow

1. **Create a feature branch**
   ```bash
   git checkout -b feature/amazing-feature
   ```

2. **Make your changes**
   - Follow the code style guidelines
   - Write clear, descriptive commit messages
   - Add tests for new functionality

3. **Test your changes**
   ```bash
   # Backend tests
   cd backend && dotnet test

   # Frontend tests
   cd frontend && npm test
   ```

4. **Commit your changes**
   ```bash
   git commit -m "Add amazing feature"
   ```

5. **Push to your fork**
   ```bash
   git push origin feature/amazing-feature
   ```

6. **Create a Pull Request**
   - Describe your changes clearly
   - Link related issues
   - Request review from maintainers

### Code Style Guidelines

#### C# / .NET
- Use PascalCase for class names and public members
- Use camelCase for private members and local variables
- Follow Microsoft C# coding conventions
- Use meaningful variable names
- Add XML documentation comments for public APIs

#### TypeScript / Angular
- Use camelCase for variables and functions
- Use PascalCase for class and interface names
- Follow Angular style guide
- Use meaningful names
- Add JSDoc comments for complex logic

### Commit Message Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:**
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation
- `style`: Code style changes
- `refactor`: Code refactoring
- `test`: Tests
- `chore`: Build, dependencies, etc.

**Example:**
```
feat(automation): add keyword-based comment detection

- Implement keyword matching algorithm
- Add case sensitivity option
- Add unit tests for keyword matching

Fixes #123
```

### Issue Reporting

When reporting issues, please include:
- Description of the issue
- Steps to reproduce
- Expected behavior
- Actual behavior
- Environment (OS, browser, versions)
- Screenshots if applicable

### Pull Request Guidelines

- Keep PRs focused and reasonably sized
- Include tests for new functionality
- Update documentation if needed
- Make sure all tests pass
- Follow the code style guidelines
- Respond to review feedback

### Running Tests

```bash
# Backend
cd backend
dotnet test

# Frontend
cd frontend
npm test
```

### Documentation

- Update README.md if you change functionality
- Update API documentation for API changes
- Add comments for complex logic
- Keep docs up to date

### Questions?

- Open an issue for questions
- Check existing issues first
- Join our community discussions

Thank you for contributing! 🎉
