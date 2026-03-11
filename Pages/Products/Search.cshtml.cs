using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Pages.Products
{
    public class SearchModel : PageModel
    {
        private readonly AppDbContext _db;

        public List<Product> Products { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public SearchModel(AppDbContext db) => _db = db;

        public async Task OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchTerm))
            {
                Products = new List<Product>();
                return;
            }

            Products = await _db.Products
                .Where(p => EF.Functions.ILike(p.Name, $"%{SearchTerm}%"))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
