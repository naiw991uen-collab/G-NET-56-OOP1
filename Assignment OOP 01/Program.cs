using Assignment_OOP_01.Cinema;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_OOP_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Question 1  

            //PointStruct P01 = new PointStruct(10,20);
            //PointStruct P02 = P01;
            //P02 = P01;
            //P01.X = 100;
            //Console.WriteLine($"P01 = {P01.X}");
            //Console.WriteLine($"P02 = {P02.X}");

            //PointClass OriginClass = new PointClass(10,20);
            //PointClass CopiedClass = OriginClass;

            //CopiedClass = OriginClass;
            //OriginClass.X = 100;
            //Console.WriteLine($"Origin Class: {OriginClass.X}");
            //Console.WriteLine($"Copied Class: {CopiedClass.X}");


            // Class is a reference type: copies the reference, supports inheritance, and is stored in Stack & Heap (Reference on Stack, Object on Heap).
            // Struct is a value type: copies the actual data, does not support inheritance, and is stored on the Stack.
            #endregion

            #region Part01 Question 2

            //Employee Emp = new Employee("Nasr" , 10000);

            //Emp.Name = "Mohamed";
            //Emp.Salary = 15000;

            //Console.WriteLine($"Name: {Emp.Name}");
            //Console.WriteLine($"Salary: {Emp.Salary}");

            // private: The member is only accessible within the class or struct it is defined in. It cannot be accessed from outside the class.
            // public: The member is accessible from anywhere in the application, both within the same assembly (project) and from other assemblies.

            #endregion

            #region Part01 Question 3
            // Step1 Create Class Library
            // 1-Open Visual Studio and select Create a new project.
            // 2-for Class Library, select the template that matches your framework and click Next.
            // 3-Search Name your project(e.g., MyUtilities) and click Create.
            // 4-Write your reusable code inside the automatically generated class file(or create a new one).
            // 5-Build the project(Press Ctrl + Shift + B). This generates a.dll file in the project's folder.

            // Step2 Use Class Library
            // Right-click your Solution -> Add -> New Project -> Choose Console App, name it, and click Create.
            // In your Console App project, right - click on Dependencies(or References) and select Add Project Reference. 
            // Check your library, click OK, and add the "using" directive at the top of your code


            #endregion

            #region Part01 Question 4

            // What is a ClassLibrary?
            // A Class Library is a separate project that contains reusable classes, but has no Main method and cannot run on its own.
            // It compiles into a .dll file

            //  Why do we use class libraries?
            // Reusability — write once, use in many projects.
            // Organization — Separate concerns into different assemblies.
            // Teamwork — different developers work on different libraries.
            // Maintenance — fix a bug once, all projects benefit.  

            #endregion


            #region Part02
            //// validation of movieName
            //string movieName;
            //bool IsMovieValid = false;

            //do
            //{
            //    Console.Write("Enter Movie Name: ");
            //    movieName = Console.ReadLine();
            //    IsMovieValid = !string.IsNullOrWhiteSpace(movieName);

            //    if (!IsMovieValid)
            //    {
            //        Console.WriteLine("Invalid Name! Movie Name can not be empty");
            //    }
            //} while (!IsMovieValid);

            //// validation of ticketType

            //int ticketType;
            //bool IsTypeValid = false;

            //do
            //{
            //    Console.Write("Enter Ticket Type(0 = Standard, 1 = VIP, 2 = IMAX): ");
            //    string input = Console.ReadLine();
            //    IsTypeValid = int.TryParse(input, out ticketType) && ticketType >= 0 && ticketType <= 2;
            //    if (!IsTypeValid)
            //    {
            //        Console.WriteLine("Invalid choise! Please enter 0 or 1 or 2 only.");
            //    }
            //} while (!IsTypeValid);
            //TicketType type = (TicketType)ticketType;

            //// validation of Seat Row

            //char row = ' ';
            //bool IsRowValid = false;

            //do
            //{
            //    Console.Write("Enter Seat Row(A, B, C....): ");
            //    string input = Console.ReadLine();
            //    IsRowValid = !string.IsNullOrEmpty(input) && char.IsLetter(input[0]);
            //    if (!IsRowValid)
            //    {
            //        Console.WriteLine("Invalid Row! Please enter a single letter");
            //    }
            //    else
            //    {
            //        row = char.ToUpper(input[0]);
            //    }
            //} while (!IsRowValid);

            //// validation of Seat Number
            //int seatNumber;
            //bool IsSeatNumberValid = false;
            //do
            //{
            //    Console.Write("Enter Seat Number: ");
            //    string input = Console.ReadLine();
            //    IsSeatNumberValid = int.TryParse(input, out seatNumber) && seatNumber > 0;
            //    if (!IsSeatNumberValid)
            //    {
            //        Console.WriteLine("Invalid Number! Please enter a positive number.");
            //    }
            //} while (!IsSeatNumberValid);

            //// validation of Price
            //double price;
            //bool IsPriceValid = false;
            //do
            //{
            //    Console.Write("Enter Price: ");
            //    string input = Console.ReadLine();
            //    IsPriceValid = double.TryParse(input, out price) && price > 0;
            //    if (!IsPriceValid)
            //    {
            //        Console.WriteLine("Invalid Number! Please enter a positive number.");
            //    }
            //} while (!IsPriceValid);

            //// valid of Discount Amount
            //double discountAmount;
            //bool IsDiscountAmountValid = false;
            //do
            //{
            //    Console.Write("Enter Discount Amount: ");
            //    string input = Console.ReadLine();
            //    IsDiscountAmountValid = double.TryParse(input, out discountAmount) && discountAmount >= 0 && discountAmount < price;
            //    if (!IsDiscountAmountValid)
            //    {
            //        Console.WriteLine("Invalid Number! Please enter a positive number.");
            //    }
            //} while (!IsDiscountAmountValid);

            //Console.WriteLine();

            //// Starting with the principles and printing.

            //Seat seat = new Seat(row, seatNumber);
            //Ticket ticket = new Ticket(movieName, type, seat, price);

            //double taxRate = 14.0;

            //Console.WriteLine("=============== Ticket Info ===============");
            //ticket.PrintTicket();
            //Console.WriteLine($"Total ({taxRate}% tax) : {ticket.CalcTotal(taxRate):F2}");

            //Console.WriteLine();

            //double DiscountBefore = discountAmount;
            //ticket.ApplyDiscount(ref discountAmount);
            //double discountAfter = discountAmount;

            //Console.WriteLine("=============== After Descount ===============");
            //Console.WriteLine($"Discount Before: {DiscountBefore:F2}");
            //Console.WriteLine($"Discount After: {discountAfter:F2}");
            //ticket.PrintTicket();
            //Console.WriteLine($"Total ({taxRate}% tax) : {ticket.CalcTotal(taxRate):F2}");


            #endregion


        }
    }
}
