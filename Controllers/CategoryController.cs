using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Interface;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("[controller]/[action]")]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public CategoryController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    // 1. TAMBAHKAN [HttpGet] di Index
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return View(categories);
    }

    // 2. PASTIKAN [HttpGet] ada di Create (Halaman Form)
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.ParentIdList = new SelectList(categories, "Id", "Nama");
        return View();
    }

    // 3. PASTIKAN [HttpPost] ada di Create (Proses Form Submit)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nama,ParentId")] Category category)
    {
        if (ModelState.IsValid)
        {
            var isSuccess = await _categoryService.CreateCategoryAsync(category);
            if (isSuccess)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Gagal menyimpan kategori baru.");
        }

        var categories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.ParentIdList = new SelectList(categories, "Id", "Nama", category.ParentId);
        return View(category);
    }

    // 4. SESUAIKAN ROUTE AGAR PARAMETER ID JELAS (Penting untuk Swagger!)
    [HttpPost]
    [Route("{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteCategoryAsync(id);

        if (result == "Sukses")
        {
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result;
        return RedirectToAction(nameof(Index));
    }

    // 5. TAMBAHKAN [HttpGet] di Wizard halaman penginputan rekursif Anda
    [HttpGet]
    public IActionResult Wizard()
    {
        return View();
    }

    // 6. PASTIKAN [HttpPost] di SaveWizardTree tetap aman
    [HttpPost]
    public async Task<IActionResult> SaveWizardTree([FromBody] CategoryTreeDto rootDto)
    {
        if (rootDto == null || string.IsNullOrEmpty(rootDto.Nama))
        {
            return BadRequest("Data struktur kosong atau tidak valid.");
        }

        try
        {
            await SaveNodeRecursivelyAsync(rootDto, null);
            return Ok(new { message = "Seluruh struktur kategori dan produk berhasil disimpan!" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Terjadi kesalahan: {ex.Message}");
        }
    }

    private async Task SaveNodeRecursivelyAsync(CategoryTreeDto node, int? parentId)
    {
        if (node.SubKategori.Count > 0 || node.Harga == null)
        {
            var category = new Category
            {
                Nama = node.Nama,
                ParentId = parentId
            };

            await _categoryService.CreateCategoryAsync(category);

            foreach (var child in node.SubKategori)
            {
                await SaveNodeRecursivelyAsync(child, category.Id);
            }
        }
        else
        {
            if (parentId.HasValue)
            {
                var product = new Product
                {
                    CategoryId = parentId.Value,
                    Nama = node.Nama,
                    Harga = node.Harga.Value,
                    Stok = 0
                };

                await _productService.CreateProductAsync(product);
            }
        }
    }
}