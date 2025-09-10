using System;

namespace Domain.entities;

public class Produto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public string ClienteId { get; set; } = string.Empty;
}
