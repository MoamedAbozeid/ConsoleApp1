
using System.ComponentModel;
using System.Drawing;
using System.Dynamic;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Versioning;
using System.Text;
using instructor;
namespace ConsoleApp1
{
    internal class Program

    {
     
        static void Main(string[] args)

        {
            {

                #region Q1

                // Q1. Create a Book class with a Title (string) and Pages (int).

                // Create a Book object and store it in a variable of type object. Print it.
                Book book = new Book ();
                object objBook = book;
                Console.WriteLine(objBook);
                    
                 #endregion

                #region Q2

                // Q2. Using the Book class above, print the result of calling ToString(),

                // Equals() (compare book with itself), GetHashCode(), and GetType() on book.

                Console.WriteLine(book.ToString());

                Console.WriteLine(book.Equals(book));

                Console.WriteLine(book.GetHashCode());

                Console.WriteLine(book.GetType());

                #endregion

                #region Q3

                // Q3. Look at the line below. Is it a compile-time error, a runtime error,

                // or a logical error? Fix it.

                // int pages = "464";

                // This is a compile-time error because "464" is a string.

                int pages = 464;

                Console.WriteLine(pages);

                #endregion

                #region Q4

                // Q4. Write code that divides 10 by 0 inside a try block,

                // catches the exception, prints "Cannot divide by zero",

                // and then prints "Done" in a finally block.

                try

                {

                    int zero = 0;

                    int result = 10 / zero;

                }

                catch (DivideByZeroException)

                {

                    Console.WriteLine("Cannot divide by zero");

                }

                finally

                {

                    Console.WriteLine("Done");

                }

                #endregion

                #region Q5

                // Q5. Declare an int pages = 300;

                // then store it in a double variable without using a cast.

                int pages5 = 300;

                double doublePages = pages5;

                Console.WriteLine(doublePages);

                #endregion

                #region Q6

                // Q6. Declare a double price = 49.99;

                // then convert it into an int using a cast.

                double price = 49.99;

                int intPrice = (int)price;

                Console.WriteLine(intPrice);

                #endregion

                #region Q7

                // Q7. Given string pagesText = "464",

                // convert it into an int using the Convert class.

                string pagesText = "464";

                int pages7 = Convert.ToInt32(pagesText);

                Console.WriteLine(pages7);

                #endregion

                #region Q8

                // Q8. Given string yearText = "2023", convert it using int.Parse().

                // Then given string badText = "abc", use int.TryParse() to safely try

                // converting it, and print "Invalid number" if it fails.

                string yearText = "2023";

                int year = int.Parse(yearText);

                Console.WriteLine(year);

                string badText = "abc";

                if (int.TryParse(badText, out int number))

                {

                    Console.WriteLine(number);

                }

                else

                {

                    Console.WriteLine("Invalid number");

                }

                #endregion

                #region Q9

                // Q9. Given int pages = 464, convert it into a string using ToString()

                // and print its type using GetType() to prove it's now a string.

                int pages9 = 464;

                string pagesString = pages9.ToString();

                Console.WriteLine(pagesString);

                Console.WriteLine(pagesString.GetType());

                #endregion

                #region Q10

                // Q10. Declare int copies = 100, Box it into an object variable,

                // then unbox it back into a new int variable, and print both.

                int copies = 100;

                object boxedCopies = copies;

                int unboxedCopies = (int)boxedCopies;

                Console.WriteLine(copies);

                Console.WriteLine(unboxedCopies);

                #endregion
            }
            }
        }
        }

           