using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RajuTrainingInstitute.Data;
using RajuTrainingInstitute.Models;

namespace RajuTrainingInstitute.Controllers;

public class HomeController(InstituteDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Courses = await db.Courses.AsNoTracking().ToListAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Enroll()
    {
        ViewBag.Courses = await db.Courses.AsNoTracking().ToListAsync();
        return View(new Enrollment());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(Enrollment enrollment)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Courses = await db.Courses.AsNoTracking().ToListAsync();
            return View(enrollment);
        }
        db.Enrollments.Add(enrollment);
        await db.SaveChangesAsync();
        return View("Success", enrollment);
    }

    [HttpGet]
    public IActionResult Contact() => View(new ContactMessage());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactMessage message)
    {
        if (!ModelState.IsValid) return View(message);
        db.ContactMessages.Add(message);
        await db.SaveChangesAsync();
        ViewBag.Sent = true;
        return View(new ContactMessage());
    }
}
