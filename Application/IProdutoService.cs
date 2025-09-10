using System;
using Domain.entities;

namespace Application;

public interface IProdutoService
{
    Task<Produto> AdicionarAsync(string clienteId, Produto produto);
    Task<List<Produto>> ListarPorClienteAsync(string clienteId);
}
