using ConcertTicketProject.ModelsProject;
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

    public async Task<IEnumerable<Event>> GetNewEventsAsync(int count)
    {
        return await _context.Events.Where(e => e.IsDeleted == false).OrderByDescending(e => e.Date).Take(count).ToListAsync() ?? new List<Event>();
    }

    public async Task<IEnumerable<Event>> GetBestSellersAsync(int count)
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

    public async Task<IEnumerable<Event>> GetSameCategoryEventsAsync(int? categoryId, int count)
    {
        return await _context.Events.Where(e => e.IsDeleted == false  && e.CategoryId == categoryId).OrderBy(e => e.Date).Take(count).ToListAsync() ?? new List<Event>();
    }

    public async Task<IEnumerable<Event>> GetNewestRecommendationsAsync(int count)
    {
        return await GetNewEventsAsync(count);
    }

    public async Task<IEnumerable<Event>> GetBestSellerRecommendationsAsync(int count)
    {
        return await GetBestSellersAsync(count);
    }

    public async Task<(IEnumerable<Event> Events, int TotalCount)> GetFilteredEventsAsync(string search, int categoryId, decimal minPrice, decimal maxPrice, string sortBy, int page, int pageSize)
    {
        IQueryable<Event> query = _context.Events
        .Where(e => e.IsDeleted == false);

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(search) ||
                e.Description.ToLower().Contains(search) ||
                e.Venue.ToLower().Contains(search));
        }

        if (categoryId > 0)
        {
            query = query.Where(e => e.CategoryId == categoryId);
        }

        if (minPrice > 0 || (maxPrice > 0 && maxPrice < decimal.MaxValue))
        {
            query = query.Where(e => e.Tickets.Any(t =>
                t.Price >= (minPrice > 0 ? minPrice : t.Price) &&
                (maxPrice > 0 ? t.Price <= maxPrice : true)));
        }

        var totalCount = await query.CountAsync();

        query = sortBy switch
        {
            "DateAsc" => query.OrderBy(e => e.Date),
            "DateDesc" => query.OrderByDescending(e => e.Date),
            "PriceAsc" => query.OrderBy(e => e.Tickets.Min(t => t.Price)),
            "PriceDesc" => query.OrderByDescending(e => e.Tickets.Max(t => t.Price)),
            "Popular" => query.OrderByDescending(e =>
                e.Tickets.Sum(t => t.OrderItems.Sum(oi => oi.Quantity))),
            _ => query.OrderBy(e => e.Date)
        };

        var events = await query
            .Include(e => e.Tickets) 
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (events, totalCount);
    }

    public async Task<List<Event>> GetEventsByOrganizationAsync(int userId)
    {
        return await _context.Events.Where(e => e.IsDeleted == false && e.UserId == userId).OrderBy(e => e.Date).ToListAsync() ?? new List<Event>();
    }

    public Task UpdateEventAsync(int id, DateTime newDate, string newVenue, string reason, int userId)
    {
        var eventChangeRequest = new EventChangeRequest
        {
            EventId = id,
            NewDate = newDate,
            NewVenue = newVenue,
            Reason = reason,
            RequestedBy = userId,
            RequestDate = DateTime.Now,
            Status = "Pending"
        };
        _context.EventChangeRequests.Add(eventChangeRequest);
        return _context.SaveChangesAsync();
    }

    public Task<List<EventChangeRequest>> GetPendingChangesAsync() 
    { 
        return _context.EventChangeRequests
            .Where(ecr => ecr.Status == "Pending")
            .Include(ecr => ecr.Event)
            .ToListAsync();
    }

    public async Task ApproveChangeAsync(int requestId, int adminId)
    {
        var changeRequest = await _context.EventChangeRequests
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (changeRequest == null) return;

        if (changeRequest.Event != null)
        {
            if (changeRequest.NewDate.HasValue)
            {
                changeRequest.Event.Date = changeRequest.NewDate.Value;
            }
            if (!string.IsNullOrEmpty(changeRequest.NewVenue))
            {
                changeRequest.Event.Venue = changeRequest.NewVenue;
            }
        }

        changeRequest.Status = "Approved";
        changeRequest.ApprovedBy = adminId;

        _context.AuditLogs.Add(new AuditLog
        {
            UserId = adminId,
            Action = "Approve Event Change",
            EntityName = $"EventChangeRequest {requestId}",
            Timestamp = DateTime.Now 
        });

        await _context.SaveChangesAsync();
    }

    public async Task RejectChangeAsync(int requestId, int adminId)
    {
        var changeRequest = await _context.EventChangeRequests
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (changeRequest == null) return;

        changeRequest.Status = "Rejected";
        changeRequest.ApprovedBy = adminId; 

        _context.AuditLogs.Add(new AuditLog
        {
            UserId = adminId,
            Action = "Reject Event Change",
            EntityName = $"EventChangeRequest {requestId}",
            Timestamp = DateTime.Now  
        });

        await _context.SaveChangesAsync();
    }

    public Task CreateEventAsync(Event evnt, int userId)
    {
        evnt.UserId = userId;
        evnt.IsDeleted = false;
        _context.Events.Add(evnt);
        return _context.SaveChangesAsync();
    }

    public async Task<List<EventChangeRequest>> GetChangeRequestsByOrganizationAsync(int userId)
    {
        return await _context.EventChangeRequests
        .Where(r => r.RequestedBy == userId)
        .Include(r => r.Event)
        .OrderByDescending(r => r.RequestDate)
        .ToListAsync();
    }

    public Task AddReviewAsync(Review review)
    {
        _context.Reviews.Add(review);
        return _context.SaveChangesAsync();
    }

    public Task<Event> GetEventByIdAsync(int eventId)
    {
        var ev = _context.Events
            .Include(e => e.Tickets)
            .Include(e => e.Reviews)
            .FirstOrDefaultAsync(e => e.Id == eventId && e.IsDeleted == false);
        return ev;
    }
}