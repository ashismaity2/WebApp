using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using WebApp.Extensions;

namespace WebApp.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public List<Product> Products { get; set; } = new();

        public IndexModel(AppDbContext db) => _db = db;

        public async Task OnGetAsync()
        {
            Products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
        }

        public IActionResult OnPostAddToCart(int productId)
        {
            const string CART_KEY = "Cart";
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item == null)
            {
                cart.Add(new CartItem { ProductId = productId, Quantity = 1 });
            }
            else
            {
                item.Quantity++;
            }
            HttpContext.Session.SetJson(CART_KEY, cart);
            return RedirectToPage(); // refresh products page
        }
    }
}