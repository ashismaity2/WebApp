using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Extensions;
using WebApp.Models;

namespace WebApp.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public List<(Product Product, int Quantity)> Items { get; set; } = new();

        public IndexModel(AppDbContext db) => _db = db;

        public async Task OnGetAsync()
        {
            const string CART_KEY = "Cart";
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (!cart.Any()) return;

            var ids = cart.Select(c => c.ProductId).ToList();
            var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToListAsync();

            Items = cart.Join(products,
                              c => c.ProductId,
                              p => p.Id,
                              (c, p) => (p, c.Quantity)).ToList();
        }

        public async Task<IActionResult> OnPostBuyAsync()
        {
            const string CART_KEY = "Cart";
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToPage();
            }

            // Load inventories for all product ids in cart
            var productIds = cart.Select(c => c.ProductId).Distinct().ToList();
            var inventories = await _db.Inventories
                .Where(i => productIds.Contains(i.ProductId))
                .ToDictionaryAsync(i => i.ProductId);

            // Check availability
            foreach (var item in cart)
            {
                if (!inventories.TryGetValue(item.ProductId, out var inv) || inv.Quantity < item.Quantity)
                {
                    TempData["Error"] = $"Insufficient stock for product id {item.ProductId}.";
                    return RedirectToPage();
                }
            }

            // Deduct quantities
            foreach (var item in cart)
            {
                var inv = inventories[item.ProductId];
                inv.Quantity -= item.Quantity;
            }

            await _db.SaveChangesAsync();

            // Clear cart
            HttpContext.Session.SetJson(CART_KEY, new List<CartItem>());

            TempData["Success"] = "Purchase completed successfully.";
            return RedirectToPage();
        }
    }
}