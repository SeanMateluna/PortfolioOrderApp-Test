using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using PortfolioOrderApp.Test.Models;

namespace PortfolioOrderApp.Test.Infrastructure
{

    public class ComplianceAuditLogger
    {
        private readonly string _logPath ="";
        private readonly object _writeLock = new();
        public ComplianceAuditLogger(IWebHostEnvironment environment)
        {
            var directory = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(directory);

            _logPath = Path.Combine(directory, "compliance_audit.log");
        }

        public void LogOrderConfirmation(string ticker, OrderSide side, int quantity)
        {
            var line =
                $"{DateTime.UtcNow:o} - Orden confirmada: {side} {ticker} x{quantity}" +
                Environment.NewLine;

            lock (_writeLock)
            {
                File.AppendAllText(_logPath, line);
            }
        }
    }
}
