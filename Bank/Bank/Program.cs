namespace Lab4
{
    class Program
    {
        static void Main()
        {
            Bank bank = new Bank(); Dovlet dovlet = new Dovlet();
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("*** MENYU ***");
                Console.WriteLine("1. Bank");
                Console.WriteLine("2. Dövlət");
                Console.WriteLine("0. Çıxış");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                Console.WriteLine(choice);
                if (choice == "1")
                {

                    bank.ShowMenu();

                }
                else if (choice == "2")
                {

                    dovlet.ShowMenu();
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Exiting....");
                    break;
                }
            }
        }
    }
}