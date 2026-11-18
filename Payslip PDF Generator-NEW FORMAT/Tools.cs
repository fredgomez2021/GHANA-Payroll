using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using System.Net.Mail;
using System.Linq;

public class Tools
{
    public static DataTable GetRecord(string SQL, out string errmsg)
    {
        errmsg = string.Empty;
        DataTable dt = new DataTable();
        SqlConnection con = null;
        SqlDataAdapter sda = null;

        try
        {
            con = new SqlConnection(Connection.GetConnectionString());
            con.Open();
            sda = new SqlDataAdapter(SQL, con);
            sda.Fill(dt);
        }
        catch (Exception ex)
        {
            errmsg = ex.ToString();
        }
        finally
        {
            if (con != null) { con.Close(); con.Dispose(); }
            if (sda != null) { sda.Dispose(); }
        }
        return dt;
    }

    public static DataTable GetRecord_ESS(string SQL, out string errmsg)
    {
        errmsg = string.Empty;
        DataTable dt = new DataTable();
        SqlConnection con = null;
        SqlDataAdapter sda = null;

        try
        {
            con = new SqlConnection(Connection.GetConnectionString_ESS());
            con.Open();
            sda = new SqlDataAdapter(SQL, con);
            sda.Fill(dt);
        }
        catch (Exception ex)
        {
            errmsg = ex.ToString();
        }
        finally
        {
            if (con != null) { con.Close(); con.Dispose(); }
            if (sda != null) { sda.Dispose(); }
        }
        return dt;
    }

    public static DataSet GetDataSet(string SQL, out string errmsg)
    {
        errmsg = string.Empty;
        DataSet ds = new DataSet();
        SqlConnection con = null;
        SqlDataAdapter sda = null;
        try
        {
            con = new SqlConnection(Connection.GetConnectionString());
            con.Open();
            sda = new SqlDataAdapter(SQL, con);
            sda.Fill(ds);
        }
        catch (Exception ex)
        {
            errmsg = ex.ToString();
        }
        finally
        {
            if (con != null) { con.Close(); con.Dispose(); }
            if (sda != null) { sda.Dispose(); }

        }
        return ds;
    }

    public static DataSet GetDataSet_ESS(string SQL, out string errmsg)
    {
        errmsg = string.Empty;
        DataSet ds = new DataSet();
        SqlConnection con = null;
        SqlDataAdapter sda = null;
        try
        {
            con = new SqlConnection(Connection.GetConnectionString_ESS());
            con.Open();
            sda = new SqlDataAdapter(SQL, con);
            sda.Fill(ds);
        }
        catch (Exception ex)
        {
            errmsg = ex.ToString();
        }
        finally
        {
            if (con != null) { con.Close(); con.Dispose(); }
            if (sda != null) { sda.Dispose(); }

        }
        return ds;
    }

    public static void fncAddCommandText(ref SqlCommand objCmd, string sSPName)
    {
        objCmd.CommandText = sSPName;
        objCmd.Parameters.Clear();
    }

    public static void fncAddParameter(ref SqlCommand objCmd, string parameterName, SqlDbType sqlDBType, int size, object value)
    {
        SqlParameter myParam = new SqlParameter(parameterName, sqlDBType, size);
        myParam.Value = value;
        objCmd.Parameters.Add(myParam);
    }

    public static SqlCommand fncCreateCommand(string sSPName)
    {
        SqlConnection objCon = new SqlConnection(Connection.GetConnectionString());
        SqlCommand objCmd = new SqlCommand(sSPName, objCon);
        objCmd.CommandType = CommandType.StoredProcedure;
        return objCmd;
    }

    public static SqlCommand fncCreateCommandWithTxn(ref SqlConnection objCon, ref SqlTransaction objTrans)
    {
        objCon = new SqlConnection(Connection.GetConnectionString());
        objCon.Open();
        SqlCommand objCmd = new SqlCommand();
        objCmd.Connection = objCon;
        objCmd.CommandType = CommandType.StoredProcedure;
        objTrans = objCon.BeginTransaction();
        objCmd.Transaction = objTrans;
        return objCmd;
    }

    public static SqlCommand fncCreateTextCommandWithTxn(ref SqlConnection objCon, ref SqlTransaction objTrans)
    {
        objCon = new SqlConnection(Connection.GetConnectionString());
        objCon.Open();
        SqlCommand objCmd = new SqlCommand();
        objCmd.Connection = objCon;
        objCmd.CommandType = CommandType.Text;
        objTrans = objCon.BeginTransaction();
        objCmd.Transaction = objTrans;
        return objCmd;
    }

    public static bool fncExecuteNonQueryWTxn(ref SqlCommand objCmd, out string errmsg)
    {
        bool fncExecuteNonQueryWTxn;
        errmsg = string.Empty;

        try
        {
            objCmd.ExecuteNonQuery();
            fncExecuteNonQueryWTxn = true;
        }
        catch (Exception exception1)
        {
            Exception ex = exception1;
            errmsg += " " + fncReplaceErrString(exception1.Message);
            fncExecuteNonQueryWTxn = false;
        }
        return fncExecuteNonQueryWTxn;
    }

    public static bool fncExecuteScalarWTxn(ref SqlCommand objCmd, ref string sScalar, out string errmsg)
    {
        bool fncExecuteScalarWTxn;
        errmsg = string.Empty;
        try
        {
            sScalar = objCmd.ExecuteScalar().ToString();
            fncExecuteScalarWTxn = true;
        }
        catch (Exception exception1)
        {
            Exception ex = exception1;
            errmsg += " " + fncReplaceErrString(exception1.Message);
            fncExecuteScalarWTxn = false;
        }
        return fncExecuteScalarWTxn;
    }

    public static string fncReplaceErrString(string sErr)
    {
        if (sErr.Length > 0)
        {
            sErr = sErr.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "\\\"").Replace("\n", "  ").Replace("\t", "  ").Replace("\r", "  ").Replace("\r\n", "  ");
        }
        return sErr;
    }

    public static string FormatSQLText(string sText)
    {
        sText = sText.Replace("'", "''");
        sText = "'" + sText + "'";
        return sText;
    }

    public static string FormatHTTPVirtualPathText(string sText)
    {
        if (sText.Length > 0)
        {
            //sText = sText.Replace("/","").Replace("\","");
            sText = sText.Replace("\\", "").Replace("//", "").Replace("/", "");
        }
        return sText;
    }

    public static string FormatSQLLikeText(string sText)
    {
        if (sText.Length > 0)
        {
            //sText = FormatSQLText(sText);
            sText = "'%" + sText + "%'";
        }
        return sText;
    }

    public static DataRow GetRecord(string sql)
    {
        SqlConnection cn = null;
        SqlDataAdapter sda = null;
        DataTable dt = null;
        DataRow dr = null;
        //int rows = 0;

        try
        {
            cn = new SqlConnection(Connection.GetConnectionString());
            cn.Open();
            sda = new SqlDataAdapter(sql, cn);
            dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dr = dt.Rows[0];
            }
        }
        catch (Exception ex)
        {
            // errmsg = ex.ToString();
            ex.ToString();
        }
        finally
        {
            if (cn != null) { cn.Close(); cn.Dispose(); }
            if (sda != null) { sda.Dispose(); }
        }

        return dr;
    }

    public static DataRow GetRecord_ESS(string sql)
    {
        SqlConnection cn = null;
        SqlDataAdapter sda = null;
        DataTable dt = null;
        DataRow dr = null;
        //int rows = 0;

        try
        {
            cn = new SqlConnection(Connection.GetConnectionString_ESS());
            cn.Open();
            sda = new SqlDataAdapter(sql, cn);
            dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dr = dt.Rows[0];
            }
        }
        catch (Exception ex)
        {
            // errmsg = ex.ToString();
            ex.ToString();
        }
        finally
        {
            if (cn != null) { cn.Close(); cn.Dispose(); }
            if (sda != null) { sda.Dispose(); }
        }

        return dr;
    }

    public static DataRow GetRow(string sql, out string errmsg)
    {
        SqlConnection cn = null;
        SqlDataAdapter sda = null;
        DataTable dt = null;
        DataRow dr = null;
        //int rows = 0;
        errmsg = string.Empty;

        try
        {
            cn = new SqlConnection(Connection.GetConnectionString());
            cn.Open();
            sda = new SqlDataAdapter(sql, cn);
            dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dr = dt.Rows[0];
            }
        }
        catch (Exception ex)
        {
            errmsg = ex.Message;
        }
        finally
        {
            if (cn != null) { cn.Close(); cn.Dispose(); }
            if (sda != null) { sda.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }

        return dr;
    }

    public static DataRow GetRow_ESS(string sql, out string errmsg)
    {
        SqlConnection cn = null;
        SqlDataAdapter sda = null;
        DataTable dt = null;
        DataRow dr = null;
        //int rows = 0;
        errmsg = string.Empty;

        try
        {
            cn = new SqlConnection(Connection.GetConnectionString_ESS());
            cn.Open();
            sda = new SqlDataAdapter(sql, cn);
            dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dr = dt.Rows[0];
            }
        }
        catch (Exception ex)
        {
            errmsg = ex.Message;
        }
        finally
        {
            if (cn != null) { cn.Close(); cn.Dispose(); }
            if (sda != null) { sda.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }

        return dr;
    }

    public static string GetData(string sql)
    {
        SqlConnection cn = null;
        SqlDataAdapter sda = null;
        DataTable dt = null;
        string ret = string.Empty;
        string errmsg = string.Empty;

        try
        {
            cn = new SqlConnection(Connection.GetConnectionString());
            sda = new SqlDataAdapter(sql, cn);
            dt = new DataTable();

            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ret = dt.Rows[0][0].ToString();
            }
        }
        catch (Exception ex)
        {
            errmsg = ex.ToString();
        }
        finally
        {
            if (cn != null) { cn.Dispose(); }
            if (sda != null) { sda.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }

        return ret;
    }

    public static string GetData_ESS(string sql)
    {
        SqlConnection cn = null;
        SqlDataAdapter sda = null;
        DataTable dt = null;
        string ret = string.Empty;
        string errmsg = string.Empty;

        try
        {
            cn = new SqlConnection(Connection.GetConnectionString_ESS());
            sda = new SqlDataAdapter(sql, cn);
            dt = new DataTable();

            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ret = dt.Rows[0][0].ToString();
            }
        }
        catch (Exception ex)
        {
            errmsg = ex.ToString();
        }
        finally
        {
            if (cn != null) { cn.Dispose(); }
            if (sda != null) { sda.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }

        return ret;
    }

    public static string GetSqlDateFormat(string date)
    {
        string ret = string.Empty;

        try
        {
            DateTime dt = DateTime.Parse(date);
            ret = dt.Year.ToString("0000").Trim() + dt.Month.ToString("00").Trim() + dt.Day.ToString("00").Trim();
        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static string GetFormattedDate(string date)
    {
        string ret = string.Empty;

        try
        {
            DateTime dt = DateTime.Parse(date.Trim());
            //ret = dt.ToString("dd-MMM-yyyy");
            ret = dt.ToString("yyyy-MM-dd");
        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static string GetFormattedTime(string date)
    {
        string ret = string.Empty;

        try
        {
            DateTime dt = DateTime.Parse(date.Trim());
            ret = dt.ToString("HHmm");
        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static string GetFormattedDateTime(string date)
    {
        string ret = string.Empty;

        try
        {
            DateTime dt = DateTime.Parse(date.Trim());
            ret = dt.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static bool IsDate(string datestring)
    {
        bool ret = false;
        string str = string.Empty;
        try
        {
            str = DateTime.Parse(datestring).ToString();
            ret = true;
        }
        catch
        {
            ret = false;
        }

        return ret;
    }

    public static bool fnCompareFromToDateTime(DateTime dt1, DateTime dt2)
    {
        bool ret = false;

        try
        {
            System.TimeSpan ts = dt2.Subtract(dt1);
            string differ = ts.Minutes.ToString();
            int duration = int.Parse(differ);

            if (duration < 0)
            {
                ret = false;
            }
            else
            {
                ret = true;
            }
        }
        catch
        {
            ret = false;
        }

        return ret;
    }


    public static string GetNewCode(string ColumnName, string TableName, string OthersTypeCode)
    {
        string ret = string.Empty;

        try
        {
            ret = Tools.GetData("select Top 1 dbo.fnNextCode(" + ColumnName + ") from " + TableName + " Where " + ColumnName + " <> '" + OthersTypeCode + "' Order By " + ColumnName + " Desc");
        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static string GetAccessDateFormat(string date)
    {
        string ret = string.Empty;

        try
        {
            DateTime dt = DateTime.Parse(date);

            ret = "#" + dt.Month.ToString("00").Trim() + "/" + dt.Day.ToString("00").Trim() + "/" + dt.Year.ToString("0000").Trim() + "#";

        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static double GetDouble(string numstring)
    {
        double ret = 0;
        double dbl = 0;

        try
        {
            dbl = System.Convert.ToDouble(numstring.Trim());
            ret = dbl;

        }
        catch
        {
            ret = 0;
        }

        return ret;
    }

    public static int GetInt(string numstring)
    {
        int ret = 0;
        int i = 0;
        try
        {
            if (numstring.IndexOf(".") != -1)
            {
                i = System.Convert.ToInt32(Convert.ToDouble(numstring));
            }
            else
            {
                i = System.Convert.ToInt32(numstring.Trim());
            }
            ret = i;
        }
        catch
        {
            ret = 0;
        }

        return ret;
    }

    public static string ConvertDataTableToXML(DataTable dtData, string TableName)
    {
        DataSet dsData = new DataSet();
        StringBuilder sbSQL;
        StringWriter swSQL;
        string XMLformat;
        try
        {
            sbSQL = new StringBuilder();
            swSQL = new StringWriter(sbSQL);
            dsData.Merge(dtData, true, MissingSchemaAction.AddWithKey);
            dsData.Tables[0].TableName = TableName;
            foreach (DataColumn col in dsData.Tables[0].Columns)
            {
                col.ColumnMapping = MappingType.Attribute;
            }
            dsData.WriteXml(swSQL, XmlWriteMode.WriteSchema);
            XMLformat = sbSQL.ToString();
            return XMLformat;
        }
        catch (Exception sysException)
        {
            throw sysException;
        }
    }

    public static string fncFormatSQLDate(string sDate)
    {
        string sOutput = null;
        DateTime dtDate = new DateTime();
        System.Globalization.CultureInfo CInfo = new System.Globalization.CultureInfo("EN-GB", true);

        try
        {
            dtDate = System.DateTime.Parse(sDate, CInfo);
            sOutput = GetFormattedDate(dtDate.ToString());
            return sOutput;
        }
        catch (Exception ex)
        {
            ex.ToString();
            return string.Empty;
        }
    }

    public static bool IsValidDateRange(string FromDate, string ToDate)
    {
        bool ret = false;

        try
        {
            DateTime dt1 = DateTime.Parse(FromDate);
            DateTime dt2 = DateTime.Parse(ToDate);

            if (DateTime.Compare(dt1, dt2) <= 0)
            {

                ret = true;
            }
        }

        catch
        {
            ret = false;
        }

        return ret;
    }

    public static bool IsInteger(string s)
    {
        if (s == null || s.Length == 0)
        {
            return false;
        }
        foreach (char c in s)
        {
            if ("0123456789".IndexOf(c) == -1)
            {
                return false;
            }
        }
        return true;
    }

    public static bool IsDouble(string s)
    {
        if (s == null || s.Length == 0)
        {
            return false;
        }
        foreach (char c in s)
        {
            if ("0123456789.".IndexOf(c) == -1)
            {
                return false;
            }
        }
        return true;
    }

    public static bool ExecNonQuery(string sQry, out string errmsg)
    {
        SqlConnection objCon = new SqlConnection();
        SqlTransaction objTrans = null;
        string sql = string.Empty;
        bool ret = false;
        errmsg = string.Empty;

        SqlCommand objCmd = Tools.fncCreateTextCommandWithTxn(ref objCon, ref objTrans);
        Tools.fncAddCommandText(ref objCmd, sQry);
        try
        {
            errmsg = "Error in " + sQry + "\n";
            objCmd.Parameters.Clear();
            Tools.fncExecuteNonQueryWTxn(ref objCmd, out errmsg);
            if (errmsg.Trim() == "")
            {
                objTrans.Commit();
                ret = true;
            }
        }
        catch (Exception ex)
        {
            objTrans.Rollback();
            ret = false;
            errmsg = ex.ToString();
        }
        finally
        {
            if (objCon != null) { objCon.Close(); objCon.Dispose(); }
            if (objCmd != null) { objCmd.Dispose(); }
            if (objTrans != null) { objTrans.Dispose(); }
        }
        return ret;
    }

    public static string getSQLPollDate(string Company)
    {
        string sql = string.Empty;
        string sFilter = string.Empty;

        try
        {
            //sql = "SELECT  substring(convert(char(8),date,112), 7, 2) + '/' + substring(convert(char(8),date,112), 5, 2) + '/' + substring(convert(char(8),date,112), 1, 4) AS poll_date FROM     daily  where com_code = " + FormatSQLText(Company) + " GROUP BY date ORDER BY date DESC";
            sql = "SELECT  substring(convert(char(8),date,112), 7, 2) + '/' + substring(convert(char(8),date,112), 5, 2) + '/' + substring(convert(char(8),date,112), 1, 4) AS poll_date FROM     daily  GROUP BY date ORDER BY date DESC";
            return sql;
        }
        catch (Exception ex)
        {
            ex.ToString();
            return string.Empty;
        }
    }

    public static int fncgetIntDay(string strDayName)
    {
        int ret = 0;
        try
        {

            switch (strDayName)
            {
                case "Sunday":
                    ret = 1;
                    break;
                case "Monday":
                    ret = 2;
                    break;
                case "Tuesday":
                    ret = 3;
                    break;
                case "Wednesday":
                    ret = 4;
                    break;
                case "Thursday":
                    ret = 5;
                    break;
                case "Friday":
                    ret = 6;
                    break;
                case "Saturday":
                    ret = 7;
                    break;
            }
        }
        catch
        {
            ret = 0;
        }
        return ret;
    }

    public static string[] GetAutoCompleteSearch(string sql, string strColumnName,
        string strPrefix, int nCount, string strCondition, string strOrder, out string errmsg)
    {
        errmsg = string.Empty;
        List<string> items = new List<string>();

        try
        {
            sql += " ";
            sql += strColumnName + " like '%" + strPrefix.ToLower() + "%' ";
            sql += strCondition + " ";
            sql += strOrder;
            DataTable dt = Tools.GetRecord(sql, out errmsg);

            if (nCount == 0)
            {
                nCount = 10;
            }

            items = new List<string>(nCount);
            for (int i = 0; i <= dt.Rows.Count - 1; i++)
            {
                string strName = dt.Rows[i][0].ToString();
                items.Add(strName);
            }
        }
        catch (Exception ex)
        {
            errmsg = ex.Message;
        }
        return items.ToArray();
    }

    public static void Form_KeyPress(Form frm, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Escape)
        {
            if (MessageBox.Show("Exit the Window?. ", Application.ProductName, MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                frm.Close();
            }
        }
    }

    public static bool KillProcess()
    {
        Process.GetCurrentProcess().Kill();
        return true;
    }

    public static void InitializeDataGridView(DataGridView gv)
    {
        return;
    }

    public static DataTable dtAddEmptyRow(DataTable dt)
    {
        DataRow dr = dt.NewRow();
        dr[0] = "";
        dr[1] = "";
        dt.Rows.InsertAt(dr, 0);
        return dt;
    }

    public static DataTable dtAddEmptyRow_Int(DataTable dt)
    {
        DataRow dr = dt.NewRow();
        dr[0] = 0;
        dr[1] = "All Employees";
        dt.Rows.InsertAt(dr, 0);
        return dt;
    }

    public static void WriteLog(string strComments, TextBox txtLog)
    {
        FileStream FS;
        StreamWriter SW;
        if (!Directory.Exists(getProjectSourcePath() + @"\Log"))
        {
            DirectoryInfo info = Directory.CreateDirectory(getProjectSourcePath() + @"\Log");
        }
        if (!Directory.Exists(getProjectSourcePath() + @"\Log\Log" + DateTime.Now.ToString("yyyyMM")))
        {
            DirectoryInfo info = Directory.CreateDirectory(getProjectSourcePath() + @"\Log\Log" + DateTime.Now.ToString("yyyyMM"));
        }

        string strPath = null;
        strPath = getProjectSourcePath() + @"\Log\Log" + DateTime.Now.ToString("yyyyMM") + "\\Log" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
        if (File.Exists(strPath))
        {
            FS = new FileStream(strPath, FileMode.Append, FileAccess.Write);
        }
        else
        {
            FS = new FileStream(strPath, FileMode.Create, FileAccess.Write);
        }
        SW = new StreamWriter(FS);

        SW.WriteLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "  " + strComments);


        //System.formthis.invoke(new Action(delegate()
        //                            {
        //                                this.txtLog.AppendText(ex.Message);
        //                            }));

        txtLog.AppendText(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "  " + strComments + Environment.NewLine);

        SW.Close();
        FS.Close();
    }

    public static string GetFaxFileName(string strCompanyCode)
    {
        if (!Directory.Exists(getProjectSourcePath() + @"\Fax_" + strCompanyCode))
        {
            DirectoryInfo info = Directory.CreateDirectory(getProjectSourcePath() + @"\Fax_" + strCompanyCode);
        }

        if (!Directory.Exists(getProjectSourcePath() + @"\Fax_" + strCompanyCode + @"\" + DateTime.Now.ToString("yyyyMM")))
        {
            DirectoryInfo info = Directory.CreateDirectory(getProjectSourcePath() + @"\Fax_" + strCompanyCode + @"\" + DateTime.Now.ToString("yyyyMM"));
        }

        string strPath = null;
        strPath = getProjectSourcePath() + @"\Fax_" + strCompanyCode + @"\" + DateTime.Now.ToString("yyyyMM") + @"\Fax" + DateTime.Now.ToString("yyyyMMdd") + ".tif";
        return strPath;
    }

    public static string getProjectSourcePath()
    {
        string tmp = Application.StartupPath;
        tmp = tmp.Replace(@"\bin\Debug", "");
        tmp = tmp.Replace(@"\bin\Release", "");
        return tmp;
    }

    public static void WriteBackup(string sTemp, string sCompany, out string errmsg)
    {
        errmsg = string.Empty;
        FileStream FS;
        StreamWriter SW;

        try
        {
            //string sDataPath = ConfigurationSettings.AppSettings["DataPath"].ToString() + @"\" + sCompany + @"\";
            string sDataPath = System.Configuration.ConfigurationManager.AppSettings["DataPath"].ToString() + @"\";
            if (!Directory.Exists(sDataPath))
            {
                DirectoryInfo info = Directory.CreateDirectory(sDataPath);
            }
            sDataPath += DateTime.Now.ToString("yyyyMMddHHmm") + ".txt";
            if (File.Exists(sDataPath))
            {
                FS = new FileStream(sDataPath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                FS = new FileStream(sDataPath, FileMode.Create, FileAccess.Write);
            }
            SW = new StreamWriter(FS);
            SW.WriteLine(sTemp);

            SW.Close();
            FS.Close();
        }
        catch (Exception ex)
        {
            errmsg = ex.Message.ToString();
        }
    }

    public static DataTable CreateTable(DataView obDataView)
    {
        if (null == obDataView)
        {
            throw new ArgumentNullException
            ("DataView", "Invalid DataView object specified");
        }

        DataTable obNewDt = obDataView.Table.Clone();
        int idx = 0;
        string[] strColNames = new string[obNewDt.Columns.Count];
        foreach (DataColumn col in obNewDt.Columns)
        {
            strColNames[idx++] = col.ColumnName;
        }

        IEnumerator viewEnumerator = obDataView.GetEnumerator();
        while (viewEnumerator.MoveNext())
        {
            DataRowView drv = (DataRowView)viewEnumerator.Current;
            DataRow dr = obNewDt.NewRow();
            try
            {
                foreach (string strName in strColNames)
                {
                    dr[strName] = drv[strName];
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.Message);
            }
            obNewDt.Rows.Add(dr);
        }

        return obNewDt;
    }

    public static DataTable RemoveDuplicateRows(DataTable dTable)
    {
        Hashtable hTable = new Hashtable();
        ArrayList duplicateList = new ArrayList();
        string sColName = string.Empty;

        foreach (DataRow drow in dTable.Rows)
        {
            sColName = string.Empty;
            sColName = DateTime.Parse(drow["DateTime"].ToString()).ToString("dd-MMM-yyyy HH:mm").ToString() + " " + drow["CardNo"].ToString();
            if (hTable.Contains(sColName))
                duplicateList.Add(drow);
            else
                hTable.Add(sColName, string.Empty);
        }


        foreach (DataRow dRow in duplicateList)
            dTable.Rows.Remove(dRow);

        return dTable;
    }

    public static string GetClockException(int nTimeIn, int nTimeOut)
    {
        string ret = string.Empty;

        try
        {
            ret = Tools.GetData("select Reason_Code From ClockException Where TimeIn = " + nTimeIn + " and [TimeOut] = " + nTimeOut);
        }
        catch
        {
            ret = string.Empty;
        }

        return ret;
    }

    public static bool ProcessRecords_ForViewing(string TranDate)
    {
        SqlConnection objCon = new SqlConnection();
        SqlTransaction objTrans = null;
        string errmsg = string.Empty;
        bool ret = false;

        DataSet dataset = new DataSet();
        using (objCon = new SqlConnection(Connection.GetConnectionString()))
        {
            SqlCommand objCmd = Tools.fncCreateCommandWithTxn(ref objCon, ref objTrans);
            Tools.fncAddCommandText(ref objCmd, "SP_Get_Percentage");

            try
            {
                errmsg = "Error in SP_Get_Percentage";
                objCmd.Parameters.Clear();

                Tools.fncAddParameter(ref objCmd, "@tranDate", SqlDbType.VarChar, 30, TranDate);

                Tools.fncExecuteNonQueryWTxn(ref objCmd, out errmsg);
                if (errmsg.Trim() == "")
                {
                    objTrans.Commit();
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                objTrans.Rollback();
                ret = false;
                errmsg = ex.ToString();
            }
            finally
            {
                if (objCon != null) { objCon.Close(); objCon.Dispose(); }
                if (objCmd != null) { objCmd.Dispose(); }
                if (objTrans != null) { objTrans.Dispose(); }
            }

            return ret;
        }
    }

    public static bool fncSendEmail_WithAttachment(string sFrom, string sTo1, string sTo2, string sTo3, string sTo4,
        string sSubject, string sBody, string sFileAttachment, string sMailServer, string sMailUserName, string sMailPassword, int iMailPort, 
        string sMailFrom, out string sErr)
    {
        bool functionReturnValue = false;
        sErr = string.Empty;
        System.Net.Mail.MailMessage Message = new System.Net.Mail.MailMessage();
        System.Net.Mail.SmtpClient SmtpMail = new System.Net.Mail.SmtpClient();

        MailMessage mail = new MailMessage();
        try
        {
            Message.From = new MailAddress(sMailFrom, "Buwelo Notification");

            if (sTo1 != "")
            {
                // Email To field
                if (sTo1.Substring(sTo1.Length - 1, 1) == ";")
                    sTo1 = sTo1.Substring(0, sTo1.Length - 1);

                foreach (string sRecipient in sTo1.Split(';'))
                    Message.To.Add(new MailAddress(sRecipient.Trim()));
            }

            if (sTo2 != "")
            {
                foreach (string sRecipient in sTo2.Split(';'))
                    Message.CC.Add(new MailAddress(sRecipient.Trim()));
            }

            if (sTo3 != "")
            {
                foreach (string sRecipient in sTo3.Split(';'))
                    Message.CC.Add(new MailAddress(sRecipient.Trim()));
            }

            if (sTo4 != "")
            {
                foreach (string sRecipient in sTo4.Split(';'))
                    Message.CC.Add(new MailAddress(sRecipient.Trim()));
            }

            //Message.Sender = new MailAddress("payslip@exactstar.com", "ExactStar Payslip");

            // handle attachment
            Attachment data = null;
            if (sFileAttachment.Length > 0)
            {
                data = new Attachment(sFileAttachment);

                //Attachment data = new Attachment(sFileAttachment, MediaTypeNames.Application.Octet);
                //// Add time stamp information for the file.
                //ContentDisposition disposition = data.ContentDisposition;
                //disposition.CreationDate = System.IO.File.GetCreationTime(sFileAttachment);
                //disposition.ModificationDate = System.IO.File.GetLastWriteTime(sFileAttachment);
                //disposition.ReadDate = System.IO.File.GetLastAccessTime(sFileAttachment);

                // Add the file attachment to this e-mail message.
                Message.Attachments.Add(data);
            }

            Message.Subject = sSubject;
            Message.IsBodyHtml = true;
            Message.Body = sBody;
            Message.Priority = MailPriority.Normal;

            SmtpMail.Host = sMailServer;
            SmtpMail.Port = iMailPort;

            if (sMailUserName != "info@primepostcards.com")
            {
                SmtpMail.UseDefaultCredentials = false;
                SmtpMail.EnableSsl = false;
            }
            else
            {
                SmtpMail.Host = "smtpout.secureserver.net";
                SmtpMail.Port = 80;
            }

            SmtpMail.Credentials = new System.Net.NetworkCredential(sMailUserName, sMailPassword);

            SmtpMail.Send(Message);
            functionReturnValue = true;
        }
        catch (IndexOutOfRangeException ex)
        {
            functionReturnValue = false;
            sErr = "";
            sErr = ex.Message;
        }
        catch (Exception ex)
        {
            functionReturnValue = false;
            sErr = "";
            sErr = ex.Message;
        }
        finally
        {
            Message.Dispose();
            SmtpMail = null;
        }

        return functionReturnValue;
    }
}