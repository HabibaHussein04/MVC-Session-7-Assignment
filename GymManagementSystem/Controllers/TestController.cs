using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[Authorize]
public class TestController : Controller
{
    public IActionResult Index()
    {
        int data = 10;
        return View(data);
    }

    public IActionResult Hamada(int id)
    {
        return View(id);
    }
}
