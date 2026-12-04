#region Question 1
//Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price (index 1).
//using System;

//class Program
//{
//    static void Main()
//    {
//        double[] prices = { 25.5, 40.0, 33.75 };

//        Console.WriteLine(prices[1]);
//    }
//}
#endregion#
#region Question 2
//Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and  shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };

//        Console.WriteLine(shelfCopies[1, 0]);
//    }
//}
#endregion
#region   question 3
//Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to the Library!".Call it from Main. 
//using System;

//class Program
//{
//    static void PrintWelcomeMessage()
//    {
//        Console.WriteLine("Welcome to the Library!");
//    }

//    static void Main()
//    {
//        PrintWelcomeMessage();
//    }
//}
#endregion
#region question 4
//Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code
using System;

class Program
{
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void Main()
    {
        PrintBookTitle("Clean Code");
    }
}
#endregion