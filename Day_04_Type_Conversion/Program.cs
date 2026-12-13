string oriString = "85";
double oriDouble = 89.75;
string greet = "Hello";

int oriInt = int.Parse(oriString);
int newInt = (int)oriDouble;
bool isConversionSuccessful = int.TryParse(greet, out int number);

Console.WriteLine($"===== TYPE CONVERSION =====\n");
Console.WriteLine($"Original String: {oriString}");
Console.WriteLine($"Parsed Integer: {oriInt}");
Console.WriteLine($"Parsed + 10: {oriInt + 10}\n");
Console.WriteLine($"Original Double: {oriDouble}");
Console.WriteLine($"Converted Integer: {newInt}\n");
Console.WriteLine($"TryParse Result: {isConversionSuccessful}");
Console.WriteLine($"TryParse Number: {number}");
