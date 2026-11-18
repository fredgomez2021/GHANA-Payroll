using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

public class AppSQL
{
    public static string sql = string.Empty, errmsg = string.Empty;
    public static string sql2 = string.Empty, errmsg2 = string.Empty;

    public static DataTable GetEmployees(bool showResigned)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT Employee_PIN AS [Code], Employee_Name AS [Description] ";
            sql += "FROM dtaEmployees ";
            sql += "WHERE 1=1 ";

            if (!showResigned)
                sql += "AND Emp_Status = 'ACTIVE' ";

            sql += "ORDER BY Employee_Name";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable GetDepartments(bool showResigned)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT Code, Description ";
            sql += "FROM dtaCodeTables ";
            sql += "WHERE Code_Category = 'Primary_Task_ID' ";

            sql += "AND Code IN (SELECT DISTINCT Primary_Task_ID FROM dtaEmployees " +
                "WHERE 1=1 ";

            if (!showResigned)
                sql += "AND Emp_Status = 'ACTIVE' ";

            sql += ") ";
            sql += "AND Code IS NOT NULL ";
            sql += "ORDER BY Description";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable Payroll_GetPayrollDetails_ByEmployee(string payrollPeriod, string employeePIN, bool resendOption)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT * ";
            sql += "FROM dtaPayrollProcess ";
            sql += "WHERE Period1 = " + Tools.FormatSQLText(payrollPeriod) + " ";

            if (Convert.ToInt32(employeePIN) > 0)
                sql += "AND Employee_PIN = " + Tools.FormatSQLText(employeePIN) + " ";

            // if already sent, do not send anymore
            if (resendOption == false)
            {
                sql += "AND ISNULL(Payslip_Sent,0) = 0 ";
            }

            //sql += "AND Project = 'ADMIN' ";

            sql += "ORDER BY Employee_PIN";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable Payroll_GetPayrollDetails_ByDepartment(string payrollPeriod, string primaryTaskId, bool resendOption)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT * ";
            sql += "FROM dtaPayrollProcess ";
            sql += "WHERE Period1 = " + Tools.FormatSQLText(payrollPeriod) + " " +
                "AND Project = " + Tools.FormatSQLText(primaryTaskId) + " ";

            // if already sent, do not send anymore
            if (resendOption == false)
            {
                sql += "AND ISNULL(Payslip_Sent,0) = 0 ";
            }

            sql += "ORDER BY Employee_PIN";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable GetEmployeeIncome_ByEmployeePIN(string employeePIN, string selectedPeriod)
    {
        DataTable dt = new DataTable();
        int SelectedPeriodYear = 0;

        try
        {
            SelectedPeriodYear = Convert.ToDateTime(selectedPeriod).Year;

            sql = "SELECT * ";
            sql += "FROM [dtaPayrollProcess] ";
            sql += "WHERE YEAR([Period1]) = " + SelectedPeriodYear + " " +
                "AND [Period1] <= " + Tools.FormatSQLText(selectedPeriod) + " " +
                "AND [Employee_PIN] = " + employeePIN + " ";
            sql += "ORDER BY [Period1]";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable GetEmployeeIncome_ByEmployeePIN_GHANA(string employeePIN)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT * ";
            sql += "FROM [tempYTDData] ";
            sql += "WHERE [EDS] = " + employeePIN + " ";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable GetEmployeeTierData_ByEmployeePIN_GHANA(string employeePIN)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT * ";
            sql += "FROM [tempYTDData_Tier] ";
            sql += "WHERE [EDS] = " + employeePIN + " ";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable GetEmployeeTier1Data_ByEmployeePIN_GHANA(string employeePIN)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT * ";
            sql += "FROM [tempYTDData_EmpTier1] ";
            sql += "WHERE [EDS] = " + employeePIN + " ";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static DataTable GetEmployeeTier3Data_ByEmployeePIN_GHANA(string employeePIN)
    {
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT * ";
            sql += "FROM [tempYTDData_Tier3] ";
            sql += "WHERE [EDS] = " + employeePIN + " ";

            dt = Tools.GetRecord(sql, out errmsg);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }

        return dt;
    }

    public static double GetEmployeeIncome_ByEmployeePIN_YTDGross(string employeePIN)
    {
        double dTotal = 0;
        DataRow dr = null;

        try
        {
            sql = "SELECT TOP 1 * ";
            sql += "FROM [temp_YTD_Gross] ";
            sql += "WHERE [EDS] = " + employeePIN + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["Total_Gross"])) dTotal = Convert.ToDouble(Convert.ToString(dr["Total_Gross"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;
            GC.Collect();
        }

        return dTotal;
    }

    public static double GetEmployeeIncome_ByEmployeePIN_YTDBonus(string employeePIN)
    {
        double dTotal = 0;
        DataRow dr = null;

        try
        {
            sql = "SELECT TOP 1 * ";
            sql += "FROM [temp_YTD_Bonus] ";
            sql += "WHERE [EDS] = " + employeePIN + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["Total_Bonus"])) dTotal = Convert.ToDouble(Convert.ToString(dr["Total_Bonus"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;
            GC.Collect();
        }

        return dTotal;
    }

    #region LEAVES
    //for leaves
    //public static void GetEmployeeLeaves_ByEmployeePIN(out double VL, out double SL, out double CL, out double EL, string employeePIN)
    //{
    //    DataRow dr2 = null;
    //    VL = SL = CL = EL = 0;
    //    DataTable dt = new DataTable();
    //    try
    //    {
    //        sql = "SELECT EmployeePIN,ReasonCode, SUM(Entitlement)Entitlement from [ES_ESS].[dbo].[LV_EmployeeEntitlement] where EmployeePIN = '" + employeePIN + "' GROUP BY EmployeePIN,ReasonCode";

    //        dr2 = Tools.GetRow(sql, out errmsg);
    //        if (dr2 != null)
    //        {

    //            if (!DBNull.Value.Equals(dr2["Entitlement"])) VL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
    //            if (!DBNull.Value.Equals(dr2["Entitlement"])) SL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
    //            if (!DBNull.Value.Equals(dr2["Entitlement"])) EL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
    //            if (!DBNull.Value.Equals(dr2["Entitlement"])) CL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ex.ToString();
    //    }
    //    finally
    //    {
    //        dr2 = null;
    //    }
    //}
    //end for leaves

    public static void GetEmployeeLeaves_ByEmployeePIN_VL(out double VL, string employeePIN)
    {
        DataRow dr2 = null;
        VL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(Entitlement)Entitlement from [ES_ESS].[dbo].[LV_EmployeeEntitlement] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'VL'" +
                "GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["Entitlement"])) VL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    public static void GetEmployeeLeaves_ByEmployeePIN_SL(out double SL,string employeePIN)
    {
        DataRow dr2 = null;
       SL= 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(Entitlement)Entitlement from [ES_ESS].[dbo].[LV_EmployeeEntitlement] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'SL'" +
                "GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["Entitlement"])) SL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    public static void GetEmployeeLeaves_ByEmployeePIN_CL(out double CL, string employeePIN)
    {
        DataRow dr2 = null;
        CL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(Entitlement)Entitlement from [ES_ESS].[dbo].[LV_EmployeeEntitlement] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'CL'" +
                "GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["Entitlement"])) CL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    public static void GetEmployeeLeaves_ByEmployeePIN_EL(out double EL, string employeePIN)
    {
        DataRow dr2 = null;
        EL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(Entitlement)Entitlement from [ES_ESS].[dbo].[LV_EmployeeEntitlement] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'EL'" +
                "GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["Entitlement"])) EL = Convert.ToDouble(Convert.ToString(dr2["Entitlement"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }

    public static void GetEmployeeLeaves_ByEmployeePIN_usedVL(out double usedVL, string employeePIN)
    {
        DataRow dr2 = null;
       usedVL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(DayCount)DayCount from [ES_ESS].[dbo].[LV_EmployeeLeave] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'VL' AND LeaveStatus = 'APPROVED' GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["DayCount"])) usedVL = Convert.ToDouble(Convert.ToString(dr2["DayCount"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    public static void GetEmployeeLeaves_ByEmployeePIN_usedSL(out double usedSL, string employeePIN)
    {
        DataRow dr2 = null;
        usedSL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(DayCount)DayCount from [ES_ESS].[dbo].[LV_EmployeeLeave] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'SL' AND LeaveStatus = 'APPROVED' GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["DayCount"])) usedSL = Convert.ToDouble(Convert.ToString(dr2["DayCount"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    public static void GetEmployeeLeaves_ByEmployeePIN_usedCL(out double usedCL, string employeePIN)
    {
        DataRow dr2 = null;
        usedCL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(DayCount)DayCount from [ES_ESS].[dbo].[LV_EmployeeLeave] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'CL' AND LeaveStatus = 'APPROVED' GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["DayCount"])) usedCL = Convert.ToDouble(Convert.ToString(dr2["DayCount"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    public static void GetEmployeeLeaves_ByEmployeePIN_usedEL(out double usedEL, string employeePIN)
    {
        DataRow dr2 = null;
        usedEL = 0;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT EmployeePIN,ReasonCode, SUM(DayCount)DayCount from [ES_ESS].[dbo].[LV_EmployeeLeave] where EmployeePIN = '" + employeePIN + "' AND ReasonCode = 'EL' AND LeaveStatus = 'APPROVED' GROUP BY EmployeePIN,ReasonCode";

            dr2 = Tools.GetRow(sql, out errmsg);
            if (dr2 != null)
            {
                if (!DBNull.Value.Equals(dr2["DayCount"])) usedEL = Convert.ToDouble(Convert.ToString(dr2["DayCount"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr2 = null;
        }
    }
    #endregion


    public static string GeneratePayslipPassword(string employeePIN, string selectedPeriod)
    {
        DataRow dr = null;
        string ReturnString = string.Empty;

        try
        {
            // password heirarchy
            // 1. last 6 digits of ATM
            // 2. email address (all small caps)
            // 3. date hired (mmddyyyy)
            // 4. employee pin

            sql = "SELECT ISNULL(ATMNumber,'') ATMNumber ";
            sql += "FROM dtaPayrollProcess ";
            sql += "WHERE Employee_PIN = " + employeePIN + " " +
                "AND Period1 = " + Tools.FormatSQLText(selectedPeriod) + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["ATMNumber"])) ReturnString = Convert.ToString(dr["ATMNumber"]);
                if (ReturnString.Length > 6)
                    ReturnString = ReturnString.Substring(ReturnString.Length - 6, 6);
            }

            if (ReturnString.Length == 0)
            {
                string Email = string.Empty, DateHired = string.Empty;

                // check email and date hired from dtaemployees
                sql = "SELECT TOP 1 Employee_PIN, ISNULL(EmailAdd1,'') Email, ISNULL(Date_Hired,'') Date_Hired ";
                sql += "FROM dtaEmployees ";
                sql += "WHERE Employee_PIN = " + employeePIN + " " +
                    "AND ProcessIncluded = 1 " +
                    "AND Emp_Status = 'ACTIVE' ";
                sql += "ORDER BY Date_Hired DESC";

                dr = Tools.GetRow(sql, out errmsg);
                if (dr != null)
                {
                    if (!DBNull.Value.Equals(dr["Email"])) Email = Convert.ToString(dr["Email"]);
                    if (!DBNull.Value.Equals(dr["Date_Hired"])) DateHired = Convert.ToDateTime(Convert.ToString(dr["Date_Hired"])).ToString("MMddyyyy");

                    if (Email.Length > 0)
                    {
                        ReturnString = Email.ToLower();
                    }
                    else if (DateHired.Length > 0)
                    {
                        ReturnString = DateHired;
                    }
                    else
                    {
                        ReturnString = employeePIN;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;

            GC.Collect();
        }

        return ReturnString;
    }

    public static void GetEmployeeMP2Contribution_ByEmployeePIN(string employeePIN, string selectedPeriod, out double MP2_EE_Total, out double MP2_ER_Total)
    {
        DataRow dr = null;

        MP2_EE_Total = MP2_ER_Total = 0;

        try
        {
            sql = "SELECT SUM(ISNULL(MP2_EE,0)) AS MP2_EE_TOTAL, SUM(ISNULL(MP2_ER,0)) AS MP2_ER_TOTAL ";
            sql += "FROM [dtaPayrollProcess] ";
            sql += "WHERE [Period1] <= " + Tools.FormatSQLText(selectedPeriod) + " " +
                "AND [Employee_PIN] = " + employeePIN + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["MP2_EE_TOTAL"])) MP2_EE_Total = Convert.ToDouble(Convert.ToString(dr["MP2_EE_TOTAL"]));
                if (!DBNull.Value.Equals(dr["MP2_ER_TOTAL"])) MP2_ER_Total = Convert.ToDouble(Convert.ToString(dr["MP2_ER_TOTAL"]));
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;
        }
    }

    public static string GetPayslipNote_ByEmployeePIN(string employeePIN, string selectedPeriod)
    {
        string ReturnString = string.Empty;
        DataRow dr = null;

        try
        {
            sql = "SELECT TOP 1 * ";
            sql += "FROM [dtaOther_Earn_Ded] ";
            sql += "WHERE [Payroll_Period] = " + Tools.FormatSQLText(selectedPeriod) + " " +
                "AND [Employee_PIN] = " + employeePIN + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["Payslip_Note"])) ReturnString = Convert.ToString(dr["Payslip_Note"]);
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;
        }

        return ReturnString;
    }

    public static bool IsEmployeeWithAbsent_ByEmployeePIN(string employeePIN, string selectedPeriod, double rateHour, double rateMonthly,
        out double AbsentCount, out double AbsentValue)
    {
        bool ReturnValue = false;
        double MonthlyRateDivisorValue = 21.74;
        double DailyRate = 0;
        DataRow dr = null;

        AbsentCount = AbsentValue = 0;

        try
        {
            if (rateMonthly > 0)
            {
                DailyRate = rateMonthly / MonthlyRateDivisorValue;
            }
            else
            {
                DailyRate = rateHour * 8;
            }

            sql = "SELECT TOP 1 * ";
            sql += "FROM [dtaBonusesDetails] ";
            sql += "WHERE [Period1] = " + Tools.FormatSQLText(selectedPeriod) + " " +
                "AND [Employee_PIN] = " + employeePIN + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["Absent_Count"])) AbsentCount = Convert.ToDouble(Convert.ToString(dr["Absent_Count"]));
                if (AbsentCount > 0)
                {
                    ReturnValue = true;

                    // compute for absent amount
                    AbsentValue = AbsentCount * DailyRate;
                }
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;
        }

        return ReturnValue;
    }

    public static bool GetATMInformation_ByEmployeePIN(string employeePIN, out string accountNumber, out string cardNumber, out string ghcardNumber, out string bankName, out string bankBranch)
    {
        bool ReturnValue = false;
        DataRow dr = null;

        accountNumber = cardNumber = ghcardNumber = bankName = bankBranch = string.Empty;

        try
        {
            sql = "SELECT TOP 1 ATM_Number, ATMCardNumber, GhCardNumber, BankName, BankBranch ";
            sql += "FROM [dtaEmployees] ";
            sql += "WHERE [Employee_PIN] = " + Tools.FormatSQLText(employeePIN) + " AND ISNULL(ProcessIncluded,0) = 1 ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null)
            {
                if (!DBNull.Value.Equals(dr["ATM_Number"])) accountNumber = Convert.ToString(dr["ATM_Number"]);
                if (!DBNull.Value.Equals(dr["ATMCardNumber"])) cardNumber = Convert.ToString(dr["ATMCardNumber"]);
                if (!DBNull.Value.Equals(dr["GhCardNumber"])) ghcardNumber = Convert.ToString(dr["GhCardNumber"]);
                if (!DBNull.Value.Equals(dr["BankName"])) bankName = Convert.ToString(dr["BankName"]);
                if (!DBNull.Value.Equals(dr["BankBranch"])) bankBranch = Convert.ToString(dr["BankBranch"]);

                ReturnValue = true;
            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            dr = null;
            GC.Collect();
        }

        return ReturnValue;
    }

    /// <summary>
    /// Leave balance (entitlement - used, floored at 0) for the new payslip
    /// format. leaveType: VACATION (VL), SICK (SL), EXTRA (EL), CHARITABLE (CL).
    /// </summary>
    public static double GetLeaveBalance_ByEmployeePIN(string employeePIN, string leaveType)
    {
        double dEntitlement = 0, dUsed = 0, dBalance = 0;

        try
        {
            switch (leaveType.ToUpper())
            {
                case "SICK":
                    GetEmployeeLeaves_ByEmployeePIN_SL(out dEntitlement, employeePIN);
                    GetEmployeeLeaves_ByEmployeePIN_usedSL(out dUsed, employeePIN);
                    break;
                case "VACATION":
                    GetEmployeeLeaves_ByEmployeePIN_VL(out dEntitlement, employeePIN);
                    GetEmployeeLeaves_ByEmployeePIN_usedVL(out dUsed, employeePIN);
                    break;
                case "EXTRA":
                    GetEmployeeLeaves_ByEmployeePIN_EL(out dEntitlement, employeePIN);
                    GetEmployeeLeaves_ByEmployeePIN_usedEL(out dUsed, employeePIN);
                    break;
                case "CHARITABLE":
                    GetEmployeeLeaves_ByEmployeePIN_CL(out dEntitlement, employeePIN);
                    GetEmployeeLeaves_ByEmployeePIN_usedCL(out dUsed, employeePIN);
                    break;
            }

            dBalance = dEntitlement - dUsed;
            if (dBalance < 0)
                dBalance = 0;
        }
        catch (Exception ex)
        {
            ex.ToString();
        }

        return dBalance;
    }

    /// <summary>
    /// dtaEmployees.Date_Hired for the new payslip format (null if not set).
    /// </summary>
    public static DateTime? GetDateHired_ByEmployeePIN(string employeePIN)
    {
        DataRow dr = null;

        try
        {
            sql = "SELECT TOP 1 Date_Hired FROM [dtaEmployees] ";
            sql += "WHERE [Employee_PIN] = " + Tools.FormatSQLText(employeePIN) + " ";

            dr = Tools.GetRow(sql, out errmsg);
            if (dr != null && !DBNull.Value.Equals(dr["Date_Hired"]))
                return Convert.ToDateTime(dr["Date_Hired"]);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }

        return null;
    }

    /// <summary>True when ES_ESS has any leave entitlement rows for this employee.</summary>
    public static bool HasLeaveEntitlement_ByEmployeePIN(string employeePIN)
    {
        try
        {
            sql = "SELECT COUNT(*) AS N FROM [ES_ESS].[dbo].[LV_EmployeeEntitlement] WHERE EmployeePIN = " + Tools.FormatSQLText(employeePIN);
            DataRow dr = Tools.GetRow(sql, out errmsg);
            return dr != null && !DBNull.Value.Equals(dr["N"]) && Convert.ToInt32(dr["N"]) > 0;
        }
        catch (Exception ex)
        {
            ex.ToString();
        }
        return false;
    }
}
