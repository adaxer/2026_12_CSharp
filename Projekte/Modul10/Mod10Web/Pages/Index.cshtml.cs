using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mod10Web.Services;

namespace Mod10Web.Pages;

public class IndexModel : PageModel
{
    private readonly IScanService scanService;

    public IndexModel(IScanService scanService)
    {
        this.scanService = scanService;
    }

    public void OnGet()
    {
//        var scanner = new ScanService();
        if (scanService.CheckIntegrity() == false)
        {
            throw new Exception("Schadsoftware gefunden. Seite abgelehnt");
        }
    }

    public void OnPost()
    {

    }
}
