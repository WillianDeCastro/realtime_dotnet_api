using System;
using Domain.entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Produto> Produtos { get; set; }
}
