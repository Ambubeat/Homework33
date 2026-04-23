using System;

class Passport
{
    public string number;
    public string fullName;
    public DateTime issueDate;

    public void ShowInfo()
    {
        Console.WriteLine("\nPassport Data:");
        Console.WriteLine("Number: " + number);
        Console.WriteLine("Full Name: " + fullName);
        Console.WriteLine("Issue Date: " + issueDate.ToShortDateString());
    }
}

class Program
{
    static void Main()
    {
        //---PART 1: NUMBER CONVERTER ---

        Console.WriteLine("Choose conversion direction:");
        Console.WriteLine("1 - Decimal -> Binary");
        Console.WriteLine("2 - Binary -> Decimal");
        Console.WriteLine("3 - Decimal -> Hexadecimal");
        Console.WriteLine("4 - Hexadecimal -> Decimal");
        Console.Write("Your choice: ");

        string choiceInput = Console.ReadLine();
        int choice;

        if (!int.TryParse(choiceInput, out choice))
        {
            Console.WriteLine("Error: Invalid choice format.");
            return;
        }

        Console.Write("Enter number: ");
        string input = Console.ReadLine();

        if (choice == 1)
        {
            if (int.TryParse(input, out int dec1))
                Console.WriteLine("Result: " + Convert.ToString(dec1, 2));
            else
                Console.WriteLine("Error: Not a valid decimal number.");
        }
        else if (choice == 2)
        {
            int bin = Convert.ToInt32(input, 2);
            Console.WriteLine("Result: " + bin);
        }
        else if (choice == 3)
        {
            if (int.TryParse(input, out int dec2))
                Console.WriteLine("Result: " + Convert.ToString(dec2, 16).ToUpper());
            else
                Console.WriteLine("Error: Not a valid decimal number.");
        }
        else if (choice == 4)
        {
            int hex = Convert.ToInt32(input, 16);
            Console.WriteLine("Result: " + hex);
        }
        else
        {
            Console.WriteLine("Wrong choice.");
        }


        //---PART 2: PASSPORT CHECK ---
        //    Console.Write("Enter passport number: ");
        //    string passNumber = Console.ReadLine();

        //    if (string.IsNullOrWhiteSpace(passNumber) || passNumber.Length < 6)
        //    {
        //        Console.WriteLine("Error: Invalid passport number.");
        //        return;
        //    }

        //    Console.Write("Enter Full Name: ");
        //    string name = Console.ReadLine();
        //    if (string.IsNullOrWhiteSpace(name))
        //    {
        //        Console.WriteLine("Error: Name cannot be empty.");
        //        return;
        //    }

        //    Console.Write("Enter issue date (dd.mm.yyyy): ");
        //    string dateInput = Console.ReadLine();
        //    DateTime date;

        //    if (!DateTime.TryParse(dateInput, out date))
        //    {
        //        Console.WriteLine("Error: Invalid date format.");
        //        return;
        //    }

        //    if (date > DateTime.Now)
        //    {
        //        Console.WriteLine("Error: Issue date cannot be in the future.");
        //        return;
        //    }

        //    Passport passport = new Passport();
        //    passport.number = passNumber;
        //    passport.fullName = name;
        //    passport.issueDate = date;
        //    passport.ShowInfo();
        //}
    }
}