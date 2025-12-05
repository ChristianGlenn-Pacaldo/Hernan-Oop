namespace BasicLibrarySystem
{
    // INHERITANCE
    public class Book : LibraryItem
    {
        public string Author { get; set; }

        public Book(int id, string title, string author) : base(id, title)
        {
            Author = author;
        }

        public override string GetDetails()
        {
            string status = IsBorrowed ? $"[Borrowed by {Borrower}]" : "[Available]";
            return $"[Book] {Id}: {Title} by {Author} - {status}";
        }
    }
}
