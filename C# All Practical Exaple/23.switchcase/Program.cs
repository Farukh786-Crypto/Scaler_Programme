
Console.WriteLine("Enter two operand :");
string[] tokens = Console.ReadLine().Split(' ');

int a = Convert.ToInt32(tokens[0]);
string operand= (tokens[1]);
int b = Convert.ToInt32(tokens[2]);

switch(operand)
{
    case "+":
        Console.WriteLine(a+b);
        break;
    case "-":
        Console.WriteLine(a-b);
        break;
    case "*":
        Console.WriteLine(a*b);
        break;
    case "/":
        Console.WriteLine(a/b);
        break;
    default:
        Console.WriteLine("Invalid operand");
        break;
}


Console.ReadKey();