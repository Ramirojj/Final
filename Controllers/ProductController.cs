using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ProductController : Controller
{
  
  private DataContext _dataContext;
  public ProductController(DataContext db) => _dataContext = db;
  public IActionResult Category() => View(_dataContext.Categories.OrderBy(c => c.CategoryName));
  public IActionResult Index(int id) => View(_dataContext.Products.Where(p => p.CategoryId == id && p.Discontinued == false).OrderBy(p => p.ProductName));
  public IActionResult Discounts()
  {
    DateTime today = DateTime.Today;
    var discounts = _dataContext.Discounts
      .Include(d => d.Product)
      .Where(d => d.StartTime <= today && d.EndTime >= today && d.Product.Discontinued == false)
      .OrderBy(d => d.EndTime)
      .ThenBy(d => d.Product.ProductName)
      .ToList();

    return View(discounts);
  }
}
