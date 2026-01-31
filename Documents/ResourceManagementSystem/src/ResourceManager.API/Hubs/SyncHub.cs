using Microsoft.AspNetCore.SignalR;
using ResourceManager.Core.Models;

namespace ResourceManager.API.Hubs
{
    public class SyncHub : Hub
    {
        private readonly ILogger<SyncHub> _logger;

        public SyncHub(ILogger<SyncHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation($"Klient połączony: {Context.ConnectionId}");
            await Groups.AddToGroupAsync(Context.ConnectionId, "SyncGroup");
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation($"Klient rozłączony: {Context.ConnectionId}");
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "SyncGroup");
            await base.OnDisconnectedAsync(exception);
        }

        public async Task NotifyResourceUpdate(Resource resource)
        {
            _logger.LogInformation($"Powiadomienie o aktualizacji zasobu: {resource.Id}");
            await Clients.Others.SendAsync("ResourceUpdated", resource);
        }

        public async Task NotifyUserUpdate(User user)
        {
            _logger.LogInformation($"Powiadomienie o aktualizacji użytkownika: {user.Id}");
            await Clients.Others.SendAsync("UserUpdated", user);
        }

        public async Task NotifyResourceCreated(Resource resource)
        {
            _logger.LogInformation($"Powiadomienie o utworzeniu zasobu: {resource.Id}");
            await Clients.Others.SendAsync("ResourceCreated", resource);
        }

        public async Task NotifyResourceDeleted(int resourceId)
        {
            _logger.LogInformation($"Powiadomienie o usunięciu zasobu: {resourceId}");
            await Clients.Others.SendAsync("ResourceDeleted", resourceId);
        }

        public async Task BroadcastMessage(string message)
        {
            _logger.LogInformation($"Broadcast wiadomości: {message}");
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
