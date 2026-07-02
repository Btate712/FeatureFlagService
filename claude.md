Generally accepted good programming practices should be followed:
- SOLID Principles
- Program to an interface, not an implementation
- Favor composition over inheritance
- Keep classes and methods small and testable
- Keep cyclomatic complextity to a minimum (soft-limit set at CC of 7)

C# coding standards:
- Never use the `var` keyword. Every new variable declaration should explicitly type the variable exactly once - use target-typed `new` to avoid redundant type declaration.
 