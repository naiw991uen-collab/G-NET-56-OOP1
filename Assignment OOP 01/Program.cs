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

        }
    }
}
