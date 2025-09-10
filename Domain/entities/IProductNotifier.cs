using System;

namespace Domain.entities;

public interface IProductNotifier
{
    Task NotifyProductAddedAsync(string clienteId, Produto produto);
}
