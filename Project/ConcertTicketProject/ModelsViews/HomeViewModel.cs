using ConcertTicketProject.Models;

public class HomeViewModel
{
    public IEnumerable<Event> FeaturedEvents { get; set; }
    public IEnumerable<Event> NewEvents { get; set; }
    public IEnumerable<Event> BestSellers { get; set; }
    public IEnumerable<Category> Categories { get; set; }
    public string SearchQuery { get; set; }
    public int CategoryId { get; set; }
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public string SortBy { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    // Recommendation lists
    public IEnumerable<Event> SameCategoryEvents { get; set; }
    public IEnumerable<Event> NewestRecommendations { get; set; }
    public IEnumerable<Event> BestSellerRecommendations { get; set; }
}