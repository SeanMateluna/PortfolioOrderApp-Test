using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Test.Models;

namespace PortfolioOrderApp.Test.Services
{
    public class DepositRequestService
    {
        
        private static readonly List<DepositRequest> _deposits = new List<DepositRequest>();
        private static int _nextId = 1;
        public const long MaxReceiptBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".jpg", ".jpeg", ".png" };
        private readonly string _uploadsPath;
        private readonly object _gate = new();

        public DepositRequestService(IWebHostEnvironment environment)
        {
            _uploadsPath = Path.Combine(
                environment.ContentRootPath, "Content\\uploads", "deposits");
        }

        public List<DepositRequest> GetAll()
        {
            return _deposits.OrderByDescending(d => d.RequestedAtUtc).ToList();
        }


        public bool TryCreateDeposit(decimal amount, IFormFile? receiptFile, out string error,
        CancellationToken cancellationToken = default)
        {
            error = null;

            if (amount <= 0)
            {
                error = "El monto debe ser mayor a cero.";
                return false;
            }

            if (receiptFile == null || receiptFile.Length == 0)
            {
                error = "Debes adjuntar el comprobante de la transferencia.";
                return false;
            }

            if (receiptFile.Length > MaxReceiptBytes)
            {
                error = "El comprobante no puede superar los 5 MB.";
                return false;
            }


            var extension = Path.GetExtension(receiptFile.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                error = "El comprobante debe ser PDF, JPG o PNG.";
                return false;
            }


            Directory.CreateDirectory(_uploadsPath);

            var fileName = string.Format("deposit-{0}{1}", _nextId, extension);

            if (!Directory.Exists(_uploadsPath))
            {
                Directory.CreateDirectory(_uploadsPath);
            }

            var physicalFilePath = Path.Combine(_uploadsPath, fileName);
            //receiptFile.SaveAs(physicalFilePath);

            using (var stream = new FileStream(
            physicalFilePath, FileMode.CreateNew, FileAccess.Write,
            FileShare.None, bufferSize: 81920, useAsync: true))
            {
                receiptFile.CopyToAsync(stream, cancellationToken);
            }

            _deposits.Add(new DepositRequest
            {
                Id = _nextId,
                Amount = amount,
                ReceiptFileName = fileName,
                RequestedAtUtc = DateTime.UtcNow,
                Status = "Pendiente de validacion"
            });

            _nextId++;
            return true;
        }
    }
}
