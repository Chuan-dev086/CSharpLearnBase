string studentName = "Chuan";
int score = 85;
string result = "";
string grade = "";

if (score >= 90)
{
    grade = "A";
}
else if (score >= 80)
{
    grade = "B";
}
else if (score >= 70)
{
    grade = "C";
}
else if (score >= 60)
{
    grade = "D";
}
else
{
    grade = "F";
}

if (grade == "F")
{
    result = "Fail";
}
else
{
    result = "Pass";
}

Console.WriteLine("====== STUDENT GRADE CHECKER ======\n");
Console.WriteLine($"Student Name: {studentName}");
Console.WriteLine($"Score: {score}");
Console.WriteLine($"Grade: {grade}");
Console.WriteLine($"Result: {result}");

Console.WriteLine("============================================");

string customerName = "Chuan";
double purchaseAmount = 250;
bool isMember = false;
string member = "";
double discountRate = 0;
double discountAmount = 0;
double finalPrice = 0;

if (purchaseAmount >= 500)
{
    discountRate = 0.20;
}
else if (purchaseAmount >= 200)
{
    discountRate = 0.10;
}
else if (purchaseAmount >= 100)
{
    discountRate = 0.05;
}
else
{
    discountRate = 0.00;
}

if (isMember)
{
    member = "Member";
    Console.WriteLine("Member Discount Applied");
}
else
{
    member = "Not Member";
    discountRate = 0;
    Console.WriteLine("Non-Member Customer");
}

discountAmount = purchaseAmount * discountRate;
finalPrice = purchaseAmount - discountAmount;

Console.WriteLine("====== SHOPPING DISCOUNT SYSTEM ======\n");
Console.WriteLine($"Customer: {customerName}");
Console.WriteLine($"Purchased Amount: RM{purchaseAmount}");
Console.WriteLine($"Membership: {member}");
Console.WriteLine($"Discount Rate: {discountRate * 100}%");
Console.WriteLine($"Discount Amount: RM{discountAmount}");
Console.WriteLine($"Final Price: RM{finalPrice}");
