using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;

namespace ConcertTicketProject.SignalR
{
    public class ReviewHub : Hub
    {
        public async Task JoinEventRoom(int eventId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Event_{eventId}");
        }

        public async Task LeaveEventRoom(int eventId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Event_{eventId}");
        }
    }
}
