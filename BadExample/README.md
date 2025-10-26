# Bad Example: Tightly Coupled Order Processing (Violates DI/IoC)

## Problem

This example demonstrates **tight coupling** and violation of Dependency Injection principles.

### Issues with this code:

1. **Hardcoded Dependencies**: `OrderProcessor` creates its own `SqlConnection` and `SmtpClient`
2. **Impossible to Test**: Every test hits the real database and sends real emails
3. **Security Risk**: Database credentials and SMTP passwords are hardcoded
4. **Violates Single Responsibility**: One class handles validation, database, and email
5. **No Flexibility**: Cannot swap implementations without rewriting the class
6. **Difficult to Maintain**: Changes to email or database logic require modifying this class

## How to Run

1. Open `BadExample.sln` in Visual Studio 2022
2. Build the solution (Ctrl+Shift+B)
3. Run the console application (F5)

**Note**: This example will fail at runtime because of hardcoded connection strings. This demonstrates why tight coupling is problematic!

## What to Look For

- Direct instantiation of dependencies (`new SqlConnection`, `new SmtpClient`)
- Hardcoded configuration values
- One class doing multiple jobs
- No interfaces or abstractions
