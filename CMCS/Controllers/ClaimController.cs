using CMCS.Data;
using CMCS.Models;
using Microsoft.AspNetCore.Mvc;


namespace CMCS.Controllers
{
    public class ClaimController : Controller
    {
        
        
            private readonly ApplicationDbContext _context;
            private readonly IWebHostEnvironment _env;

            public ClaimController(ApplicationDbContext context, IWebHostEnvironment env)
            {
                _context = context;
                _env = env;
            }

            // Lecturer Submit Form
            [HttpGet]
            public IActionResult Submit()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Submit(Claim claim, IFormFile file)
            {
                if (ModelState.IsValid)
                {
                    if (file != null)
                    {
                        var uploads = Path.Combine(_env.WebRootPath, "uploads");
                        Directory.CreateDirectory(uploads);
                        var filePath = Path.Combine(uploads, file.FileName);
                        using (var fs = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(fs);
                        }
                        claim.DocumentPath = "/uploads/" + file.FileName;
                    }

                    _context.Claims.Add(claim);
                    _context.SaveChanges();
                    TempData["Message"] = "Claim submitted successfully!";
                    return RedirectToAction("Submit");
                }
                return View(claim);
            }

            // Coordinator/Manager view
            [HttpGet]
            public IActionResult Review()
            {
                var claims = _context.Claims.ToList();
                return View(claims);
            }

            [HttpPost]
            public IActionResult Approve(int id)
            {
                var claim = _context.Claims.Find(id);
                if (claim != null)
                {
                    claim.Status = ClaimStatus.Approved;
                    _context.SaveChanges();
                }
                return RedirectToAction("Review");
            }

            [HttpPost]
            public IActionResult Reject(int id)
            {
                var claim = _context.Claims.Find(id);
                if (claim != null)
                {
                    claim.Status = ClaimStatus.Rejected;
                    _context.SaveChanges();
                }
                return RedirectToAction("Review");
            }
        }
    }


