using EduRideCode.BL.Logging;
using EduRideCode.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace EduRideCode.Services
{
    public class ReportGenerator
    {
        private readonly IAppLogger _logger;

        public ReportGenerator(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("ReportGenerator Service Initialized");
        }

        /// <summary>
        /// Generate attendance report PDF
        /// </summary>
        public byte[] GenerateAttendanceReportPDF(List<Attendance> attendances, DateTime fromDate, DateTime toDate)
        {
            _logger.Information($"Generating attendance report PDF for {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE ATTENDANCE REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)
                };
                document.Add(header);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph($"Period: {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}"));
                document.Add(new Paragraph($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"));
                document.Add(new Paragraph(" "));

                // Table
                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 20f, 20f, 15f, 15f, 30f });

                AddHeaderCell(table, "Date");
                AddHeaderCell(table, "Driver");
                AddHeaderCell(table, "Check In");
                AddHeaderCell(table, "Check Out");
                AddHeaderCell(table, "Status");

                foreach (var att in attendances)
                {
                    AddCell(table, att.Date.ToString("yyyy-MM-dd"), false);
                    AddCell(table, att.Driver?.Name ?? "Unknown", false);
                    AddCell(table, att.CheckInTime?.ToString("HH:mm") ?? "--", false);
                    AddCell(table, att.CheckOutTime?.ToString("HH:mm") ?? "--", false);
                    AddCell(table, att.Status, false);
                }

                document.Add(table);
                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate all challans report PDF
        /// </summary>
        public byte[] GenerateAllChallansReportPDF(List<Challan> challans, DateTime fromDate, DateTime toDate)
        {
            _logger.Information($"Generating challans report PDF for {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE CHALLANS REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)
                };
                document.Add(header);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph($"Period: {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}"));
                document.Add(new Paragraph($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"));
                document.Add(new Paragraph(" "));

                // Table
                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 10f, 15f, 15f, 15f, 15f, 15f });

                AddHeaderCell(table, "ID");
                AddHeaderCell(table, "Offender Type");
                AddHeaderCell(table, "Offender ID");
                AddHeaderCell(table, "Amount");
                AddHeaderCell(table, "Issue Date");
                AddHeaderCell(table, "Status");

                decimal totalAmount = 0;
                foreach (var c in challans)
                {
                    AddCell(table, c.ChallanId.ToString(), false);
                    AddCell(table, c.OffenderType, false);
                    AddCell(table, c.OffenderId.ToString(), false);
                    AddCell(table, $"₨ {c.Amount:N0}", false);
                    AddCell(table, c.IssueDate.ToString("yyyy-MM-dd"), false);
                    AddCell(table, c.Status, false);
                    totalAmount += c.Amount;
                }

                document.Add(table);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph($"Total Amount: ₨ {totalAmount:N0}"));

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate bus occupancy report PDF
        /// </summary>
        public byte[] GenerateBusOccupancyReportPDF(List<Bus> buses)
        {
            _logger.Information($"Generating bus occupancy report PDF for {buses.Count} buses");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE BUS OCCUPANCY REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)
                };
                document.Add(header);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"));
                document.Add(new Paragraph(" "));

                // Table
                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 20f, 15f, 15f, 15f, 20f });

                AddHeaderCell(table, "Bus Number");
                AddHeaderCell(table, "Capacity");
                AddHeaderCell(table, "Current Occupancy");
                AddHeaderCell(table, "Available");
                AddHeaderCell(table, "Status");

                foreach (var bus in buses)
                {
                    int available = bus.Capacity - bus.CurrentOccupancy;
                    string status = bus.CurrentOccupancy >= bus.Capacity ? "FULL" :
                                   (available <= 5 ? "Almost Full" :
                                   (available <= 15 ? "Limited" : "Available"));

                    AddCell(table, bus.BusNumber, false);
                    AddCell(table, bus.Capacity.ToString(), false);
                    AddCell(table, $"{bus.CurrentOccupancy}/{bus.Capacity}", false);
                    AddCell(table, available.ToString(), false);
                    AddCell(table, status, false);
                }

                document.Add(table);
                document.Close();
                return stream.ToArray();
            }
        }

        // Helper Methods
        private void AddCell(PdfPTable table, string text, bool isHeader)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text ?? ""));
            cell.Border = Rectangle.BOX;
            cell.Padding = 5;

            if (isHeader)
            {
                cell.BackgroundColor = new BaseColor(200, 200, 200);
                cell.Phrase.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            }

            table.AddCell(cell);
        }

        private void AddHeaderCell(PdfPTable table, string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text));
            cell.Border = Rectangle.BOX;
            cell.Padding = 5;
            cell.BackgroundColor = new BaseColor(100, 100, 200);
            cell.Phrase.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(255, 255, 255));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
        }
    }
}
