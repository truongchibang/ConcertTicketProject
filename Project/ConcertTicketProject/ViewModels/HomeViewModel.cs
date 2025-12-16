using ConcertTicketProject.ModelsProject;
using ConcertTicketProject.Models;

public class HomeViewModel
{
    public IEnumerable<Event> FeaturedEvents { get; set; } = new List<Event>();
    public IEnumerable<Event> NewEvents { get; set; } = new List<Event>();
    public IEnumerable<Event> BestSellers { get; set; } = new List<Event>();
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public IEnumerable<Event> FilteredEvents { get; set; } = new List<Event>();
    public string SearchQuery { get; set; }
    public int CategoryId { get; set; }
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public string SortBy { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public IEnumerable<Event> SameCategoryEvents { get; set; } = new List<Event>();
    public IEnumerable<Event> NewestRecommendations { get; set; } = new List<Event>();
    public IEnumerable<Event> BestSellerRecommendations { get; set; } = new List<Event>();
}