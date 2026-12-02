using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Test.Services;

namespace PortfolioOrderApp.Test.Controllers
{
    public class InstrumentsController : Controller
    {
        private readonly InstrumentCatalogService _catalogService = new InstrumentCatalogService();

        public ActionResult Index()
        {
            var instruments = _catalogService.GetInstruments();
            return View(instruments);
        }


    }
}
