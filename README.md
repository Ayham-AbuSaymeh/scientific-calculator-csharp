# Scientific Calculator (C#)

A multi-functional C# console calculator built around a nested menu structure (`while` loop and `switch` statements) with safe input validation.

## Features

- **Regular Calculator**
  - Addition, Subtraction, Multiplication, and Division
  - Division-by-zero protection
- **Geometry Areas**
  - Circle, Triangle, Square, Rectangle, and Cylinder (Total Surface Area)
  - Validates that dimensions and radii are greater than `0`
- **Trigonometry**
  - `sin`, `cos`, and `tan` calculations using degrees (converted to radians)
  - Output formatted to 4 decimal places (`:F4`)
  - Prints `Undefined` for `tan` when cosine is near zero (e.g., `90°`, `270°`)
- **Input Validation & Navigation**
  - Uses `int.TryParse` and `double.TryParse` to prevent crashes from invalid or empty input
  - Consistent `0. Back to Main Menu` option across sub-menus and `0: Exit` in the main menu

## Project Structure

- `Project_10.slnx` — Visual Studio solution file
- `Project_10/Program.cs` — Main application code

## How to Run

1. Clone the repository:
   ```bash
   git clone [https://github.com/Ayham-AbuSaymeh/scientific-calculator-csharp.git](https://github.com/Ayham-AbuSaymeh/scientific-calculator-csharp.git)
