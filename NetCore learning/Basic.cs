/* --------------->>>>>>>>>>>> Basic <<<<<<<<<<<--------------- */
// console.write is used to display a message without a newline at the end, so the cursor stays on the same line.
Console.Write("Press any key .... ");
// console.writeline is used to display a message followed by a newline, so the cursor moves to the next line after printing the message.
Console.WriteLine("Hello, World!");
// console.readline is used to wait for the user to input something and press Enter. It reads the input from the console and returns it as a string. In this case, it is used to keep the console window open until the user decides to close it by pressing Enter.
Console.ReadLine();

/* ------------------>>>>>>>>>>>> Data Type <<<<<<<<<<<--------------- 
* Integer - int harry;  --> 4 bytes
* Floating point number - float that;  --> 4 bytes
* Character - char a = 'A';  --> 2 bytes
* Boolean - bool isTrue = true;  -- 1 bit
* String - string name = "John";  --> 2 bytes per character
* Long - long a = 10L;  --> 8 bytes (precision for long is better than integer)
* Double - double d = 10.5;  --> 8 bytes (precision for double is better than float)
*/
int j = 10; // integer variable declaration and initialization

// Displaying the value of variables using different methods
Console.WriteLine("the value of j is " + j); // Concatenation
Console.WriteLine($"the value of j is {j}"); // Interpolation
Console.WriteLine("the value of j is {0}", j); // Formatting

// Data types example
int a = 34;
float b = 34.4F; // In float data type if F is not added as Suffix, error will be thrown ( Literal of type double cannot be implicitly converted to type 'float'; use an 'F' suffix to create a literal of this type )
double c = 34.4; // In double data type if D is not added, code will still compile and work as decimal values are considered as double data type.
bool isTrue = true;
char d = 'r';
string e = "This is a String";
Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c);
Console.WriteLine(isTrue);
Console.WriteLine(d);
Console.WriteLine(e);

/* ---->>>>>>> Input from a user <<<<<------------ */
string? inp = Console.ReadLine();
Console.WriteLine("the input user entered is: " + inp);

/* --------------->>>>>>>>>>> Type casting (converting one value of data type to another) <<<<<<<<---------------- */
// There are two type of type casting - implicit casting and explicit casting
//  * implicit casting
// char -> int -> long -> float -> double (order of promotion and downgrade is not possible so char can be promoted to int but int can be promoted to char)

int x = 3;
double y = x;
int z = 'y';
Console.WriteLine(x);
Console.WriteLine(y);
Console.WriteLine(z);

// * Explicit casting 
// You explicitly tell to change the value to a required data type;

int p = (int)43.23;
double x1 = (double)34.23;
Console.WriteLine(p);
Console.WriteLine(x1);

// * using built in functions
float var = Convert.ToInt64(43.54);
Console.WriteLine(var);

/* --------------->>>>>>>>>>>>>>>>>>> Operators <<<<<<<<<<<<<<<<--------------------------*/
// 1. Arithmetic operators
// 2. Assignment Operators
// 3. Logical Operators
// 4. Comparison Operators

// Arithmetic operators
int num1 = 4;
int num2 = 2;
Console.WriteLine("Example for Arithmetic Operator");
Console.WriteLine("The value of a + b is: " + (num1 + num2));
Console.WriteLine("The value of a - b is: " + (num1 - num2));
Console.WriteLine("The value of a * b is: " + (num1 * num2));
Console.WriteLine("The value of a / b is: " + (num1 / num2));

// Assignment Operators
int m = 4;
int n = m;
// n += 4;
// n -= 4;
// n *= 4;
n /= 4;
Console.WriteLine("Example for Assignment Operator" + n);

// Logical Operators
// AND
Console.WriteLine("Example for AND operator");
Console.WriteLine(true && false);
Console.WriteLine(true && true);
Console.WriteLine(false && false);
// OR
Console.WriteLine("Example for OR operator");
Console.WriteLine(true || false);
Console.WriteLine(true || true);
Console.WriteLine(false || false);
// NOT
Console.WriteLine("Example for NOT operator");
Console.WriteLine(!false);
Console.WriteLine(!true);

// Comparison Operators
Console.WriteLine("Example for Comparison Operator");
Console.WriteLine(324 > 555);
Console.WriteLine(324 < 555);
Console.WriteLine(324 <= 555);
Console.WriteLine(324 >= 555);
Console.WriteLine(324 != 555);
Console.WriteLine(324 == 555);

/* ------>>>>>>>>> Math Class <<<<<<<<<<--------- */
int max = Math.Max(3, 5);
int min = Math.Min(2, 6);
double srt = Math.Sqrt(36); // Can't use int for square root as it can be decimal as well
int abs = Math.Abs(39);
Console.WriteLine("Using max from Math Class: " + max);
Console.WriteLine("Using min from Math Class: " + min);
Console.WriteLine("Using sqrt from Math Class: " + srt);
Console.WriteLine("Using abs from Math Class: " + abs);

/* ------>>>>>>>>> String manipulation <<<<<<<<<<--------- */
string hello = "Hello world this is C#"; // to add a " in the "" then use back slash - "Hello world this \" is c#";
Console.WriteLine("String Length: " + hello.Length);
Console.WriteLine("String Lowercase: " + hello.ToLower());
Console.WriteLine("String Uppercase: " + hello.ToUpper());
Console.WriteLine("String Concat: " + string.Concat(hello, " You are nice"));
Console.WriteLine("String Join: " + hello);
Console.WriteLine("Accessing a particular letter: " + hello[3]);
Console.WriteLine("Index of a particular letter: " + hello.IndexOf("world"));
Console.WriteLine("Substring: " + hello.Substring(3));
Console.WriteLine("Substring: " + hello[3..]);

/* ------>>>>>>>>> Basic Code <<<<<<<<<<--------- */
string? candy = Console.ReadLine();
Console.WriteLine("You will get 4 more candies: " + (Convert.ToInt32(candy) + 4));

string? name = Console.ReadLine();
string? age = Console.ReadLine();
Console.WriteLine($"Your name is {name}. Your age is {age}");

