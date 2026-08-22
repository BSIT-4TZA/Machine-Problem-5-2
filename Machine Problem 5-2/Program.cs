using System;

public class BankAccount
{
    static void Main()
    {
        Console.Write("Accound Holder: ");
        string accountholder = Console.ReadLine();
        Console.Write("Account Number: ");
        string accountnumber = Console.ReadLine();
        Console.Write("Balance: ");
        int balance = int.Parse(Console.ReadLine());
        {
            Console.WriteLine("Accound Holder: " + accountholder);
            Console.WriteLine("Accound Number: " + accountnumber);
            Console.WriteLine("Balance: " + balance);
        }
     }
}