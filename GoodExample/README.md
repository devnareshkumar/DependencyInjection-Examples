# Good Example: Dependency Injection Implementation

## Solution

This example demonstrates **proper Dependency Injection** and **Inversion of Control** principles.

### Benefits of this approach:

1. **Loose Coupling**: Classes depend on interfaces, not concrete implementations
2. **Testable**: Easy to inject mock implementations for unit testing
3. **Flexible**: Can swap implementations (SQL to MongoDB, SMTP to SendGrid) without changing business logic
4. **Single Responsibility**: Each class has one clear job
5. **Maintainable**: Changes are isolated to specific classes
6. **Follows SOLID Principles**: Especially Dependency Inversion Principle

## How to Run

1. Open `GoodExample.sln` in Visual Studio 2022
2. Build the solution (Ctrl+Shift+B)
3. Run the console application (F5)

This example uses in-memory implementations to demonstrate the concept without requiring database setup.

## What to Look For

- Interfaces for all dependencies (`IOrderRepository`, `IEmailService`, `IOrderValidator`)
- Constructor injection in `OrderProcessor`
- Separation of concerns (validation, data access, email all separate)
- Composition root in `Program.cs` where dependencies are wired together
- Ability to swap implementations easily
