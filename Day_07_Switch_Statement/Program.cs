string playerName = "Chuan";
int choice = 2;

Console.WriteLine("====== GAME MENU ======");
Console.WriteLine();
Console.WriteLine($"Player: {playerName}");
Console.WriteLine();

Console.WriteLine("1. Start Game");
Console.WriteLine("2. Load Game");
Console.WriteLine("3. Settings");
Console.WriteLine("4. Exit");
Console.WriteLine();

Console.WriteLine($"Selected: {choice}");

switch (choice)
{
    case 1:
        Console.WriteLine("Start Game");
        break;

    case 2:
        Console.WriteLine("Load Game");
        break;

    case 3:
        Console.WriteLine("Settings");
        break;

    case 4:
        Console.WriteLine("Exit");
        break;

    default:
        Console.WriteLine("Invalid Choice");
        break;
}
