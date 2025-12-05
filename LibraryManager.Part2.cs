namespace BasicLibrarySystem
{
    public partial class LibraryManager
    {
        private void ShowError(string message)
        {
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine($"║ ERROR: {message.PadRight(31)} ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
        }

        private void ShowSuccess(string message)
        {
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine($"║ ✓ {message.PadRight(36)} ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
        }

        public void AddItem(LibraryItem newItem)
        {
            try
            {
                if (FindItem(newItem.Id) != null)
                {
                    ShowError($"Item ID {newItem.Id} exists!");
                    return;
                }

                _items.Add(newItem);
                ShowSuccess("Item added successfully!");
                OnLogEvent?.Invoke($"Added new item: {newItem.Title}");
            }
            catch (Exception ex)
            {
                ShowError($"Adding item: {ex.Message}");
            }
        }

        public void BorrowItem(int id, string? borrowerName)
        {
            if (string.IsNullOrWhiteSpace(borrowerName))
            {
                ShowError("Borrower name cannot be empty.");
                return;
            }

            var item = FindItem(id);

            if (item == null)
            {
                ShowError($"Item ID {id} not found!");
                return;
            }

            if (item.IsBorrowed)
            {
                ShowError($"Borrowed by {item.Borrower}!");
                return;
            }

            item.IsBorrowed = true;
            item.Borrower = borrowerName;

            ShowSuccess($"'{item.Title}' loaned to {borrowerName}");
            OnLogEvent?.Invoke($"Item {id} borrowed by {borrowerName}");
        }

        public void ReturnItem(int id)
        {
            var item = FindItem(id);

            if (item == null)
            {
                ShowError($"Item ID {id} not found!");
                return;
            }

            if (!item.IsBorrowed)
            {
                ShowError($"'{item.Title}' not borrowed!");
                return;
            }

            string? borrower = item.Borrower;

            item.IsBorrowed = false;
            item.Borrower = null;

            ShowSuccess($"Returned from {borrower}");
            OnLogEvent?.Invoke($"Item {id} returned by {borrower}");
        }

        private void LogToFile(string message)
        {
            try
            {
                File.AppendAllText("log.txt", $"{DateTime.Now}: {message}\n");
            }
            catch
            {
                Console.WriteLine("Unable to write log.");
            }
        }
    }
}
