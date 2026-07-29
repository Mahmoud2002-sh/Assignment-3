namespace Assignment_3
{
    internal class Program
    {
        //Q3
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        //Q4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        //Q5
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        //Q6
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        //Q7
        static void AddBonusPages( ref int pages)
        {
            pages += 50;
        }
        //Q8
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        //Q9
        static bool TryGetPrice(string title, out double price)
        {
            if(title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }
        //Q10
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }
        //Q12
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        static void Main(string[] args)
        {
            #region Q1
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion

            #region Q2
            //int[,] shelfcopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfcopies[1,0]);
            #endregion

            #region Q3FunctionCalling
            //PrintWelcomeMessage();
            #endregion

            #region Q4FunctionCalling
            //PrintBookTitle("clean Code");
            #endregion

            #region Q5FunctionCalling
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages); // pages will not change as the function is called by value
            #endregion

            #region Q6FunctionCalling
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);
            #endregion

            #region Q7FunctionCalling
            //int pages = 400;
            //AddBonusPages(ref pages);
            //Console.WriteLine(pages); // pages will change as the function is called by reference
            #endregion

            #region Q8FunctionCalling
            //double[] prices = { 25.5, 40.0 };
            //ReplaceArray( ref prices);
            //Console.WriteLine(prices.Length);
            #endregion

            #region Q9FunctionCalling
            //string x = "Clean Code";
            //Console.WriteLine(TryGetPrice(x,out double y));
            //Console.WriteLine($"price = {y}");
            #endregion

            #region Q10FunctionCalling
            //PrintBookInfo("Clean Code");
            //PrintBookInfo("Clean Code", 464);
            #endregion

            #region Q11FunctionCalling
            //PrintBookInfo(pages: 250, title: "Clean Code");
            #endregion

            #region Q12FunctionCalling
            //PrintAllTitles("The Hobby", "Clean Code", "Refactoring");
            #endregion


        }
    }
}
