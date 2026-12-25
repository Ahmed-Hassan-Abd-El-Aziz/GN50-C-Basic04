namespace GN50_C_Basic04_C_Basic04;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the question text from the sheet above it.
internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
        // the second price (index 1).
        {
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine($"prices[1] = {prices[1]}");
        }
        #endregion

        #region Question 2
        // Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
        // shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.
        {
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine($"shelf 1, slot 0 = {shelfCopies[1, 0]}");
        }
        #endregion

        #region Question 3
        // Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to
        // the Library!". Call it from Main.
        {
            PrintWelcomeMessage();
        }
        #endregion

        #region Question 4
        // Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it
        // with "Clean Code".
        {
            PrintBookTitle("Clean Code");
        }
        #endregion

        #region Question 5
        // Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
        // int pages = 400; and print pages afterward. What do you expect to see, and why?
        {
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine($"after AddBonusPages(pages): pages = {pages} (unchanged, it was a copy)");
        }
        #endregion

        #region Question 6
        // Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
        // with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward. What do you expect
        // to see, and why?
        {
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine($"after ApplyDiscount(prices): prices[0] = {prices[0]} (changed, same array)");
        }
        #endregion

        #region Question 7
        // Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref. Call
        // it and print pages afterward. How is the result different from question 5?
        {
            int pages = 400;
            AddBonusPagesByRef(ref pages);
            Console.WriteLine($"after AddBonusPagesByRef(ref pages): pages = {pages} (changed)");
        }
        #endregion

        #region Question 8
        // Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a new
        // array { 10.0, 12.5, 15.0 }. Call it with your prices array and print prices.Length
        // afterward.
        {
            double[] prices = { 25.5, 40.0, 33.75 };
            ReplaceArray(ref prices);
            Console.WriteLine($"prices.Length = {prices.Length}, first = {prices[0]}");
        }
        #endregion

        #region Question 9
        // Write a method bool TryGetPrice(string title, out double price) that returns true and
        // sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.
        // Call it 1 and print the price if found Write a method PrintBookInfo(string title, int
        // pages = 300) where pages is optional. Call it once with only a title, and once passing
        // both a title and pages.
        {
            if (TryGetPrice("Clean Code", out double price))
                Console.WriteLine($"found, price = {price}");
            else
                Console.WriteLine("not found");

            if (!TryGetPrice("Unknown Book", out double missing))
                Console.WriteLine($"not found, price = {missing}");
        }
        #endregion

        #region Question 10
        // Using the PrintBookInfo method from the question above, call it by naming the parameters,
        // passing pages before title.
        {
            PrintBookInfo("Clean Code");
            PrintBookInfo("Refactoring", 448);
        }
        #endregion

        #region Question 11
        // Write a method PrintAllTitles(params string[] titles) that prints each title on its own
        // line. Call it with three book titles.
        {
            PrintBookInfo(pages: 464, title: "Clean Code");
        }
        #endregion

        #region Question 12
        // Write a method PrintAllTitles(params string[] titles) that prints each title on its own
        // line. Call it with no arguments and then with three titles.
        {
            PrintAllTitles();
            PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
            
            static void PrintAllTitles(params string[] titles)
            {
                if (titles.Length == 0)
                {
                    Console.WriteLine("(no titles passed)");
                    return;
                }
                foreach (string title in titles)
                    Console.WriteLine(title);
            }
        }
        #endregion



    }


    private static void Section(string title) => Console.WriteLine($"\n=== {title} ===");

    // Q1: one-dimensional array.
    private static void Q01_OneDimensionalArray()
    {
        Section("Q1 - double[] prices");
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine($"prices[1] = {prices[1]}");
    }


    private static void PrintWelcomeMessage() => Console.WriteLine("Welcome to the Library!");

    // Q4: method with one parameter.
    private static void Q04_PrintBookTitle()
    {
        Section("Q4 - PrintBookTitle");
        PrintBookTitle("Clean Code");
    }


    private static void PrintBookTitle(string title) => Console.WriteLine("Book title: " + title);

    // Q5: value type is passed by value, the caller's variable does not change.
    private static void Q05_ValueParameter()
    {
        Section("Q5 - value parameter");
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine($"after AddBonusPages(pages): pages = {pages} (unchanged, it was a copy)");
    }


    private static void AddBonusPages(int pages) => pages += 50;

    // Q6: the reference is copied, but it points to the same array, so the contents change.
    private static void Q06_ReferenceTypeParameter()
    {
        Section("Q6 - reference type parameter");
        double[] prices = { 25.5, 40.0 };
        ApplyDiscount(prices);
        Console.WriteLine($"after ApplyDiscount(prices): prices[0] = {prices[0]} (changed, same array)");
    }


    private static void ApplyDiscount(double[] prices) => prices[0] -= 5;

    // Q7: ref passes the variable itself.
    private static void Q07_RefParameter()
    {
        Section("Q7 - ref parameter");
        int pages = 400;
        AddBonusPagesByRef(ref pages);
        Console.WriteLine($"after AddBonusPagesByRef(ref pages): pages = {pages} (changed)");
    }


    private static void AddBonusPagesByRef(ref int pages) => pages += 50;

    // Q8: ref lets the method replace the whole array.
    private static void Q08_ReplaceArrayByRef()
    {
        Section("Q8 - replacing an array through ref");
        double[] prices = { 25.5, 40.0, 33.75 };
        ReplaceArray(ref prices);
        Console.WriteLine($"prices.Length = {prices.Length}, first = {prices[0]}");
    }


    private static void ReplaceArray(ref double[] prices) => prices = new[] { 10.0, 12.5, 15.0 };

    // Q9: out returns a value through a parameter.
    private static void Q09_OutParameter()
    {
        Section("Q9 - out parameter");
        if (TryGetPrice("Clean Code", out double price))
            Console.WriteLine($"found, price = {price}");
        else
            Console.WriteLine("not found");

        if (!TryGetPrice("Unknown Book", out double missing))
            Console.WriteLine($"not found, price = {missing}");
    }


    private static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        price = 0;
        return false;
    }


    private static void PrintBookInfo(string title, int pages = 300) =>
        Console.WriteLine($"{title} - {pages} pages");

    // Q11: named arguments in any order.
    private static void Q11_NamedArguments()
    {
        Section("Q11 - named arguments");
        PrintBookInfo(pages: 464, title: "Clean Code");
    }
}
