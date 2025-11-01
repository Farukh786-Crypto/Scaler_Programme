// C# Program to Display the ATM Transaction

using System.Xml.Serialization;

int amount = 100 , deposite , withdraw;
int choice;
Console.WriteLine("Enter your Pin Number =");
int pin = Convert.ToInt32(Console.ReadLine());

while(true)
{
    Console.WriteLine("******************* Welcome to ATM Service ***************\n ");
    Console.WriteLine("1. Check Balance \n");
    Console.WriteLine("2. Withdraw Cash \n");
    Console.WriteLine("3. Deposit Cash \n");
    Console.WriteLine("4. Quit \n");

    Console.WriteLine("*******************************************************\n\n");
    Console.WriteLine("Enter your choice : ");
    choice = Convert.ToInt32(Console.ReadLine());

    switch (true)
    {
        //case 1:
        //    Console.WriteLine($"\n Your Balance is : {amount}" );
        //    break;

        //case 2:
        //    Console.WriteLine($"\n ");
        //default:
        //    break;
    }

}