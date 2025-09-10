using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<Pizza> Pizzas { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<User> Users { get; set; } 
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Pizza)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.PizzaId);
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Pizza)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.PizzaId);
        modelBuilder.Entity<Pizza>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Pizzas)
            .HasForeignKey(p => p.CategoryId);
    }
}