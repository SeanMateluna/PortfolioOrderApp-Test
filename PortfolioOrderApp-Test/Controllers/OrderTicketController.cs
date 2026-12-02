using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Test.Models;
using PortfolioOrderApp.Test.Services;

namespace PortfolioOrderApp.Test.Controllers
{
    public class OrderTicketController : Controller
    {
        private readonly OrderTicketService _ticketService;
        private readonly InstrumentCatalogService _catalogService;

        public OrderTicketController(InstrumentCatalogService catalogService, OrderTicketService ticketService)
        {
            _catalogService = catalogService;
            _ticketService = ticketService;
        }
        public ActionResult Index()
        {
            var draft = _ticketService.GetDraft();
            ViewBag.EstimatedTotal = _ticketService.GetEstimatedTotal(_catalogService.GetInstruments());
            return View(draft);
        }

        [HttpPost]
        public ActionResult Add(int instrumentId, OrderSide side, int quantity, string ticker)
        {
            _ticketService.AddLine(new OrderLine { InstrumentId = instrumentId, Side = side, Quantity = quantity, Ticker = ticker });
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Confirm()
        {
            _ticketService.ConfirmTicket(_catalogService.GetInstruments());
            return RedirectToAction("Index");
        }
    }
}
