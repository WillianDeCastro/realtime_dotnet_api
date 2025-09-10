using System;
using Microsoft.AspNetCore.SignalR;

namespace WebApi.hubs;

public class ProdutoHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var clienteId = Context.GetHttpContext()?.Request.Query["clienteId"];
        if (!string.IsNullOrEmpty(clienteId))
            await Groups.AddToGroupAsync(Context.ConnectionId, clienteId!);

        await base.OnConnectedAsync();
    }
}
