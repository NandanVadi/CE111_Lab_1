using System;

class Program
{
    static void Main()
    {
        double[] marks = new double[5];
        double total = 0;

        Console.WriteLine("Enter marks for 5 subjects (0-100):");

        for (int i = 0; i < 5; i++)
        {
            while (true)
            {
                Console.Write("Subject " + (i + 1) + ": ");

                if (double.TryParse(Console.ReadLine(), out marks[i]) && marks[i] >= 0 && marks[i] <= 100)
                {
                    total += marks[i];
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input! Enter marks between 0 and 100.");
                }
            }
        }

        double percentage = total / 5;
        string grade;

        if (percentage >= 90)
            grade = "A+";
        else if (percentage >= 80)
            grade = "A";
        else if (percentage >= 70)
            grade = "B";
        else if (percentage >= 60)
            grade = "C";
        else if (percentage >= 50)
            grade = "D";
        else
            grade = "F";

        Console.WriteLine("\n----- RESULT -----");
        Console.WriteLine("Total Marks : " + total + "/500");
        Console.WriteLine("Percentage  : " + percentage + "%");
        Console.WriteLine("Grade       : " + grade);
    }
}