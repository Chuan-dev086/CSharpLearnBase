string studentName = "Chuan";
int age = 25;
double GPA = 3.35;
bool isGraduated = false;

const string SCHOOL_NAME = "FORWARD COLLEGE";

System.Console.WriteLine("======STUDENT INFORMATION======");
System.Console.WriteLine($"School: {SCHOOL_NAME}");
System.Console.WriteLine($"Name: {studentName}");
System.Console.WriteLine($"Age: {age}");
System.Console.WriteLine($"GPA: {GPA}");
System.Console.WriteLine($"Graduated: {isGraduated}");

age = age +1;
System.Console.WriteLine("\n=====UPDATED INFORMATION=====");
System.Console.WriteLine($"Age: {age}");
