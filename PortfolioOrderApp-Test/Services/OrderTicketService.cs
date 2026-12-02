using PortfolioOrderApp.Test.Infrastructure;
using PortfolioOrderApp.Test.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace PortfolioOrderApp.Test.Services
{

    public class OrderTicketService
    {
        private const string SessionKey = "CurrentOrderTicket";
         
        //Incorporacion de Sesion por Conext
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ComplianceAuditLogger _auditLogger;
        public OrderTicketService(IHttpContextAccessor httpContextAccessor, ComplianceAuditLogger auditLogger)
        {
            _httpContextAccessor = httpContextAccessor;
            _auditLogger = auditLogger;
        }

        //Generador de Sesion
        private ISession Session =>
        _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException(
            "Los Ticket requiere una sesión habilitada.");

        private static readonly List<OrderLine> _confirmedOrders = new List<OrderLine>();

        public List<OrderLine> GetDraft()
        {
            var draft = Session.GetString(SessionKey);
            if (draft == null)
            {
                return new List<OrderLine>();
            }
            return JsonSerializer.Deserialize<List<OrderLine>>(draft);
        }

        public void AddLine(OrderLine line)
        {
            List<OrderLine> draft = GetDraft();
            draft.Add(line);
            Session.SetString(SessionKey, JsonSerializer.Serialize(draft));
        }

        public decimal GetEstimatedTotal(IEnumerable<Instrument> catalog)
        {
            var draft = GetDraft();
            return draft.Sum(l =>
            {
                var instrument = catalog.FirstOrDefault(i => i.Id == l.InstrumentId);
                return instrument == null ? 0 : l.Quantity * instrument.Price;
            });
        }

        public void ConfirmTicket(IEnumerable<Instrument> catalog)
        {
            var draft = GetDraft();

            foreach (var line in draft)
            {
                _confirmedOrders.Add(line);
                var instrument = catalog.FirstOrDefault(i => i.Id == line.InstrumentId);
                _auditLogger.LogOrderConfirmation(
                    instrument != null ? instrument.Ticker : "N/A",
                    line.Side,
                    line.Quantity);
            }

            Session.Remove(SessionKey);
        }
    }
}
