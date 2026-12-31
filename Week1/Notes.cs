// SECTION 1 ASSIGNMENT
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
bool bo;
bo = false;

// bool nullable (bool?) can hold true, false or null
bool? nullable = null;


Console.WriteLine(bo);
// can also use Parse (bool.Parse()) to convert str to bool


// ARRAYS
int[] myNumbers = new int[] {15, 34, 23, 5, 1};
int[] myNumbersCollectionInstantiation = [10, 9, 94, 2, 1];

int[] myNumbers2; // declare the variable as an int array 
myNumbers2 = new int[6]; // Allocate the memory for a new int array of size 6
myNumbers2[0] = 15;

string[] days = new string[]
{
    "Sunday",
    "Monday",
    "Tuesday",
    "Wednesday",
    "Thursday",
    "Friday",
    "Saturday"
};

string[] days2;
days2 = new string[7];
days2[0] = "Sunday";
// and so on...


// SECTION 2 ASSIGNMENT
// Ex 1
char mychar = 'c';
Console.WriteLine(mychar);

// Ex 2
Console.WriteLine("What is your name?");
//string name = Console.ReadLine();
//Console.WriteLine("Hello " + name + " !");

// Ex 3
//Console.WriteLine($"Hello {name} !");


// C# UNARY OPERATORS
/* ++ (increment)
a++ (postfix) 
++a (prefix) */
int a = 10;
int b = a++;
Console.WriteLine($"Postfix ++ a = {a} & b = {b}"); // first b is assigned to a, then a is incremented

int a2 = 10;
int b2 = ++a2;
Console.WriteLine($"Prefix ++ a = {a2} & b = {b2}"); // first a is incremented, then is assigned to b

/* -- (decrement)
a-- (postfix)
--a (prefix) */
int a3 = 10;
int b3 = a3--;
Console.WriteLine($"Postfix -- a = {a3} & b = {b3}"); // same but reversed

int a4 = 10;
int b4 = --a4;
Console.WriteLine($"Prefix -- a = {a4} & b = {b4}"); // same but reversed

// Conditional operators (with true and false)
// && (AND): a && b 
// || (OR): a || b
bool idk = (true && false); // false
bool idk2 = (true || false); // true

// Bitwise Operators (with 1 and 0)
// & (AND) ; | (OR) ; ^ (XOR)