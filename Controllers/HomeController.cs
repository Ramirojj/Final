

using Microsoft.AspNetCore.Mvc;

public class HomeController(DataContext db) : Controller
{
    private readonly DataContext _db = db;

    public IActionResult Index()
    {
        var categories = _db.Categories.ToList();
        return View(categories);
    }
}


/*





*/