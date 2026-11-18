using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Payslip_PDF_Generator
{
    /// <summary>
    /// Placeholder data for one payslip in the new dashboard-style format.
    /// Every field defaults to the sample values used in the design mock-up
    /// so PayslipModernRenderer.Generate can be called with no wiring at all
    /// while the real data-source mapping is done later.
    /// </summary>
    public class PayslipData
    {
        public string LogoPath = "";
        public string CompanyName = "EXACTSTAR";
        public string CompanySubName = "SUBIC BAY CORPORATION";
        public string PayPeriodText = "Pay Period: May 1 - May 31, 2025";
        public string PayDateText = "Pay Date: June 14, 2025";

        public string EmployeeName = "JANE DOE";
        public string EmployeeId = "13030206";
        public string Position = "HR Generalist";
        public string Department = "Human Resources";
        public string Location = "Subic Bay, Philippines";
        public string DateHired = "July 14, 2023";
        // dtaEmployees.Monthly_Rate / Rate_Hour; each is shown only when > 0
        public double MonthlyRate = 41356.00;
        public double RateHour = 0;

        public double NetPay = 12361.31;

        // ---- Ghana additions ------------------------------------------------
        // Currency prefix used for every amount (Calibri has the cedi glyph U+20B5).
        public string CurrencySymbol = "GH₵";
        // Optional extra identity line in the hero box (e.g. "GH Card No.").
        public string IdCardLabel = "";
        public string IdCardNumber = "";
        // Optional bank/payment line shown under the Pay Date in the header.
        public string BankLine = "";
        public string DeductionsTitle = "DEDUCTIONS";
        // Sub-caption under "PERFECT ATTENDANCE" in the attendance flow panel.
        public string AttendanceFlowBonusText = "= BONUS";
        // Section toggles - hidden sections are removed and the remaining
        // boxes in that row are re-spaced to fill the full width.
        public bool ShowLeaveSection = true;          // "4. Your Leave Benefits"
        public bool ShowAnniversarySections = true;   // "Anniversary Bonus" + "The Power of Staying" cards
        public bool ShowLifetimeTickets = true;       // "Total Lifetime Tickets Earned" panel
        // Shown in "The Power of Staying" card when AnniversaryTiers is empty.
        public string AnniversaryTiersEmptyText = "Ask HR about the anniversary bonus schedule.";

        // These four sections are shown as shells (title/icon/layout) even
        // when the underlying data isn't wired up yet - set the matching
        // flag to false to render a neutral "not available yet" state
        // instead of the sample numbers below.
        public bool PerformanceDataAvailable = true;
        public bool LeaveDataAvailable = true;
        public bool ProfitSharingDataAvailable = true;
        public bool LifetimeTicketsDataAvailable = true;

        public int PerformancePoints = 93;
        public int PerformanceMax = 100;
        public string CurrentLevel = "GOLD";
        public string NextLevel = "PLATINUM";
        public int PointsToNextLevel = 2;

        public List<Tier> Tiers = new List<Tier>
        {
            new Tier("BRONZE", "80 - 84.99", "50%"),
            new Tier("SILVER", "85 - 89.99", "75%"),
            new Tier("GOLD", "90 - 94.99", "100%"),
            new Tier("PLATINUM", "95 - 97.99", "125%"),
            new Tier("DIAMOND", "98 - 100", "150%"),
        };

        public bool PerfectAttendance = true;
        public double AttendanceBonusAmount = 1000;

        public double BasicPay = 20678.00;
        public double TotalEarnings = 26884.55;
        public double TotalDeductions = 14873.24;

        public List<LineItem> HowYouEarnedIt = new List<LineItem>
        {
            new LineItem("Basic Pay", 20678.00),
            new LineItem("ND Pay", 1111.67),
            new LineItem("Holiday ND Pay", 320.50),
        };
        public double TotalFixedPay = 22110.17;

        public List<LineItem> OtherEarningsBeforeTax = new List<LineItem>
        {
            new LineItem("Item 1", 100.00), new LineItem("Item 2", 200.00), new LineItem("Item 3", 300.00),
            new LineItem("Item 4", 400.00), new LineItem("Item 5", 500.00),
        };
        public List<LineItem> OtherEarningsAfterTax = new List<LineItem>
        {
            new LineItem("Item 1", 150.00), new LineItem("Item 2", 300.00), new LineItem("Item 3", 450.00),
        };
        public List<LineItem> AdjustmentPay = new List<LineItem>
        {
            new LineItem("Item 1", 75.00), new LineItem("Item 2", 150.00),
            new LineItem("Item 3", 225.00), new LineItem("Item 4", 300.00),
        };

        public List<LineItem> PerformanceIncentives = new List<LineItem>
        {
            new LineItem("KPI Bonus", 0),
            new LineItem("Quality Bonus", 0),
            new LineItem("Training Bonus", 0),
            new LineItem("Reliability Bonus", 4423.13),
            new LineItem("Client Incentive", 0),
            new LineItem("Meal Allowance", 0),
            new LineItem("Transport Allowance", 0),
            new LineItem("Additional Bonus", 0),
            new LineItem("Other Bonus", 0),
        };
        public double TotalIncentives = 4423.13;

        public List<LineItem> RewardsAndBonuses = new List<LineItem>
        {
            new LineItem("Perfect Attendance Bonus", 2500.00),
            new LineItem("Retention Bonus", 2500.00),
            new LineItem("Anniversary Bonus", 0),
            new LineItem("Referral Bonus", 0),
            new LineItem("Profit Sharing", 3285.00),
            new LineItem("Other Incentives", 0),
        };
        public double TotalRewards = 5785.00;

        public List<string> WhatCanYouDoBullets = new List<string>
        {
            "Improve your Performance Points and reach the next level",
            "Excel in Quality and KPIs",
            "Complete trainings and follow best practices",
            "Live our values and demonstrate great behavior",
        };

        public List<LineItem> CompanyContributions = new List<LineItem>
        {
            new LineItem("SSS (Employer Share)", 1075.00),
            new LineItem("PhilHealth (Employer Share)", 650.00),
            new LineItem("Pag-IBIG (Employer Share)", 200.00),
            new LineItem("Retirement / MP2", 1000.00),
        };
        public double TotalCompanyContributions = 2925.00;

        public List<LeaveItem> LeaveCredits = new List<LeaveItem>
        {
            new LeaveItem("Sick Leave", 6),
            new LeaveItem("Vacation Leave", 10),
            new LeaveItem("Extra Leave", 2),
            new LeaveItem("Charitable Leave", 0),
        };

        public List<LineItem> YearToDate = new List<LineItem>
        {
            new LineItem("YTD Gross Pay", 196679.39),
            new LineItem("YTD Incentives", 75005.51),
            new LineItem("YTD Total Earnings", 271684.90),
            new LineItem("YTD Deductions", 101667.72),
        };
        public double YtdNetPay = 170017.18;
        // Shown after YTD NET PAY: YTD contributions and withholding tax
        public List<LineItem> YearToDateDetails = new List<LineItem>
        {
            new LineItem("SSS Premium", 4500.00),
            new LineItem("PhilHealth Premium", 2250.00),
            new LineItem("HDMF Premium", 900.00),
            new LineItem("Buwelo MP2 Contr.", 9000.00),
            new LineItem("WithHolding Tax", 18124.38),
        };

        public List<LineItem> Deductions1 = new List<LineItem>
        {
            new LineItem("SSS (Employee share)", 500.00),
            new LineItem("PhilHealth (Employee share)", 250.00),
            new LineItem("Pag-IBIG (Employee share)", 100.00),
            new LineItem("Withholding Tax", 2013.82),
            new LineItem("Red Ribbon Advances", 0),
            new LineItem("Cash Advances", 900.00),
            new LineItem("MP2 (Employee share)", 0),
        };
        public List<LineItem> Deductions2 = new List<LineItem>
        {
            new LineItem("HDMF Loan", 650.00),
            new LineItem("SSS Loan", 480.25),
            new LineItem("HDMF Calamity", 0),
            new LineItem("SSS Calamity", 0),
            new LineItem("Other 1", 0),
            new LineItem("Other 2", 0),
        };

        public string AnniversaryDate = "July 14, 2025";
        public int AnniversaryMonthsToGo = 2;

        public string ProfitSharingQuarter = "Quarter Ended: March 31, 2025";
        public string ProfitSharingPaymentDate = "Payment Date: June 14, 2025\n(45 days after quarter end)";
        public double ProfitSharingAmount = 3285.00;

        public List<string> RetentionBullets = new List<string>
        {
            "Retention Bonus eligibility",
            "Priority for new opportunities",
            "Stronger performance reviews",
            "Career growth and development",
        };

        public List<AnniversaryTier> AnniversaryTiers = new List<AnniversaryTier>
        {
            new AnniversaryTier("6 Months", 2500),
            new AnniversaryTier("12 Months", 5000),
            new AnniversaryTier("24 Months", 10000),
            new AnniversaryTier("36 Months", 15000),
            new AnniversaryTier("48 Months", 20000),
            new AnniversaryTier("60 Months", 25000),
            new AnniversaryTier("72+ Months", 25000),
        };

        public int LifetimeTickets = 125;

        // Benefit cards in the bottom grid (first sentence, line break, details).
        public string SalesCommissionText = "Turn sales into extra income.\nEligible sales agents can earn commission based on qualifying sales and program rules.";
        public string MedicalBenefitsText = "Your health matters.\nExplore medical benefits and coverage available to eligible employees under company policy.";
        public string EmployeePurchaseText = "Enjoy employee purchase opportunities and convenient payment options on eligible items, subject to program terms.";
        public string CareerGrowthText = "Grow your career with us.\nBuild new skills, take on new opportunities and be recognized and rewarded for your contributions.";

        public string ContactEmail = "hr@buwelo.com";
        public string ContactPhone = "(047) 250-2254";

        // Generic company notices - no data source wired up yet, so this
        // holds placeholder copy until there's somewhere real to pull it from.
        public List<string> Announcements = new List<string>
        {
            //"Company outing is scheduled next month - details to follow.",
            //"New HMO enrollment opens June 1.",
        };

        // When set (e.g. from dtaPayrollProcess.Remarks), replaces the
        // default "Have questions?" copy in that contact box with this
        // message instead.
        public string RemarksMessage = "";
    }

    public class Tier
    {
        public string Name; public string Range; public string Multiplier;
        public Tier(string name, string range, string multiplier) { Name = name; Range = range; Multiplier = multiplier; }
    }

    public class LineItem
    {
        public string Label; public double Amount;
        public LineItem(string label, double amount) { Label = label; Amount = amount; }
    }

    public class LeaveItem
    {
        public string Label; public double Balance;
        public LeaveItem(string label, double balance) { Label = label; Balance = balance; }
    }

    public class AnniversaryTier
    {
        public string Label; public double Amount;
        public AnniversaryTier(string label, double amount) { Label = label; Amount = amount; }
    }

    /// <summary>
    /// Draws the new dashboard-style payslip on a single Letter page using
    /// the same Document/PdfWriter API already used elsewhere in this
    /// project. All drawing is done on PdfContentByte (rectangles/arcs/text
    /// at explicit coordinates), matching this codebase's existing style,
    /// with ColumnText used only where a paragraph needs to wrap.
    ///
    /// Icons come from two fonts already installed with Windows - no new
    /// image assets are needed:
    ///   - Segoe MDL2 Assets (segmdl2.ttf): calendar, checkmark, headset,
    ///     bank, star, heart, chevrons.
    ///   - Segoe UI Emoji (seguiemj.ttf): iTextSharp can only extract the
    ///     monochrome outline glyphs (no color layers), which renders as
    ///     clean line-art - used for trophy, gift, ticket, umbrella and
    ///     the growth-chart icon that Segoe MDL2 Assets doesn't have.
    /// </summary>
    public static class PayslipModernRenderer
    {
        // ---- palette -------------------------------------------------------
        static readonly BaseColor Navy = new BaseColor(19, 34, 76);
        static readonly BaseColor NavyDark = new BaseColor(12, 22, 52);
        static readonly BaseColor Orange = new BaseColor(237, 88, 40);
        static readonly BaseColor TextDark = new BaseColor(40, 44, 52);
        static readonly BaseColor TextMuted = new BaseColor(110, 116, 128);
        static readonly BaseColor BorderGray = new BaseColor(225, 227, 233);
        static readonly BaseColor PanelBg = new BaseColor(248, 249, 251);
        static readonly BaseColor LightBlueBg = new BaseColor(219, 231, 251);
        static readonly BaseColor LightGreenBg = new BaseColor(220, 243, 228);
        static readonly BaseColor LightPeachBg = new BaseColor(253, 233, 224);
        static readonly BaseColor LightLavenderBg = new BaseColor(238, 231, 250);
        static readonly BaseColor Green = new BaseColor(34, 139, 74);
        static readonly BaseColor White = BaseColor.WHITE;
        static readonly BaseColor PastelPurple = new BaseColor(163, 129, 217);

        // Shared vertical offset (from each five-column section's top) for the
        // note box at the bottom of the Company Contributions / Leave /
        // Year-to-Date columns, so all three line up regardless of how many
        // rows of content precede them in each column.
        const float NoteBoxTopOffset = 96f;

        public static void Generate(string outputPath, PayslipData d)
        {
            var renderer = new RendererInstance();
            renderer.Run(outputPath, d);
        }

        /// <summary>
        /// Non-static inner worker so fonts/content-byte can be held as
        /// instance state instead of threading them through every helper.
        /// </summary>
        private class RendererInstance
        {
            BaseFont bfRegular, bfBold, bfMdl2, bfEmoji;
            PdfContentByte cb;
            string cur = "GH₵";

            public void Run(string outputPath, PayslipData d)
            {
                if (!string.IsNullOrEmpty(d.CurrencySymbol)) cur = d.CurrencySymbol;

                // IDENTITY_H + embedded (not the CP1252 codepage used elsewhere in
                // this project) because CP1252 has no glyph for the peso sign
                // (U+20B1) - it would otherwise render every amount without it.
                bfRegular = BaseFont.CreateFont(WindowsFont("calibri.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                bfBold = BaseFont.CreateFont(WindowsFont("calibrib.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                bfMdl2 = BaseFont.CreateFont(WindowsFont("segmdl2.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                bfEmoji = BaseFont.CreateFont(WindowsFont("seguiemj.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                Document doc = new Document(new Rectangle(612f, 894f), 18, 18, 18, 18);
                using (FileStream fs = new FileStream(outputPath, FileMode.Create))
                {
                    PdfWriter wri = PdfWriter.GetInstance(doc, fs);
                    doc.AddAuthor(d.CompanyName);
                    doc.AddTitle(d.CompanyName + " Payslip");
                    doc.Open();

                    cb = wri.DirectContent;

                    float left = 18, right = 594, top = 876, bottom = 18;
                    float width = right - left;

                    float y = top;

                    y = DrawHeader(d, left, y, width) - 5;
                    y = DrawHero(d, left, y, width) - 5;
                    y = DrawTopRow(d, left, y, width, 151) - 5;
                    y = DrawFiveColumnSection(d, left, y, width, 245) - 5;
                    // Benefit card grid fills the space down to the footer
                    // (less the lifetime-tickets panel when that is shown).
                    float footerH = 34, ticketsH = 78;
                    float gridBottom = bottom + footerH + 5 + (d.ShowLifetimeTickets ? ticketsH + 5 : 0);
                    DrawPromoGrid(d, left, y, width, y - gridBottom);
                    if (d.ShowLifetimeTickets) DrawBottomRow(d, left, bottom + footerH + 5 + ticketsH, width, ticketsH);
                    DrawFooter(d, left, bottom, width, footerH);

                    doc.Close();
                }
            }

            static string WindowsFont(string fileName)
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts", fileName);
            }

            // ---- generic drawing helpers -----------------------------------

            void FillRoundRect(float x, float y, float w, float h, float r, BaseColor color)
            {
                cb.SaveState();
                cb.SetColorFill(color);
                cb.RoundRectangle(x, y, w, h, r);
                cb.Fill();
                cb.RestoreState();
            }

            void StrokeRoundRect(float x, float y, float w, float h, float r, BaseColor color, float lineWidth)
            {
                cb.SaveState();
                cb.SetColorStroke(color);
                cb.SetLineWidth(lineWidth);
                cb.RoundRectangle(x, y, w, h, r);
                cb.Stroke();
                cb.RestoreState();
            }

            void Text(string s, BaseFont f, float size, BaseColor color, float x, float y, int align)
            {
                cb.SaveState();
                cb.SetColorFill(color);
                cb.BeginText();
                cb.SetFontAndSize(f, size);
                cb.ShowTextAligned(align, s, x, y, 0);
                cb.EndText();
                cb.RestoreState();
            }

            void Icon(string glyph, BaseFont f, float size, BaseColor color, float cx, float cy)
            {
                cb.SaveState();
                cb.SetColorFill(color);
                cb.BeginText();
                cb.SetFontAndSize(f, size);
                cb.ShowTextAligned(Element.ALIGN_CENTER, glyph, cx, cy - size * 0.36f, 0);
                cb.EndText();
                cb.RestoreState();
            }

            string Mdl2(int codepoint) { return ((char)codepoint).ToString(); }
            string Emoji(int codepoint) { return char.ConvertFromUtf32(codepoint); }

            float DrawWrapped(string text, BaseFont f, float size, BaseColor color, float x, float y, float w, float leading)
            {
                iTextSharp.text.Font font = new iTextSharp.text.Font(f, size, iTextSharp.text.Font.NORMAL, color);
                ColumnText ct = new ColumnText(cb);
                ct.SetSimpleColumn(x, y - 500, x + w, y);
                ct.Leading = leading;
                ct.AddElement(new Phrase(text, font));
                ct.Go();
                return ct.YLine;
            }

            void Money(double amount, BaseFont f, float size, BaseColor color, float x, float y, int align = Element.ALIGN_RIGHT)
            {
                Text(FormatMoney(amount), f, size, color, x, y, align);
            }

            string FormatMoney(double amount)
            {
                // negative amounts render as -GH₵1,234.00
                return (amount < 0 ? "-" : "") + cur + string.Format("{0:#,##0.00}", Math.Abs(amount));
            }

            void SectionHeaderBar(float x, float y, float w, string title, BaseColor bg, BaseColor fg)
            {
                FillRoundRect(x, y - 16, w, 16, 3, bg);
                Text(title, bfBold, 7.5f, fg, x + 6, y - 11.5f, Element.ALIGN_LEFT);
            }

            void LineRow(List<LineItem> items, float x, float y, float w, float rowH, BaseFont labelFont, float size)
            {
                foreach (var it in items)
                {
                    Text(it.Label, labelFont, size, TextDark, x, y, Element.ALIGN_LEFT);
                    Money(it.Amount, bfRegular, size, TextDark, x + w, y, Element.ALIGN_RIGHT);
                    y -= rowH;
                }
            }

            /// <summary>
            /// Light highlight band behind a column sub-header row (e.g.
            /// "EARNINGS / CURRENT PAY"). baselineY is the text baseline the
            /// caller is about to draw on top of this.
            /// </summary>
            void SubHeaderHighlight(float x, float w, float baselineY)
            {
                FillRoundRect(x - 3, baselineY - 2.5f, w + 6, 9.5f, 2, LightBlueBg);
            }

            /// <summary>
            /// Small icon placed to the left of a numbered column header
            /// ("1. HOW YOU EARNED IT", etc.), matching the mock-up.
            /// Returns the x-offset the header title text should start at.
            /// </summary>
            float ColumnHeaderIcon(string glyph, BaseFont f, BaseColor color, float x, float baselineY)
            {
                Icon(glyph, f, 13f, color, x + 6, baselineY + 2.5f);
                return x + 17;
            }

            // ---- sections ----------------------------------------------------

            float DrawHeader(PayslipData d, float x, float topY, float w)
            {
                float h = 56;
                float y = topY - h;

                // Fallback logo height (used to position the subtitle) if no
                // logo file loads - keeps the subtitle sensibly placed either way.
                float logoRenderWidth = 100;
                float logoHeight = 24;

                // The logo PNG has ~11.6% blank padding on its left edge
                // (measured directly from the file) before the "b" actually
                // starts, so left-aligning text to the image's raw bounding
                // box sits visibly left of the logo itself - offset by that
                // same padding, scaled to the logo's render width, to compensate.
                float logoLeftPadding = logoRenderWidth * 0.1163f;

                if (!string.IsNullOrEmpty(d.LogoPath) && File.Exists(d.LogoPath))
                {
                    try
                    {
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(d.LogoPath);
                        logo.ScaleToFit(logoRenderWidth, 24);
                        logoHeight = logo.ScaledHeight;
                        logo.SetAbsolutePosition(x, y + h - logoHeight);
                        cb.AddImage(logo);
                    }
                    catch { /* fall back to text if the image can't be loaded */ }
                }

                // Company name sits as a small subtitle under the buwelo logo,
                // left-aligned to its visible wordmark (not the image's raw
                // left edge - see logoLeftPadding above).
                Text(d.CompanyName, bfBold, 9, Navy, x + logoLeftPadding, y + h - logoHeight - 11, Element.ALIGN_LEFT);
                Text(d.CompanySubName, bfBold, 6.5f, Orange, x + logoLeftPadding, y + h - logoHeight - 20, Element.ALIGN_LEFT);

                Text("PAYSLIP & EARNINGS STATEMENT", bfBold, 11.5f, TextDark, x + w, y + h - 12, Element.ALIGN_RIGHT);
                Text(d.PayPeriodText, bfRegular, 9.5f, TextMuted, x + w, y + h - 28, Element.ALIGN_RIGHT);
                Text(d.PayDateText, bfRegular, 9.5f, TextMuted, x + w, y + h - 41, Element.ALIGN_RIGHT);
                if (!string.IsNullOrEmpty(d.BankLine))
                    Text(d.BankLine, bfRegular, 7.5f, TextMuted, x + w, y + h - 53, Element.ALIGN_RIGHT);

                cb.SaveState();
                cb.SetColorStroke(BorderGray);
                cb.SetLineWidth(1);
                cb.MoveTo(x, y - 4);
                cb.LineTo(x + w, y - 4);
                cb.Stroke();
                cb.RestoreState();

                return y - 4;
            }

            float DrawHero(PayslipData d, float x, float topY, float w)
            {
                float h = 96;
                float y = topY - h;
                FillRoundRect(x, y, w, h, 8, Navy);

                Text("Hello,", bfRegular, 8, new BaseColor(190, 200, 225), x + 16, y + h - 14, Element.ALIGN_LEFT);
                Text(d.EmployeeName, bfBold, 14, Orange, x + 16, y + h - 28, Element.ALIGN_LEFT);
                // Detail lines with labels in a fixed column; an optional ID-card
                // line tightens the spacing so everything still fits the box.
                var heroLines = new List<string[]>
                {
                    new[] { "Employee ID", d.EmployeeId },
                    new[] { "Position", d.Position },
                    new[] { "Department", d.Department },
                    new[] { "Location", d.Location },
                    new[] { "Date Hired", d.DateHired },
                };
                if (!string.IsNullOrEmpty(d.IdCardNumber))
                    heroLines.Add(new[] { string.IsNullOrEmpty(d.IdCardLabel) ? "ID Number" : d.IdCardLabel, d.IdCardNumber });

                // Rate line: monthly and/or hourly rate, each only when > 0
                string rateLine = string.Empty;
                if (d.MonthlyRate > 0) rateLine = "Monthly Rate: " + FormatMoney(d.MonthlyRate);
                if (d.RateHour > 0)
                    rateLine += (rateLine.Length > 0 ? "     " : string.Empty) + "Rate per Hour: " + FormatMoney(d.RateHour);

                float step = (heroLines.Count + (rateLine.Length > 0 ? 1 : 0)) > 6 ? 8f : 9f;
                float ly = y + h - 39;
                foreach (var hl in heroLines)
                {
                    Text(hl[0], bfRegular, 7, White, x + 16, ly, Element.ALIGN_LEFT);
                    Text(hl[1] ?? string.Empty, bfRegular, 7, White, x + 62, ly, Element.ALIGN_LEFT);
                    ly -= step;
                }
                if (rateLine.Length > 0)
                    Text(rateLine, bfRegular, 7, White, x + 16, ly, Element.ALIGN_LEFT);

                float midX = x + w * 0.5f;
                cb.SaveState(); cb.SetColorStroke(new BaseColor(60, 75, 115)); cb.SetLineWidth(1);
                cb.MoveTo(midX - 65, y + 8); cb.LineTo(midX - 65, y + h - 8);
                cb.MoveTo(midX + 95, y + 8); cb.LineTo(midX + 95, y + h - 8);
                cb.Stroke(); cb.RestoreState();

                // Three-line block centered between the two dividers, both
                // horizontally and vertically within the hero box.
                float netX = midX + 15;
                Text("NET PAY", bfBold, 10, new BaseColor(190, 200, 225), netX, y + h - 25, Element.ALIGN_CENTER);
                Text(FormatMoney(d.NetPay), bfBold, 25, Orange, netX, y + h - 54, Element.ALIGN_CENTER);
                Text("Thank you for your hard work!", bfRegular, 8, White, netX, y + h - 76, Element.ALIGN_CENTER);

                // Heart + three-line tagline, centered as one group in the zone
                // right of the second divider (same vertical centering as Net Pay).
                float zoneL = midX + 95, zoneR = x + w;
                float heartW = 19, heartGap = 10;
                float textW = bfBold.GetWidthPoint("THE MORE YOU EARN.", 10.5f);
                float groupL = (zoneL + zoneR) / 2f - (heartW + heartGap + textW) / 2f;
                float textCx = groupL + heartW + heartGap + textW / 2f;
                Icon(Emoji(0x2764), bfEmoji, 19, Orange, groupL + heartW / 2f, y + h - 48);
                Text("THE BETTER", bfBold, 10.5f, White, textCx, y + h - 38, Element.ALIGN_CENTER);
                Text("YOU PERFORM,", bfBold, 10.5f, White, textCx, y + h - 51, Element.ALIGN_CENTER);
                Text("THE MORE YOU EARN.", bfBold, 10.5f, Orange, textCx, y + h - 64, Element.ALIGN_CENTER);

                return y;
            }

            float DrawTopRow(PayslipData d, float x, float topY, float w, float h)
            {
                float gap = 6;
                float colA = w * 0.32f;
                float colB = w * 0.28f;
                float colC = w - colA - colB - gap * 2;

                float y = topY - h;

                DrawAnnouncementsAndQuestionsColumn(d, x, y, colA, h);
                DrawProfitSharingCard(d, x + colA + gap, y, colB, h);
                DrawAtAGlanceAndDeductionsColumn(d, x + colA + gap + colB + gap, y, colC, h);

                return y;
            }

            void DrawAnnouncementsAndQuestionsColumn(PayslipData d, float x, float y, float w, float h)
            {
                float questionsH = 44;
                float announceH = h - questionsH - 6;

                DrawAnnouncementsPanel(d, x, y + questionsH + 6, w, announceH);
                DrawHaveQuestionsPanel(d, x, y, w, questionsH);
            }

            void DrawAnnouncementsPanel(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 8, White);
                StrokeRoundRect(x, y, w, h, 8, BorderGray, 0.75f);

                Icon(Mdl2(0xE715), bfMdl2, 10, Orange, x + 15, y + h - 12);
                Text("ANNOUNCEMENTS", bfBold, 7.5f, Navy, x + 24, y + h - 10, Element.ALIGN_LEFT);

                float ry = y + h - 26;
                foreach (var a in d.Announcements)
                {
                    Icon(Mdl2(0xE930), bfMdl2, 5.5f, Green, x + 10, ry - 5.4f);
                    float endY = DrawWrapped(a, bfRegular, 5.6f, TextDark, x + 16, ry + 1, w - 22, 7f);
                    ry = endY - 3;
                }
            }

            void DrawHaveQuestionsPanel(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 8, Navy);
                Icon(Mdl2(0xE95B), bfMdl2, 12, White, x + 16, y + h - 16);

                if (!string.IsNullOrWhiteSpace(d.RemarksMessage))
                {
                    Text("A NOTE ON THIS PAYSLIP", bfBold, 6.5f, Orange, x + 28, y + h - 13, Element.ALIGN_LEFT);
                    DrawWrapped(d.RemarksMessage, bfRegular, 6f, White, x + 16, y + h - 24, w - 26, 7.5f);
                }
                else
                {
                    Text("Have questions?", bfBold, 6.5f, White, x + 28, y + h - 13, Element.ALIGN_LEFT);
                    Text("We're here to help!", bfRegular, 6, new BaseColor(200, 208, 230), x + 28, y + h - 22, Element.ALIGN_LEFT);
                    string contact = string.Join("  |  ", new[] { d.ContactEmail, d.ContactPhone }
                        .Where(s => !string.IsNullOrWhiteSpace(s)));
                    if (contact.Length > 0)
                        Text(contact, bfRegular, 6, Orange, x + 16, y + 8, Element.ALIGN_LEFT);
                }
            }

            void DrawAtAGlanceAndDeductionsColumn(PayslipData d, float x, float y, float w, float h)
            {
                float glanceH = 60;
                float dedH = h - glanceH - 6;

                DrawAtAGlancePanel(d, x, y + dedH + 6, w, glanceH);
                DrawDeductionsCompactPanel(d, x, y, w, dedH);
            }

            void DrawAtAGlancePanel(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 8, White);
                StrokeRoundRect(x, y, w, h, 8, BorderGray, 0.75f);

                Text("AT A GLANCE", bfBold, 7.5f, Navy, x + 10, y + h - 11, Element.ALIGN_LEFT);

                var rows = new[]
                {
                    new { Label = "Basic Pay", Val = d.BasicPay, Icon = 0xE77B },
                    new { Label = "Total Earnings", Val = d.TotalEarnings, Icon = 0xE787 },
                    new { Label = "Total Deductions", Val = d.TotalDeductions, Icon = 0xE787 },
                };
                float ry = y + h - 24;
                foreach (var r in rows)
                {
                    Icon(Mdl2(r.Icon), bfMdl2, 6f, TextMuted, x + 15, ry + 2.2f);
                    Text(r.Label, bfRegular, 5.8f, TextDark, x + 24, ry, Element.ALIGN_LEFT);
                    Money(r.Val, bfBold, 5.8f, TextDark, x + w - 10, ry, Element.ALIGN_RIGHT);
                    ry -= 10;
                }

                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                cb.MoveTo(x + 10, ry + 4); cb.LineTo(x + w - 10, ry + 4); cb.Stroke(); cb.RestoreState();
                ry -= 2;

                Text("NET PAY", bfBold, 7f, Orange, x + 10, ry - 2, Element.ALIGN_LEFT);
                Money(d.NetPay, bfBold, 7.5f, Orange, x + w - 10, ry - 2, Element.ALIGN_RIGHT);
            }

            void DrawDeductionsCompactPanel(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 8, White);
                StrokeRoundRect(x, y, w, h, 8, BorderGray, 0.75f);
                Text(d.DeductionsTitle, bfBold, 7.5f, Navy, x + 10, y + h - 11, Element.ALIGN_LEFT);

                // Two columns (left up to seven lines, right six); no total row.
                float colW = (w - 16 - 12) / 2f;
                float rowH = 9f;
                float ry = y + h - 23;
                LineRow(d.Deductions1, x + 8, ry, colW, rowH, bfRegular, 5.0f);
                LineRow(d.Deductions2, x + 8 + colW + 12, ry, colW, rowH, bfRegular, 5.0f);

                // Vertical divider centered in the 12pt gutter between the columns.
                float divX = x + 8 + colW + 6;
                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                cb.MoveTo(divX, y + 7); cb.LineTo(divX, y + h - 19);
                cb.Stroke(); cb.RestoreState();
            }

            float DrawFiveColumnSection(PayslipData d, float x, float topY, float w, float h)
            {
                float gap = 12;
                float y = topY - h;

                FillRoundRect(x, y, w, h, 8, White);
                StrokeRoundRect(x, y, w, h, 8, BorderGray, 0.75f);

                float pad = 8;
                float innerTop = topY - pad;

                // Band 1: section 1 (Earnings, Performance & Incentives) and
                // section 2 (Rewards & Bonuses, What can you do to earn more?).
                DrawEarningsBand(d, x + pad, w - 2 * pad, innerTop);

                // Band 2: sections 3, (4), YTD.
                float band2Top = innerTop - 92;
                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                cb.MoveTo(x + pad, band2Top + 4); cb.LineTo(x + w - pad, band2Top + 4); cb.Stroke(); cb.RestoreState();

                // Columns are laid out on equal slots; YTD takes two slots
                // (it is drawn as two sub-columns).
                var cols = new List<KeyValuePair<int, Action<float, float>>>();
                cols.Add(new KeyValuePair<int, Action<float, float>>(1, (cx, cw) => DrawContributionsColumn(d, cx, band2Top, cw)));
                if (d.ShowLeaveSection)
                    cols.Add(new KeyValuePair<int, Action<float, float>>(1, (cx, cw) => DrawLeaveColumn(d, cx, band2Top, cw)));
                cols.Add(new KeyValuePair<int, Action<float, float>>(2, (cx, cw) => DrawYtdColumn(d, cx, band2Top, cw)));

                int slots = cols.Sum(c => c.Key);
                float slotW = (w - 2 * pad - (slots - 1) * gap) / slots;
                float cxPos = x + pad;
                var dividerXs = new List<float>();
                for (int i = 0; i < cols.Count; i++)
                {
                    float cw = cols[i].Key * slotW + (cols[i].Key - 1) * gap;
                    if (i > 0) dividerXs.Add(cxPos - gap / 2f);
                    cols[i].Value(cxPos, cw);
                    cxPos += cw + gap;
                }
                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                foreach (float lx in dividerXs) { cb.MoveTo(lx, y + 8); cb.LineTo(lx, band2Top); }
                cb.Stroke(); cb.RestoreState();

                return y;
            }

            float SubRow(float x, float w, float baseline, string left, string right)
            {
                SubHeaderHighlight(x, w, baseline);
                Text(left, bfBold, 5, TextMuted, x, baseline, Element.ALIGN_LEFT);
                if (right != null) Text(right, bfBold, 5, TextMuted, x + w, baseline, Element.ALIGN_RIGHT);
                return baseline - 11;
            }

            void DrawEarningsBand(PayslipData d, float x0, float totalW, float y)
            {
                float rowH = 9.5f;
                float fs = 5.4f;
                float cg = 8;
                // Four columns across the band: Earnings, Performance &
                // Incentives (section 1), Rewards & Bonuses and "What can you
                // do to earn more?" (section 2). Fixed weights; the bullets
                // column is widest so the text wraps as little as possible.
                float[] weights = { 0.235f, 0.235f, 0.235f, 0.295f };
                float avail = totalW - cg * 2 * 3;
                float[] ws = new float[4];
                float[] xs = new float[4];
                float cx = x0;
                for (int i = 0; i < 4; i++) { ws[i] = avail * weights[i]; xs[i] = cx; cx += ws[i] + cg * 2; }

                float titleX = ColumnHeaderIcon(Emoji(0x1F4B0), bfEmoji, Orange, x0, y - 8);
                Text("1. HOW YOU EARNED IT", bfBold, 7f, Navy, titleX, y - 8, Element.ALIGN_LEFT);
                float title2X = ColumnHeaderIcon(Emoji(0x1F3C6), bfEmoji, Orange, xs[2], y - 8);
                Text("2. YOUR REWARDS & BONUSES", bfBold, 7f, Navy, title2X, y - 8, Element.ALIGN_LEFT);

                float top = y - 20;
                float r0 = SubRow(xs[0], ws[0], top, "EARNINGS", "CURRENT PAY");
                float r1 = SubRow(xs[1], ws[1], top, "PERFORMANCE & INCENTIVES", "CURRENT PAY");
                float r2 = SubRow(xs[2], ws[2], top, "REWARDS & BONUSES", "CURRENT PAY");
                float r3 = SubRow(xs[3], ws[3], top, "WHAT CAN YOU DO TO EARN MORE?", null);

                int earnRows = DrawColumnList(d.HowYouEarnedIt, xs[0], r0, ws[0], rowH, fs);
                int perfRows = DrawColumnList(d.PerformanceIncentives, xs[1], r1, ws[1], rowH, fs);
                int rewRows = DrawColumnList(d.RewardsAndBonuses, xs[2], r2, ws[2], rowH, fs);

                float by = r3;
                foreach (var bullet in d.WhatCanYouDoBullets)
                {
                    // ColumnText puts its first baseline 7.5pt below the top
                    // edge (size 5 / leading 6), so offset it to land the first
                    // bullet on the same baseline as the neighbouring rows.
                    Icon(Mdl2(0xE930), bfMdl2, 5.5f, Green, xs[3] + 3, by + 2f);
                    float endBullet = DrawWrapped(bullet, bfRegular, 5, TextDark, xs[3] + 8, by + 7.5f, ws[3] - 8, 6f);
                    by = endBullet - 8.5f;
                }

                // All three totals share one baseline, below the longest list.
                int totalRows = Math.Max(4, Math.Max(earnRows, Math.Max(perfRows, rewRows)));
                float totalY = r0 - totalRows * rowH;
                Text("Total Earnings Pay", bfBold, fs, Orange, xs[0], totalY, Element.ALIGN_LEFT);
                Money(d.TotalFixedPay, bfBold, fs, Orange, xs[0] + ws[0], totalY, Element.ALIGN_RIGHT);
                Text("Total Incentives", bfBold, fs, Orange, xs[1], totalY, Element.ALIGN_LEFT);
                Money(d.TotalIncentives, bfBold, fs, Orange, xs[1] + ws[1], totalY, Element.ALIGN_RIGHT);
                Text("Total Rewards", bfBold, fs, Orange, xs[2], totalY, Element.ALIGN_LEFT);
                Money(d.TotalRewards, bfBold, fs, Orange, xs[2] + ws[2], totalY, Element.ALIGN_RIGHT);

                // Thin dividers between columns; the one separating section 1
                // from section 2 runs up through the title row.
                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                for (int i = 1; i < 4; i++)
                {
                    float mx = xs[i] - cg;
                    cb.MoveTo(mx, i == 2 ? y - 1 : top + 6); cb.LineTo(mx, totalY - 3);
                }
                cb.Stroke(); cb.RestoreState();
            }

            // Up to 4 items: one list across the full column width, amounts
            // under "CURRENT PAY". More: split evenly into two sub-columns.
            // The font shrinks if the widest label + amount would not fit.
            // Returns the number of rows used.
            int DrawColumnList(List<LineItem> items, float x, float y, float w, float rowH, float fs)
            {
                if (items.Count <= 4)
                {
                    LineRow(items, x, y, w, rowH, bfRegular, FitListFont(items, w, fs));
                    return items.Count;
                }
                float subGap = 10;
                float subW = (w - subGap) / 2;
                int left = (items.Count + 1) / 2;
                DrawSplitList(items, left, x, y, subW, subGap, rowH, FitListFont(items, subW, fs));
                return left;
            }

            float FitListFont(List<LineItem> items, float w, float fs)
            {
                float need = 0;
                foreach (var it in items)
                    need = Math.Max(need, bfRegular.GetWidthPoint(it.Label ?? "", fs) + bfRegular.GetWidthPoint(FormatMoney(it.Amount), fs) + 4);
                return need > w ? fs * w / need : fs;
            }

            // Draws items[0..leftCount) in a left sub-column and the rest in a
            // right sub-column, with a thin divider when the right one is used.
            void DrawSplitList(List<LineItem> items, int leftCount, float x, float y, float subW, float subGap, float rowH, float fs)
            {
                LineRow(items.GetRange(0, leftCount), x, y, subW, rowH, bfRegular, fs);
                int rightCount = items.Count - leftCount;
                if (rightCount <= 0) return;
                LineRow(items.GetRange(leftCount, rightCount), x + subW + subGap, y, subW, rowH, bfRegular, fs);
                float divX = x + subW + subGap / 2;
                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                cb.MoveTo(divX, y + 5); cb.LineTo(divX, y - leftCount * rowH + 6);
                cb.Stroke(); cb.RestoreState();
            }

            // Column title beside its icon, shrunk just enough to fit the column.
            void FitTitle(string title, float titleX, float colRight, float baselineY)
            {
                float size = 6.2f;
                float tw = bfBold.GetWidthPoint(title, size);
                if (tw > colRight - titleX) size = size * (colRight - titleX) / tw;
                Text(title, bfBold, size, Navy, titleX, baselineY, Element.ALIGN_LEFT);
            }

            void DrawContributionsColumn(PayslipData d, float x, float y, float w)
            {
                float titleX = ColumnHeaderIcon(Mdl2(0xE825), bfMdl2, Orange, x, y - 8);
                FitTitle("3. COMPANY CONTRIBUTIONS", titleX, x + w, y - 8);
                SubHeaderHighlight(x, w, y - 20);
                Text("COMPANY CONTRIBUTIONS", bfBold, 5, TextMuted, x, y - 20, Element.ALIGN_LEFT);
                Text("THIS PAY", bfBold, 5, TextMuted, x + w, y - 20, Element.ALIGN_RIGHT);
                float ry = y - 30;
                LineRow(d.CompanyContributions, x, ry, w, 12, bfRegular, 5.4f);
                ry -= d.CompanyContributions.Count * 12 + 4;
                Text("Total Company Contributions", bfBold, 5.4f, Orange, x, ry, Element.ALIGN_LEFT);
                Money(d.TotalCompanyContributions, bfBold, 5.4f, Orange, x + w, ry, Element.ALIGN_RIGHT);

                // Fixed offset (not tied to this column's own content length)
                // so this note box lines up with its counterparts in the Leave
                // and YTD columns regardless of how many rows precede it.
                float noteTop = y - NoteBoxTopOffset;
                FillRoundRect(x, noteTop - 40, w, 40, 5, LightBlueBg);
                Icon(Mdl2(0xE716), bfMdl2, 10, Navy, x + w / 2, noteTop - 12);
                DrawWrapped("These are benefits provided by Buwelo to help secure your future and well-being.",
                    bfRegular, 4.8f, TextDark, x + 6, noteTop - 16, w - 12, 6f);
            }

            void DrawLeaveColumn(PayslipData d, float x, float y, float w)
            {
                float titleX = ColumnHeaderIcon(Mdl2(0xE787), bfMdl2, Orange, x, y - 8);
                Text("4. YOUR LEAVE BENEFITS", bfBold, 6.2f, Navy, titleX, y - 8, Element.ALIGN_LEFT);
                SubHeaderHighlight(x, w, y - 20);
                Text("LEAVE CREDITS", bfBold, 5, TextMuted, x, y - 20, Element.ALIGN_LEFT);
                Text("BALANCE", bfBold, 5, TextMuted, x + w, y - 20, Element.ALIGN_RIGHT);
                float ry = y - 30;
                foreach (var it in d.LeaveCredits)
                {
                    Text(it.Label, bfRegular, 5.4f, TextDark, x, ry, Element.ALIGN_LEFT);
                    Text(d.LeaveDataAvailable ? it.Balance.ToString() + " day(s)" : "—", bfBold, 5.4f, TextDark, x + w, ry, Element.ALIGN_RIGHT);
                    ry -= 12;
                }

                float noteTop = y - NoteBoxTopOffset;
                FillRoundRect(x, noteTop - 40, w, 40, 5, LightPeachBg);
                Icon(Emoji(0x2602), bfEmoji, 12, Orange, x + w / 2, noteTop - 12);
                DrawWrapped(d.LeaveDataAvailable
                    ? "Rest, recharge and take care. You've earned it!"
                    : "Leave balance tracking is coming soon.",
                    bfRegular, 4.8f, TextDark, x + 6, noteTop - 16, w - 12, 6f);
            }

            void DrawYtdColumn(PayslipData d, float x, float y, float w)
            {
                float titleX = ColumnHeaderIcon(Emoji(0x1F4C8), bfEmoji, Orange, x, y - 8);
                // numbered after Company Contributions; "4." when the leave section is hidden
                FitTitle((d.ShowLeaveSection ? "5." : "4.") + " YTD EARNINGS/DEDUCTIONS", titleX, x + w, y - 8);

                // Two sub-columns: summary + YTD net pay on the left,
                // contributions / tax detail lines (PAYE onwards) on the right.
                float subGap = 12;
                float subW = (w - subGap) / 2;
                float xR = x + subW + subGap;
                float rowH = 9.5f;

                float ry = SubRow(x, subW, y - 20, "YTD SUMMARY", "AMOUNT") + 1;
                LineRow(d.YearToDate, x, ry, subW, rowH, bfRegular, 5.4f);
                ry -= d.YearToDate.Count * rowH + 1;
                Text("YTD NET PAY", bfBold, 5.6f, Orange, x, ry, Element.ALIGN_LEFT);
                Money(d.YtdNetPay, bfBold, 5.6f, Orange, x + subW, ry, Element.ALIGN_RIGHT);

                float rr = SubRow(xR, subW, y - 20, "YTD TAX & CONTRIBUTIONS", "AMOUNT") + 1;
                LineRow(d.YearToDateDetails, xR, rr, subW, rowH, bfRegular, 5.4f);

                int rows = Math.Max(d.YearToDate.Count + 1, d.YearToDateDetails.Count);
                float divX = x + subW + subGap / 2;
                cb.SaveState(); cb.SetColorStroke(BorderGray); cb.SetLineWidth(0.5f);
                cb.MoveTo(divX, y - 15); cb.LineTo(divX, y - 30 - (rows - 1) * rowH - 4);
                cb.Stroke(); cb.RestoreState();

                // Same fixed offset as the Company Contributions and Leave note
                // boxes so all three line up; light purple background.
                float noteTop = y - NoteBoxTopOffset;
                FillRoundRect(x, noteTop - 40, w, 40, 5, LightLavenderBg);
                Icon(Emoji(0x1F4C8), bfEmoji, 12, Navy, x + 16, noteTop - 12);
                Text("Your growth is our success.", bfBold, 5.2f, Navy, x + 26, noteTop - 8, Element.ALIGN_LEFT);
                DrawWrapped("Let's keep building a better future together.", bfRegular, 4.8f, TextDark, x + 6, noteTop - 20, w - 12, 6f);
            }

            // Bottom grid, three cards per row:
            //   Sales Commission | Retention Matters | Medical Benefits
            //   Employee Purchase | Career Growth & Employee Rewards | slogan
            // (Anniversary cards, when enabled, are placed first.)
            void DrawPromoGrid(PayslipData d, float x, float topY, float w, float h)
            {
                float gap = 5;
                var cards = new List<Action<float, float, float, float>>();
                if (d.ShowAnniversarySections)
                {
                    cards.Add((cx, cy, cw, ch) => DrawAnniversaryCard(d, cx, cy, cw, ch));
                    cards.Add((cx, cy, cw, ch) => DrawStayingCard(d, cx, cy, cw, ch));
                }
                cards.Add((cx, cy, cw, ch) => DrawInfoCard(cx, cy, cw, ch, "SALES COMMISSION", Orange, LightPeachBg, "$", bfBold, 9f, d.SalesCommissionText));
                cards.Add((cx, cy, cw, ch) => DrawRetentionCard(d, cx, cy, cw, ch));
                cards.Add((cx, cy, cw, ch) => DrawInfoCard(cx, cy, cw, ch, "MEDICAL BENEFITS", Navy, LightBlueBg, "+", bfBold, 10f, d.MedicalBenefitsText));
                cards.Add((cx, cy, cw, ch) => DrawInfoCard(cx, cy, cw, ch, "EMPLOYEE PURCHASE", Green, LightGreenBg, Mdl2(0xE73E), bfMdl2, 7f, d.EmployeePurchaseText));
                cards.Add((cx, cy, cw, ch) => DrawInfoCard(cx, cy, cw, ch, "CAREER GROWTH & EMPLOYEE REWARDS", PastelPurple, LightLavenderBg, Mdl2(0xE734), bfMdl2, 7f, d.CareerGrowthText));
                cards.Add((cx, cy, cw, ch) => DrawSloganCard(cx, cy, cw, ch));

                int perRow = 3;
                int rows = (cards.Count + perRow - 1) / perRow;
                float cardW = (w - gap * (perRow - 1)) / perRow;
                float cardH = (h - gap * (rows - 1)) / rows;
                for (int i = 0; i < cards.Count; i++)
                {
                    int r = i / perRow, c = i % perRow;
                    cards[i](x + (cardW + gap) * c, topY - (cardH + gap) * r - cardH, cardW, cardH);
                }
            }

            // Card with a coloured title band across the top and a light body.
            // Returns the y of the bottom edge of the title band.
            float HeaderCard(float x, float y, float w, float h, string title, BaseColor accent, BaseColor bodyBg)
            {
                float bandH = 20;
                FillRoundRect(x, y, w, h, 7, bodyBg);
                cb.SaveState();
                cb.SetColorFill(accent);
                cb.RoundRectangle(x, y + h - bandH, w, bandH, 7);
                cb.Fill();
                cb.Rectangle(x, y + h - bandH, w, bandH / 2);
                cb.Fill();
                cb.RestoreState();
                float size = 8f;
                float tw = bfBold.GetWidthPoint(title, size);
                if (tw > w - 12) size = size * (w - 12) / tw;
                Text(title, bfBold, size, White, x + w / 2, y + h - bandH / 2 - size * 0.35f, Element.ALIGN_CENTER);
                return y + h - bandH;
            }

            // Title band + outlined circle icon + centred description.
            void DrawInfoCard(float x, float y, float w, float h, string title, BaseColor accent, BaseColor bodyBg,
                string glyph, BaseFont glyphFont, float glyphSize, string text)
            {
                float bodyTop = HeaderCard(x, y, w, h, title, accent, bodyBg);

                // Icon + text block centred vertically in the card body.
                float r = 11, iconGap = 5, fs = 7f, leading = 9f;
                float textH = DrawWrappedCentered(text, bfRegular, fs, TextDark, x + 10, 0, w - 20, leading, true);
                float blockH = r * 2 + iconGap + textH;
                float blockTop = bodyTop - Math.Max(6, (bodyTop - y - blockH) / 2);

                float icy = blockTop - r;
                cb.SaveState(); cb.SetColorStroke(accent); cb.SetLineWidth(1.1f);
                cb.Circle(x + w / 2, icy, r); cb.Stroke(); cb.RestoreState();
                Icon(glyph, glyphFont, glyphSize, accent, x + w / 2, icy + (glyphFont == bfBold ? 0.6f : 0f));

                DrawWrappedCentered(text, bfRegular, fs, TextDark, x + 10, icy - r - iconGap, w - 20, leading, false);
            }

            // Centred wrapped text with its top at y. With measureOnly, nothing
            // is drawn and the height the text would take is returned;
            // otherwise the final y line is returned.
            float DrawWrappedCentered(string text, BaseFont f, float size, BaseColor color, float x, float y, float w, float leading, bool measureOnly)
            {
                iTextSharp.text.Font font = new iTextSharp.text.Font(f, size, iTextSharp.text.Font.NORMAL, color);
                ColumnText ct = new ColumnText(cb);
                ct.SetSimpleColumn(x, y - 500, x + w, y);
                var p = new Paragraph(leading, text, font);
                p.Alignment = Element.ALIGN_CENTER;
                ct.AddElement(p);
                ct.Go(measureOnly);
                // ColumnText's YLine sits at the last baseline; add the
                // descent so the measured height covers the whole last line.
                return measureOnly ? (y - ct.YLine) + size * 0.25f - (leading - size) : ct.YLine;
            }

            // Navy box with the three slogan lines, centred both ways.
            void DrawSloganCard(float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 7, Navy);
                string[] lines = { "MORE THAN A PAYCHECK", "MORE OPPORTUNITIES", "A BETTER FUTURE" };
                float size = 11f, step = 17f;
                float cy = y + h / 2;
                for (int i = 0; i < lines.Length; i++)
                {
                    float lineCenter = cy + step - i * step;
                    Text(lines[i], bfBold, size, i == lines.Length - 1 ? Orange : White, x + w / 2, lineCenter - size * 0.35f, Element.ALIGN_CENTER);
                }
            }

            void CardShell(float x, float y, float w, float h, BaseColor bg, string title, int iconCp, bool emoji, BaseColor accent)
            {
                FillRoundRect(x, y, w, h, 7, bg);
                Icon(emoji ? Emoji(iconCp) : Mdl2(iconCp), emoji ? bfEmoji : bfMdl2, 15, accent, x + w / 2, y + h - 19);
                Text(title, bfBold, 7f, accent, x + w / 2, y + h - 36, Element.ALIGN_CENTER);
            }

            void DrawAnniversaryCard(PayslipData d, float x, float y, float w, float h)
            {
                CardShell(x, y, w, h, LightPeachBg, "ANNIVERSARY BONUS", 0x1F381, true, Orange);
                Text(d.AnniversaryMonthsToGo + " months to go!", bfBold, 6.5f, TextDark, x + w / 2, y + h - 52, Element.ALIGN_CENTER);
                Text("Your Anniversary Date:", bfRegular, 6f, TextMuted, x + w / 2, y + h - 68, Element.ALIGN_CENTER);
                Text(d.AnniversaryDate, bfBold, 6.5f, TextDark, x + w / 2, y + h - 78, Element.ALIGN_CENTER);
                FillRoundRect(x + 8, y + 10, w - 16, 20, 8, Orange);
                Text(d.AnniversaryMonthsToGo + " MONTHS TO GO", bfBold, 6f, White, x + w / 2, y + 18, Element.ALIGN_CENTER);
            }

            void DrawProfitSharingCard(PayslipData d, float x, float y, float w, float h)
            {
                // Content is laid out for a ~94pt box; in a taller box it is
                // shifted down so it sits in the vertical middle.
                float off = Math.Max(0, (h - 94) / 2);
                FillRoundRect(x, y, w, h, 7, LightBlueBg);
                Icon(Emoji(0x1F4C8), bfEmoji, 15, Navy, x + w / 2, y + h - off - 19);
                Text("PROFIT SHARING", bfBold, 7f, Navy, x + w / 2, y + h - off - 36, Element.ALIGN_CENTER);
                Text("You share in our success!", bfRegular, 6f, TextMuted, x + w / 2, y + h - off - 52, Element.ALIGN_CENTER);

                if (d.ProfitSharingDataAvailable)
                {
                    Text(d.ProfitSharingQuarter, bfRegular, 5.6f, TextDark, x + w / 2, y + h - off - 66, Element.ALIGN_CENTER);
                    Money(d.ProfitSharingAmount, bfBold, 10, Navy, x + w / 2, y + h - off - 82, Element.ALIGN_CENTER);
                    //FillRoundRect(x + 8, y + 10, w - 16, 20, 8, Navy);
                    //Text("PAID IN 45 DAYS", bfBold, 6f, White, x + w / 2, y + 18, Element.ALIGN_CENTER);
                }
                else
                {
                    Text("—", bfBold, 15, TextMuted, x + w / 2, y + h - off - 70, Element.ALIGN_CENTER);
                    FillRoundRect(x + 8, y + 10, w - 16, 20, 8, TextMuted);
                    Text("COMING SOON", bfBold, 6f, White, x + w / 2, y + 18, Element.ALIGN_CENTER);
                }
            }

            void DrawRetentionCard(PayslipData d, float x, float y, float w, float h)
            {
                float bodyTop = HeaderCard(x, y, w, h, "RETENTION MATTERS", Green, LightGreenBg);
                float pillTop = y + 9 + 17;
                float listH = (d.RetentionBullets.Count - 1) * 11 + 6;
                float ry = bodyTop - Math.Max(10, (bodyTop - pillTop - listH) / 2) - 6;
                foreach (var b in d.RetentionBullets)
                {
                    Icon(Mdl2(0xE73E), bfMdl2, 6.5f, Green, x + 14, ry + 1.5f);
                    Text(b, bfRegular, 7f, TextDark, x + 22, ry, Element.ALIGN_LEFT);
                    ry -= 11;
                }
                FillRoundRect(x + 10, y + 9, w - 20, 17, 8, Green);
                Text("EVERY MONTH COUNTS!", bfBold, 6f, White, x + w / 2, y + 15.5f, Element.ALIGN_CENTER);
            }

            void DrawStayingCard(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 7, White);
                StrokeRoundRect(x, y, w, h, 7, BorderGray, 0.75f);

                // Pastel purple banner across the full top edge (mirrors the
                // reference layout: header band, then a distinct
                // sub-header row, then the tier table, then a closing note).
                float headerH = 18;
                cb.SaveState();
                cb.SetColorFill(PastelPurple);
                cb.RoundRectangle(x, y + h - headerH, w, headerH, 7);
                cb.Fill();
                cb.Rectangle(x, y + h - headerH, w, headerH / 2);
                cb.Fill();
                cb.RestoreState();
                Text("THE POWER OF STAYING", bfBold, 6.6f, White, x + w / 2, y + h - headerH / 2 - 3, Element.ALIGN_CENTER);

                float subHeaderH = 15;
                Text("ANNIVERSARY BONUS", bfBold, 6.4f, Navy, x + w / 2, y + h - headerH - subHeaderH + 5, Element.ALIGN_CENTER);

                cb.SaveState();
                cb.SetColorStroke(BorderGray);
                cb.SetLineWidth(0.5f);
                cb.MoveTo(x + 8, y + h - headerH - subHeaderH);
                cb.LineTo(x + w - 8, y + h - headerH - subHeaderH);
                cb.Stroke();
                cb.RestoreState();

                float ry = y + h - headerH - subHeaderH - 8;
                if (d.AnniversaryTiers == null || d.AnniversaryTiers.Count == 0)
                {
                    ry = DrawWrapped(d.AnniversaryTiersEmptyText, bfRegular, 6f, TextMuted, x + 8, ry + 6, w - 16, 7.5f) - 10;
                }
                else foreach (var t in d.AnniversaryTiers)
                {
                    Text(t.Label, bfRegular, 5.8f, TextDark, x + 8, ry, Element.ALIGN_LEFT);
                    Money(t.Amount, bfBold, 5.8f, Navy, x + w - 8, ry, Element.ALIGN_RIGHT);
                    ry -= 10f;
                }

                DrawWrapped("Your commitment today builds a better tomorrow - for you, your team, and your future.",
                    bfBold, 5.4f, Navy, x + 6, ry + 4, w - 12, 6.5f);
            }

            void DrawTicketsWidePanel(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 8, White);
                StrokeRoundRect(x, y, w, h, 8, BorderGray, 0.75f);

                BaseColor purple = new BaseColor(120, 90, 190);
                Icon(Emoji(0x1F3AB), bfEmoji, 15, purple, x + 22, y + h - 21);
                Text("TOTAL LIFETIME TICKETS EARNED", bfBold, 7.5f, Navy, x + 40, y + h - 18, Element.ALIGN_LEFT);

                if (d.LifetimeTicketsDataAvailable)
                {
                    Text(d.LifetimeTickets.ToString(), bfBold, 22, purple, x + 18, y + h - 46, Element.ALIGN_LEFT);
                    Text("TICKETS", bfRegular, 6.5f, TextMuted, x + 66, y + h - 42, Element.ALIGN_LEFT);
                    DrawWrapped("The more tickets you have, the more chances you get to win monthly prizes!",
                        bfRegular, 6f, TextDark, x + 12, y + 22, w - 24, 7.5f);
                }
                else
                {
                    Text("—", bfBold, 22, TextMuted, x + 18, y + h - 46, Element.ALIGN_LEFT);
                    DrawWrapped("Ticket tracking is coming soon.",
                        bfRegular, 6f, TextDark, x + 12, y + 22, w - 24, 7.5f);
                }
            }

            float DrawBottomRow(PayslipData d, float x, float topY, float w, float h)
            {
                // "Attendance Drives Your Success" panel removed; the tickets
                // panel (if shown) now takes the full width of the row.
                if (!d.ShowLifetimeTickets) return topY;

                float y = topY - h;
                DrawTicketsWidePanel(d, x, y, w, h);
                return y;
            }

            void DrawFooter(PayslipData d, float x, float y, float w, float h)
            {
                FillRoundRect(x, y, w, h, 6, Navy);
                Icon(Emoji(0x2764), bfEmoji, 10, Orange, x + 18, y + h / 2);
                Text("Thank you for being an important part of the Buwelo family.", bfRegular, 6, White, x + 30, y + h / 2 + 4, Element.ALIGN_LEFT);
                Text("Your dedication drives our success. We value you. We appreciate you.", bfRegular, 6, White, x + 30, y + h / 2 - 6, Element.ALIGN_LEFT);
                Text("TOGETHER, WE ACHIEVE MORE.", bfBold, 8, Orange, x + w - 14, y + h / 2 - 1, Element.ALIGN_RIGHT);
            }
        }
    }
}
