namespace BasicLibrarySystem
{
    public class Magazine : LibraryItem
    {
        public int Issue { get; set; }

        public Magazine(int id, string title, int issue) : base(id, title)
        {
            Issue = issue;
        }

        public override string GetDetails()
        {
            string status = IsBorrowed ? $"[Borrowed by {Borrower}]" : "[Available]";
            return $"[Magazine] {Id}: {Title} (Issue #{Issue}) - {status}";
        }
    }
}
