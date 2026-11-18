using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Configuration;

namespace Payslip_PDF_Generator
{
    public partial class frmMain : Form
    {
        bool bSendEmail = bool.Parse(ConfigurationManager.AppSettings["SendEmail"].ToString());
        bool bForceResendEmail = bool.Parse(ConfigurationManager.AppSettings["ForceResendEmail"].ToString());

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            string[] args;
            string sStartParam = string.Empty;
            string sCloseParam = string.Empty;
            bool bProceedToSendPayslip = false;

            args = Environment.GetCommandLineArgs();
            
            try
            {
                chkSend.Checked = bSendEmail;
                chkForceResendEmail.Checked = bForceResendEmail;
                cboFilterBy.SelectedIndex = 0;

                SetComboData_Employees();

                // get PDF path
                if (System.Configuration.ConfigurationManager.AppSettings["PDFPath"] != null)
                {
                    lblPath.Text = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["PDFPath"]);
                }

                // determine pay period to send
                DeterminePayPeriod(out bProceedToSendPayslip);

                // this will check if there are parameters passed, if no parameter is passed, run program normally
                if (args.Length > 1)
                {
                    // to automatically download parameter is -DOWNLOAD
                    sStartParam = args[1].ToString();

                    // check if there is a second parameter (to automatically close the program, parameter is PROCESS_EXIT)
                    if (args.Length > 2)
                        sCloseParam = args[2].ToString();

                    if (sStartParam.ToUpper() == "-SEND")
                    {
                        this.Cursor = Cursors.WaitCursor;

                        // if current day is same as scheduled date to send pay slip
                        if (bProceedToSendPayslip)
                        {
                            ProcessAndSendPayslip();
                        }
                    }

                    if (sCloseParam.ToUpper() == "PROCESS_EXIT")
                        Tools.KillProcess();
                }
                else
                {
                    // start thread
                    //Thread tStartTimer = new Thread(new ThreadStart(startTimer));
                    //tStartTimer.Start();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private void DeterminePayPeriod(out bool sendPayslip)
        {
            int iYear = DateTime.Now.Year, iMonth = DateTime.Now.Month, iDay = DateTime.Now.Day;
            DateTime curDate = DateTime.Today;
            DateTime scheduledDate = DateTime.MinValue;
            int iDaysInAMonth = DateTime.DaysInMonth(iYear, iMonth);
            DateTime dtPayPeriod = DateTime.MinValue;

            sendPayslip = false;

            if (iMonth == 1
                && (iDay >= 1 && iDay <= 15))
            {
                dtPayPeriod = new DateTime((iYear - 1), 12, 16);

                scheduledDate = new DateTime(iYear, iMonth, 15);
            }
            else if (iDay >= 1 && iDay <= 15)
            {
                dtPayPeriod = new DateTime(iYear, (iMonth - 1), 16);

                scheduledDate = new DateTime(iYear, iMonth, 15);
            }
            else if (iDay >= 16 && iDay <= iDaysInAMonth)
            {
                dtPayPeriod = new DateTime(iYear, iMonth, 1);

                scheduledDate = new DateTime(iYear, iMonth, iDaysInAMonth);
            }

            // set pay period
            dtPeriod.Value = dtPayPeriod;

            // check day if need to send pay slip
            if (scheduledDate.DayOfWeek == DayOfWeek.Sunday)
            {
                scheduledDate = scheduledDate.AddDays(-2);
            }
            else if (scheduledDate.DayOfWeek == DayOfWeek.Saturday)
            {
                scheduledDate = scheduledDate.AddDays(-1);
            }

            //scheduledDate = DateTime.Today;
            if (curDate == scheduledDate)
            {
                sendPayslip = true;
            }
        }
        public static PdfPTable TestTable()
        {
            PdfPTable table = new PdfPTable(3);
            PdfPCell cell = new PdfPCell(new Phrase("Header spanning 3 columns"));
            cell.Colspan = 3;
            cell.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
            table.AddCell(cell);
            table.AddCell("Col 1 Row 1");
            table.AddCell("Col 2 Row 1");
            table.AddCell("Col 3 Row 1");
            table.AddCell("Col 1 Row 2");
            table.AddCell("Col 2 Row 2");
            table.AddCell("Col 3 Row 2");

            return table;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ProcessAndSendPayslip();
        }
        private void ProcessAndSendPayslip()
        {
            bool bSendEmail = false, bUpdatePayrollTable = false;
            string errMessage = string.Empty, EmailBody = string.Empty, EmailSubject = string.Empty, sqlStr = string.Empty;
            string MailServer = string.Empty, MailServerUserId = string.Empty, MailServerUserPassword = string.Empty;
            string sqlErrMsg = string.Empty, MailFrom = string.Empty;
            int MailServerPort = 0;

            BaseFont f_cb = BaseFont.CreateFont("c:\\windows\\fonts\\calibrib.ttf", BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont f_cn = BaseFont.CreateFont("c:\\windows\\fonts\\calibri.ttf", BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont f_cbold = BaseFont.CreateFont("c:\\windows\\fonts\\calibri.ttf", BaseFont.CP1257, BaseFont.NOT_EMBEDDED);

            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            string PayrollPeriod = string.Empty, SelectedEmployeePIN = string.Empty, SelectedDepartmentCode = string.Empty;
            string PayrollPeriodString = string.Empty, CompanyName = string.Empty, PayslipFilenamePath = string.Empty;
            string PayrollPeriodLabel = string.Empty;
         
            // always delete admin payslip from payslip folder
            bool bDeleteAdminPDF = true;
            bool bForceResendEmail = false;

            string HRNote = string.Empty;

            // log - start Payslip PDF Generator
            Tools.WriteLog("BEGIN Payslip PDF Generator process", txtLog);

            Tools.WriteLog("Retrieve mail server settings", txtLog);

            // get mail server settings from config file
            GetMailServerSettings(out MailServer, out MailServerUserId, out MailServerUserPassword, out MailServerPort, out MailFrom);

            // get company name
            if (System.Configuration.ConfigurationManager.AppSettings["CompanyName"] != null)
            {
                CompanyName = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["CompanyName"]);
            }

            // get HR note
            if (System.Configuration.ConfigurationManager.AppSettings["HRNote"] != null)
            {
                HRNote = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["HRNote"]);
            }

            bForceResendEmail = chkForceResendEmail.Checked;

            PayrollPeriod = dtPeriod.Text;

            // reformat payroll period
            if (PayrollPeriod.Length > 0)
            {
                string tempMonthFrom = string.Empty, tempDateFrom = "21", tempYearFrom = string.Empty;
                string tempMonthTo = string.Empty, tempDateTo = "20", tempYearTo = string.Empty;

                // determine payroll period to
                if (Convert.ToDateTime(PayrollPeriod).Month == 12)
                {
                    tempMonthFrom = Convert.ToDateTime(PayrollPeriod).ToString("MMM"); ;
                    tempYearFrom = Convert.ToDateTime(PayrollPeriod).ToString("yyyy");

                    tempMonthTo = "Jan";
                    tempYearTo = Convert.ToDateTime(PayrollPeriod).AddYears(1).ToString("yyyy");
                }
                else
                {
                    tempMonthFrom = Convert.ToDateTime(PayrollPeriod).ToString("MMM");
                    tempYearFrom = Convert.ToDateTime(PayrollPeriod).ToString("yyyy");

                    tempMonthTo = Convert.ToDateTime(PayrollPeriod).AddMonths(1).ToString("MMM");
                    tempYearTo = Convert.ToDateTime(PayrollPeriod).Year.ToString();
                }

                //if (Convert.ToDateTime(PayrollPeriod).Month == 1)
                //{
                //    tempMonthFrom = "Dec";
                //    tempYearFrom = Convert.ToDateTime(PayrollPeriod).AddYears(-1).ToString("yyyy");

                //    tempMonthTo = Convert.ToDateTime(PayrollPeriod).ToString("MMM");
                //    tempYearTo = Convert.ToDateTime(PayrollPeriod).ToString("yyyy");
                //}
                //else
                //{
                //    tempMonthFrom = Convert.ToDateTime(PayrollPeriod).AddMonths(-1).ToString("MMM");
                //    tempYearFrom = Convert.ToDateTime(PayrollPeriod).ToString("yyyy");

                //    tempMonthTo = Convert.ToDateTime(PayrollPeriod).ToString("MMM");
                //    tempYearTo = Convert.ToDateTime(PayrollPeriod).Year.ToString();
                //}

                PayrollPeriodLabel = tempDateFrom + "-" + tempMonthFrom + "-" + tempYearFrom + " - " + 
                    tempDateTo + "-" + tempMonthTo + "-" + tempYearTo;

                PayrollPeriodString = Convert.ToDateTime(PayrollPeriod).Year.ToString() +
                    Convert.ToDateTime(PayrollPeriod).ToString("MM") +
                    Convert.ToDateTime(PayrollPeriod).ToString("dd");
            }

            // get employees
            if (cboFilterBy.Text.ToUpper() == "INDIVIDUAL")
            {
                Tools.WriteLog("Generate list to process by Individual", txtLog);

                if (cboFilterValue.Text.Length > 0)
                    SelectedEmployeePIN = Convert.ToString(cboFilterValue.SelectedValue);

                dt = AppSQL.Payroll_GetPayrollDetails_ByEmployee(PayrollPeriod, SelectedEmployeePIN, bForceResendEmail);
            }
            else if (cboFilterBy.Text.ToUpper() == "DEPARTMENT")
            {
                Tools.WriteLog("Generate list to process by Department", txtLog);

                if (cboFilterValue.Text.Length > 0)
                    SelectedDepartmentCode = Convert.ToString(cboFilterValue.SelectedValue);

                dt = AppSQL.Payroll_GetPayrollDetails_ByDepartment(PayrollPeriod, SelectedDepartmentCode, bForceResendEmail);
            }

            if (dt.Rows.Count > 0)
            {
                Tools.WriteLog("Total records in the list to process: " + dt.Rows.Count.ToString(), txtLog);

                if (lblPath.Text.Substring(lblPath.Text.Length - 1, 1) != @"\")
                {
                    lblPath.Text = lblPath.Text + @"\";
                }

                // check if directory exists
                if (!Directory.Exists(lblPath.Text + PayrollPeriodString))
                {
                    Tools.WriteLog("Creating directory: " + lblPath.Text + PayrollPeriodString, txtLog);

                    Directory.CreateDirectory(lblPath.Text + PayrollPeriodString);
                }
                else
                {
                    Tools.WriteLog("Directory already exists: " + lblPath.Text + PayrollPeriodString, txtLog);
                }

                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);


                // loop through the list
                foreach (DataRow dr in dt.Rows)
                {
                    try
                    {
                        // get employee details
                        string EmployeeName = string.Empty, EmployeePIN = string.Empty;
                        string PDFFileName = string.Empty;
                        string Project = string.Empty, TaxCode = string.Empty, Position = string.Empty;
                        string DaysWorked = "0", EmployeeEmail = string.Empty;
                        double MonthlyRate = 0, DailyRate = 0, HourlyRate = 0, BasicPay1 = 0, BasicPay2 = 0, HolidayPay2 = 0;
                        double Tax = 0, SSS_EE = 0, MPF_EE = 0, PhilHealth_EE = 0, Pagibig_EE = 0, SSS_ER = 0, PhilHealth_ER = 0, Pagibig_ER = 0;
                        double DaysAbsent = 0, OT_Pay = 0, NightDiffPay = 0, COLA = 0, DayOffPay = 0, DayOffNDPay = 0;
                        double DayOffOTPay = 0, HolidayOTPay = 0, HolidayNDPay = 0, GrossPay = 0, NetPay = 0, TotalDeductions = 0;
                        double ECC_ER = 0, MPF_ER = 0;
                        //enhance govt number
                        string sssNO = string.Empty; string phicNo = string.Empty; string pagibigNo = string.Empty; string tin = string.Empty;
                        string BankName = string.Empty, BankBranch = string.Empty, AccountNumber = string.Empty; string GhCardNumber = string.Empty;

                        string OtherEarn1Desc = string.Empty, OtherEarn2Desc = string.Empty, OtherEarn3Desc = string.Empty;
                        string OtherEarn4Desc = string.Empty, OtherEarn5Desc = string.Empty;
                        string OtherDed1Desc = string.Empty, OtherDed2Desc = string.Empty, OtherDed3Desc = string.Empty;
                        string OtherDed4Desc = string.Empty, OtherDed5Desc = string.Empty;
                        double OtherEarn1 = 0, OtherEarn2 = 0, OtherEarn3 = 0, OtherEarn4 = 0, OtherEarn5 = 0;
                        double OtherDed1 = 0, OtherDed2 = 0, OtherDed3 = 0, OtherDed4 = 0, OtherDed5 = 0;
                        //enhance other
                        string OtherDed7Desc = string.Empty;
                        double OtherDed7 = 0;

                        double YTDIncome = 0, YTDBonus = 0, YTDDeduction = 0, YTDTax = 0, YTDGrossPay = 0;
                        double YTDSSS = 0, YTDPhilHealth = 0, YTDPagIbig = 0;
                        double BonusUPH = 0, BonusQuality = 0, BonusRetention = 0, BonusAttendance = 0, BonusPAttendance = 0;
                        double SBCashAdvance = 0, MP2EE = 0, MP2ER = 0, YTDTotalMP2Contribution = 0;
                        double BonusOthers = 0;
                        //enhance
                        double BonusTraining = 0;
                        double BonusFreeField1 = 0;
                        //new fields
                        double BonusTransport = 0, BonusMeal = 0, BonusClientIncentive = 0, BonusProfitSharing = 0;

                        // YTD employer share
                        double YTDSSS_ER = 0, YTDPhilHealth_ER = 0, YTDPagIbig_ER = 0, YTDMP2_ER = 0;
                        string OtherEarn1Desc_AfterTax = string.Empty, OtherEarn2Desc_AfterTax = string.Empty, OtherEarn3Desc_AfterTax = string.Empty;
                        double OtherEarn1_AfterTax = 0, OtherEarn2_AfterTax = 0, OtherEarn3_AfterTax = 0;
                        string OtherDed1Desc_AfterTax = string.Empty, OtherDed2Desc_AfterTax = string.Empty, OtherDed3Desc_AfterTax = string.Empty;
                        string OtherDed4Desc_AfterTax = string.Empty, OtherDed5Desc_AfterTax = string.Empty, OtherDed6Desc_AfterTax = string.Empty;
                        double OtherDed1_AfterTax = 0, OtherDed2_AfterTax = 0, OtherDed3_AfterTax = 0;
                        double OtherDed4_AfterTax = 0, OtherDed5_AfterTax = 0, OtherDed6_AfterTax = 0;
                        //enhance other

                        string OtherDed7Desc_AfterTax = string.Empty, OtherDed8Desc_AfterTax = string.Empty;
                        double OtherDed7_AfterTax = 0, OtherDed8_AfterTax = 0;

                        // monthly salary variables
                        double JanNetPay = 0, FebNetPay = 0, MarNetPay = 0, AprNetPay = 0, MayNetPay = 0, JunNetPay = 0;
                        double JulNetPay = 0, AugNetPay = 0, SepNetPay = 0, OctNetPay = 0, NovNetPay = 0, DecNetPay = 0;
                        double PeriodCount = 0, AverageNetPay = 0;

                        // tier 1
                        double YTDTier1_EE = 0;

                        if (!DBNull.Value.Equals(dr["EmployeeName"])) EmployeeName = Convert.ToString(dr["EmployeeName"]);
                        if (!DBNull.Value.Equals(dr["Employee_PIN"])) EmployeePIN = Convert.ToString(dr["Employee_PIN"]);

                        // get email
                        EmployeeEmail = Tools.GetData("SELECT TOP 1 ISNULL(EmailAdd1,'') " +
                            "FROM dtaEmployees " +
                            "WHERE Employee_PIN = " + EmployeePIN);

                        // log - processing payroll
                        Tools.WriteLog("Generating payslip PDF for " + EmployeeName + " (" + EmployeePIN + ")", txtLog);

                        if (!DBNull.Value.Equals(dr["Project"])) Project = Convert.ToString(dr["Project"]);
                        if (Project.ToUpper() != "ADMIN")
                            Project = "OPERATIONS";

                        if (!DBNull.Value.Equals(dr["TaxCode"])) TaxCode = Convert.ToString(dr["TaxCode"]);
                        if (!DBNull.Value.Equals(dr["PositionCode"])) Position = Convert.ToString(dr["PositionCode"]);

                        if (!DBNull.Value.Equals(dr["Rate_Month1"])) MonthlyRate = Convert.ToDouble(Convert.ToString(dr["Rate_Month1"]));
                        if (!DBNull.Value.Equals(dr["Basic_Pay1"])) BasicPay1 = Convert.ToDouble(Convert.ToString(dr["Basic_Pay1"]));

                        //if (MonthlyRate > 0)
                        //{
                        //    BasicPay1 = MonthlyRate / 2;
                        //    if (!DBNull.Value.Equals(dr["Holiday_Pay1"])) HolidayPay1 = Convert.ToDouble(Convert.ToString(dr["Holiday_Pay1"]));
                        //    if (HolidayPay1 == 0)
                        //        if (!DBNull.Value.Equals(dr["Holiday_Pay2"])) HolidayPay1 = Convert.ToDouble(Convert.ToString(dr["Holiday_Pay2"]));
                        //}
                        //else
                        //{
                        //    // get agent basic pay
                        //    //if (!DBNull.Value.Equals(dr["Holiday_Pay2"])) HolidayPay2 = Convert.ToDouble(Convert.ToString(dr["Holiday_Pay2"]));
                        //}

                        //get leave employee
                        double VL = 0, SL = 0, CL = 0, EL = 0;
                        double usedVL = 0, usedSL = 0, usedCL = 0, usedEL = 0;


                        if (!DBNull.Value.Equals(dr["With_Tax"])) Tax = Convert.ToDouble(Convert.ToString(dr["With_Tax"]));
                        if (!DBNull.Value.Equals(dr["COLA2"])) COLA = Convert.ToDouble(Convert.ToString(dr["COLA2"]));
                        if (!DBNull.Value.Equals(dr["Day_Off_Pay2"])) DayOffPay = Convert.ToDouble(Convert.ToString(dr["Day_Off_Pay2"]));
                        if (!DBNull.Value.Equals(dr["OT_DayOff"])) DayOffOTPay = Convert.ToDouble(Convert.ToString(dr["OT_DayOff"]));
                        if (!DBNull.Value.Equals(dr["ND_DayOff"])) DayOffNDPay = Convert.ToDouble(Convert.ToString(dr["ND_DayOff"]));
                        if (!DBNull.Value.Equals(dr["Gross_Pay"])) GrossPay = Convert.ToDouble(Convert.ToString(dr["Gross_Pay"]));
                        if (!DBNull.Value.Equals(dr["Total_Ded"])) TotalDeductions = Convert.ToDouble(Convert.ToString(dr["Total_Ded"]));
                        if (!DBNull.Value.Equals(dr["Net_Pay"])) NetPay = Convert.ToDouble(Convert.ToString(dr["Net_Pay"]));
                        if (!DBNull.Value.Equals(dr["SSS_EE"])) SSS_EE = Convert.ToDouble(Convert.ToString(dr["SSS_EE"]));
                        if (!DBNull.Value.Equals(dr["MPF_EE"])) MPF_EE = Convert.ToDouble(Convert.ToString(dr["MPF_EE"]));
                        if (!DBNull.Value.Equals(dr["SSS_ER"])) SSS_ER = Convert.ToDouble(Convert.ToString(dr["SSS_ER"]));
                        if (!DBNull.Value.Equals(dr["MPF_ER"])) MPF_ER = Convert.ToDouble(Convert.ToString(dr["MPF_ER"]));
                        if (!DBNull.Value.Equals(dr["ECC_ER"])) ECC_ER = Convert.ToDouble(Convert.ToString(dr["ECC_ER"]));

                        // other earnings before and after tax
                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc1"])) OtherEarn1Desc = Convert.ToString(dr["Other_Earn_Desc1"]); // bonus adjustment
                        if (OtherEarn1Desc.Length > 0) OtherEarn1Desc = OtherEarn1Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc2"])) OtherEarn2Desc = Convert.ToString(dr["Other_Earn_Desc2"]); // holiday
                        if (OtherEarn2Desc.Length > 0) OtherEarn2Desc = OtherEarn2Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc3"])) OtherEarn3Desc = Convert.ToString(dr["Other_Earn_Desc3"]); // leave cash in
                        if (OtherEarn3Desc.Length > 0) OtherEarn3Desc = OtherEarn3Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc4"])) OtherEarn4Desc = Convert.ToString(dr["Other_Earn_Desc4"]); // severance pay
                        if (OtherEarn4Desc.Length > 0) OtherEarn4Desc = OtherEarn4Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc5"])) OtherEarn5Desc = Convert.ToString(dr["Other_Earn_Desc5"]); // basic salary adjustment
                        if (OtherEarn5Desc.Length > 0) OtherEarn5Desc = OtherEarn5Desc.Trim();


                        // earnings after tax
                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc1_AfterTax"])) OtherEarn1Desc_AfterTax = Convert.ToString(dr["Other_Earn_Desc1_AfterTax"]);
                        if (OtherEarn1Desc_AfterTax.Length > 0) OtherEarn1Desc_AfterTax = OtherEarn1Desc_AfterTax.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc2_AfterTax"])) OtherEarn2Desc_AfterTax = Convert.ToString(dr["Other_Earn_Desc2_AfterTax"]);
                        if (OtherEarn2Desc_AfterTax.Length > 0) OtherEarn2Desc_AfterTax = OtherEarn2Desc_AfterTax.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn_Desc3_AfterTax"])) OtherEarn3Desc_AfterTax = Convert.ToString(dr["Other_Earn_Desc3_AfterTax"]);
                        if (OtherEarn3Desc_AfterTax.Length > 0) OtherEarn3Desc_AfterTax = OtherEarn3Desc_AfterTax.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Earn1"])) OtherEarn1 = Convert.ToDouble(Convert.ToString(dr["Other_Earn1"])); // bonus adjustment
                        if (!DBNull.Value.Equals(dr["Other_Earn2"])) OtherEarn2 = Convert.ToDouble(Convert.ToString(dr["Other_Earn2"])); // holiday
                        if (!DBNull.Value.Equals(dr["Other_Earn3"])) OtherEarn3 = Convert.ToDouble(Convert.ToString(dr["Other_Earn3"])); // leave cash in
                        if (!DBNull.Value.Equals(dr["Other_Earn4"])) OtherEarn4 = Convert.ToDouble(Convert.ToString(dr["Other_Earn4"])); // severance pay
                        if (!DBNull.Value.Equals(dr["Other_Earn5"])) OtherEarn5 = Convert.ToDouble(Convert.ToString(dr["Other_Earn5"])); // basic salary adjustment

                        if (!DBNull.Value.Equals(dr["Other_Earn1_AfterTax"])) OtherEarn1_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Earn1_AfterTax"]));
                        if (!DBNull.Value.Equals(dr["Other_Earn2_AfterTax"])) OtherEarn2_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Earn2_AfterTax"]));
                        if (!DBNull.Value.Equals(dr["Other_Earn3_AfterTax"])) OtherEarn3_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Earn3_AfterTax"]));

                        // other deductions before and after tax
                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc1"])) OtherDed1Desc = Convert.ToString(dr["Other_Ded_Desc1"]); // overtime
                        if (OtherDed1Desc.Length > 0) OtherDed1Desc = OtherDed1Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc2"])) OtherDed2Desc = Convert.ToString(dr["Other_Ded_Desc2"]); // allowance
                        if (OtherDed2Desc.Length > 0) OtherDed2Desc = OtherDed2Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc3"])) OtherDed3Desc = Convert.ToString(dr["Other_Ded_Desc3"]); // salary adjustment
                        if (OtherDed3Desc.Length > 0) OtherDed3Desc = OtherDed3Desc.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc4"])) OtherDed4Desc = Convert.ToString(dr["Other_Ded_Desc4"]); // salary adjustment
                        if (OtherDed4Desc.Length > 0) OtherDed4Desc = OtherDed4Desc.Trim();


                        // deductions after tax
                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc2_AfterTax"])) OtherDed2Desc_AfterTax = Convert.ToString(dr["Other_Ded_Desc2_AfterTax"]); // cash advances
                        if (OtherDed2Desc_AfterTax.Length > 0) OtherDed2Desc_AfterTax = OtherDed2Desc_AfterTax.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc4_AfterTax"])) OtherDed4Desc_AfterTax = Convert.ToString(dr["Other_Ded_Desc4_AfterTax"]); // ss loan
                        if (OtherDed4Desc_AfterTax.Length > 0) OtherDed4Desc_AfterTax = OtherDed4Desc_AfterTax.Trim();

                        //enhance other
                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc7_AfterTax"])) OtherDed7Desc_AfterTax = Convert.ToString(dr["Other_Ded_Desc7_AfterTax"]); // other adjustment 3
                        if (OtherDed7Desc_AfterTax.Length > 0) OtherDed7Desc_AfterTax = OtherDed7Desc_AfterTax.Trim();

                        if (!DBNull.Value.Equals(dr["Other_Ded_Desc8_AfterTax"])) OtherDed8Desc_AfterTax = Convert.ToString(dr["Other_Ded_Desc8_AfterTax"]);
                        if (OtherDed8Desc_AfterTax.Length > 0) OtherDed8Desc_AfterTax = OtherDed8Desc_AfterTax.Trim();


                        if (!DBNull.Value.Equals(dr["Other_Ded1"])) OtherDed1 = Convert.ToDouble(Convert.ToString(dr["Other_Ded1"])); // overtime
                        if (!DBNull.Value.Equals(dr["Other_Ded2"])) OtherDed2 = Convert.ToDouble(Convert.ToString(dr["Other_Ded2"])); // allowance
                        if (!DBNull.Value.Equals(dr["Other_Ded3"])) OtherDed3 = Convert.ToDouble(Convert.ToString(dr["Other_Ded3"])); // salary adjustment
                        if (!DBNull.Value.Equals(dr["Other_Ded4"])) OtherDed4 = Convert.ToDouble(Convert.ToString(dr["Other_Ded4"])); // salary adjustment

                        if (!DBNull.Value.Equals(dr["Other_Ded1_AfterTax"])) OtherDed1_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded1_AfterTax"])); // bistro advances
                        if (!DBNull.Value.Equals(dr["Other_Ded2_AfterTax"])) OtherDed2_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded2_AfterTax"])); // cash advances
                        if (!DBNull.Value.Equals(dr["Other_Ded3_AfterTax"])) OtherDed3_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded3_AfterTax"])); // hire purchase advances
                        if (!DBNull.Value.Equals(dr["Other_Ded4_AfterTax"])) OtherDed4_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded4_AfterTax"])); // ss loan
                        if (!DBNull.Value.Equals(dr["Other_Ded5_AfterTax"])) OtherDed5_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded5_AfterTax"])); // other adjustment 1
                        if (!DBNull.Value.Equals(dr["Other_Ded6_AfterTax"])) OtherDed6_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded6_AfterTax"])); // other adjustment 2
                        //enhance other
                        if (!DBNull.Value.Equals(dr["Other_Ded7_AfterTax"])) OtherDed7_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded7_AfterTax"])); // other adjustment 3
                        if (!DBNull.Value.Equals(dr["Other_Ded8_AfterTax"])) OtherDed8_AfterTax = Convert.ToDouble(Convert.ToString(dr["Other_Ded8_AfterTax"]));

                        // bonuses
                        if (!DBNull.Value.Equals(dr["Bonus_UPH"])) BonusUPH = Convert.ToDouble(Convert.ToString(dr["Bonus_UPH"]));
                        if (!DBNull.Value.Equals(dr["Bonus_Quality"])) BonusQuality = Convert.ToDouble(Convert.ToString(dr["Bonus_Quality"])); // special bonus
                        if (!DBNull.Value.Equals(dr["Bonus_Retention"])) BonusRetention = Convert.ToDouble(Convert.ToString(dr["Bonus_Retention"]));

                        if (!DBNull.Value.Equals(dr["Bonus_Others"])) BonusOthers = Convert.ToDouble(Convert.ToString(dr["Bonus_Others"]));
                        //enhance
                        if (!DBNull.Value.Equals(dr["Bonus_FreeField1"])) BonusFreeField1 = Convert.ToDouble(Convert.ToString(dr["Bonus_FreeField1"]));

                        // new fields
                        //if (!DBNull.Value.Equals(dr["Bonus_Client_Incentive"])) BonusClientIncentive = Convert.ToDouble(Convert.ToString(dr["Bonus_Client_Incentive"]));
                        if (!DBNull.Value.Equals(dr["Bonus_Profit_Sharing"])) BonusProfitSharing = Convert.ToDouble(Convert.ToString(dr["Bonus_Profit_Sharing"]));

                        if (!DBNull.Value.Equals(dr["SB_CashAdvance"])) SBCashAdvance = Convert.ToDouble(Convert.ToString(dr["SB_CashAdvance"]));
                        SBCashAdvance = SBCashAdvance + OtherDed1_AfterTax;

                        if (!DBNull.Value.Equals(dr["MP2_EE"])) MP2EE = Convert.ToDouble(Convert.ToString(dr["MP2_EE"]));
                        if (!DBNull.Value.Equals(dr["MP2_ER"])) MP2ER = Convert.ToDouble(Convert.ToString(dr["MP2_ER"]));

                        //enhance govt numbers
                        if (!DBNull.Value.Equals(dr["sssNo"])) sssNO = Convert.ToString(dr["sssNo"]);
                        if (!DBNull.Value.Equals(dr["tin"])) tin = Convert.ToString(dr["tin"]);
                        string discardCardNumber = string.Empty;
                        AppSQL.GetATMInformation_ByEmployeePIN(EmployeePIN, out AccountNumber, out discardCardNumber, out GhCardNumber, out BankName, out BankBranch);
                        Application.DoEvents();


                        //// get description of other deductions after tax
                        //if (Convert.ToDateTime(PayrollPeriod) < Convert.ToDateTime("2019-05-16"))
                        //{
                        //    if (!DBNull.Value.Equals(dr["Other_Ded_Desc5"])) OtherDed5Desc = Convert.ToString(dr["Other_Ded_Desc5"]);
                        //    if (OtherDed5Desc.Length > 0) OtherDed5Desc = OtherDed5Desc.Trim();

                        //    //if (!DBNull.Value.Equals(dr["Other_Ded4"])) OtherDed4 = Convert.ToDouble(Convert.ToString(dr["Other_Ded4"]));
                        //    if (!DBNull.Value.Equals(dr["Other_Ded5"])) OtherDed5 = Convert.ToDouble(Convert.ToString(dr["Other_Ded5"]));

                        //    // assign to variables
                        //    OtherDed1Desc_AfterTax = OtherDed4Desc;
                        //    OtherDed2Desc_AfterTax = OtherDed5Desc;

                        //    OtherDed1_AfterTax = OtherDed4;
                        //    OtherDed2_AfterTax = OtherDed5;

                        //    if (OtherDed2Desc_AfterTax.Length == 0)
                        //        OtherDed2Desc_AfterTax = "Cash Advances:";
                        //}
                        //else
                        //{
                        //    OtherDed2Desc_AfterTax = "Cash Advances:";
                        //}

                        OtherDed3Desc_AfterTax = "Hire Purchase:";
                        OtherDed4Desc_AfterTax = "SS Loan:";
                        OtherDed5Desc_AfterTax = "Other Adjustment:";
                        //OtherDed8Desc_AfterTax = "Student Loan:";

                        //OtherDed4Desc_AfterTax = "SSS Loan:";
                        //OtherDed7Desc_AfterTax = "Hire Purchase:";
                        //OtherDed8Desc_AfterTax = "Student Loan:";

                        // get total income and bonus
                        //enhance govt numbers
                        GetEmployeeIncome(EmployeePIN, PayrollPeriod, out YTDIncome, out YTDBonus, out YTDTotalMP2Contribution, out YTDSSS,
                            out YTDPhilHealth, out YTDPagIbig, out YTDGrossPay, out YTDDeduction, out YTDTax, out YTDSSS_ER, out YTDPhilHealth_ER,
                            out YTDPagIbig_ER, out YTDMP2_ER,
                            out JanNetPay, out FebNetPay, out MarNetPay, out AprNetPay, out MayNetPay, out JunNetPay,
                            out JulNetPay, out AugNetPay, out SepNetPay, out OctNetPay, out NovNetPay, out DecNetPay,
                            out PeriodCount, out AverageNetPay, out YTDTier1_EE);

                        // get pay slip note
                        string sPayslipNote = string.Empty;
                        sPayslipNote = AppSQL.GetPayslipNote_ByEmployeePIN(EmployeePIN, PayrollPeriod);

                        bool bWithAbsent = false;
                        double dAbsentCount = 0, dAbsentValue = 0;
                        bWithAbsent = AppSQL.IsEmployeeWithAbsent_ByEmployeePIN(EmployeePIN, PayrollPeriod, HourlyRate, MonthlyRate,
                            out dAbsentCount, out dAbsentValue);

                        // build PDF filename
                        PDFFileName = EmployeePIN + "_" + EmployeeName + "_" + PayrollPeriodString + ".PDF";

                        PayslipFilenamePath = lblPath.Text + PayrollPeriodString + @"\" + PDFFileName;

                        // check if PDF was already generated
                        if (File.Exists(PayslipFilenamePath))
                        {
                            PDFFileName = EmployeePIN + "_" + EmployeeName + "_" + PayrollPeriodString + "_"
                                + DateTime.Now.ToString("hhmmss") + ".PDF";

                            PayslipFilenamePath = lblPath.Text + PayrollPeriodString + @"\" + PDFFileName;
                        }

                        float fLine1 = 770, fLine2 = 740, fLine3 = 725, fLine4 = 710, fLine5 = 695, fLine6 = 675, fLine7 = 660, fLine8 = 645, fLine9 = 630, fLine10 = 615;
                        float fLine11 = 600, fLine12 = 585, fLine13 = 570, fLine14 = 555, fLine15 = 540, fLine16 = 525, fLine17 = 510, fLine18 = 495, fLine19 = 480, fLine20 = 465;
                        float fLine21 = 450, fLine22 = 435, fLine23 = 420, fLine24 = 405, fLine25 = 390, fLine26 = 375, fLine27 = 360, fLine28 = 345, fLine29 = 330, fLine30 = 315;
                        float fLine31 = 300, fLine32 = 285, fLine33 = 270, fLine34 = 255, fLine35 = 240, fLine36 = 225, fLine37 = 210, fLine38 = 195, fLine39 = 180, fLine40 = 165;
                        float fLine41 = 150, fLine42 = 135, fLine43 = 120, fLine44 = 105, fLine45 = 90, fLine46 = 75, fLine47 = 60, fLine48 = 45, fLine49 = 30, fLine50 = 15;

                        Document doc = new Document(iTextSharp.text.PageSize.LETTER, 10, 10, 10, 10);
                        PdfWriter wri = PdfWriter.GetInstance(doc, new FileStream(PayslipFilenamePath, FileMode.Create));

                        // Add meta information to the document
                        doc.AddAuthor(CompanyName);
                        doc.AddCreator(CompanyName + " Payslip Generator");
                        doc.AddSubject(CompanyName + " Payslip Generator");
                        doc.AddTitle(CompanyName + " Payslip");

                        doc.Open();

                        PdfContentByte cb = wri.DirectContent;
                        PdfContentByte cb2 = wri.DirectContent;

                        // Company logo - top right corner
                        string logoPath = Path.Combine(Application.StartupPath, "Images", "BUWELO.png");
                        if (File.Exists(logoPath))
                        {
                            iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                            float logoWidth = 100f;
                            float logoHeight = logoWidth * logo.Height / logo.Width;
                            logo.ScaleAbsolute(logoWidth, logoHeight);
                            logo.SetAbsolutePosition(602 - logoWidth, 782 - logoHeight);
                            cb2.AddImage(logo);
                        }

                        cb.BeginText();
                        cb.SetFontAndSize(f_cn, 12);
                        cb.SetTextMatrix(20, fLine1); cb.ShowText(CompanyName);
                        cb.SetTextMatrix(280, fLine1); cb.ShowText("Pay Slip");

                        cb.SetFontAndSize(f_cn, 9);
                        // 1st line
                        cb.SetTextMatrix(20, fLine2); cb.ShowText("Name: ");
                        cb.SetTextMatrix(50, fLine2); cb.ShowText(EmployeeName);

                        cb.SetFontAndSize(f_cbold, 13);
                        cb.SetColorFill(BaseColor.BLUE);
                        cb.SetTextMatrix(300, fLine2); cb.ShowText("NET PAY: ");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", NetPay), 420, fLine2, 0);
                        cb.SetFontAndSize(f_cn, 9);
                        cb.SetColorFill(BaseColor.BLACK);

                        // 2nd line
                        cb.SetTextMatrix(20, fLine3); cb.ShowText("Department: ");
                        cb.SetTextMatrix(70, fLine3); cb.ShowText(Project);
                        cb.SetTextMatrix(300, fLine3); cb.ShowText("Pay Period: ");
                        cb.SetTextMatrix(360, fLine3); cb.ShowText(PayrollPeriodLabel);

                        // 3rd line                        
                        cb.SetTextMatrix(20, fLine4); cb.ShowText("Position: ");
                        cb.SetTextMatrix(60, fLine4); cb.ShowText(Position);
                        cb.SetTextMatrix(300, fLine4); cb.ShowText("EDS #: ");
                        cb.SetTextMatrix(340, fLine4); cb.ShowText(EmployeePIN);

                        // 4th line
                        cb.SetTextMatrix(20, fLine5); cb.ShowText("Email: ");
                        cb.SetTextMatrix(50, fLine5); cb.ShowText(EmployeeEmail);
                        cb.SetTextMatrix(300, fLine5); cb.ShowText("GH Card Number: ");
                        cb.SetTextMatrix(380, fLine5); cb.ShowText(GhCardNumber);

                        //5th line
                        cb.SetColorFill(BaseColor.RED);
                        cb.SetTextMatrix(20, fLine6); cb.ShowText("Current Pay");
                        cb.SetTextMatrix(200, fLine6); cb.ShowText("Employer Share");
                        cb.SetTextMatrix(370, fLine6); cb.ShowText("YTD Employer Share");
                        cb.SetColorFill(BaseColor.BLACK);

                        // 6th line
                        cb.SetTextMatrix(20, fLine7); cb.ShowText("Gross Pay:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", GrossPay), 180, fLine7, 0);
                        cb.SetTextMatrix(200, fLine7); cb.ShowText("TIER 1 (Pension):");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", (ECC_ER + SSS_ER + MPF_ER)), 360, fLine7, 0);
                        cb.SetTextMatrix(370, fLine7); cb.ShowText("TIER 1 (Pension):");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDSSS_ER), 570, fLine7, 0);

                        // 7th line
                        cb.SetTextMatrix(20, fLine8); cb.ShowText("Total Deductions:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", TotalDeductions), 180, fLine8, 0);
                        cb.SetTextMatrix(200, fLine8); cb.ShowText("TIER 3 ER:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", MP2ER), 360, fLine8, 0);
                        cb.SetTextMatrix(370, fLine8); cb.ShowText("TIER 3 ER:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDMP2_ER), 570, fLine8, 0);

                        // 8th line
                        cb.SetTextMatrix(20, fLine9); cb.ShowText("EARNINGS");
                        cb.SetTextMatrix(370, fLine9); cb.ShowText("DEDUCTIONS");

                        // 9th line
                        cb.SetTextMatrix(20, fLine10); cb.ShowText("Monthly Rate:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", MonthlyRate), 180, fLine10, 0);
                        cb.SetTextMatrix(200, fLine10); cb.ShowText("Allowance:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed2), 360, fLine10, 0);
                        //reserve for allowance value
                        cb.SetTextMatrix(370, fLine10); cb.ShowText("Statutory");

                        // 10th line
                        cb.SetTextMatrix(20, fLine11); cb.ShowText("Basic Pay:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BasicPay1), 180, fLine11, 0);
                        cb.SetTextMatrix(200, fLine11); cb.ShowText("Overtime:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed1), 360, fLine11, 0);
                        cb.SetTextMatrix(370, fLine11); cb.ShowText("PAYE:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", Tax), 570, fLine11, 0);

                        // 11th line
                        cb.SetTextMatrix(200, fLine12); cb.ShowText("Total Bonus:");
                        double TotalBonus = BonusUPH + BonusRetention + BonusOthers + BonusQuality + BonusFreeField1 + BonusProfitSharing;
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", TotalBonus), 360, fLine12, 0);

                        cb.SetTextMatrix(370, fLine12); cb.ShowText("TIER 1 (Pension):");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", (BasicPay1 * 0.005)), 570, fLine12, 0);

                        cb.SetTextMatrix(370, fLine13); cb.ShowText("TIER 2 (Pension):");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", (SSS_EE + MPF_EE) - (BasicPay1 * 0.005)), 570, fLine13, 0);

                        // 12th line
                        cb.SetTextMatrix(370, fLine14); cb.ShowText("TIER 3 EE:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", MP2EE), 570, fLine14, 0);

                        // 13th line
                        // blank

                        // 14th line
                        cb.SetTextMatrix(20, fLine15); cb.ShowText("Other Earnings Before Tax");
                        cb.SetTextMatrix(200, fLine15); cb.ShowText("Other Earnings After Tax");
                        cb.SetTextMatrix(370, fLine15); cb.ShowText("Others");

                        //// 14th line                        
                        //cb.SetTextMatrix(20, fLine15); cb.ShowText("Holiday Pay:");
                        //cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn2), 180, fLine15, 0);

                        // 15th line
                        // other earnings before tax 1
                        if (OtherEarn1Desc.Length == 0)
                            OtherEarn1Desc = "Bonus Adjustment:";

                        cb.SetTextMatrix(20, fLine16); cb.ShowText("1.");
                        cb.SetTextMatrix(30, fLine16); cb.ShowText(OtherEarn1Desc);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn1), 180, fLine16, 0);

                        //other earnings after tax 1
                        cb.SetTextMatrix(200, fLine16); cb.ShowText("1.");
                        cb.SetTextMatrix(210, fLine16); cb.ShowText(OtherEarn1Desc_AfterTax);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn1_AfterTax), 360, fLine16, 0);

                        //CASH ADVANCES
                        if (OtherDed2Desc_AfterTax.Length > 0)
                        {
                            cb.SetTextMatrix(370, fLine16); cb.ShowText(OtherDed2Desc_AfterTax);
                        }
                        else
                        {
                            cb.SetTextMatrix(370, fLine16); cb.ShowText("Cash Advances:");
                        }

                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed2_AfterTax), 570, fLine16, 0);

                        // 16th line
                        // other earning before tax 2
                        cb.SetTextMatrix(20, fLine17); cb.ShowText("2.");
                        cb.SetTextMatrix(30, fLine17); cb.ShowText(OtherEarn2Desc);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn2), 180, fLine17, 0);

                        //other earnings after tax 2
                        cb.SetTextMatrix(200, fLine17); cb.ShowText("2.");
                        cb.SetTextMatrix(210, fLine17); cb.ShowText(OtherEarn2Desc_AfterTax);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn2_AfterTax), 360, fLine17, 0);

                        //MEALS
                        cb.SetTextMatrix(370, fLine17); cb.ShowText("Meals:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", SBCashAdvance), 570, fLine17, 0);

                        // 17th line
                        //OTHER EARNING BEFORE TAX 3
                        cb.SetTextMatrix(20, fLine18); cb.ShowText("3.");
                        cb.SetTextMatrix(30, fLine18); cb.ShowText(OtherEarn3Desc);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn3), 180, fLine18, 0);

                        //other earning after tax 3
                        cb.SetTextMatrix(200, fLine18); cb.ShowText("3.");
                        cb.SetTextMatrix(210, fLine18); cb.ShowText(OtherEarn3Desc_AfterTax);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn3_AfterTax), 360, fLine18, 0);


                        //SSS LOAN
                        cb.SetTextMatrix(370, fLine18); cb.ShowText(OtherDed4Desc_AfterTax);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed4_AfterTax), 570, fLine18, 0);


                        // 18th line
                        //OTHER EARNING BEFORE TAX 4
                        cb.SetTextMatrix(20, fLine19); cb.ShowText("4.");
                        cb.SetTextMatrix(30, fLine19); cb.ShowText(OtherEarn4Desc);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn4), 180, fLine19, 0);

                        //HIRE PURCHASE
                        cb.SetTextMatrix(370, fLine19); cb.ShowText(OtherDed3Desc_AfterTax);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed3_AfterTax), 570, fLine19, 0);

                        // 19th  line
                        //OTHER EARNING BEFORE TAX 5
                        cb.SetTextMatrix(20, fLine20); cb.ShowText("5.");
                        cb.SetTextMatrix(30, fLine20); cb.ShowText(OtherEarn5Desc);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherEarn5), 180, fLine20, 0);

                        //Other Adjustment 1
                        cb.SetTextMatrix(370, fLine20); cb.ShowText(OtherDed5Desc_AfterTax);
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed5_AfterTax), 570, fLine20, 0);

                        ////STUDENT LOAN
                        //cb.SetTextMatrix(370, fLine20); cb.ShowText(OtherDed8Desc_AfterTax);
                        //cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", OtherDed8_AfterTax), 570, fLine20, 0);

                        // 20th line
                        cb.SetTextMatrix(20, fLine21); cb.ShowText("Bonus:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BonusUPH), 180, fLine21, 0);
                        cb.SetTextMatrix(200, fLine21); cb.ShowText("Retention Bonus:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BonusRetention), 360, fLine21, 0);
                        cb.SetTextMatrix(370, fLine21); cb.ShowText("Other Bonus:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BonusQuality), 570, fLine21, 0);

                        // 21st line
                        cb.SetTextMatrix(20, fLine22); cb.ShowText("Commission Bonus:"); // bonus_others in excel template
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BonusOthers), 180, fLine22, 0);
                        cb.SetTextMatrix(200, fLine22); cb.ShowText("Ops Bonus:"); // bonus_freefield1 in excel template
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BonusFreeField1), 360, fLine22, 0);
                        cb.SetTextMatrix(370, fLine22); cb.ShowText("Profit Sharing:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", BonusProfitSharing), 570, fLine22, 0);

                        // 22nd line
                        cb.SetColorFill(BaseColor.RED);
                        cb.SetTextMatrix(20, fLine23); cb.ShowText("YTD Figures");
                        cb.SetColorFill(BaseColor.BLACK);

                        // 23rd line
                        cb.SetTextMatrix(20, fLine24); cb.ShowText("Gross Pay:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDGrossPay), 180, fLine24, 0);
                        cb.SetTextMatrix(200, fLine24); cb.ShowText("Deductions:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDDeduction), 360, fLine24, 0);
                        cb.SetTextMatrix(370, fLine24); cb.ShowText("PAYE:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDTax), 570, fLine24, 0);

                        // 24th line
                        cb.SetTextMatrix(20, fLine25); cb.ShowText("Net Pay:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDIncome), 180, fLine25, 0);
                        cb.SetTextMatrix(200, fLine25); cb.ShowText("Bonus:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDBonus), 360, fLine25, 0);
                        cb.SetTextMatrix(370, fLine25); cb.ShowText("TIER 1:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDTier1_EE), 570, fLine25, 0);

                        // 25th line
                        cb.SetTextMatrix(20, fLine26); cb.ShowText("TIER 2 (Pension):");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDSSS), 180, fLine26, 0);
                        cb.SetTextMatrix(200, fLine26); cb.ShowText("TIER 3:");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, string.Format("{0:###,##0.#0}", YTDTotalMP2Contribution), 360, fLine26, 0);
                        //cb.SetTextMatrix(20, fLine26); cb.ShowText("");

                        // 26th line
                        cb.SetColorFill(BaseColor.BLACK);
                        cb.SetTextMatrix(20, fLine27); cb.ShowText("HR/Accounting Comment:");
                        cb.SetTextMatrix(20, fLine28); cb.ShowText(sPayslipNote);

                        if (dAbsentCount > 0)
                        {
                            if (HRNote.Length > 0)
                            {
                                cb.SetTextMatrix(20, fLine29); cb.ShowText("Note: \nYou should have received Php " + dAbsentValue + " if you do not have " +
                                    dAbsentCount + " number of absence(s).\n " +
                                    HRNote);
                            }
                            else
                            {
                                cb.SetTextMatrix(20, fLine29); cb.ShowText("Note: \nYou should have received Php " + dAbsentValue + " if you do not have " + dAbsentCount + " number of absence(s).");
                            }

                            // with absent count, adjust this text lower
                            cb.SetTextMatrix(20, fLine30); cb.ShowText("Received By:");
                        }
                        else
                        {
                            if (HRNote.Length > 0)
                            {
                                cb.SetTextMatrix(20, fLine29); cb.ShowText("Note: \n" + HRNote);

                                cb.SetTextMatrix(20, fLine30); cb.ShowText("Received By:");
                            }
                            else
                            {
                                // without absent count, adjust this text higher
                                cb.SetTextMatrix(20, fLine30); cb.ShowText("Received By:");
                            }
                        }

                        // 27th line
                        cb.SetTextMatrix(20, fLine33); cb.ShowText("Bank : ");
                        cb.SetTextMatrix(50, fLine33); cb.ShowText(BankName + " (" + BankBranch + ")");
                        cb.SetTextMatrix(370, fLine33); cb.ShowText("Account Number :");
                        cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, AccountNumber, 530, fLine33, 0);

                        cb.EndText();

                        Application.DoEvents();

                        PdfPTable table = new PdfPTable(3);
                        //actual width of table in points
                        table.TotalWidth = 580f;
                        //fix the absolute width of the table
                        table.LockedWidth = true;

                        //relative col widths in proportions - 1/3 and 2/3
                        float[] widths = new float[] { 2f, 1.68f, 2.32f };
                        table.SetWidths(widths);
                        table.HorizontalAlignment = 0;
                        //leave a gap before and after the table
                        table.SpacingBefore = 30f;

                        // header and employee information
                        PdfPCell cell = new PdfPCell(new Phrase(" "));
                        cell.Colspan = 3;
                        cell.Border = 0;
                        cell.HorizontalAlignment = 1;
                        table.AddCell(cell);
                        table.AddCell(cell);
                        table.AddCell(cell);
                        table.AddCell(cell);
                        table.AddCell(cell);
                        table.AddCell(cell);

                        // Gross Pay / Employer Share
                        PdfPCell cell7 = new PdfPCell(new Phrase(" "));
                        cell7.Colspan = 2;
                        cell7.HorizontalAlignment = 1;
                        cell7.MinimumHeight = 45f;
                        table.AddCell(cell7);

                        // Earnings / Deductions header
                        PdfPCell cell2 = new PdfPCell(new Phrase(" "));
                        cell2.Colspan = 3;
                        cell2.HorizontalAlignment = 1;
                        table.AddCell(cell2);
                        table.AddCell(cell2);

                        // Admin / Agent salary details
                        PdfPCell cell3 = new PdfPCell(new Phrase(" "));
                        cell3.Colspan = 2;
                        cell3.HorizontalAlignment = 1;
                        cell3.MinimumHeight = 165f;
                        table.AddCell(cell3);
                        table.AddCell(cell3);

                        // Bonuses
                        PdfPCell cell4 = new PdfPCell(new Phrase(" "));
                        cell4.Colspan = 3;
                        cell4.HorizontalAlignment = 1;
                        cell4.MinimumHeight = 30f;
                        table.AddCell(cell4);

                        // YTD Figures
                        PdfPCell cell6 = new PdfPCell(new Phrase(" "));
                        cell6.Colspan = 3;
                        cell6.HorizontalAlignment = 1;
                        cell6.MinimumHeight = 60f;
                        table.AddCell(cell6);

                        // HR/Accounting Comment
                        PdfPCell cell8 = new PdfPCell(new Phrase(" "));
                        cell8.Colspan = 3;
                        cell8.HorizontalAlignment = 1;
                        cell8.MinimumHeight = 105f;
                        table.AddCell(cell8);

                        doc.Add(table);
                        doc.Close();
                        wri.Close();

                        // generation completed
                        Tools.WriteLog("Payslip PDF file generated for " + EmployeeName + " (" + EmployeePIN + ")", txtLog);

                        // send email
                        Tools.WriteLog("Checking if Sending of Payslip PDF is enabled", txtLog);


                        if (chkSend.Checked == true)
                        {
                            // log - send email is enabled
                            Tools.WriteLog("Sending of Payslip PDF via email is selected", txtLog);

                            // get employee email
                            // log - get employee email address
                            Tools.WriteLog("Sending Payslip PDF email to " + EmployeeName + "(" + EmployeePIN + ")", txtLog);

                            EmployeeEmail = Tools.GetData("SELECT TOP 1 ISNULL(EmailAdd1,'') FROM dtaEmployees WHERE Employee_PIN = " +
                                EmployeePIN + " AND Emp_Status IN ('ACTIVE','MATERNITY LEAVE') AND ProcessIncluded = 1");

                            if (EmployeeEmail.Length > 0)
                            {
                                // log - display employee email address
                                Tools.WriteLog("Email found for " + EmployeeName + "(" + EmployeeEmail + ")", txtLog);

                                EmailSubject = CompanyName + " - " + EmployeeName + " Payslip for " + PayrollPeriodString + " period";


                                // get ATM account and card number by employee
                                string ATMAccountNumber = string.Empty, ATMCardNumber = string.Empty; GhCardNumber = string.Empty;
                                AppSQL.GetATMInformation_ByEmployeePIN(EmployeePIN, out ATMAccountNumber, out ATMCardNumber, out GhCardNumber, out BankName, out BankBranch);

                                if (ATMAccountNumber.Length > 0 && ATMCardNumber.Length > 0 && GhCardNumber.Length > 0)
                                {
                                    // with payroll account number
                                    EmailBody = "<p style='color:blue'>Please see below company payroll ATM account and card numbers.</p>";
                                    EmailBody += "<p style='color:blue'>EDS: <b>" + EmployeePIN + "</b><br/>";
                                    EmailBody += "Name: <b>" + EmployeeName + "</b><br/>";
                                    EmailBody += "Account Number: <b>" + ATMAccountNumber + "</b><br/>";
                                    EmailBody += "Card Number: <b>" + ATMCardNumber + "</b></p>";
                                    EmailBody += "GH Card Number: <b>" + GhCardNumber + "</b></p>";
                                    EmailBody += "<br/><br/>";
                                    // with payroll account number
                                }


                                EmailBody += "Disclaimer: Employees are given 30 days to file for dispute and HR has 2 business days to process it." +
                                    "<br/><br/>" +
                                    "This is a system generated email.  No response needed." +
                                    "<br/><br/>";

                                if (MailServer.Length > 0 && MailFrom.Length > 0)
                                //if (MailServer.Length > 0 && MailServerUserId.Length > 0 && MailServerUserPassword.Length > 0)
                                {
                                    // log - send payslip to employee email address
                                    Tools.WriteLog("Attempting to send Payslip PDF...", txtLog);

                                    Application.DoEvents();

                                    // send payslip
                                    // attach file
                                    bSendEmail = Tools.fncSendEmail_WithAttachment(MailServerUserId, EmployeeEmail, string.Empty,
                                        string.Empty, string.Empty, EmailSubject, EmailBody, PayslipFilenamePath, MailServer,
                                        MailServerUserId, MailServerUserPassword, MailServerPort, MailFrom, out errMessage);

                                    // update dtapayrollprocess
                                    if (bSendEmail)
                                    {
                                        // log - update payslip pdf path in payroll process table
                                        Tools.WriteLog("Payslip PDF email has been sent to " + EmployeeName + " (" + EmployeeEmail + ")", txtLog);

                                        // update dtapayrollprocess - email is sent along with the path
                                        sqlStr = "UPDATE dtaPayrollProcess SET " +
                                            "PDF_Payslip_Path = " + Tools.FormatSQLText(PayslipFilenamePath) + ", " +
                                            "Payslip_Sent = 1, " +
                                            "Payslip_Sent_DateTime = GETDATE() ";
                                        sqlStr += "WHERE Period1 = " + Tools.FormatSQLText(PayrollPeriod) + " " +
                                            "AND Employee_PIN = " + EmployeePIN;

                                        bUpdatePayrollTable = Tools.ExecNonQuery(sqlStr, out sqlErrMsg);
                                        if (bUpdatePayrollTable)
                                        {
                                            // log - payroll process table has been updated
                                            Tools.WriteLog("Payroll Process table has been updated", txtLog);
                                        }
                                    }
                                    else
                                    {
                                        // log - email not sent, display error
                                        Tools.WriteLog("Error occurred in sending mail: " + errMessage, txtLog);
                                    }
                                }
                                else
                                {
                                    // log - mail server information are required and cannot be blank
                                    Tools.WriteLog("Error occurred: Mail Server information are required and cannot be blank", txtLog);
                                }
                            }
                            else
                            {
                                // log - no email set for this employee
                                Tools.WriteLog("No email address found for " + EmployeeName + " (" + EmployeePIN + ")", txtLog);
                            }
                        }
                        else
                        {
                            // log - send payslip pdf to email not checked
                            Tools.WriteLog("Sending of Payslip PDF email is not enabled", txtLog);
                        }


                        //if (Project.ToUpper() == "ADMIN")
                        //{
                        //    if (File.Exists(PayslipFilenamePath))
                        //    {
                        //        File.Delete(PayslipFilenamePath);
                        //    }
                        //}

                        // clear variables
                        //enhance govt number
                        EmployeeName = EmployeePIN = PDFFileName = Project = TaxCode = Position = sssNO = phicNo = pagibigNo = tin = GhCardNumber = string.Empty;
                        DaysWorked = "0";
                        MonthlyRate = DailyRate = HourlyRate = BasicPay1 = BasicPay2 = HolidayPay2 = 0;
                        Tax = SSS_EE = PhilHealth_EE = Pagibig_EE = SSS_ER = PhilHealth_ER = Pagibig_ER = 0;
                        DaysAbsent = OT_Pay = NightDiffPay = COLA = DayOffPay = DayOffNDPay = 0;
                        DayOffOTPay = HolidayOTPay = HolidayNDPay = GrossPay = NetPay = TotalDeductions = ECC_ER = 0;
                        //enhance
                        BonusUPH = BonusQuality = BonusRetention = BonusAttendance = BonusTraining = SBCashAdvance = 0;

                        bSendEmail = bUpdatePayrollTable = false;
                        errMessage = EmailBody = EmailSubject = sqlStr = sqlErrMsg = string.Empty;

                        MPF_EE = MPF_ER = 0;


                        Application.DoEvents();
                    }
                    catch (Exception ex)
                    {
                        Tools.WriteLog("System Error: " + ex.ToString(), txtLog);
                    }
                }

                Tools.WriteLog("END of Payslip PDF Generator process", txtLog);
            }
            else
            {
                Tools.WriteLog("No records found.", txtLog);
            }
        }

        private void GetMailServerSettings(out string mailServer, out string mailServerUserId, out string mailServerUserPassword,
            out int mailServerPort, out string mailFrom)
        {
            string TempMailServerPort = "587";

            mailServer = mailServerUserId = mailServerUserPassword = mailFrom = string.Empty;
            mailServerPort = 587;

            try
            {
                if (System.Configuration.ConfigurationManager.AppSettings["MailServer"] != null)
                    mailServer = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["MailServer"]);

                if (System.Configuration.ConfigurationManager.AppSettings["MailServerUserId"] != null)
                    mailServerUserId = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["MailServerUserId"]);

                if (System.Configuration.ConfigurationManager.AppSettings["MailServerUserPassword"] != null)
                    mailServerUserPassword = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["MailServerUserPassword"]);

                if (System.Configuration.ConfigurationManager.AppSettings["MailServerPort"] != null)
                    TempMailServerPort = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["MailServerPort"]);

                if (System.Configuration.ConfigurationManager.AppSettings["MailFrom"] != null)
                    mailFrom = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["MailFrom"]);

                if (TempMailServerPort.Length > 0)
                {
                    mailServerPort = Convert.ToInt32(TempMailServerPort);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BaseFont f_cb = BaseFont.CreateFont("c:\\windows\\fonts\\calibrib.ttf", BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont f_cn = BaseFont.CreateFont("c:\\windows\\fonts\\calibri.ttf", BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            BaseFont f_cbold = BaseFont.CreateFont("c:\\windows\\fonts\\calibri.ttf", BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

            Document doc = new Document(iTextSharp.text.PageSize.LETTER, 10, 10, 42, 35);
            PdfWriter wri = PdfWriter.GetInstance(doc, new FileStream("Test.pdf", FileMode.Create));

            doc.Open();

            PdfPTable table = new PdfPTable(3);
            //actual width of table in points
            table.TotalWidth = 580f;
            //fix the absolute width of the table
            table.LockedWidth = true;

            //relative col widths in proportions - 1/3 and 2/3
            float[] widths = new float[] { 2f, 2f, 2f };
            table.SetWidths(widths);
            table.HorizontalAlignment = 0;
            //leave a gap before and after the table
            table.SpacingBefore = 20f;
            table.SpacingAfter = 30f;

            PdfPCell cell = new PdfPCell(new Phrase(" "));
            cell.Colspan = 3;
            cell.Border = 0;            
            cell.HorizontalAlignment = 1;
            table.AddCell(cell);
            table.AddCell(cell);
            table.AddCell(cell);
            table.AddCell(cell);

            PdfPCell cell2 = new PdfPCell(new Phrase(" "));
            cell2.Colspan = 2;
            cell2.HorizontalAlignment = 1;
            cell2.MinimumHeight = 500f;

            table.AddCell(cell2);
            table.AddCell(cell2);
            table.AddCell(cell2);

            doc.Add(table);

            doc.Close();
        }

        private void cboFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFilterBy.SelectedIndex == 0)
            {
                SetComboData_Employees();
            }
            else if (cboFilterBy.SelectedIndex == 1)
            {
                SetComboData_Departments();
            }
        }

        private void SetComboData_Employees()
        {
            DataTable dt = new DataTable();

            try
            {
                dt = AppSQL.GetEmployees(chkShowResigned.Checked);

                cboFilterValue.ValueMember = "Code";
                cboFilterValue.DisplayMember = "Description";

                dt = Tools.dtAddEmptyRow_Int(dt);

                cboFilterValue.DataSource = dt;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void SetComboData_Departments()
        {
            DataTable dt = new DataTable();

            try
            {
                dt = AppSQL.GetDepartments(chkShowResigned.Checked);

                cboFilterValue.ValueMember = "Code";
                cboFilterValue.DisplayMember = "Description";

                dt = Tools.dtAddEmptyRow(dt);

                cboFilterValue.DataSource = dt;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void GetEmployeeIncome(string employeePIN, string selectedPeriod, out double totalIncome, out double totalBonus, 
            out double totalMP2Contribution, out double totalSSSContribution, out double totalPhilHealthContribution,
            out double totalPagIbigContribution, out double totalGrossPay, out double totalDeductions, out double totalTax,
            out double totalSSS_ER, out double totalPhilHealth_ER, out double totalPagIbig_ER, out double totalMP2_ER,
            out double janNetPay, out double febNetPay, out double marNetPay, out double aprNetPay, out double mayNetPay, out double junNetPay,
            out double julNetPay, out double augNetPay, out double sepNetPay, out double octNetPay, out double novNetPay, out double decNetPay,
            out double periodCount, out double averageNetPay, out double totalTier1_EE)
        {
            DataTable dt = new DataTable();
            string Earning1 = string.Empty, Earning2 = string.Empty;
            double BonusUPH = 0, BonusQuality = 0, BonusAttendance = 0, BonusRetention = 0, BonusPAttendance = 0;
            double dNetPay = 0, Earning1Amount = 0, Earning2Amount = 0;
            double dMP2EE = 0, dMP2ER = 0;
            double dSSSER = 0, dSSSER_EC = 0, dPhilHealthER = 0, dPagIbigER = 0;
            double dSSSEE = 0, dPhilHealthEE = 0, dPagIbigEE = 0;
            double dMPF_EE = 0, dMPF_ER = 0;

            double dGrossPay = 0, dDeductions = 0, dTax = 0, dBonus = 0;
            string PayPeriod = string.Empty;

            double BonusOthers = 0;

            totalIncome = totalBonus = totalMP2Contribution = 0;
            totalSSSContribution = totalPhilHealthContribution = totalPagIbigContribution = 0;
            totalGrossPay = totalDeductions = totalTax = totalMP2_ER = 0;
            totalSSS_ER = totalPhilHealth_ER = totalPagIbig_ER = 0;

            totalTier1_EE = 0;

            // monthly net pay
            janNetPay = febNetPay = marNetPay = aprNetPay = mayNetPay = junNetPay = 0;
            julNetPay = augNetPay = sepNetPay = octNetPay = novNetPay = decNetPay = 0;
            periodCount = averageNetPay = 0;

            double totalYTDNetPay = 0;
            double dBonusAdjustment = 0;

            try
            {
                dt = AppSQL.GetEmployeeIncome_ByEmployeePIN(employeePIN, selectedPeriod);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!DBNull.Value.Equals(dr["Period1"])) PayPeriod = Convert.ToString(dr["Period1"]);
                    if (!DBNull.Value.Equals(dr["Net_Pay"])) dNetPay = Convert.ToDouble(Convert.ToString(dr["Net_Pay"]));
                    if (!DBNull.Value.Equals(dr["Gross_Pay"])) dGrossPay = Convert.ToDouble(Convert.ToString(dr["Gross_Pay"]));
                    if (!DBNull.Value.Equals(dr["With_Tax"])) dTax = Convert.ToDouble(Convert.ToString(dr["With_Tax"]));
                    if (!DBNull.Value.Equals(dr["Total_Ded"])) dDeductions = Convert.ToDouble(Convert.ToString(dr["Total_Ded"]));

                    if (!DBNull.Value.Equals(dr["Other_Earn1"])) dBonusAdjustment = Convert.ToDouble(Convert.ToString(dr["Other_Earn1"]));


                    totalBonus += dBonusAdjustment;

                    //if (!DBNull.Value.Equals(dr["Other_Earn_Desc4"])) Earning1 = Convert.ToString(dr["Other_Earn_Desc4"]);
                    //if (Earning1.Length > 0) Earning1 = Earning1.Trim();
                    //if (!DBNull.Value.Equals(dr["Other_Earn4"])) Earning1Amount = Convert.ToDouble(Convert.ToString(dr["Other_Earn4"]));
                    //if (!DBNull.Value.Equals(dr["Other_Earn_Desc4"])) Earning2 = Convert.ToString(dr["Other_Earn_Desc4"]);
                    //if (Earning2.Length > 0) Earning2 = Earning2.Trim();
                    //if (!DBNull.Value.Equals(dr["Other_Earn5"])) Earning2Amount = Convert.ToDouble(Convert.ToString(dr["Other_Earn5"]));

                    //// check for the bonus pay entry
                    //if ((Earning1.ToUpper() == "101 - BONUS PAY")
                    //    || (Earning1.ToUpper() == "101-BONUS PAY"))
                    //{
                    //    totalBonus += Earning1Amount;
                    //}
                    //else if ((Earning2.ToUpper() == "101 - BONUS PAY")
                    //    || (Earning2.ToUpper() == "101-BONUS PAY"))
                    //{
                    //    totalBonus += Earning2Amount;
                    //}

                    // add other bonuses
                    if (!DBNull.Value.Equals(dr["Bonus_UPH"])) BonusUPH = Convert.ToDouble(Convert.ToString(dr["Bonus_UPH"]));
                    if (!DBNull.Value.Equals(dr["Bonus_Quality"])) BonusQuality = Convert.ToDouble(Convert.ToString(dr["Bonus_Quality"]));
                    if (!DBNull.Value.Equals(dr["Bonus_Attendance"])) BonusAttendance = Convert.ToDouble(Convert.ToString(dr["Bonus_Attendance"]));
                    if (!DBNull.Value.Equals(dr["Bonus_PerfectAttendance"])) BonusPAttendance = Convert.ToDouble(Convert.ToString(dr["Bonus_PerfectAttendance"]));
                    if (!DBNull.Value.Equals(dr["Bonus_Retention"])) BonusRetention = Convert.ToDouble(Convert.ToString(dr["Bonus_Retention"]));
                    if (!DBNull.Value.Equals(dr["Bonus_Others"])) BonusOthers = Convert.ToDouble(Convert.ToString(dr["Bonus_Others"]));

                    dBonus = (BonusUPH + BonusQuality + BonusAttendance + BonusPAttendance + BonusRetention + BonusOthers);
                    totalBonus += dBonus;

                    //// for 2018 from January 1 - March 1, add totalbonus to gross pay
                    //// this is because it was not previously added to gross, and directly added to net pay
                    //int iYear = Convert.ToDateTime(PayPeriod).Year;
                    //int iMonth = Convert.ToDateTime(PayPeriod).Month;
                    //int iDay = Convert.ToDateTime(PayPeriod).Day;

                    //if (iYear == 2018 && iMonth == 3 && iDay == 1)
                    //{
                    //    dGrossPay += dBonus;
                    //}
                    //else if (iYear == 2018 && iMonth == 3 && iDay == 16)
                    //{
                    //    // if 16th of march, do nothing
                    //}
                    //else if (iYear == 2018 && iMonth <= 3)
                    //{
                    //    dGrossPay += dBonus;
                    //}

                    totalGrossPay += dGrossPay;
                    totalDeductions += dDeductions;
                    totalTax += dTax;
                    totalIncome += dNetPay;

                    // contributions SSS, PhilHealth and PagIbig
                    if (!DBNull.Value.Equals(dr["SSS_ER"])) dSSSER = Convert.ToDouble(Convert.ToString(dr["SSS_ER"]));
                    if (!DBNull.Value.Equals(dr["MPF_ER"])) dMPF_ER = Convert.ToDouble(Convert.ToString(dr["MPF_ER"]));
                    if (!DBNull.Value.Equals(dr["ECC_ER"])) dSSSER_EC = Convert.ToDouble(Convert.ToString(dr["ECC_ER"]));
                    if (!DBNull.Value.Equals(dr["PhilHealth_ER"])) dPhilHealthER = Convert.ToDouble(Convert.ToString(dr["PhilHealth_ER"]));
                    if (!DBNull.Value.Equals(dr["PagIbig_ER"])) dPagIbigER = Convert.ToDouble(Convert.ToString(dr["PagIbig_ER"]));

                    if (!DBNull.Value.Equals(dr["SSS_EE"])) dSSSEE = Convert.ToDouble(Convert.ToString(dr["SSS_EE"]));
                    if (!DBNull.Value.Equals(dr["MPF_EE"])) dMPF_EE = Convert.ToDouble(Convert.ToString(dr["MPF_EE"]));
                    if (!DBNull.Value.Equals(dr["PhilHealth_EE"])) dPhilHealthEE = Convert.ToDouble(Convert.ToString(dr["PhilHealth_EE"]));
                    if (!DBNull.Value.Equals(dr["PagIbig_ER"])) dPagIbigEE = Convert.ToDouble(Convert.ToString(dr["PagIbig_ER"]));

                    totalSSSContribution += (dSSSEE + dMPF_EE) - ((dSSSEE + dMPF_EE) * 0.0909);
                    totalPhilHealthContribution += dPhilHealthEE;
                    totalPagIbigContribution += dPagIbigEE;

                    totalSSS_ER += (dSSSER + dSSSER_EC + dMPF_ER) + ((dSSSEE + dMPF_EE) * 0.0909);
                    totalPhilHealth_ER += dPhilHealthER;
                    totalPagIbig_ER += dPagIbigER;

                    // sss = tier 1
                    // capture the tier 1 ee share (which was added to tier1 er share)
                    totalTier1_EE += ((dSSSEE + dMPF_EE) * 0.0909);

                    // get monthly net pay
                    //if (iMonth == 1) janNetPay += dNetPay;
                    //else if (iMonth == 2) febNetPay += dNetPay;
                    //else if (iMonth == 3) marNetPay += dNetPay;
                    //else if (iMonth == 4) aprNetPay += dNetPay;
                    //else if (iMonth == 5) mayNetPay += dNetPay;
                    //else if (iMonth == 6) junNetPay += dNetPay;
                    //else if (iMonth == 7) julNetPay += dNetPay;
                    //else if (iMonth == 8) augNetPay += dNetPay;
                    //else if (iMonth == 9) sepNetPay += dNetPay;
                    //else if (iMonth == 10) octNetPay += dNetPay;
                    //else if (iMonth == 11) novNetPay += dNetPay;
                    //else decNetPay += dNetPay;

                    // get total net pay
                    totalYTDNetPay += dNetPay;

                    // clear variables
                    dNetPay = Earning1Amount = Earning2Amount = 0;
                    dMP2EE = dMP2ER = 0;
                    Earning1 = Earning2 = string.Empty;
                    BonusUPH = BonusQuality = BonusAttendance = BonusPAttendance = BonusRetention = BonusOthers = 0;
                    dSSSER = dSSSER_EC = dSSSEE = dPhilHealthER = dPhilHealthEE = dPagIbigER = dPagIbigEE = 0;
                    dGrossPay = dDeductions = dTax = dBonus = 0;
                    dMPF_EE = dMPF_ER = 0;
                }

                // get mp2 contributions
                AppSQL.GetEmployeeMP2Contribution_ByEmployeePIN(employeePIN, selectedPeriod, out totalMP2Contribution, out totalMP2_ER);

                //// get total period
                //periodCount = (double)dt.Rows.Count;
                //if (periodCount > 0)
                //    averageNetPay = totalYTDNetPay / periodCount;

                //// get YTD Gross Pay
                //totalGrossPay = AppSQL.GetEmployeeIncome_ByEmployeePIN_YTDGross(employeePIN);

                //// get YTD bonus
                //totalBonus = AppSQL.GetEmployeeIncome_ByEmployeePIN_YTDBonus(employeePIN);


                // get other ytd figures
                // from GetEmployeeIncome_ByEmployeePIN_GHANA
                DataTable dtYTDData = new DataTable();
                DataTable dtYTDDataTier = new DataTable();
                DataTable dtYTDDataEmpTier1 = new DataTable();
                double dBasicPay_YTD = 0, dBonus_YTD = 0, dAllowance_YTD = 0, dSSNIT_EE_YTD = 0, dNetPay_YTD = 0, dPAYE_YTD = 0;
                double dTier1_YTD = 0, dTier2_YTD = 0, dTier1_YTD_EE = 0;

                dtYTDData = AppSQL.GetEmployeeIncome_ByEmployeePIN_GHANA(employeePIN);
                foreach (DataRow dr in dtYTDData.Rows)
                {
                    if (!DBNull.Value.Equals(dr["Basic Pay"])) dBasicPay_YTD = Convert.ToDouble(Convert.ToString(dr["Basic Pay"]));
                    if (!DBNull.Value.Equals(dr["Bonus"])) dBonus_YTD = Convert.ToDouble(Convert.ToString(dr["Bonus"]));
                    if (!DBNull.Value.Equals(dr["Allowance"])) dAllowance_YTD = Convert.ToDouble(Convert.ToString(dr["Allowance"]));
                    if (!DBNull.Value.Equals(dr["SSNIT_EE"])) dSSNIT_EE_YTD = Convert.ToDouble(Convert.ToString(dr["SSNIT_EE"]));
                    if (!DBNull.Value.Equals(dr["NetPay"])) dNetPay_YTD = Convert.ToDouble(Convert.ToString(dr["NetPay"]));
                    if (!DBNull.Value.Equals(dr["Paye"])) dPAYE_YTD = Convert.ToDouble(Convert.ToString(dr["Paye"]));

                    totalGrossPay += (dBasicPay_YTD + dBonus_YTD + dAllowance_YTD);
                    totalDeductions += (dSSNIT_EE_YTD + dPAYE_YTD);

                    dBasicPay_YTD = dBonus_YTD = dAllowance_YTD = dSSNIT_EE_YTD = dNetPay_YTD = dPAYE_YTD = 0;
                }


                // get Tier 1 ytd
                // from GetEmployeeTier1Data_ByEmployeePIN_GHANA
                dtYTDDataEmpTier1 = AppSQL.GetEmployeeTier1Data_ByEmployeePIN_GHANA(employeePIN);
                foreach (DataRow dr in dtYTDDataEmpTier1.Rows)
                {
                    if (!DBNull.Value.Equals(dr["Total Sum of Tier1 EE"])) dTier1_YTD_EE = Convert.ToDouble(Convert.ToString(dr["Total Sum of Tier1 EE"]));

                    totalTier1_EE += dTier1_YTD_EE;

                    totalDeductions += dTier1_YTD_EE;

                    dTier1_YTD_EE = 0;
                }

                // get Tier 2 ytd
                // from GetEmployeeTierData_ByEmployeePIN_GHANA
                dtYTDDataTier = AppSQL.GetEmployeeTierData_ByEmployeePIN_GHANA(employeePIN);
                foreach (DataRow dr in dtYTDDataTier.Rows)
                {
                    if (!DBNull.Value.Equals(dr["T1"])) dTier1_YTD = Convert.ToDouble(Convert.ToString(dr["T1"]));
                    if (!DBNull.Value.Equals(dr["T2"])) dTier2_YTD = Convert.ToDouble(Convert.ToString(dr["T2"]));

                    totalSSS_ER += dTier1_YTD;
                    totalSSSContribution += dTier2_YTD;

                    totalDeductions += dTier2_YTD;

                    dTier1_YTD = dTier2_YTD = 0;
                }


                double dTier3_EE_YTD = 0, dTier3_ER_YTD = 0;

                // get Tier 3 ytd
                // from GetEmployeeTier3Data_ByEmployeePIN_GHANA
                dtYTDDataTier = AppSQL.GetEmployeeTier3Data_ByEmployeePIN_GHANA(employeePIN);
                foreach (DataRow dr in dtYTDDataTier.Rows)
                {
                    if (!DBNull.Value.Equals(dr["Tier3 ee"])) dTier3_EE_YTD = Convert.ToDouble(Convert.ToString(dr["Tier3 ee"]));
                    if (!DBNull.Value.Equals(dr["Tier3 er"])) dTier3_ER_YTD = Convert.ToDouble(Convert.ToString(dr["Tier3 er"]));

                    totalMP2Contribution += dTier3_EE_YTD;
                    totalMP2_ER += dTier3_ER_YTD;

                    totalDeductions += dTier3_EE_YTD;

                    dTier3_EE_YTD = dTier3_ER_YTD = 0;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                dt.Dispose();
            }
        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkSend_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkForceResendEmail_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkShowResigned_CheckedChanged(object sender, EventArgs e)
        {
            if (cboFilterBy.SelectedIndex == 0)
            {
                SetComboData_Employees();
            }
            else if (cboFilterBy.SelectedIndex == 1)
            {
                SetComboData_Departments();
            }
        }
    }
}
