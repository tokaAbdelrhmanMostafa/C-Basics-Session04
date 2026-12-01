using System.Drawing;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C__Basics_Session04
{
    internal class Program
    {
        static void Main(string[] args)

        {
            {





                   #region Q1
                //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
                //the second price(index 1).

                //double[] array = { 25.5, 40.0, 33.75 };
                //Console.WriteLine(array[1]);
                #endregion
                #region Q2
                //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
                // shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
                //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
                //Console.WriteLine(shelfCopies[1,0]);
                #endregion
                #region Q3

                //Write a method called PrintWelcomeMessage that takes no parameters and prints
                //     "Welcome to the Library!".Call it from Main.

        //public void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library!");
        //}
                #endregion
        #region Q4
        //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
        //  "Clean Code".

                //Public void PrintBookTitle(string title)
                //{
                //    Console.WriteLine("Book title: " + title);
                //}
                #endregion
                #region Q5
                //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
                //    int pages = 400; and print pages afterward. What do you expect to see, and why?

                #endregion

                #region Q6
                //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
                //            with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
                //see, and why?
                #endregion
                #region Q7
                //            Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
                //Call it and print pages afterward. How is the result different from question 5 ?

                #endregion

                #region Q8
                //            Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
                //new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
                //afterward.
                #endregion
                #region Q9
                // Write a method bool TryGetPrice(string title, out double price) that returns true and sets
                //price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
                //2
                //and print the price if found
                //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
                //it once with only a title, and once passing both a title and pages.

                #endregion

                #region Q10
                //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
                //            price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
                //2
                //and print the price if found
                //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
                //it once with only a title, and once passing both a title and pages.

                #endregion
                #region Q11
                //Using the PrintBookInfo method from the question above, call it by naming the
                //   parameters, passing pages before title
                #endregion

                #region Q12
                //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
                //  Call it with three book titles.
                #endregion


            }
}
        
      
   }
}