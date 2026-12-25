# MathAssistant

![.NET CI](https://github.com/abbasiarashaa-hash/MathAssistant/actions/workflows/dotnet.yml/badge.svg?branch=master)

A C# library focused on mathematical operations and fractional numbers, featuring custom `Fraction` and `Rational` structs.

## Overview

MathAssistant is a .NET library that provides two custom value types for working with fractional numbers:

- **`Fraction`** — Represents fractions using `decimal` values for the numerator and denominator.
- **`Rational`** — Represents rational numbers using `int` values for the numerator and denominator.

Both types support arithmetic operations, comparisons, equality checks, and explicit simplification.

The library is designed to preserve the original numerator and denominator instead of automatically simplifying every result. This gives developers control over when simplification occurs.

## Features

### Fraction

The `Fraction` struct provides:

- Arithmetic operators: `+`, `-`, `*`, `/`
- Increment and decrement operators: `++`, `--`
- Unary negation: `-`
- Comparison operators: `==`, `!=`, `>`, `<`, `>=`, `<=`
- Equality and hash code support
- Reciprocal value through the `Reciprocal` property
- Simplification through the `Simplified` property
- Implicit conversions from `decimal` and `Rational`
- A default value representing `0/1`

### Rational

The `Rational` struct provides:

- Arithmetic operators: `+`, `-`, `*`, `/`
- Increment and decrement operators: `++`, `--`
- Unary negation: `-`
- Comparison operators: `==`, `!=`, `>`, `<`, `>=`, `<=`
- Equality and hash code support
- Reciprocal value through the `Reciprocal` property
- Simplification through the `Simplified` property
- Conversion from `float` using `FromFloat`
- Conversion from `decimal` using `DecimalToFraction`
- Conversion to `Fraction` using `ToFraction`
- A default value representing `0/1`

## Design and Behavior

### No Automatic Simplification

Both structs preserve their numerator and denominator when constructed and when performing arithmetic operations.

For example:

```csharp
var a = new Fraction(2m, 4m);
var b = new Fraction(2m, 4m);

var result = a + b;
// result: 4/4
```

The result is not automatically simplified.

To get a simplified representation, use the `Simplified` property:

```csharp
Fraction simplified = result.Simplified;
// simplified: 1/1
```

The original value remains unchanged.

### Default Values

Both structs are designed so that their default-initialized instances represent zero:

```csharp
Fraction fraction = default;
Rational rational = default;

// Both represent 0/1.
```

This behavior is implemented without requiring an explicit parameterless constructor.

### Denominator Validation

A denominator of zero is not allowed.

Constructors and denominator setters throw a `DivideByZeroException` when a zero denominator is supplied.

Negative denominators are allowed. Addition operations normalize their signs before calculating the result.

## Usage Examples

Make sure to import the `MathNumbers` namespace:

```csharp
using MathNumbers;
```

### Working with Fraction

```csharp
var a = new Fraction(1m, 2m);
var b = new Fraction(1m, 3m);

// Arithmetic
var sum = a + b;
var difference = a - b;
var product = a * b;
var quotient = a / b;

// Comparison
bool areEqual = a == new Fraction(2m, 4m);

// Simplification
var simplified = new Fraction(2m, 4m).Simplified;
```

### Working with Rational

```csharp
var a = new Rational(1, 2);
var b = new Rational(1, 3);

// Arithmetic
var sum = a + b;
var difference = a - b;
var product = a * b;
var quotient = a / b;

// Comparison
bool areEqual = a == new Rational(2, 4);

// Simplification
var simplified = new Rational(2, 4).Simplified;
```

### Conversions

`Rational` provides methods for converting floating-point and decimal values:

```csharp
// Convert a float using 4 decimal places by default.
Rational fromFloat = Rational.FromFloat(0.75f);

// Convert a decimal value.
Rational fromDecimal = Rational.DecimalToFraction(1.25m);

// Convert a Rational into a Fraction.
Fraction fraction = fromDecimal.ToFraction();
```

## Getting Started

### Requirements

- .NET 10 SDK to build and run the complete test solution.
- A .NET implementation compatible with .NET Standard 2.1 to reference the library.

### Clone the Repository

```bash
git clone https://github.com/abbasiarashaa-hash/MathAssistant.git
cd MathAssistant
```

You can then build the solution or run the tests.

## Testing

MathAssistant includes an automated unit test project built with **MSTest**.

The tests cover important behaviors of both structs, including:

- Default values
- Constructor validation
- Arithmetic operations
- Comparison and equality
- Simplification
- Negative denominators
- Conversion methods
- Hash code consistency

To run the tests from the solution directory:

```bash
dotnet test
```

## Continuous Integration

This project uses GitHub Actions for continuous integration.

On every push and pull request targeting the `master` branch, the workflow automatically:

- Restores project dependencies.
- Builds the solution in Release configuration.
- Runs the automated unit tests.

The build and test results are displayed directly on GitHub, helping ensure that changes do not break existing functionality.

## Project Structure

```text
MathAssistant/
│
├── MathAssistant/
│   ├── Fraction.cs
│   ├── Rational.cs
│   └── MathAssistant.csproj
│
├── Test for Lib/
│   ├── FractionTests.cs
│   ├── RationalTests.cs
│   └── Test for Lib.csproj
│
├── MathAssistant.slnx
├── .gitignore
└── README.md
```

## Technical Details

| Component | Configuration |
|---|---|
| Language | C# 9.0 |
| Library Target | .NET Standard 2.1 |
| Test Target | .NET 10 |
| Test Framework | MSTest |
| Namespace | `MathNumbers` |

### Numeric Limitations

- `Fraction` uses the .NET `decimal` type. Its calculations are limited by the range and precision of `decimal`.
- `Rational` uses 32-bit signed integers (`int`) for its numerator and denominator. Operations can throw an `OverflowException` when a result exceeds the supported range.
- `Fraction` comparisons use decimal values, while `Rational` comparisons use integer-based cross multiplication.

## Project Status

MathAssistant is an actively developed project. Its features and internal design may evolve as new mathematical types and operations are added.

---

Developed as a C# project focused on mathematical structures, operator overloading, value types, and software testing.
