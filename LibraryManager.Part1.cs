namespace BasicLibrarySystem
{
    public partial class LibraryManager
    {
        private List<LibraryItem> _items = new List<LibraryItem>();

        public delegate void LogEventHandler(string message);
        public event LogEventHandler? OnLogEvent;   // make nullable

        public LibraryManager()
        {
            _items.Add(new Book(1, "The Great Gatsby", "F. Scott Fitzgerald"));
            _items.Add(new Book(2, "C# For Beginners", "John Doe"));
            _items.Add(new Magazine(3, "Tech Today", 50));

            OnLogEvent += LogToFile;
        }

        public LibraryItem? FindItem(int id)
        {
            return _items.Find(item => item.Id == id);
        }

        public void ShowInventory()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                      LIBRARY INVENTORY                             ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════╣");
            _items.ForEach(item => Console.WriteLine($"║ {item.GetDetails().PadRight(66)} ║"));
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝");
        }

        public void ShowActiveLoans()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                        ACTIVE LOANS                                ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════╣");
            bool found = false;

            _items.ForEach(item =>
            {
                if (item.IsBorrowed)
                {
                    Console.WriteLine($"║ {item.GetDetails().PadRight(66)} ║");
                    found = true;
                }
            });

            if (!found) 
            {
                Console.WriteLine("║ No active loans.                                                   ║");
            }
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝");
        }
    }
}
