using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
namespace ASC.Web.Hubs
{
    public class ServiceRequestHub : Microsoft.AspNetCore.SignalR.Hub
    {
        public async Task SendUpdate(string requestId, string status, string notes)
        {
            await Clients.All.SendAsync("ReceiveStatusUpdate", requestId, status, notes);
        }
    }
}
