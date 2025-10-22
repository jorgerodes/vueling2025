

using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using GNB.Domain.Transaction;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace GNB.Infrastructure;

public sealed  class ApplicationDbContext : DbContext, IUnitOfWork
{
    public ApplicationDbContext( DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Rate> Rates => Set<Rate>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }


}
