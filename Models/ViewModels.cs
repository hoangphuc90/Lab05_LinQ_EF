namespace Lab05_LinQ_EF.Models
{
    public class ProductIndexViewModel
    {
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        public string? SearchKeyword { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 5;
        public int TotalCount { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }

    public class CategoryStatViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int Count { get; set; }
        public double MaxPrice { get; set; }
        public double MinPrice { get; set; }
        public double AvgPrice { get; set; }
        public double TotalPrice { get; set; }
    }
}
