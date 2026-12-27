using System;
using System.Drawing;

// This is a single line comment 

/* This is
a multiline comment */

// Exercice 1.4
Console.WriteLine("What is your name?");

// string? name = Console.ReadLine();

// Console.WriteLine("Hello, " + name);


// STRINGS
char c = 'c';

int i = sizeof(char);

string s = "hello";

Console.WriteLine(c);
Console.WriteLine(i);
Console.WriteLine(s);

// Different ways to represent strings
// Literals
string str1 = "World";
// Verbatim
string str2 = @"/no escape sequence";
// Interpolated (you can insert variables inside)
string str3 = $"Hello {str1} ";

Console.WriteLine(str1);
Console.WriteLine(str2);
Console.WriteLine(str3);

// NUMBERS

/* Whole numbers (int, short, long, uint)
Decimal numbers (float, double, decimal) */

// equivalent of int() in python
// int j = int.Parse(Console.ReadLine());

int i2 = 10;

Console.WriteLine(i2);

short shawty = 100;
long l = -123121312312L;
uint ui = 200;

// converting /!\ variables have to be in range
int intNum = (int)l;
short shortNum = (short)i;

// Decimal numbers (F and M is to specify float or decimal, and not assume double)
float f = 10.5F;
double d = 123.99;
decimal dd = 345.80M;


// BOOLEAN
bool b;
b = false;

// bool nullable (bool?) can hold true, false or null
bool? nullable = null;


Console.WriteLine(b);
// can also use Parse (bool.Parse()) to convert str to bool