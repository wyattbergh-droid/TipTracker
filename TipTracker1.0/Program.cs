
using Tiptracker1;

namespace TipTracker1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tip tip = new Tip();
            List<Tip> Tips = new List<Tip>();

        }
        public void Menu()
        {
            Console.WriteLine("|=================================================|\n" +
                              "|             Welcome to TipTracker1.0            |\n" +
                              "|                                                 |\n" +
                              "|         What would you like to do today?        |\n" +
                              "|    1 - Add New Tip                              |" +
                              "|    2 - View ");
        }
    }
}
