using System;
using System.Data;
using System.Web.Services;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Net.Mail;
using ClosedXML.Excel;
using Bus_EReport;
using System.Data.SqlClient;
using DBase_EReport;
using System.Net;

public partial class MasterFiles_AutoMail_Reports_Med : System.Web.UI.Page
{
    string mode = string.Empty;
    string Date = string.Empty;
    string smnthnam = string.Empty;
    string modename = string.Empty;
    string smnth = string.Empty;
    string syear = string.Empty;
    DateTime Fdt = new DateTime();
    DateTime Fdt2 = new DateTime();
    DateTime Tdt = new DateTime();
    System.Data.DataTable dt = new System.Data.DataTable();
    public static string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
    DB_EReporting db_ER = new DB_EReporting();
    protected void Page_Load(object sender, EventArgs e)
    {
        Date = DateTime.Today.ToString("yyyy-MM-dd");
        Fdt = DateTime.Today.AddDays(-1);
        loadReport(Date);
    }
    protected void loadReport(string Date)
    {
        DateTime date = DateTime.Parse(Date);

        string dayName = date.ToString("ddd");
        int monthNumber = date.Month;
        int dayOfMonth = date.Day;

        Fdt = DateTime.Today.AddDays(-1);
        Tdt = DateTime.Today.AddDays(-1);

        if (dayOfMonth == 1 || dayOfMonth == 8 || dayOfMonth == 15 || dayOfMonth == 22 || dayOfMonth == 28)
        {
            modename = "( Weekly )";
            Loadmodes("W");
        }
        if (dayOfMonth == 1)
        {
            modename = "( Monthly )";
            Loadmodes("M");
        }
        if (dayOfMonth == 1 || dayOfMonth == 16)
        {
            modename = "( Bimonthly )";
            Loadmodes("B");
        }
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            modename = "( Weekly )";
            Loadmodes("W");
        }
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            modename = "( Monthly )";
            Loadmodes("M");
        }
        if (dayOfMonth <= 7)
        {
            Fdt = DateTime.Today.AddDays(-dayOfMonth);
            Tdt = DateTime.Today.AddDays(-dayOfMonth);
            modename = "( Bimonthly )";
            Loadmodes("B");
        }
        Loadmodes("W");
    }
    protected void Loadmodes(string mode)
    {
        DBase_EReport.DB_EReporting dsp = new DBase_EReport.DB_EReporting();
        System.Data.DataTable dt = new System.Data.DataTable();
        //dt = dsp.Exec_DataTable("select ROW_NUMBER() OVER (ORDER BY division_code,sf_code) AS slno,'Rep Monthly Activity Summary' as Report_Name,sf_email," +
        //                        "sf_code,sf_name,replace(division_code,',','') division_code from mas_salesforce where  Division_Code in ('2,','3,','4,','6,','7,','8,','9,','11,','13,','14,','15,') and " +
        //                        "sf_type=2 and sf_status !=2  order by division_code,sf_code asc");

        dt = dsp.Exec_DataTable("select ROW_NUMBER() OVER (ORDER BY division_code,sf_code) AS slno,* from (select 'Rep Monthly Activity Summary' as Report_Name, sf_email,"+
                                "sf_code, sf_name, replace(division_code, ',', '') division_code from mas_salesforce where Division_Code in ('2,', '3,', '4,', '6,', '7,', '8,', '9,', '11,', '13,', '14,', '15,') and "+
                                "sf_type = 2 and sf_status != 2  and sf_email != '' union all " +
                                "select 'Manager MAS' as Report_Name, sf_email," +
                                "sf_code, sf_name, replace(division_code, ',', '') division_code from mas_salesforce where Division_Code in ('2,', '3,', '4,', '6,', '7,', '8,', '9,', '11,', '13,', '14,', '15,') and " +
                                "sf_type = 2 and sf_status != 2   and sf_email != '' " +
                                "union all select 'Manager Activity' as Report_Name, sf_email,"+
                                "sf_code, sf_name, replace(division_code, ',', '') division_code from mas_salesforce where Division_Code in ('2,', '3,', '4,', '6,', '7,', '8,', '9,', '11,', '13,', '14,', '15,') and "+
                                "sf_type = 2 and sf_status != 2   and sf_email != '' " +
                                "union all select 'Daily Activity Summary' as Report_Name, sf_email," +
                                "sf_code, sf_name, replace(division_code, ',', '') division_code from mas_salesforce where Division_Code in ('2,', '3,', '4,', '6,', '7,', '8,', '9,', '11,', '13,', '14,', '15,') and " +
                                "sf_type = 2 and sf_status != 2   and sf_email != '' "+
                                " ) a order by Report_Name, division_code, sf_code asc");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow row = dt.Rows[i];
            string id = row["slno"].ToString();
            string Report_Name = row["Report_Name"].ToString();
            string Divcode = row["division_code"].ToString();
            string Tomailid = row["sf_email"].ToString();
            string sf_code = row["sf_code"].ToString();
            string proc = "";
           
            string tdt = Tdt.ToString("yyyy-MM-dd");
            DateTime lastMonthDate = Fdt.AddMonths(-1);
            string lastMonth = lastMonthDate.ToString("MM");
            string smnth2 = lastMonthDate.ToString("MM");
            smnthnam = lastMonthDate.ToString("MM");
          
            string fdt = Fdt2.ToString("yyyy-MM-dd");
            smnth = Fdt.ToString("MM");

            syear = Fdt.ToString("yyyy");
            string tmnth = Tdt.ToString("MM");
            string tyear = Tdt.ToString("yyyy");
            string fdat = Fdt.ToString("dd");
            string tdat = Tdt.ToString("dd");

            if (Report_Name == "Rep Monthly Activity Summary")
            {
                RepMonthly(sf_code, Divcode, smnth, syear, Report_Name, Tomailid);
            }
            else if (Report_Name == "Manager MAS")
            {
                ManagerMAS(sf_code, Divcode, smnth, syear, Report_Name, Tomailid);
            }
            else if (Report_Name == "Manager Activity")
            {
                ManagerActivity(sf_code, Divcode, smnth, syear, Report_Name, Tomailid);
            }
            else if (Report_Name == "Daily Activity Summary")
            {
                DailyActivitySummary(sf_code, Divcode, smnth, syear, Report_Name, Tomailid);
            }
        }
    }
    protected void RepMonthly(string sf_code, string div_code, string smnth, string syear, string Report_Name, string Tomailid)
    {
        try
        {
            int months = (Convert.ToInt32(syear) - Convert.ToInt32(syear)) * 12 + Convert.ToInt32(smnth) - Convert.ToInt32(smnth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(smnth);
            int cyear = Convert.ToInt32(syear);
            string Namemnth = Fdt2.ToString("MMM");

            int iMn = 0, iYr = 0;
            System.Data.DataTable dtMnYr = new System.Data.DataTable();
            dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
            dtMnYr.Columns["INX"].AutoIncrementStep = 1;
            dtMnYr.Columns.Add("MNTH", typeof(int));
            dtMnYr.Columns.Add("YR", typeof(int));

            while (months >= 0)
            {
                if (cmonth == 13)
                {
                    cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
                }
                else
                {
                    iMn = cmonth; iYr = cyear;
                }
                dtMnYr.Rows.Add(null, iMn, iYr);
                months--; cmonth++;
            }
            DB_EReporting db = new DB_EReporting();
            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon_Report"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
            string sProc_Name = "";

            // sProc_Name = "Activity_mr_mnthly_final";
            sProc_Name = "Activity_Mr_Mnthly_Final_Auto_Mail";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", sf_code);
            cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
            cmd.CommandTimeout = 1000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();

            //dsts.Tables[0].Columns.RemoveAt(10);
            //dsts.Tables[0].Columns.RemoveAt(12);
            //dsts.Tables[0].Columns.RemoveAt(11);

            //dsts.Tables[0].Columns.RemoveAt(5);

            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);
            //      //  row["CCP Calls"] = "( " + ccp + " / " + ccpCalls + " )";
            //        row["CCP Calls"] = Convert.ToDouble(ccp.ToString()+"/"+ccpCalls.ToString()).ToString();
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }

            //}

            DataTable table = dsts.Tables[0];

            // Find the position (index) of the column you want to replace (in this case "CCP")
            int columnIndex = table.Columns.IndexOf("CCP");

            // Remove the "CCP" column
            //    table.Columns.Remove("CCP");

            // Add the "CCP Calls Display" column at the same position (index) where "CCP" was
            DataColumn newColumn = new DataColumn("CCP Calls ", typeof(string));
            table.Columns.Add(newColumn);
            DataColumn newColumn2 = new DataColumn("Last Day Reported ", typeof(string));
            table.Columns.Add(newColumn2);
            // Move the new column to the same position as the removed column
            table.Columns["CCP Calls "].SetOrdinal(columnIndex);

            // Now, you can populate the new column "CCP Calls Display"
            foreach (DataRow row in table.Rows)
            {
                if (row["CCP Calls"].ToString() != "")
                {
                    double ccp = Convert.ToDouble(row["CCP"]);
                    double ccpCalls = Convert.ToDouble(row["CCP Calls"]);

                    // Format the fraction and assign to "CCP Calls Display"
                    row["CCP Calls "] = String.Format("({0}/{1})", ccp, ccpCalls);
                }
                else
                {
                    row["CCP Calls "] = "";
                }
                int imet = Convert.ToInt32((row["Dr Calls as per Visit"] == "&nbsp;") || (row["Dr Calls as per Visit"] == "-") || (row["Dr Calls as per Visit"] == "") ? "0" : row["Dr Calls as per Visit"]);
                int idr = Convert.ToInt32((row["%DRVF Cvrg as per Visit"] == "&nbsp;") || (row["%DRVF Cvrg as per Visit"] == "-") || (row["%DRVF Cvrg as per Visit"] == "") ? "0" : row["%DRVF Cvrg as per Visit"]);
                if (idr != 0)
                {
                    row["%DRVF Cvrg as per Visit"] = (Decimal.Divide((imet * 100), idr)).ToString("0.##");
                }
                if (row["Last Day Reported"] != DBNull.Value)
                {
                    // Get the Excel serial date (double)
                    double lastReportedDouble = Convert.ToDouble(row["Last Day Reported"]);

                    // Convert the Excel serial date to a DateTime
                    DateTime lastReportedDate = DateTime.FromOADate(lastReportedDouble);

                    // Parse the month and year from the provided values
                    int month = int.Parse(smnth);
                    int year = int.Parse(syear);

                    // Create a new DateTime using the given year, month, and the day from the lastReportedDate
                    //     DateTime newDate = new DateTime(year, month, lastReportedDate.Day);

                    // Assign the new DateTime to the "Last Day Reported" column in OADate format
                    // row["Last Day Reported"] = newDate.ToOADate();
                    if (lastReportedDouble != 0)
                    {
                        row["Last Day Reported "] = String.Format("{0} - {1} - {2}", lastReportedDouble, month, year);
                    }
                }

            }
            dsts.Tables[0].Columns.Remove("ccp");
            dsts.Tables[0].Columns.Remove("CCP Calls");
            dsts.Tables[0].Columns.Remove("Last Day Reported");
            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);

            //        // Perform the division and set the result as a string in the "CCP Calls" column
            //       // row["CCP Calls"] = (ccp / ccpCalls).ToString();
            //         row["CCP Calls"] = "{ccp}/{ccpCalls}";
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }
            //}




            // dsts.Tables[0].Columns.Remove("ccp");


            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");

            DataTable newTable = new DataTable();
            ws.Cell(1, 1).InsertTable(dsts.Tables[0]);

            //ws.Cell(1, 1).Value = "SlNo";
            //ws.Cell(1, 2).Value = "BU";
            //ws.Cell(1, 3).Value = "Level 3 Mgr";
            //ws.Cell(1, 4).Value = "Level 2 Mgr";
            //ws.Cell(1, 5).Value = "Level 1 Mgr";
            //ws.Cell(1, 6).Value = "FieldForce Name";
            //ws.Cell(1, 7).Value = "HQ";
            //ws.Cell(1, 8).Value = "Designation";
            //ws.Cell(1, 9).Value = "Emp Code";
            //ws.Cell(1, 10).Value = "DOJ";
            //ws.Cell(1, 11).Value = "Month";
            //ws.Cell(1, 12).Value = "Work Days";
            //ws.Cell(1, 13).Value = "Sunday and Holiday";
            //ws.Cell(1, 14).Value = "Leave";
            //ws.Cell(1, 15).Value = "NCA";
            //ws.Cell(1, 16).Value = "FDW";
            //ws.Cell(1, 17).Value = "Dr-Lca";
            //ws.Cell(1, 18).Value = "CCP Calls";
            //ws.Cell(1, 19).Value = "CCP";
            //ws.Cell(1, 20).Value = "Dr-U";
            //ws.Cell(1, 21).Value = "DrCA-L";
            //ws.Cell(1, 22).Value = "DrCA-T";
            //ws.Cell(1, 23).Value = "Dr Cvrg";
            //ws.Cell(1, 24).Value = "Actual Drs To be Met";
            //ws.Cell(1, 25).Value = "Actual Drs Met";
            //ws.Cell(1, 26).Value = "Dr Cvrg Prorate";
            //ws.Cell(1, 27).Value = "DrVF Cvrg";
            //ws.Cell(1, 28).Value = "Dr Calls as per Visit";
            //ws.Cell(1, 29).Value = "DRVF Cvrg as per Visit";
            //ws.Cell(1, 30).Value = "Missed Dr";
            //ws.Cell(1, 31).Value = "MissDrCalls";
            //ws.Cell(1, 32).Value = "CH L Calls";
            //ws.Cell(1, 33).Value = "CH U Calls";
            //ws.Cell(1, 34).Value = "CH T";
            //ws.Cell(1, 35).Value = "CH CA";
            //ws.Cell(1, 36).Value = "POB (DR Ch)";
            //ws.Cell(1, 37).Value = "POB Count";
            //ws.Cell(1, 38).Value = "St L";
            //ws.Cell(1, 39).Value = "St T";
            //ws.Cell(1, 40).Value = "St CA";
            //ws.Cell(1, 41).Value = "Joint Calls";
            //ws.Cell(1, 42).Value = "Dr Added";
            //ws.Cell(1, 43).Value = "Dr Deleted";
            //ws.Cell(1, 44).Value = "Last Day Reported";
            //ws.Cell(1, 45).Value = "Last Day Reported d";

            sentmail(wbook, "Rep Monthly Activity Summary", Tomailid);
        }
        catch (Exception e)
        {
            Log("Request error: Rep Monthly Activity Summary " + div_code + "__" + e.Message);
        }
    }
    protected void ManagerMAS(string sf_code, string div_code, string smnth, string syear, string Report_Name, string Tomailid)
    {
        try
        {
            int months = (Convert.ToInt32(syear) - Convert.ToInt32(syear)) * 12 + Convert.ToInt32(smnth) - Convert.ToInt32(smnth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(smnth);
            int cyear = Convert.ToInt32(syear);
            string Namemnth = Fdt2.ToString("MMM");

            int iMn = 0, iYr = 0;
            System.Data.DataTable dtMnYr = new System.Data.DataTable();
            dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
            dtMnYr.Columns["INX"].AutoIncrementStep = 1;
            dtMnYr.Columns.Add("MNTH", typeof(int));
            dtMnYr.Columns.Add("YR", typeof(int));

            while (months >= 0)
            {
                if (cmonth == 13)
                {
                    cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
                }
                else
                {
                    iMn = cmonth; iYr = cyear;
                }
                dtMnYr.Rows.Add(null, iMn, iYr);
                months--; cmonth++;
            }
            DB_EReporting db = new DB_EReporting();
            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon_Report"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
            string sProc_Name = "";

            // sProc_Name = "Activity_mr_mnthly_final";
            sProc_Name = "Activity_Mgr_Mnthly_Auto_Mail";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", sf_code);
            cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
            cmd.CommandTimeout = 1000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();

            //dsts.Tables[0].Columns.RemoveAt(10);
            //dsts.Tables[0].Columns.RemoveAt(12);
            //dsts.Tables[0].Columns.RemoveAt(11);

            //dsts.Tables[0].Columns.RemoveAt(5);

            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);
            //      //  row["CCP Calls"] = "( " + ccp + " / " + ccpCalls + " )";
            //        row["CCP Calls"] = Convert.ToDouble(ccp.ToString()+"/"+ccpCalls.ToString()).ToString();
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }

            //}

            DataTable table = dsts.Tables[0];

            // Find the position (index) of the column you want to replace (in this case "CCP")
          //  int columnIndex = table.Columns.IndexOf("CCP");

            // Remove the "CCP" column
            //    table.Columns.Remove("CCP");

            // Add the "CCP Calls Display" column at the same position (index) where "CCP" was
        //    DataColumn newColumn = new DataColumn("CCP Calls ", typeof(string));
          //  table.Columns.Add(newColumn);
            DataColumn newColumn2 = new DataColumn("Last Day Reported ", typeof(string));
            table.Columns.Add(newColumn2);
            // Move the new column to the same position as the removed column
         //   table.Columns["CCP Calls "].SetOrdinal(columnIndex);

            // Now, you can populate the new column "CCP Calls Display"
            foreach (DataRow row in table.Rows)
            {
                //if (row["CCP Calls"].ToString() != "")
                //{
                //    double ccp = Convert.ToDouble(row["CCP"]);
                //    double ccpCalls = Convert.ToDouble(row["CCP Calls"]);

                //    // Format the fraction and assign to "CCP Calls Display"
                //    row["CCP Calls "] = String.Format("({0}/{1})", ccp, ccpCalls);
                //}
                //else
                //{
                //    row["CCP Calls "] = "";
                //}
                //int imet = Convert.ToInt32((row["Dr Calls as per Visit"] == "&nbsp;") || (row["Dr Calls as per Visit"] == "-") || (row["Dr Calls as per Visit"] == "") ? "0" : row["Dr Calls as per Visit"]);
                //int idr = Convert.ToInt32((row["%DRVF Cvrg as per Visit"] == "&nbsp;") || (row["%DRVF Cvrg as per Visit"] == "-") || (row["%DRVF Cvrg as per Visit"] == "") ? "0" : row["%DRVF Cvrg as per Visit"]);
                //if (idr != 0)
                //{
                //    row["%DRVF Cvrg as per Visit"] = (Decimal.Divide((imet * 100), idr)).ToString("0.##");
                //}
                if (row["Last Day Reported"] != DBNull.Value)
                {
                    // Get the Excel serial date (double)
                    double lastReportedDouble = Convert.ToDouble(row["Last Day Reported"]);

                    // Convert the Excel serial date to a DateTime
                    DateTime lastReportedDate = DateTime.FromOADate(lastReportedDouble);

                    // Parse the month and year from the provided values
                    int month = int.Parse(smnth);
                    int year = int.Parse(syear);

                    // Create a new DateTime using the given year, month, and the day from the lastReportedDate
                    //     DateTime newDate = new DateTime(year, month, lastReportedDate.Day);

                    // Assign the new DateTime to the "Last Day Reported" column in OADate format
                    // row["Last Day Reported"] = newDate.ToOADate();
                    if (lastReportedDouble != 0)
                    {
                        row["Last Day Reported "] = String.Format("{0} - {1} - {2}", lastReportedDouble, month, year);
                    }
                }

            }
         //   dsts.Tables[0].Columns.Remove("ccp");
        //    dsts.Tables[0].Columns.Remove("CCP Calls");
            dsts.Tables[0].Columns.Remove("Last Day Reported");
            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);

            //        // Perform the division and set the result as a string in the "CCP Calls" column
            //       // row["CCP Calls"] = (ccp / ccpCalls).ToString();
            //         row["CCP Calls"] = "{ccp}/{ccpCalls}";
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }
            //}




            // dsts.Tables[0].Columns.Remove("ccp");


            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");

            DataTable newTable = new DataTable();
            ws.Cell(1, 1).InsertTable(dsts.Tables[0]);


            sentmail(wbook, "Manager MAS", Tomailid);
        }
        catch (Exception e)
        {
            Log("Request error: Manager MAS " + div_code + "__" + e.Message);
        }
    }
    protected void ManagerActivity(string sf_code, string div_code, string smnth, string syear, string Report_Name, string Tomailid)
    {
        try
        {
            int months = (Convert.ToInt32(syear) - Convert.ToInt32(syear)) * 12 + Convert.ToInt32(smnth) - Convert.ToInt32(smnth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth = Convert.ToInt32(smnth);
            int cyear = Convert.ToInt32(syear);
            string Namemnth = Fdt2.ToString("MMM");

            int iMn = 0, iYr = 0;
            System.Data.DataTable dtMnYr = new System.Data.DataTable();
            dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
            dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
            dtMnYr.Columns["INX"].AutoIncrementStep = 1;
            dtMnYr.Columns.Add("MNTH", typeof(int));
            dtMnYr.Columns.Add("YR", typeof(int));

            while (months >= 0)
            {
                if (cmonth == 13)
                {
                    cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
                }
                else
                {
                    iMn = cmonth; iYr = cyear;
                }
                dtMnYr.Rows.Add(null, iMn, iYr);
                months--; cmonth++;
            }
            DB_EReporting db = new DB_EReporting();
            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon_Report"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
            string sProc_Name = "";

            // sProc_Name = "Activity_mr_mnthly_final";
            sProc_Name = "Manager_Activity_Rpt_Auto_Mail";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@Msf_code", sf_code);
            cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
            cmd.Parameters.AddWithValue("@Vacant", "0");
            cmd.CommandTimeout = 1000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();

            //dsts.Tables[0].Columns.RemoveAt(10);
            //dsts.Tables[0].Columns.RemoveAt(12);
            //dsts.Tables[0].Columns.RemoveAt(11);

            //dsts.Tables[0].Columns.RemoveAt(5);

            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);
            //      //  row["CCP Calls"] = "( " + ccp + " / " + ccpCalls + " )";
            //        row["CCP Calls"] = Convert.ToDouble(ccp.ToString()+"/"+ccpCalls.ToString()).ToString();
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }

            //}

            DataTable table = dsts.Tables[0];

            // Find the position (index) of the column you want to replace (in this case "CCP")
            //  int columnIndex = table.Columns.IndexOf("CCP");

            // Remove the "CCP" column
            //    table.Columns.Remove("CCP");

            // Add the "CCP Calls Display" column at the same position (index) where "CCP" was
            //    DataColumn newColumn = new DataColumn("CCP Calls ", typeof(string));
            //  table.Columns.Add(newColumn);
            DataColumn newColumn2 = new DataColumn("Last Day Reported ", typeof(string));
            table.Columns.Add(newColumn2);
            // Move the new column to the same position as the removed column
            //   table.Columns["CCP Calls "].SetOrdinal(columnIndex);

            // Now, you can populate the new column "CCP Calls Display"
            foreach (DataRow row in table.Rows)
            {
                //if (row["CCP Calls"].ToString() != "")
                //{
                //    double ccp = Convert.ToDouble(row["CCP"]);
                //    double ccpCalls = Convert.ToDouble(row["CCP Calls"]);

                //    // Format the fraction and assign to "CCP Calls Display"
                //    row["CCP Calls "] = String.Format("({0}/{1})", ccp, ccpCalls);
                //}
                //else
                //{
                //    row["CCP Calls "] = "";
                //}
                //int imet = Convert.ToInt32((row["Dr Calls as per Visit"] == "&nbsp;") || (row["Dr Calls as per Visit"] == "-") || (row["Dr Calls as per Visit"] == "") ? "0" : row["Dr Calls as per Visit"]);
                //int idr = Convert.ToInt32((row["%DRVF Cvrg as per Visit"] == "&nbsp;") || (row["%DRVF Cvrg as per Visit"] == "-") || (row["%DRVF Cvrg as per Visit"] == "") ? "0" : row["%DRVF Cvrg as per Visit"]);
                //if (idr != 0)
                //{
                //    row["%DRVF Cvrg as per Visit"] = (Decimal.Divide((imet * 100), idr)).ToString("0.##");
                //}
                if (row["Last Day Reported"] != DBNull.Value)
                {
                    // Get the Excel serial date (double)
                    double lastReportedDouble = Convert.ToDouble(row["Last Day Reported"]);

                    // Convert the Excel serial date to a DateTime
                    DateTime lastReportedDate = DateTime.FromOADate(lastReportedDouble);

                    // Parse the month and year from the provided values
                    int month = int.Parse(smnth);
                    int year = int.Parse(syear);

                    // Create a new DateTime using the given year, month, and the day from the lastReportedDate
                    //     DateTime newDate = new DateTime(year, month, lastReportedDate.Day);

                    // Assign the new DateTime to the "Last Day Reported" column in OADate format
                    // row["Last Day Reported"] = newDate.ToOADate();
                    if (lastReportedDouble != 0)
                    {
                        row["Last Day Reported "] = String.Format("{0} - {1} - {2}", lastReportedDouble, month, year);
                    }
                }

            }
            //   dsts.Tables[0].Columns.Remove("ccp");
            //    dsts.Tables[0].Columns.Remove("CCP Calls");
            dsts.Tables[0].Columns.Remove("Last Day Reported");
            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);

            //        // Perform the division and set the result as a string in the "CCP Calls" column
            //       // row["CCP Calls"] = (ccp / ccpCalls).ToString();
            //         row["CCP Calls"] = "{ccp}/{ccpCalls}";
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }
            //}




            // dsts.Tables[0].Columns.Remove("ccp");


            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");

            DataTable newTable = new DataTable();
            ws.Cell(1, 1).InsertTable(dsts.Tables[0]);


            sentmail(wbook, "Manager Activity", Tomailid);
        }
        catch (Exception e)
        {
            Log("Request error: Manager Activity " + div_code + "__" + e.Message);
        }
    }
    protected void DailyActivitySummary(string sf_code, string div_code, string smnth, string syear, string Report_Name, string Tomailid)
    {
        try
        {
          
            DB_EReporting db = new DB_EReporting();
            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon_Report"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
            string sProc_Name = "";

            // sProc_Name = "Activity_mr_mnthly_final";
            sProc_Name = "Daily_activity_summ_MGR_Auto_Mail";
            SqlCommand cmd = new SqlCommand(sProc_Name, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@div_code", Convert.ToInt32(div_code));
            cmd.Parameters.AddWithValue("@sf_code", sf_code);
            cmd.Parameters.AddWithValue("@year", syear);
            cmd.Parameters.AddWithValue("@month", smnth);
            cmd.CommandTimeout = 1000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();

            //dsts.Tables[0].Columns.RemoveAt(10);
            //dsts.Tables[0].Columns.RemoveAt(12);
            //dsts.Tables[0].Columns.RemoveAt(11);

            //dsts.Tables[0].Columns.RemoveAt(5);

            //foreach (DataRow row in dsts.Tables[0].Rows)
            //{
            //    if (row["CCP Calls"].ToString() != "")
            //    {
            //        double ccp = Convert.ToDouble(row["CCP"]);
            //        double ccpCalls = Convert.ToDouble(row["CCP Calls"]);
            //      //  row["CCP Calls"] = "( " + ccp + " / " + ccpCalls + " )";
            //        row["CCP Calls"] = Convert.ToDouble(ccp.ToString()+"/"+ccpCalls.ToString()).ToString();
            //    }
            //    else
            //    {
            //        row["CCP Calls"] = "";
            //    }

            //}

            DataTable table = dsts.Tables[0];

            // Find the position (index) of the column you want to replace (in this case "CCP")
            //  int columnIndex = table.Columns.IndexOf("CCP");

        
        


            var wbook = new XLWorkbook();
            var ws = wbook.Worksheets.Add("tab1");

            DataTable newTable = new DataTable();
            ws.Cell(1, 1).InsertTable(dsts.Tables[0]);


            sentmail(wbook, "Daily Activity Summary", Tomailid);
        }
        catch (Exception e)
        {
            Log("Request error: Daily Activity Summary " + div_code + "__" + e.Message);
        }
    }
    protected void sentmail(XLWorkbook wbook, string Report_Name, string Tomailid)
    {
        SalesForce sf = new SalesForce();
        string strFrmMonth = getMonthNameNew(smnth.ToString());
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);

            memoryStream.Position = 0;


            MailMessage mail = new MailMessage();
            if (Tomailid != "")
            {
                mail.To.Add(Tomailid);
            }
            //if (Ccmailid != "") { mail.CC.Add(Ccmailid); }
            mail.From = new MailAddress("customercare@saneforce.com", "SANeForce");
            //string smtpServer = "smtp.cloudzimail.com";
            //int smtpPort = 587;
            //string smtpUsername = "mobileapp@themismedicare.com";
            //string smtpPassword = "Ho@220823";
            SmtpClient smtp = new SmtpClient("smtp.sendgrid.net", 25);
            //smtp.Credentials = new System.Net.NetworkCredential("apikey", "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");
            smtp.Credentials = new System.Net.NetworkCredential("apikey", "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");
            smtp.EnableSsl = false;
            string currentMonthName = DateTime.Now.ToString("MMMM");
            //MailMessage mail = new MailMessage();
            mail.Subject = " --- " + Report_Name + " " + modename + " From SANeForce... ---";
            mail.Body += "Sir/Madam , <br/>";
            mail.Body += "Here with we have attached " + Report_Name + " " + modename + " for " + strFrmMonth + " - " + syear + " <br/><br/>";
            mail.Body += "Thanking You...<br/><br/>";
            mail.Body += "Regards<br/><br/>";
            mail.Body += "<b>SANeFORCE.</b> <br/>";
            mail.IsBodyHtml = true;
         //   mail.Attachments.Add(new Attachment(memoryStream, "'" + Report_Name + "'.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));
            mail.Attachments.Add(new Attachment(memoryStream, Report_Name + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));
            //SmtpClient smtp = new SmtpClient(smtpServer, smtpPort);
            //smtp.Credentials = new System.Net.NetworkCredential(smtpUsername, smtpPassword);
            //smtp.EnableSsl = true;
            try
            {
                smtp.Send(mail);
                //Page.RegisterStartupScript("UserMsg", "<script>alert('Successfully Send...')</script>");
            }
            catch (Exception ex)
            {
                Exception ex2 = ex;
                string errorMessage = string.Empty;
                Log(ex.Message);
                while (ex2 != null)
                {
                    errorMessage += ex2.ToString();
                    ex2 = ex2.InnerException;
                }
                //Page.RegisterStartupScript("UserMsg", "<script>alert('Sending Failed...')</script>");
            }
        }
    }
    public string getMonthNameNew(string sMonth)
    {
        string sReturn = string.Empty;

        if (sMonth == "01")
        {
            sReturn = "January";
        }
        else if (sMonth == "02")
        {
            sReturn = "February";
        }

        else if (sMonth == "03")
        {
            sReturn = "March";
        }
        else if (sMonth == "04")
        {
            sReturn = "April";
        }
        else if (sMonth == "05")
        {
            sReturn = "May";
        }
        else if (sMonth == "06")
        {
            sReturn = "June";
        }
        else if (sMonth == "07")
        {
            sReturn = "July";
        }
        else if (sMonth == "08")
        {
            sReturn = "August";
        }
        else if (sMonth == "09")
        {
            sReturn = "September";
        }
        else if (sMonth == "10")
        {
            sReturn = "October";
        }
        else if (sMonth == "11")
        {
            sReturn = "November";
        }
        else if (sMonth == "12")
        {
            sReturn = "December";
        }

        return sReturn;
    }
    public static void Log(string logMessage)
    {
        //using (StreamWriter w = File.AppendText(HttpContext.Current.Server.MapPath("/DCR") + "/log_autorepo/log2" + DateTime.Today.ToString("yyy_MM_dd") + ".txt"))
        //{
        //    w.WriteLine("Log Entry :{0} {1} {2}", DateTime.Now.ToLongDateString(), DateTime.Now.ToLongTimeString(), logMessage);
        //    w.WriteLine("-------------------------------");
        //}
    }
}