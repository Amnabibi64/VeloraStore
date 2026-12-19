using System.Text.Json; using VeloraStore.Data; using Microsoft.EntityFrameworkCore;
namespace VeloraStore.Services;
public record CartLine(int ProductId,string Name,decimal Price,int Quantity,string? ImageUrl,int Stock);
public class CartService(ApplicationDbContext db,IHttpContextAccessor? accessor=null){ private const string Key="VELORA_CART"; public static List<CartLine> Get(ISession s)=>JsonSerializer.Deserialize<List<CartLine>>(s.GetString(Key)??"[]")??new(); public static void Save(ISession s,List<CartLine> c)=>s.SetString(Key,JsonSerializer.Serialize(c)); }
