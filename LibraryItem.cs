namespace BasicLibrarySystem
{
    public abstract class LibraryItem
    {
        public int Id { get; protected set; }
        public string Title { get; protected set; }
        public bool IsBorrowed { get; set; }

        // Nullable version
        public string? Borrower { get; set; }

        public LibraryItem(int id, string title)
        {
            Id = id;
            Title = title;
            IsBorrowed = false;
            Borrower = null;
        }

        public abstract string GetDetails();
    }
}
