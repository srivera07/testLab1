using System;
using static System.Console;

// Name and .NET version (required everywhere in the lab)
WriteLine("Name: Samuel Rivera");
WriteLine($"Version: {Environment.Version}");
WriteLine();

// --------------------
// One-dimensional arrays
// --------------------

string[] names; // can reference any size array of strings

// allocating memory for four strings in an array
names = new string[4];

// storing items at index positions (modified data)
names[0] = "Samuel";
names[1] = "Alex";
names[2] = "Jordan";
names[3] = "Taylor";

string[] names2 = new[] { "Samuel", "Alex", "Jordan", "Taylor", "Morgan" };

// looping through the names
for (int i = 0; i < names2.Length; i++)
{
  WriteLine(names2[i]);
}

WriteLine();

// --------------------
// Two-dimensional array
// --------------------

string[,] grid1 = new[,] // two dimensions
{
  { "Red", "Green", "Blue", "Yellow" },
  { "Apple", "Banana", "Cherry", "Date" },
  { "Car", "Bike", "Train", "Plane" }
};

WriteLine($"Lower bound of the first dimension is: {grid1.GetLowerBound(0)}");
WriteLine($"Upper bound of the first dimension is: {grid1.GetUpperBound(0)}");
WriteLine($"Lower bound of the second dimension is: {grid1.GetLowerBound(1)}");
WriteLine($"Upper bound of the second dimension is: {grid1.GetUpperBound(1)}");

for (int row = 0; row <= grid1.GetUpperBound(0); row++)
{
  for (int col = 0; col <= grid1.GetUpperBound(1); col++)
  {
    WriteLine($"Row {row}, Column {col}: {grid1[row, col]}");
  }
}

WriteLine();

// --------------------
// Alternative syntax
// --------------------

string[,] grid2 = new string[3, 4];
grid2[0, 0] = "One";
grid2[0, 1] = "Two";
grid2[1, 2] = "Three";
grid2[2, 3] = "Four";

// --------------------
// Jagged array
// --------------------

string[][] jagged = new[]
{
  new[] { "CS", "IT", "BI" },
  new[] { "Python", "C#", "SQL", "Power BI" },
  new[] { "Windows", "Linux" }
};

WriteLine($"Upper bound of array of arrays is: {jagged.GetUpperBound(0)}");

for (int array = 0; array <= jagged.GetUpperBound(0); array++)
{
  WriteLine($"Upper bound of array {array} is: {jagged[array].GetUpperBound(0)}");
}

for (int row = 0; row <= jagged.GetUpperBound(0); row++)
{
  for (int col = 0; col <= jagged[row].GetUpperBound(0); col++)
  {
    WriteLine($"Row {row}, Column {col}: {jagged[row][col]}");
  }
}

WriteLine();

// --------------------
// Pattern matching with arrays (modified values)
// --------------------

int[] sequentialNumbers = { 1, 2, 3, 4, 5 };
int[] oneTwoNumbers = { 1, 2 };
int[] oneTwoTenNumbers = { 1, 2, 10 };
int[] oneTwoThreeTenNumbers = { 1, 2, 3, 10 };
int[] primeNumbers = { 3, 5, 7, 11, 13 };
int[] fibonacciNumbers = { 1, 1, 2, 3, 5, 8 };
int[] emptyNumbers = { };
int[] threeNumbers = { 8, 6, 4 };
int[] sixNumbers = { 10, 8, 6, 4, 2, 0 };

WriteLine($"{nameof(sequentialNumbers)}: {CheckSwitch(sequentialNumbers)}");
WriteLine($"{nameof(oneTwoNumbers)}: {CheckSwitch(oneTwoNumbers)}");
WriteLine($"{nameof(oneTwoTenNumbers)}: {CheckSwitch(oneTwoTenNumbers)}");
WriteLine($"{nameof(oneTwoThreeTenNumbers)}: {CheckSwitch(oneTwoThreeTenNumbers)}");
WriteLine($"{nameof(primeNumbers)}: {CheckSwitch(primeNumbers)}");
WriteLine($"{nameof(fibonacciNumbers)}: {CheckSwitch(fibonacciNumbers)}");
WriteLine($"{nameof(emptyNumbers)}: {CheckSwitch(emptyNumbers)}");
WriteLine($"{nameof(threeNumbers)}: {CheckSwitch(threeNumbers)}");
WriteLine($"{nameof(sixNumbers)}: {CheckSwitch(sixNumbers)}");

static string CheckSwitch(int[] values) => values switch
{
  [] => "Empty array",
  [1, 2, _, 10] => "Contains 1, 2, any single number, 10.",
  [1, 2, .., 10] => "Contains 1, 2, any range including empty, 10.",
  [1, 2] => "Contains 1 then 2.",
  [int item1, int item2, int item3] =>
    $"Contains {item1} then {item2} then {item3}.",
  [0, _] => "Starts with 0, then one other number.",
  [0, ..] => "Starts with 0, then any range of numbers.",
  [2, .. int[] others] => $"Starts with 2, then {others.Length} more numbers.",
  [..] => "Any items in any order.",
};                                          