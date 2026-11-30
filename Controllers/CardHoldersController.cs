using Microsoft.AspNetCore.Mvc;
using CardPortal.Data; using CardPortal.Models;
namespace CardPortal.Controllers;

public class CardHoldersController : Controller {
    private readonly Db _db; public CardHoldersController(Db db) => _db = db;

    public IActionResult Index(SearchVm s) { s.Results = _db.Search(s); return View(s); }

    [HttpGet] public IActionResult Create() => View(new CardHolder());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(CardHolder h) {
        if (!string.IsNullOrWhiteSpace(h.CardNumber) && _db.CardExists(h.CardNumber.Trim()))
            ModelState.AddModelError("CardNumber", "This card number is already registered.");
        if (!ModelState.IsValid) return View(h);
        var id = _db.AddCardHolder(h);
        TempData["ok"] = "Card holder registered. Add family members below.";
        return RedirectToAction("Details", new { id });
    }
    public IActionResult Details(int id) {
        var h = _db.Get(id); if (h == null) return NotFound();
        ViewBag.Relationships = new SearchVm().Relationships; return View(h);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddFamily(FamilyMember m) {
        if (!ModelState.IsValid) { TempData["err"] = "Enter the member name and relationship."; return RedirectToAction("Details", new { id = m.CardHolderId }); }
        _db.AddFamily(m); TempData["ok"] = "Family member added.";
        return RedirectToAction("Details", new { id = m.CardHolderId });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteFamily(int id, int cardHolderId) {
        _db.DeleteFamily(id); TempData["ok"] = "Family member removed.";
        return RedirectToAction("Details", new { id = cardHolderId });
    }
}
