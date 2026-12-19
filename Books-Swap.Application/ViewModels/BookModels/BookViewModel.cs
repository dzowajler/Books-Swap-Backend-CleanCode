namespace Books_Swap_Backend_CleanCode.ViewModels.BookModels
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Genre { get; set; }
        public string PhotoPath { get; set; }
    }
}
