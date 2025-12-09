using ConcertTicketProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class EventRepository : IEventRepository
{
    private readonly ConcertTicketDbContext _context;

    public EventRepository(ConcertTicketDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Event>> GetFeaturedEventsAsync()
    {
        return await _context.Events.Where(e => e.IsDeleted == false && e.IsFeatured == true).OrderBy(e => e.Date).ToListAsync() ?? new List<Event>();
    }

    public async Task<IEnumerable<Event>> GetNewEventsAsync(int count = 10)
    {
        return await _context.Events.Where(e => e.IsDeleted == false).OrderByDescending(e => e.Date).Take(count).ToListAsync() ?? new List<Event>();
    }

    public async Task<IEnumerable<Event>> GetBestSellersAsync(int count = 10)
    {
        // Best-sellers by sales quantity (join OrderItems)
        var best = await (from e in _context.Events
                          join t in _context.Tickets on e.Id equals t.EventId
                          join oi in _context.OrderItems on t.Id equals oi.TicketId
                          where e.IsDeleted == false
                          group oi by e into g
                          orderby g.Sum(oi => oi.Quantity) descending
                          select g.Key).Take(count).ToListAsync();
        return best ?? new List<Event>();
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.ToListAsync() ?? new List<Category>();
    }

    public async Task<IEnumerable<Event>> GetSameCategoryEventsAsync(int categoryId, int count = 10)
    {
        return await _context.Events.Where(e => e.IsDeleted == false  && e.CategoryId == categoryId).OrderBy(e => e.Date).Take(count).ToListAsync() ?? new List<Event>();
    }

    public async Task<IEnumerable<Event>> GetNewestRecommendationsAsync(int count = 10)
    {
        return await GetNewEventsAsync(count);
    }

    public async Task<IEnumerable<Event>> GetBestSellerRecommendationsAsync(int count = 10)
    {
        return await GetBestSellersAsync(count);
    }

    public async Task<(IEnumerable<Event> Events, int TotalCount)> GetFilteredEventsAsync(string search, int categoryId, decimal minPrice, decimal maxPrice, string sortBy, int page, int pageSize)
    {
        var query = _context.Events.Where(e => e.IsDeleted == false);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(e => e.Name.Contains(search) || e.Description.Contains(search) || e.Venue.Contains(search));

        if (categoryId > 0)
            query = query.Where(e => e.CategoryId == categoryId);

        // Workaround for CS0854: Move price filtering out of the expression tree
        var eventsList = await query.ToListAsync();

        if (minPrice > 0 || maxPrice > 0)
        {
            eventsList = eventsList.Where(e =>
            {
                if (string.IsNullOrEmpty(e.PriceRange))
                    return false;
                var priceRange = e.PriceRange.Replace(" VND", "");
                var parts = priceRange.Split('-');
                if (parts.Length == 2 &&
                    decimal.TryParse(parts[0].Replace(".", ""), out var eventMin) &&
                    decimal.TryParse(parts[1].Replace(".", ""), out var eventMax))
                {
                    return (minPrice <= eventMax) && (maxPrice == 0 || maxPrice >= eventMin);
                }
                return false;
            }).ToList();
        }

        // Sorting
        eventsList = sortBy switch
        {
            "DateAsc" => eventsList.OrderBy(e => e.Date).ToList(),
            "DateDesc" => eventsList.OrderByDescending(e => e.Date).ToList(),
            "Popular" => eventsList.OrderByDescending(e =>
                _context.OrderItems
                    .Where(oi => _context.Tickets
                        .Where(t => t.EventId == e.Id)
                        .Select(t => t.Id)
                        .ToList() // Materialize to List<int>
                        .Contains(oi.TicketId ?? 0) // Handle nullable TicketId
                    )
                    .Sum(oi => oi.Quantity)
            ).ToList(),
            _ => eventsList.OrderBy(e => e.Date).ToList()
        };

        var total = eventsList.Count;
        var pagedEvents = eventsList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return (pagedEvents, total);
    }
}