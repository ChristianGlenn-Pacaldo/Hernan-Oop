using System;

namespace BasicLibrarySystem
{
    class Program
    {
        static void ShowError(string message)
        {
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine($"║ ERROR: {message.PadRight(31)} ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
        }

        static void ShowSuccess(string message)
        {
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine($"║ {message.PadRight(38)} ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
        }

        static void Main(string[] args)
        {
            LibraryManager manager = new LibraryManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║        LIBRARY MENU                    ║");
                Console.WriteLine("╠════════════════════════════════════════╣");
                Console.WriteLine("║  1. Show Inventory                     ║");
                Console.WriteLine("║  2. View Active Loans                  ║");
                Console.WriteLine("║  3. Add New Item                       ║");
                Console.WriteLine("║  4. Loan Item                          ║");
                Console.WriteLine("║  5. Return Item                        ║");
                Console.WriteLine("║  6. Exit                               ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("Choose: ");

                string? choice = Console.ReadLine();

                if (choice == null)
                {
                    running = false;
                    break;
                }

                switch (choice)
                {
                    case "1":
                        manager.ShowInventory();
                        break;

                    case "2":
                        manager.ShowActiveLoans();
                        break;

                    case "3":
                        Console.Write("Type (1=Book, 2=Magazine): ");
                        string? type = Console.ReadLine();

                        Console.Write("Enter ID: ");
                        string? idInput = Console.ReadLine();
                        
                        if (idInput == null || !int.TryParse(idInput, out int id))
                        {
                            ShowError("Invalid ID! Enter a number.");
                            break;
                        }

                        Console.Write("Enter Title: ");
                        string? title = Console.ReadLine();
                        if (title == null)
                        {
                            ShowError("Invalid title!");
                            break;
                        }

                        if (type == "1")
                        {
                            Console.Write("Enter Author: ");
                            string? author = Console.ReadLine();
                            if (author == null)
                            {
                                ShowError("Invalid author name!");
                                break;
                            }

                            manager.AddItem(new Book(id, title, author));
                        }
                        else
                        {
                            Console.Write("Enter Issue: ");
                            string? issueInput = Console.ReadLine();
                            
                            if (issueInput == null || !int.TryParse(issueInput, out int issue))
                            {
                                ShowError("Invalid issue number!");
                                break;
                            }

                            manager.AddItem(new Magazine(id, title, issue));
                        }
                        break;

                    case "4":
                        Console.Write("Enter ID: ");
                        string? bidInput = Console.ReadLine();
                        
                        if (bidInput == null || !int.TryParse(bidInput, out int bid))
                        {
                            ShowError("Invalid ID! Enter a number.");
                            break;
                        }

                        Console.Write("Enter Borrower Name: ");
                        string? borrower = Console.ReadLine();
                        
                        if (borrower == null)
                        {
                            ShowError("Invalid borrower name!");
                            break;
                        }

                        manager.BorrowItem(bid, borrower);
                        break;

                    case "5":
                        Console.Write("Enter ID: ");
                        string? ridInput = Console.ReadLine();
                        
                        if (ridInput == null || !int.TryParse(ridInput, out int rid))
                        {
                            ShowError("Invalid ID! Enter a number.");
                            break;
                        }

                        manager.ReturnItem(rid);
                        break;

                    case "6":
                        Console.WriteLine("\n╔════════════════════════════════════════╗");
                        Console.WriteLine("║  Thank you for using the Library!     ║");
                        Console.WriteLine("║  Have a great day! 📚                  ║");
                        Console.WriteLine("╚════════════════════════════════════════╝\n");
                        running = false;
                        break;
                }
            }
        }
    }
}
