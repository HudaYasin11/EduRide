using EduRideCode.BL.Logging;
using EduRideCode.Models;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace EduRideCode.BL
{
    public class ReportGenerator
    {
        private readonly IAppLogger _logger;

        public ReportGenerator(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("ReportGenerator Service Initialized");
        }

        // ==========================================
        // TEXT REPORT METHODS (Keep for preview)
        // ==========================================

        /// <summary>
        /// Generate text attendance report for a specific driver
        /// </summary>
        public string GenerateDriverAttendanceReportTXT(Driver driver, List<Attendance> attendances, int month, int year)
        {
            _logger.Information("Generating text attendance report for driver: " + driver.Name);

            StringBuilder report = new StringBuilder();

            report.AppendLine("=" + new string('=', 78) + "=");
            report.AppendLine("|" + CenterText("EDURIDE ATTENDANCE REPORT", 78) + "|");
            report.AppendLine("=" + new string('=', 78) + "=");
            report.AppendLine("| Driver Name: " + PadRight(driver.Name, 65) + "|");
            report.AppendLine("| Driver ID: " + PadRight(driver.DriverId.ToString(), 67) + "|");
            report.AppendLine("| License Number: " + PadRight(driver.LicenseNumber, 63) + "|");
            report.AppendLine("| Month: " + PadRight(GetMonthName(month) + " " + year, 69) + "|");
            report.AppendLine("| Report Generated: " + PadRight(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 58) + "|");
            report.AppendLine("-" + new string('-', 78) + "-");

            report.AppendLine("| " + PadRight("Date", 12) + " | " + PadRight("Check In", 10) + " | " + PadRight("Check Out", 10) + " | " + PadRight("Status", 10) + " | " + PadRight("Remarks", 25) + " |");
            report.AppendLine("|" + new string('-', 14) + "|" + new string('-', 12) + "|" + new string('-', 12) + "|" + new string('-', 12) + "|" + new string('-', 27) + "|");

            int presentCount = 0;
            int lateCount = 0;

            for (int i = 0; i < attendances.Count; i++)
            {
                Attendance att = attendances[i];
                string dateStr = att.Date.ToString("yyyy-MM-dd");
                string checkInStr = att.CheckInTime.HasValue ? att.CheckInTime.Value.ToString("HH:mm:ss") : "--:--:--";
                string checkOutStr = att.CheckOutTime.HasValue ? att.CheckOutTime.Value.ToString("HH:mm:ss") : "--:--:--";
                string statusStr = att.Status;
                string remarksStr = att.Remarks != null ? att.Remarks : "";

                if (remarksStr.Length > 25)
                {
                    remarksStr = remarksStr.Substring(0, 22) + "...";
                }

                report.AppendLine("| " + PadRight(dateStr, 12) + " | " + PadRight(checkInStr, 10) + " | " + PadRight(checkOutStr, 10) + " | " + PadRight(statusStr, 10) + " | " + PadRight(remarksStr, 25) + " |");

                if (statusStr == "Present")
                {
                    presentCount = presentCount + 1;
                }
                else if (statusStr == "Late")
                {
                    lateCount = lateCount + 1;
                }
            }

            report.AppendLine("-" + new string('-', 78) + "-");

            int totalDays = attendances.Count;
            int absentCount = DateTime.DaysInMonth(year, month) - totalDays;
            if (absentCount < 0) absentCount = 0;

            double attendancePercentage = 0;
            if (DateTime.DaysInMonth(year, month) > 0)
            {
                attendancePercentage = (double)presentCount / DateTime.DaysInMonth(year, month) * 100;
            }

            report.AppendLine("| SUMMARY:" + new string(' ', 70) + "|");
            report.AppendLine("|   Total Working Days: " + PadRight(DateTime.DaysInMonth(year, month).ToString(), 58) + "|");
            report.AppendLine("|   Days Present: " + PadRight(presentCount.ToString(), 64) + "|");
            report.AppendLine("|   Days Late: " + PadRight(lateCount.ToString(), 67) + "|");
            report.AppendLine("|   Days Absent: " + PadRight(absentCount.ToString(), 66) + "|");
            report.AppendLine("|   Attendance Percentage: " + PadRight(attendancePercentage.ToString("F2") + "%", 56) + "|");
            report.AppendLine("=" + new string('=', 78) + "=");

            return report.ToString();
        }

        // ==========================================
        // PDF REPORT METHODS
        // ==========================================

        /// <summary>
        /// Generate PDF attendance report for a specific driver
        /// </summary>
        public byte[] GenerateDriverAttendanceReportPDF(Driver driver, List<Attendance> attendances, int month, int year)
        {
            _logger.Information("Generating PDF attendance report for driver: " + driver.Name);

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Add Logo/Header
                Paragraph header = new Paragraph("EDURIDE BUS MANAGEMENT SYSTEM")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                document.Add(header);

                Paragraph subHeader = new Paragraph("ATTENDANCE REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)
                };
                document.Add(subHeader);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph(" "));

                // Driver Information
                PdfPTable infoTable = new PdfPTable(2);
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 30f, 70f });

                AddCell(infoTable, "Driver Name:", true);
                AddCell(infoTable, driver.Name, false);
                AddCell(infoTable, "Driver ID:", true);
                AddCell(infoTable, driver.DriverId.ToString(), false);
                AddCell(infoTable, "License Number:", true);
                AddCell(infoTable, driver.LicenseNumber, false);
                AddCell(infoTable, "Month:", true);
                AddCell(infoTable, GetMonthName(month) + " " + year, false);
                AddCell(infoTable, "Report Date:", true);
                AddCell(infoTable, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), false);

                document.Add(infoTable);
                document.Add(new Paragraph(" "));

                // Attendance Table
                PdfPTable attendanceTable = new PdfPTable(5);
                attendanceTable.WidthPercentage = 100;
                attendanceTable.SetWidths(new float[] { 20f, 15f, 15f, 15f, 35f });
                attendanceTable.SpacingBefore = 10f;
                attendanceTable.SpacingAfter = 10f;

                // Table Header
                AddHeaderCell(attendanceTable, "Date");
                AddHeaderCell(attendanceTable, "Check In");
                AddHeaderCell(attendanceTable, "Check Out");
                AddHeaderCell(attendanceTable, "Status");
                AddHeaderCell(attendanceTable, "Remarks");

                int presentCount = 0;
                int lateCount = 0;

                for (int i = 0; i < attendances.Count; i++)
                {
                    Attendance att = attendances[i];
                    string dateStr = att.Date.ToString("yyyy-MM-dd");
                    string checkInStr = att.CheckInTime.HasValue ? att.CheckInTime.Value.ToString("HH:mm:ss") : "--:--:--";
                    string checkOutStr = att.CheckOutTime.HasValue ? att.CheckOutTime.Value.ToString("HH:mm:ss") : "--:--:--";
                    string statusStr = att.Status;
                    string remarksStr = att.Remarks != null ? att.Remarks : "";

                    AddCell(attendanceTable, dateStr, false);
                    AddCell(attendanceTable, checkInStr, false);
                    AddCell(attendanceTable, checkOutStr, false);
                    AddCell(attendanceTable, statusStr, false);
                    AddCell(attendanceTable, remarksStr, false);

                    if (statusStr == "Present")
                    {
                        presentCount = presentCount + 1;
                    }
                    else if (statusStr == "Late")
                    {
                        lateCount = lateCount + 1;
                    }
                }

                document.Add(attendanceTable);

                // Summary Section
                int totalDays = attendances.Count;
                int absentCount = DateTime.DaysInMonth(year, month) - totalDays;
                if (absentCount < 0) absentCount = 0;

                double attendancePercentage = 0;
                if (DateTime.DaysInMonth(year, month) > 0)
                {
                    attendancePercentage = (double)presentCount / DateTime.DaysInMonth(year, month) * 100;
                }

                PdfPTable summaryTable = new PdfPTable(2);
                summaryTable.WidthPercentage = 100;
                summaryTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(summaryTable, "SUMMARY", true);
                AddCell(summaryTable, "Total Working Days:", true);
                AddCell(summaryTable, DateTime.DaysInMonth(year, month).ToString(), false);
                AddCell(summaryTable, "Days Present:", true);
                AddCell(summaryTable, presentCount.ToString(), false);
                AddCell(summaryTable, "Days Late:", true);
                AddCell(summaryTable, lateCount.ToString(), false);
                AddCell(summaryTable, "Days Absent:", true);
                AddCell(summaryTable, absentCount.ToString(), false);
                AddCell(summaryTable, "Attendance Percentage:", true);
                AddCell(summaryTable, attendancePercentage.ToString("F2") + "%", false);

                document.Add(summaryTable);

                // Footer
                document.Add(new Paragraph(" "));
                document.Add(new Paragraph(" "));
                Paragraph footer = new Paragraph("This is a computer generated report. No signature required.")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA, 8)
                };
                document.Add(footer);

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate PDF challan report
        /// UC1.7: View Challan
        /// </summary>
        public byte[] GenerateChallanReportPDF(List<Challan> challans, string offenderName, string offenderType)
        {
            _logger.Information("Generating PDF challan report for " + offenderType + ": " + offenderName);

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE BUS MANAGEMENT SYSTEM")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                document.Add(header);

                Paragraph subHeader = new Paragraph("CHALLAN REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)
                };
                document.Add(subHeader);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph(" "));

                // Offender Information
                PdfPTable infoTable = new PdfPTable(2);
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 30f, 70f });

                AddCell(infoTable, "Offender Name:", true);
                AddCell(infoTable, offenderName, false);
                AddCell(infoTable, "Offender Type:", true);
                AddCell(infoTable, offenderType, false);
                AddCell(infoTable, "Report Date:", true);
                AddCell(infoTable, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), false);

                document.Add(infoTable);
                document.Add(new Paragraph(" "));

                // Challan Table
                PdfPTable challanTable = new PdfPTable(5);
                challanTable.WidthPercentage = 100;
                challanTable.SetWidths(new float[] { 15f, 25f, 15f, 20f, 15f });
                challanTable.SpacingBefore = 10f;
                challanTable.SpacingAfter = 10f;

                AddHeaderCell(challanTable, "Challan ID");
                AddHeaderCell(challanTable, "Violation");
                AddHeaderCell(challanTable, "Amount");
                AddHeaderCell(challanTable, "Issue Date");
                AddHeaderCell(challanTable, "Status");

                decimal totalAmount = 0;
                decimal paidAmount = 0;
                decimal unpaidAmount = 0;

                for (int i = 0; i < challans.Count; i++)
                {
                    Challan c = challans[i];
                    AddCell(challanTable, c.ChallanId.ToString(), false);
                    AddCell(challanTable, c.ViolationType, false);
                    AddCell(challanTable, "$" + c.Amount.ToString(), false);
                    AddCell(challanTable, c.IssueDate.ToString("yyyy-MM-dd"), false);

                    // Add color coding for status
                    Phrase statusPhrase = new Phrase(c.Status);
                    if (c.Status == "Paid")
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                    }
                    else
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                    }

                    PdfPCell statusCell = new PdfPCell(statusPhrase);
                    statusCell.Border = Rectangle.BOX;
                    statusCell.Padding = 5;
                    challanTable.AddCell(statusCell);

                    totalAmount = totalAmount + c.Amount;
                    if (c.Status == "Paid")
                    {
                        paidAmount = paidAmount + c.Amount;
                    }
                    else
                    {
                        unpaidAmount = unpaidAmount + c.Amount;
                    }
                }

                document.Add(challanTable);

                // Summary
                PdfPTable summaryTable = new PdfPTable(2);
                summaryTable.WidthPercentage = 100;
                summaryTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(summaryTable, "SUMMARY", true);
                AddCell(summaryTable, "Total Challans:", true);
                AddCell(summaryTable, challans.Count.ToString(), false);
                AddCell(summaryTable, "Total Amount:", true);
                AddCell(summaryTable, "$" + totalAmount.ToString(), false);
                AddCell(summaryTable, "Paid Amount:", true);
                AddCell(summaryTable, "$" + paidAmount.ToString(), false);
                AddCell(summaryTable, "Unpaid Amount:", true);
                AddCell(summaryTable, "$" + unpaidAmount.ToString(), false);

                document.Add(summaryTable);

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate PDF bus occupancy report
        /// UC3.7: Bus occupancy reports
        /// </summary>
        public byte[] GenerateBusOccupancyReportPDF(List<Bus> allBuses)
        {
            _logger.Information("Generating PDF bus occupancy report for " + allBuses.Count + " buses");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE BUS MANAGEMENT SYSTEM")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                document.Add(header);

                Paragraph subHeader = new Paragraph("BUS OCCUPANCY REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)
                };
                document.Add(subHeader);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("Report Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                document.Add(new Paragraph(" "));

                // Bus Table
                PdfPTable busTable = new PdfPTable(5);
                busTable.WidthPercentage = 100;
                busTable.SetWidths(new float[] { 15f, 15f, 20f, 15f, 20f });
                busTable.SpacingBefore = 10f;
                busTable.SpacingAfter = 10f;

                AddHeaderCell(busTable, "Bus Number");
                AddHeaderCell(busTable, "Capacity");
                AddHeaderCell(busTable, "Current Occupancy");
                AddHeaderCell(busTable, "Available");
                AddHeaderCell(busTable, "Status");

                int totalCapacity = 0;
                int totalOccupancy = 0;
                int fullBuses = 0;
                int almostFullBuses = 0;

                for (int i = 0; i < allBuses.Count; i++)
                {
                    Bus bus = allBuses[i];
                    int availableSeats = bus.Capacity - bus.CurrentOccupancy;
                    string statusText = "";

                    if (bus.CurrentOccupancy >= bus.Capacity)
                    {
                        statusText = "FULL";
                        fullBuses = fullBuses + 1;
                    }
                    else if (availableSeats <= 5)
                    {
                        statusText = "Almost Full";
                        almostFullBuses = almostFullBuses + 1;
                    }
                    else if (availableSeats <= 15)
                    {
                        statusText = "Limited";
                    }
                    else
                    {
                        statusText = "Available";
                    }

                    AddCell(busTable, bus.BusNumber, false);
                    AddCell(busTable, bus.Capacity.ToString(), false);
                    AddCell(busTable, bus.CurrentOccupancy.ToString() + "/" + bus.Capacity, false);
                    AddCell(busTable, availableSeats.ToString(), false);

                    // Color code status
                    Phrase statusPhrase = new Phrase(statusText);
                    if (statusText == "FULL")
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                    }
                    else if (statusText == "Almost Full")
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 165, 0));
                    }
                    else
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                    }

                    PdfPCell statusCell = new PdfPCell(statusPhrase);
                    statusCell.Border = Rectangle.BOX;
                    statusCell.Padding = 5;
                    busTable.AddCell(statusCell);

                    totalCapacity = totalCapacity + bus.Capacity;
                    totalOccupancy = totalOccupancy + bus.CurrentOccupancy;
                }

                document.Add(busTable);

                // Summary
                double overallOccupancyPercentage = 0;
                if (totalCapacity > 0)
                {
                    overallOccupancyPercentage = (double)totalOccupancy / totalCapacity * 100;
                }

                PdfPTable summaryTable = new PdfPTable(2);
                summaryTable.WidthPercentage = 100;
                summaryTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(summaryTable, "SUMMARY", true);
                AddCell(summaryTable, "Total Buses:", true);
                AddCell(summaryTable, allBuses.Count.ToString(), false);
                AddCell(summaryTable, "Total Capacity:", true);
                AddCell(summaryTable, totalCapacity.ToString(), false);
                AddCell(summaryTable, "Total Occupancy:", true);
                AddCell(summaryTable, totalOccupancy.ToString(), false);
                AddCell(summaryTable, "Overall Occupancy:", true);
                AddCell(summaryTable, overallOccupancyPercentage.ToString("F1") + "%", false);
                AddCell(summaryTable, "Full Buses:", true);
                AddCell(summaryTable, fullBuses.ToString(), false);
                AddCell(summaryTable, "Almost Full Buses:", true);
                AddCell(summaryTable, almostFullBuses.ToString(), false);

                document.Add(summaryTable);

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate PDF complaint report
        /// UC3.5: View Complaints
        /// </summary>
        public byte[] GenerateComplaintReportPDF(List<Complaint> complaints)
        {
            _logger.Information("Generating PDF complaint report for " + complaints.Count + " complaints");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE BUS MANAGEMENT SYSTEM")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                document.Add(header);

                Paragraph subHeader = new Paragraph("COMPLAINT REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)
                };
                document.Add(subHeader);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("Report Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                document.Add(new Paragraph(" "));

                // Complaint Table
                PdfPTable complaintTable = new PdfPTable(5);
                complaintTable.WidthPercentage = 100;
                complaintTable.SetWidths(new float[] { 10f, 20f, 15f, 20f, 20f });
                complaintTable.SpacingBefore = 10f;
                complaintTable.SpacingAfter = 10f;

                AddHeaderCell(complaintTable, "ID");
                AddHeaderCell(complaintTable, "Type");
                AddHeaderCell(complaintTable, "Status");
                AddHeaderCell(complaintTable, "Created");
                AddHeaderCell(complaintTable, "Resolved");

                int pendingCount = 0;
                int resolvedCount = 0;

                for (int i = 0; i < complaints.Count; i++)
                {
                    Complaint c = complaints[i];
                    string complaintType = c.ComplaintType;
                    if (complaintType.Length > 20) complaintType = complaintType.Substring(0, 17) + "...";

                    string resolvedDate = "";
                    if (c.ResolvedAt.HasValue)
                    {
                        resolvedDate = c.ResolvedAt.Value.ToString("yyyy-MM-dd");
                        resolvedCount = resolvedCount + 1;
                    }
                    else
                    {
                        resolvedDate = "Pending";
                        pendingCount = pendingCount + 1;
                    }

                    AddCell(complaintTable, c.ComplaintId.ToString(), false);
                    AddCell(complaintTable, complaintType, false);

                    // Color code status
                    Phrase statusPhrase = new Phrase(c.Status);
                    if (c.Status == "Resolved")
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                    }
                    else
                    {
                        statusPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                    }

                    PdfPCell statusCell = new PdfPCell(statusPhrase);
                    statusCell.Border = Rectangle.BOX;
                    statusCell.Padding = 5;
                    complaintTable.AddCell(statusCell);

                    AddCell(complaintTable, c.CreatedAt.ToString("yyyy-MM-dd"), false);
                    AddCell(complaintTable, resolvedDate, false);
                }

                document.Add(complaintTable);

                // Summary
                double resolutionRate = 0;
                if (complaints.Count > 0)
                {
                    resolutionRate = (double)resolvedCount / complaints.Count * 100;
                }

                PdfPTable summaryTable = new PdfPTable(2);
                summaryTable.WidthPercentage = 100;
                summaryTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(summaryTable, "SUMMARY", true);
                AddCell(summaryTable, "Total Complaints:", true);
                AddCell(summaryTable, complaints.Count.ToString(), false);
                AddCell(summaryTable, "Pending:", true);
                AddCell(summaryTable, pendingCount.ToString(), false);
                AddCell(summaryTable, "Resolved:", true);
                AddCell(summaryTable, resolvedCount.ToString(), false);
                AddCell(summaryTable, "Resolution Rate:", true);
                AddCell(summaryTable, resolutionRate.ToString("F1") + "%", false);

                document.Add(summaryTable);

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate PDF analytics dashboard
        /// UC3.7: View Analytics - Complete dashboard
        /// </summary>
        public byte[] GenerateAnalyticsDashboardPDF(int totalStudents, int totalDrivers, int totalBuses, int activeRoutes,
                                                   int pendingComplaints, int unpaidChallans, double averageOccupancy)
        {
            _logger.Information("Generating PDF analytics dashboard");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE BUS MANAGEMENT SYSTEM")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)
                };
                document.Add(header);

                Paragraph subHeader = new Paragraph("ANALYTICS DASHBOARD")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                document.Add(subHeader);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("Report Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                document.Add(new Paragraph(" "));

                // System Overview Section
                PdfPTable systemTable = new PdfPTable(2);
                systemTable.WidthPercentage = 100;
                systemTable.SetWidths(new float[] { 40f, 60f });
                systemTable.SpacingBefore = 10f;

                AddHeaderCell(systemTable, "SYSTEM OVERVIEW", true);
                AddCell(systemTable, "Total Students:", true);
                AddCell(systemTable, totalStudents.ToString(), false);
                AddCell(systemTable, "Total Drivers:", true);
                AddCell(systemTable, totalDrivers.ToString(), false);
                AddCell(systemTable, "Total Buses:", true);
                AddCell(systemTable, totalBuses.ToString(), false);
                AddCell(systemTable, "Active Routes:", true);
                AddCell(systemTable, activeRoutes.ToString(), false);

                document.Add(systemTable);
                document.Add(new Paragraph(" "));

                // Issues Overview Section
                PdfPTable issuesTable = new PdfPTable(2);
                issuesTable.WidthPercentage = 100;
                issuesTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(issuesTable, "ISSUES OVERVIEW", true);
                AddCell(issuesTable, "Pending Complaints:", true);

                Phrase pendingPhrase = new Phrase(pendingComplaints.ToString());
                if (pendingComplaints > 10)
                {
                    pendingPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                }
                else if (pendingComplaints > 0)
                {
                    pendingPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 165, 0));
                }
                else
                {
                    pendingPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                }

                PdfPCell pendingCell = new PdfPCell(pendingPhrase);
                pendingCell.Border = Rectangle.BOX;
                pendingCell.Padding = 5;
                issuesTable.AddCell(pendingCell);

                AddCell(issuesTable, "Unpaid Challans:", true);

                Phrase unpaidPhrase = new Phrase(unpaidChallans.ToString());
                if (unpaidChallans > 5)
                {
                    unpaidPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                }
                else if (unpaidChallans > 0)
                {
                    unpaidPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 165, 0));
                }
                else
                {
                    unpaidPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                }

                PdfPCell unpaidCell = new PdfPCell(unpaidPhrase);
                unpaidCell.Border = Rectangle.BOX;
                unpaidCell.Padding = 5;
                issuesTable.AddCell(unpaidCell);

                document.Add(issuesTable);
                document.Add(new Paragraph(" "));

                // Operational Metrics Section
                PdfPTable opsTable = new PdfPTable(2);
                opsTable.WidthPercentage = 100;
                opsTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(opsTable, "OPERATIONAL METRICS", true);
                AddCell(opsTable, "Average Bus Occupancy:", true);

                Phrase occupancyPhrase = new Phrase(averageOccupancy.ToString("F1") + "%");
                if (averageOccupancy > 85)
                {
                    occupancyPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                }
                else if (averageOccupancy > 60)
                {
                    occupancyPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 165, 0));
                }
                else
                {
                    occupancyPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                }

                PdfPCell occupancyCell = new PdfPCell(occupancyPhrase);
                occupancyCell.Border = Rectangle.BOX;
                occupancyCell.Padding = 5;
                opsTable.AddCell(occupancyCell);

                document.Add(opsTable);

                // Footer
                document.Add(new Paragraph(" "));
                document.Add(new Paragraph(" "));
                Paragraph footer = new Paragraph("This is a computer generated report. No signature required.")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA, 8)
                };
                document.Add(footer);

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Generate PDF monthly attendance summary report
        /// </summary>
        public byte[] GenerateMonthlyAttendanceReportPDF(List<AttendanceSummary> summaries, int month, int year)
        {
            _logger.Information("Generating PDF monthly attendance report");

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Header
                Paragraph header = new Paragraph("EDURIDE BUS MANAGEMENT SYSTEM")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                document.Add(header);

                Paragraph subHeader = new Paragraph("MONTHLY ATTENDANCE SUMMARY REPORT")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)
                };
                document.Add(subHeader);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("Month: " + GetMonthName(month) + " " + year));
                document.Add(new Paragraph("Report Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                document.Add(new Paragraph(" "));

                // Attendance Table
                PdfPTable attendanceTable = new PdfPTable(5);
                attendanceTable.WidthPercentage = 100;
                attendanceTable.SetWidths(new float[] { 25f, 15f, 15f, 15f, 20f });
                attendanceTable.SpacingBefore = 10f;
                attendanceTable.SpacingAfter = 10f;

                AddHeaderCell(attendanceTable, "Driver Name");
                AddHeaderCell(attendanceTable, "Present");
                AddHeaderCell(attendanceTable, "Late");
                AddHeaderCell(attendanceTable, "Absent");
                AddHeaderCell(attendanceTable, "Percentage");

                int totalPresent = 0;
                int totalLate = 0;
                int totalAbsent = 0;

                for (int i = 0; i < summaries.Count; i++)
                {
                    AttendanceSummary summary = summaries[i];
                    string driverName = summary.DriverName;
                    if (driverName == null) driverName = "Unknown";
                    if (driverName.Length > 25) driverName = driverName.Substring(0, 22) + "...";

                    AddCell(attendanceTable, driverName, false);
                    AddCell(attendanceTable, summary.PresentDays.ToString(), false);
                    AddCell(attendanceTable, summary.LateDays.ToString(), false);
                    AddCell(attendanceTable, summary.AbsentDays.ToString(), false);

                    // Color code percentage
                    Phrase percentPhrase = new Phrase(summary.AttendancePercentage.ToString() + "%");
                    if (summary.AttendancePercentage < 75)
                    {
                        percentPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 0, 0));
                    }
                    else if (summary.AttendancePercentage < 90)
                    {
                        percentPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(255, 165, 0));
                    }
                    else
                    {
                        percentPhrase.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 128, 0));
                    }

                    PdfPCell percentCell = new PdfPCell(percentPhrase);
                    percentCell.Border = Rectangle.BOX;
                    percentCell.Padding = 5;
                    attendanceTable.AddCell(percentCell);

                    totalPresent = totalPresent + summary.PresentDays;
                    totalLate = totalLate + summary.LateDays;
                    totalAbsent = totalAbsent + summary.AbsentDays;
                }

                document.Add(attendanceTable);

                // Summary
                PdfPTable summaryTable = new PdfPTable(2);
                summaryTable.WidthPercentage = 100;
                summaryTable.SetWidths(new float[] { 40f, 60f });

                AddHeaderCell(summaryTable, "TOTALS", true);
                AddCell(summaryTable, "Total Present Days:", true);
                AddCell(summaryTable, totalPresent.ToString(), false);
                AddCell(summaryTable, "Total Late Days:", true);
                AddCell(summaryTable, totalLate.ToString(), false);
                AddCell(summaryTable, "Total Absent Days:", true);
                AddCell(summaryTable, totalAbsent.ToString(), false);

                document.Add(summaryTable);

                document.Close();
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Save text report to file
        /// </summary>
        public void SaveReportToFile(string reportContent, string fileName)
        {
            try
            {
                string directory = "Reports";

                if (System.IO.Directory.Exists(directory) == false)
                {
                    System.IO.Directory.CreateDirectory(directory);
                }

                string filePath = System.IO.Path.Combine(directory, fileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
                System.IO.File.WriteAllText(filePath, reportContent);

                _logger.Information("Report saved to: " + filePath);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to save report");
            }
        }

        /// <summary>
        /// Save PDF report to file
        /// </summary>
        public void SavePDFReportToFile(byte[] pdfBytes, string fileName)
        {
            try
            {
                string directory = "Reports";

                if (System.IO.Directory.Exists(directory) == false)
                {
                    System.IO.Directory.CreateDirectory(directory);
                }

                string filePath = System.IO.Path.Combine(directory, fileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");
                System.IO.File.WriteAllBytes(filePath, pdfBytes);

                _logger.Information("PDF report saved to: " + filePath);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to save PDF report");
            }
        }

        // ==========================================
        // HELPER METHODS
        // ==========================================

        private string CenterText(string text, int width)
        {
            if (text.Length >= width)
            {
                return text.Substring(0, width);
            }

            int leftPadding = (width - text.Length) / 2;
            int rightPadding = width - text.Length - leftPadding;

            return new string(' ', leftPadding) + text + new string(' ', rightPadding);
        }

        private string PadRight(string text, int width)
        {
            if (text == null)
            {
                text = "";
            }

            if (text.Length >= width)
            {
                return text.Substring(0, width);
            }

            return text + new string(' ', width - text.Length);
        }

        private string GetMonthName(int month)
        {
            switch (month)
            {
                case 1: return "January";
                case 2: return "February";
                case 3: return "March";
                case 4: return "April";
                case 5: return "May";
                case 6: return "June";
                case 7: return "July";
                case 8: return "August";
                case 9: return "September";
                case 10: return "October";
                case 11: return "November";
                case 12: return "December";
                default: return "Unknown";
            }
        }

        // PDF Helper Method - Add regular cell
        private void AddCell(PdfPTable table, string text, bool isHeader)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text));
            cell.Border = Rectangle.BOX;
            cell.Padding = 5;

            if (isHeader == true)
            {
                cell.BackgroundColor = new BaseColor(200, 200, 200);
                cell.Phrase.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            }

            table.AddCell(cell);
        }

        // PDF Helper Method - Add header cell (without merge)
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

        // PDF Helper Method - Add header cell (with merge across)
        private void AddHeaderCell(PdfPTable table, string text, bool mergeAcross)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text));
            cell.Border = Rectangle.BOX;
            cell.Padding = 5;
            cell.BackgroundColor = new BaseColor(100, 100, 200);
            cell.Phrase.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(255, 255, 255));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;

            if (mergeAcross == true)
            {
                cell.Colspan = 2;
            }

            table.AddCell(cell);
        }
    }
}
