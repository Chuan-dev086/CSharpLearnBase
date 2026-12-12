// what is DataTypes ?
/* Data Types is just a container that can store a specific things
    C# has several built-in data types.
    int - use to store integers  eg. 34 , 55
    float - use to store a small decimal place number need to add f for declare eg. 38.9f, 8.9f
    double - use to store decimal number & is a default value when declare eg. 3.335, 9.0089
    string - store a words eg. "Chuan" , "Jazzy"
    char - used to store a single 16-bit Unicode character & use single quotes('') to delclare eg. 'A', 'K'
    bool - only store two results either true or false
    */

string productName = "Gaming Keyboard";
int quantity = 3;
decimal price = 129.90m;
float discountRate = 0.10f;
char productCategory = 'E';
bool isAvailable = true;
double rating = 4.85;

Console.WriteLine("====== PRODUCT INFORMATION ======\n");
Console.WriteLine($"Product Name: {productName}");
Console.WriteLine($"Quantity: {quantity}");
Console.WriteLine($"Price: {price:F1}");
Console.WriteLine($"Discount Rate: {discountRate}");
Console.WriteLine($"Category: {productCategory}");
Console.WriteLine($"Available: {isAvailable}");
Console.WriteLine($"Rating: {rating}");



