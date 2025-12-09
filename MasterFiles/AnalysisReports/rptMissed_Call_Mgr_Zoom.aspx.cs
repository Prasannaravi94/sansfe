using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Text;
using Bus_EReport;
using System.Net;
using System.Data.SqlClient;
using DBase_EReport;

public partial class AnalysisReports_rptMissed_Call_Mgr_Zoom : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string MrsfCode = string.Empty;
    string sfName = string.Empty;
    string div_code = string.Empty;
    string Mnthyr = string.Empty;
    string FYear = string.Empty;
    string Fmonth = string.Empty;
    string TYear = string.Empty;
    string Tmonth = string.Empty;
    string Monthd = string.Empty;
    string Mode = string.Empty;
    int Month=-1;

    protected void Page_Load(object sender, EventArgs e)
    {

          sfName = Request.QueryString["Mrsf_name"].ToString();
          MrsfCode = Request.QueryString["Mrsf_code"].ToString();
          sfCode = Request.QueryString["sfcode"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        Fmonth = Request.QueryString["FMonth"].ToString();
        TYear = Request.QueryString["Tyr"].ToString();
        Tmonth = Request.QueryString["Tmon"].ToString(); 
            div_code = Request.QueryString["div_code"].ToString();


        //Month = Convert.ToInt32(Request.QueryString["Month"].ToString());
        //  System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        //  string strMonthName = mfi.GetMonthName(Month).ToString();
         
         // lblHead.Text = "Missed Call Report of " + sfName + " " + "for" + " " + strMonthName + " " + Year;
          BindGrid();
                
           
    } 

    private void BindGrid()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(Tmonth) - Convert.ToInt32(Fmonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(Fmonth);
        int cyear = Convert.ToInt32(FYear);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //dtMnYr.Rows.Add(null, Convert.ToInt32(Request.QueryString["FMonth"].ToString()), Convert.ToInt32(Request.QueryString["Fyear"].ToString()));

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

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        //sProc_Name = "MissedCall";
        //sProc_Name = "MissedCall_Mgr";
        sProc_Name = "GetMissedDoc_Details";


        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        
        cmd.Parameters.AddWithValue("@Msfcode", sfCode);
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Mr_sfCode", MrsfCode);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 6000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        // dtrowClr = dsts.Tables[0].Copy(); 
        grdRemarks.DataSource = dsts;
        grdRemarks.DataBind();
        //DataSet dsRemarks = new DataSet();
        //DCR Dcr=new DCR();
        //dsRemarks = Dcr.GetMissedDoc_Details(sfCode,div_code, MrsfCode,Mnthyr);
        //if (dsRemarks.Tables[0].Rows.Count > 0)
        //{
        //    grdRemarks.DataSource = dsRemarks;
        //    grdRemarks.DataBind(); 
        //}
        //else
        //{
        //    grdRemarks.DataSource = dsRemarks;
        //    grdRemarks.DataBind(); 
        //}
    }

     
}