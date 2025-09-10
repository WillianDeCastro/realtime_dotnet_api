using System;
using Domain.entities;
using Microsoft.AspNetCore.SignalR;
using WebApi.hubs;

namespace WebApi.Realtime;

public class SignalRProductNotifier : IProductNotifier
{
    private readonly IHubContext<ProdutoHub> _hub;

    public SignalRProductNotifier(IHubContext<ProdutoHub> hub)
    {
        _hub = hub;
    }

    public Task NotifyProductAddedAsync(string clienteId, Produto produto) =>
        _hub.Clients.Group(clienteId).SendAsync("ProdutoAdicionado", produto);
}
