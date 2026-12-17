using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OctoCon.Web.Data;
using OctoCon.Web.Models;

namespace OctoCon.Web.Controllers;

public class HomeController : Controller
{
    // Order sorgt dafür, dass Links auf die Startseite als "/" erzeugt werden
    [Route("/", Order = 0)]
    [Route("/startseite", Order = 1)]
    public IActionResult Index()
    {
        return View(SiteContent.Event);
    }

    [Route("/ticketshop")]
    public IActionResult Ticketshop()
    {
        ViewData["Event"] = SiteContent.Event;
        return View(SiteContent.Ticketshop);
    }

    [Route("/faq")]
    public IActionResult Faq()
    {
        ViewData["Event"] = SiteContent.Event;
        return View(SiteContent.Faq);
    }

    [Route("/impressum")]
    public IActionResult Impressum()
    {
        ViewData["Event"] = SiteContent.Event;
        return View(SiteContent.Impressum);
    }

    [Route("/datenschutz")]
    public IActionResult Datenschutz()
    {
        ViewData["Event"] = SiteContent.Event;
        return View(SiteContent.Impressum);
    }

    [Route("/404")]
    public IActionResult SeiteNichtGefunden()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
