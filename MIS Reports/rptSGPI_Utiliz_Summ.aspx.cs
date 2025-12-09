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
public partial class MIS_Reports_rptSGPI_Utiliz_Summ : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    int iMonth = -1;
    int iYear = -1;
    DataSet dsDoctor = null;
    DataSet dsDoctr = null;
    string sMode = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string Prod = string.Empty;
    string Prod_Name = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsmgrsf = new DataSet();
    DataSet dsDoc = null;
    int fldwrk_total = 0;
    int doctor_total = 0;
    int Chemist_total = 0;
    int Stock_toatal = 0;
    int Stock_calls_Seen_Total = 0;
    int ChemistPOB_total = 0;
    int UnListDoc = 0;
    int doc_met_total = 0;
    int doc_calls_seen_total = 0;
    int CSH_calls_seen_total = 0;
    int Dcr_Sub_days = 0;
    int Dcr_Leave = 0;
    double dblCoverage = 0.00;
    int UnLstdoc_calls_seen_total = 0;
    double dblaverage = 0.00;
    DateTime dtCurrent;
    string tot_fldwrk = string.Empty;
    string ChemistPOB_visit = string.Empty;

    string tot_Sub_days = string.Empty;
    string tot_dr = string.Empty;
    string Chemist_visit = string.Empty;
    string Stock_Visit = string.Empty;
    string tot_Stock_Calls_Seen = string.Empty;
    string tot_Dcr_Leave = string.Empty;
    string UnlistVisit = string.Empty;
    string tot_dcr_dr = string.Empty;
    string tot_doc_met = string.Empty;
    string tot_doc_calls_seen = string.Empty;
    string tot_doc_Unlstcalls_seen = string.Empty;
    string tot_CSH_calls_seen = string.Empty;
    string Monthsub = string.Empty;
    string strSf_Code = string.Empty;

    string sCurrentDate = string.Empty;
    DataTable dtrowClr = null;
    List<int> iLstMonth = new List<int>();
    List<int> iLstYear = new List<int>();
    string mode = string.Empty;
    string SGPICode = string.Empty;
    string SGPIName = string.Empty;


    protected void Page_Load(object sender, EventArgs e)
    {

        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["sfcode"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        TMonth = Request.QueryString["TMonth"].ToString();
        TYear = Request.QueryString["TYear"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        mode = Request.QueryString["mode"];
        SGPICode = Request.QueryString["SGPICode"];
        SGPIName = Request.QueryString["SGPIName"];

        Label2.Text = SGPIName;


        lblRegionName.Text = sfname;
        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

        if (mode == "1")
        {

            lblHead.Text = "SGPI Distribution Summary (Sample) for the Month of " + "<span style=color:red>" + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear + "</span>";
          

        }
        else if (mode == "2")
        {

            lblHead.Text = "SGPI Distribution Summary (Input) for the Month of " + "<span style=color:red>" + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear + "</span>";
           
        }


        FillAll_Product1();


    }

    private void FillAll_Product1()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);


        int iMn = 0; int iYr = 0;
        DataTable dtMnYr = new DataTable();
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

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("SGPI_Utiliz_Report", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(divcode));
        cmd.Parameters.AddWithValue("@Msf_code", sfCode);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.Parameters.AddWithValue("@fromyear", FYear);
        cmd.Parameters.AddWithValue("@frommonth", FMonth);
        cmd.Parameters.AddWithValue("@toyear", TYear);
        cmd.Parameters.AddWithValue("@tomonth", TMonth);
        cmd.Parameters.AddWithValue("@prdinpu", SGPICode);
        cmd.Parameters.AddWithValue("@type", mode);
        cmd.CommandTimeout = 300;

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();
        //dsts.Tables[0].Columns.RemoveAt(6);
        dsts.Tables[0].Columns.RemoveAt(4);
        dsts.Tables[0].Columns.RemoveAt(2);
        GrdPrdExp.DataSource = dsts;
        GrdPrdExp.DataBind();

    }

  
    protected void GrdPrdExp_RowCreated(object sender, GridViewRowEventArgs e)
    {
      
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //
                #region Object
                //Creating a gridview object            
                GridView objGridView = (GridView)sender;

                //Creating a gridview row object
                GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
                //Creating a table cell object
                TableCell objtablecell = new TableCell();
                GridViewRow objgridviewrow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
                //Creating a table cell object
                TableCell objtablecell1 = new TableCell();


                #endregion
                //
                #region Merge cells

                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "BU", "#0097AC", true);

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Speciality", "#0097AC", true);
              
                



                int months = (Convert.ToInt32(Request.QueryString["TYear"].ToString()) - Convert.ToInt32(Request.QueryString["FYear"].ToString())) * 12 + Convert.ToInt32(Request.QueryString["TMonth"].ToString()) - Convert.ToInt32(Request.QueryString["FMonth"].ToString()); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                int cmonth = Convert.ToInt32(Request.QueryString["FMonth"].ToString());
                int cyear = Convert.ToInt32(Request.QueryString["FYear"].ToString());




                SalesForce sf = new SalesForce();

                for (int i = 0; i <= months; i++)
                {
                    iLstMonth.Add(cmonth);
                    iLstYear.Add(cyear);
                    string sTxt = "&nbsp;" + sf.getMonthName(cmonth.ToString()) + "-" + cyear;
                    AddMergedCells(objgridviewrow, objtablecell, 0, 2, sTxt, "#0097AC", true);
                    AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, "No. of Drs", "#0097AC", true);
                    AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, "Qty", "#0097AC", true);
                    cmonth = cmonth + 1;

                    if (cmonth == 13)
                    {
                        cmonth = 1;
                        cyear = cyear + 1;
                    }
                }

                AddMergedCells(objgridviewrow, objtablecell, 0, 2, "Total", "#0097AC", true);
                AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, "No. of Drs", "#0097AC", true);
                AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, "Qty", "#0097AC", true);
                //
                objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
                objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
                //
                #endregion
                //
            }
        
        

         
        
    }

    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Style.Add("background-color", backcolor);
        //if (celltext == "Total")
        //{
        //    objtablecell.Style.Add("color", "red");
        //}
        //else
        //{
        objtablecell.Style.Add("color", "white");
        //}
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void GrdPrdExp_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int iInx = e.Row.RowIndex;
            for (int i = 3, j = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text != "0")
                {
                    HyperLink hLink = new HyperLink();
                    hLink.Text = e.Row.Cells[i].Text;
                    //string Prd_code = dtrowClr.Rows[iInx][1].ToString();
                    //string Prd_Name = dtrowClr.Rows[iInx][2].ToString();
                    //int cMnth = iLstMonth[j];
                    //int cYr = iLstYear[j];

                    //if (cMnth == 12)
                    //{
                    //    sCurrentDate = "01-01-" + (cYr + 1).ToString();
                    //}
                    //else
                    //{
                    //    sCurrentDate = (cMnth + 1).ToString() + "-01-" + cYr.ToString();
                    //}

                    //hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp('" + sfCode.ToString() + "', '" + sfname + "', '" + cyear + "', '" + cmonth + "', '" + drFF["Product_Detail_Name"] + "', '" + drFF["Product_Code_SlNo"] + "','" + sCurrentDate + "')");
                    //hLink.Attributes.Add("href", "javascript:show('" + sfCode + "', '" + sfname + "', '" + cYr + "', '" + cMnth + "','" + Prd_Name + "','" + Prd_code + "', '" + sCurrentDate + "','" + mode + "')");
                    //hLink.ToolTip = "Click here";
                    //hLink.ForeColor = System.Drawing.Color.Blue;
                    //e.Row.Cells[i].Controls.Add(hLink);
                    //int k = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                    //e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[k][5].ToString()));
                    j++;
                }


                if (e.Row.Cells[i].Text == "0" || e.Row.Cells[i].Text == "-")
                {
                    e.Row.Cells[i].Text = "";
                }
                e.Row.Cells[i].Attributes.Add("align", "center");

            }

            if (dtrowClr.Rows[iInx][1].ToString() == "Total")
            {
                e.Row.Attributes.Add("style", "background-color:LightBlue;font-bold:true;font-size:14px;Color:Red;border-color:Black");
                e.Row.Cells[0].Text = "";
                e.Row.Cells[1].Text = "Total";
                e.Row.Cells[1].Attributes.Add("align", "center");
            }
        }
    }

          

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlbutton;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }
    public static void PrintWebControl(Control ControlToPrint)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ControlToPrint is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage);
            ((WebControl)ControlToPrint).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ControlToPrint);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();

    }


    protected void btnClose_Click(object sender, EventArgs e)
    {

    }

  

}
