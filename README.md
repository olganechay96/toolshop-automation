# toolshop-automation

Test automation framework
Contains API, UI And Integration automation tests for Toolshop application.

## How to run

1. Install .NET SDK, .NET 11 and PowerShell 7
2. Build the project:
   ```dotnet build```
3. Install Playwright browsers:
   ```pwsh Toolshop.Tests/bin/Debug/net11.0/playwright.ps1 install chromium```
4. Run tests:
   ```dotnet test```

## Project structure
- Toolshop.Core — browser session management (no test runner dependency)
- Toolshop.Tests — NUnit tests and BaseTest

## Locator strategy
1. GetByRole / GetByLabel — elements with a clear role and label
2. data-test attributes — elements marked for testing in Toolshop
3. CSS / XPath — only if nothing else works

## Configuration

Settings are stored in `Toolshop.Tests/appsettings.json`:

```json
{
  "TestSettings": {
    "BaseUrl": "https://practicesoftwaretesting.com",
    "Headless": true
  }
}
```

Settings are loaded in layers; each next layer overrides the previous one:

1. `appsettings.json` — default values
2. `appsettings.{TEST_ENV}.json` — environment-specific values (optional)
3. Environment variables — highest priority

### Running against another environment

Create `appsettings.{env}.json` with the values that differ and set `TEST_ENV`:

```
$env:TEST_ENV = "local"
dotnet test
```

### Overriding a single setting

Use an environment variable with `__` as the section separator:

```
$env:TestSettings__Headless = "false"
dotnet test
```

### Secrets

Secrets (passwords, tokens) are never stored in `appsettings*.json`.
They are passed only via environment variables locally and via protected CI variables in the pipeline.