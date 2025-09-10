using System;
using Data;
using Domain.entities;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Application;

public class ProdutoService : IProdutoService
{
    private readonly AppDbContext _db;
    private readonly IProductNotifier _notifier;

    public ProdutoService(AppDbContext db, IProductNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public async Task<Produto> AdicionarAsync(string clienteId, Produto produto)
    {
        produto.ClienteId = clienteId;
        _db.Produtos.Add(produto);
        await _db.SaveChangesAsync();

        // notificar cliente específico
        await _notifier.NotifyProductAddedAsync(clienteId, produto);
        return produto;
    }

    public async Task<List<Produto>> ListarPorClienteAsync(string clienteId)
    {
        return await _db.Produtos.Where(p => p.ClienteId == clienteId).ToListAsync();
    }
}
