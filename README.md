# Number Sorter - Descending Order

A simple C# console application that sorts four numbers in descending order using if-else statements.

## Description

This program accepts four integer inputs from the user and sorts them in descending order (largest to smallest) using a series of conditional comparisons and swap operations. The sorted values are then displayed with labels A, B, C, and D.

## Features

- Accepts 4 integer inputs from the user
- Sorts numbers in descending order using bubble sort logic
- Displays sorted results in a clear format
- Built with .NET Framework 4.8

## Requirements

- .NET Framework 4.8 or higher
- Visual Studio 2019 or later (recommended)

## How to Run

1. Clone this repository:
   ```bash
   git clone https://github.com/SKahasun/If-Else-Number-Desc-Function
   ```

2. Open the solution file in Visual Studio

3. Build and run the project (F5 or Ctrl+F5)

4. Follow the prompts to enter four numbers

## Usage Example

```
insert number 1: 15
insert into 2: 42
insert into 3: 8
insert into 4: 23

A=42, B=23, C=15, D=8
```

## How It Works

The program uses a bubble sort approach with if-else statements:
- Compares pairs of numbers sequentially
- Swaps values if the first number is smaller than the second
- After all comparisons, the numbers are arranged in descending order
- Variable `a` contains the largest number, `d` contains the smallest

## Code Structure

- `Program.cs` - Main program logic with sorting algorithm
- `App.config` - Application configuration for .NET Framework 4.8

## License

This project is open source and available under the MIT License.

## Contributing

Feel free to fork this project and submit pull requests for any improvements.

## Author

Sheikh Ahasunul Islam

---

*A learning project demonstrating basic C# concepts including user input, conditional statements, and variable swapping.*
