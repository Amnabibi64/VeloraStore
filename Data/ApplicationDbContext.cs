using Microsoft.AspNetCore.Identity.EntityFrameworkCore; using Microsoft.EntityFrameworkCore; using VeloraStore.Models;
namespace VeloraStore.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):IdentityDbContext<ApplicationUser>(options)
{ public DbSet<Product> Products=>Set<Product>(); public DbSet<Category> Categories=>Set<Category>(); public DbSet<Address> Addresses=>Set<Address>(); public DbSet<Order> Orders=>Set<Order>(); public DbSet<OrderItem> OrderItems=>Set<OrderItem>(); public DbSet<Review> Reviews=>Set<Review>();
 protected override void OnModelCreating(ModelBuilder b){base.OnModelCreating(b); b.Entity<Product>().HasOne(x=>x.Category).WithMany(x=>x.Products).HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict); b.Entity<OrderItem>().HasOne(x=>x.Order).WithMany(x=>x.Items).HasForeignKey(x=>x.OrderId); b.Entity<Review>().HasOne(x=>x.Product).WithMany(x=>x.Reviews).HasForeignKey(x=>x.ProductId); b.Entity<Address>().HasOne(x=>x.User).WithMany(x=>x.Addresses).HasForeignKey(x=>x.UserId); b.Entity<Order>().HasIndex(x=>x.OrderNumber).IsUnique(); }
}
