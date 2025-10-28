
using Data_Layer.Entities;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class ChatHub : Hub
{
    private readonly AppDbContext _db;

    public ChatHub(AppDbContext db)
    {
        _db = db;
    }

    public async Task SendMessageToGroup(string username, string groupName, string message)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        var group = await _db.Groups.FirstOrDefaultAsync(g => g.Name == groupName);
        if (user == null || group == null) return;

        var msg = new Message
        {
            Text = message,
            SenderId = user.Id,
            GroupId = group.Id,
            SentAt = DateTime.UtcNow
        };
        _db.Messages.Add(msg);
        await _db.SaveChangesAsync();

        await Clients.Group(groupName).SendAsync("ReceiveGroupMessage", username, message);
    }

    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    public async Task SendPrivateMessage(string senderUsername, string receiverUsername, string message)
    {
        var sender = await _db.Users.FirstOrDefaultAsync(u => u.Username == senderUsername);
        var receiver = await _db.Users.FirstOrDefaultAsync(u => u.Username == receiverUsername);
        if (sender == null || receiver == null) return;

        var pm = new PrivateMessage
        {
            Text = message,
            SenderId = sender.Id,
            ReceiverId = receiver.Id,
            SentAt = DateTime.UtcNow
        };
        _db.PrivateMessages.Add(pm);
        await _db.SaveChangesAsync();

        await Clients.User(receiver.Id.ToString()).SendAsync("ReceivePrivateMessage", senderUsername, message);
    }
    public override async Task OnConnectedAsync()
    {
        await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
