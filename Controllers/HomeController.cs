using Microsoft.AspNetCore.Mvc;
using AdSoyad_Sinav.Models;
using Microsoft.EntityFrameworkCore;

namespace AdSoyad_Sinav.Controllers;

public class HomeController : Controller
{
    private readonly KampusContext _db;
    public HomeController(KampusContext db) { _db = db; }

    // GÖREV 4: localhost:5000/Etkinlikler yazıldığında da bu sayfanın açılması sağlandı.
    [Route("")]
    [Route("Etkinlikler")]
    [HttpGet]
    public IActionResult Index() {
        return View(_db.Etkinlikler.OrderBy(e => e.Tarih).ToList());
    }

    [HttpPost]
    public IActionResult Ekle(Etkinlik yeniEtkinlik) {
        if (ModelState.IsValid) {
            _db.Etkinlikler.Add(yeniEtkinlik);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View("Index", _db.Etkinlikler.ToList());
    }

    // GÖREV 1: Veritabanından etkinlik silme işlemini gerçekleştiren metot.
    [HttpPost]
    public IActionResult Sil(int id) {
        var etkinlik = _db.Etkinlikler.Find(id);
        if (etkinlik != null) {
            _db.Etkinlikler.Remove(etkinlik);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}