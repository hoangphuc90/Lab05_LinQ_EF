using Lab05_LinQ_EF.Data;
using Lab05_LinQ_EF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lab05_LinQ_EF.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // =============================================
        // 2.1 + 2.2 + 2.3: Index với TÌM KIẾM & PHÂN TRANG
        // LINQ: Include(), Where(), Count(), Skip(), Take()
        // =============================================
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            // Truy vấn cơ bản với Include() để load Category liên quan
            var query = _context.Products
                .Include(p => p.Category)   // LINQ: Include()
                .AsQueryable();

            // 2.1 Tìm kiếm theo tên sản phẩm
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p => p.Name.Contains(keyword)); // LINQ: Where()
            }

            // 2.2 + 2.3 Phân trang (kết quả tìm kiếm cũng được phân trang đúng)
            int totalCount = await query.CountAsync(); // LINQ: Count()
            int totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

            var products = await query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * PageSize)   // LINQ: Skip()
                .Take(PageSize)                  // LINQ: Take()
                .ToListAsync();

            var viewModel = new ProductIndexViewModel
            {
                Products   = products,
                SearchKeyword = keyword,
                CurrentPage = page,
                TotalPages  = totalPages,
                TotalCount  = totalCount,
                PageSize    = PageSize
            };

            return View(viewModel);
        }

        // =============================================
        // 2.4: Thống kê sản phẩm theo danh mục
        // LINQ: GroupBy(), Count(), Max(), Min(), Average(), Sum()
        // =============================================
        public async Task<IActionResult> Statistics()
        {
            var stats = await _context.Products
                .Include(p => p.Category)           // LINQ: Include()
                .GroupBy(p => p.Category!.Name)     // LINQ: GroupBy()
                .Select(g => new CategoryStatViewModel
                {
                    CategoryName = g.Key,
                    Count      = g.Count(),             // LINQ: Count()
                    MaxPrice   = g.Max(p => p.Price),   // LINQ: Max()
                    MinPrice   = g.Min(p => p.Price),   // LINQ: Min()
                    AvgPrice   = g.Average(p => p.Price), // LINQ: Average()
                    TotalPrice = g.Sum(p => p.Price)    // LINQ: Sum()
                })
                .OrderBy(s => s.CategoryName)
                .ToListAsync();

            return View(stats);
        }

        // GET: /Product/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: /Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: /Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa sản phẩm thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
