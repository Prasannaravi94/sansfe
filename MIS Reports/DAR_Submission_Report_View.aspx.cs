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
using DBase_EReport;
using System.Data.SqlClient;

public partial class MIS_Reports_DAR_Submission_Report_View : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    int iMonth = -1;
    int iYear = -1;
    DataSet dsDoctor = null;
    string sMode = string.Empty;
    string Fdate = string.Empty;
    string Tdate = string.Empty;

    string Prod = string.Empty;
    string Prod_Name = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsmgrsf = new DataSet();
    DataSet dsDoc = null;
    DataSet dsLeave = null;
    string Monthsub = string.Empty;
    string tot_dr = string.Empty;
    string Days = string.Empty;
    string strSf_Code = string.Empty;
    string sCurrentDate = string.Empty;
    DateTime dtCurrent;
    string sts = string.Empty;
    DataSet dsSales = new DataSet();
    DataTable dtrowClr = null;
    List<int> iLstMonth = new List<int>();
    List<int> iLstYear = new List<int>();
    int total = 0;
    int total2 = 0;
    int total3 = 0;
    int total4 = 0;
    int fulltotal = 0;
    string tot = string.Empty;
    DateTime Fdate2;
    DateTime Tdate2;

    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["sfcode"].ToString();
        Fdate = Request.QueryString["txtEffFrom"].ToString();
        
   
        sfname = Request.QueryString["sf_name"].ToString();
        sts = Request.QueryString["sts"].ToString();
        lblRegionName.Text = sfname;
        //System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        //string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        //string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);



       

        Fdate2 = Convert.ToDateTime(Fdate);
        


        lblHead.Text = "DAR Submission Report " + "<span style='color:red'>" + Fdate2.ToString("MMM") + " " + Fdate2.Day + " " + Fdate2.Year + "</span>" ;
        lblIDMonth.Visible = false;
        lblIDYear.Visible = false;
        FillSample_Prd();
        //if (Detailed == "1")
        //{
        //    FillSF_Leave_Type();
        //}
        //else
        //{
        //    FillSF();
        //}   

    }

    private void FillSample_Prd()
    {
       

        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
       

           // SqlCommand cmd = new SqlCommand("Leave_Status_DCR_Periodically", con);
        SqlCommand cmd = null;
        if (sts == "All")
        {
            cmd = new SqlCommand("DAR_Submission_Report_All", con);
        


            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Sf_Code", sfCode);
            cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(divcode));
            
            cmd.Parameters.AddWithValue("@Fdate", Fdate2.ToString("MM/dd/yyyy"));
            
            cmd.CommandTimeout = 150;
        }
        else if (sts == "S")
        {
            cmd = new SqlCommand("DAR_Submission_Report_Submit", con);



            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Sf_Code", sfCode);
            cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(divcode));
            cmd.Parameters.AddWithValue("@Fdate", Fdate2.ToString("MM/dd/yyyy"));
            cmd.CommandTimeout = 150;
        }
        else if (sts == "NS")
        {
            cmd = new SqlCommand("DAR_Submission_Report_Not_Submit", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Sf_Code", sfCode);
            cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(divcode));
            cmd.Parameters.AddWithValue("@Fdate", Fdate2.ToString("MM/dd/yyyy"));
            cmd.CommandTimeout = 150;
        }
           
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();
            dtrowClr = dsts.Tables[0].Copy();
            dsts.Tables[0].Columns.RemoveAt(20);
            dsts.Tables[0].Columns.RemoveAt(19);
            dsts.Tables[0].Columns.RemoveAt(18); 
            dsts.Tables[0].Columns.RemoveAt(17);
            dsts.Tables[0].Columns.RemoveAt(16);
            dsts.Tables[0].Columns.RemoveAt(15);
            dsts.Tables[0].Columns.RemoveAt(14);
            dsts.Tables[0].Columns.RemoveAt(2);
            dsts.Tables[0].Columns.RemoveAt(1);
            Grdprd.DataSource = dsts;
            Grdprd.DataBind();
        

    }

    protected void Grdprd_RowCreated(object sender, GridViewRowEventArgs e)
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
                GridViewRow objgridviewrow1 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
                //Creating a table cell object
                TableCell objtablecell1 = new TableCell();
                #endregion
                //
                #region Merge cells

                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "S.No", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Division Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 3 Mgr", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 2 Mgr", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 1 Mgr", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FieldForce Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "HQ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Designation", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Employee Code", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Doj", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "  Last DAR  ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "  Pending DAR  ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "User Status", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Status", "#0097AC", true);
                
        


                SalesForce sf = new SalesForce();

               
                objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
                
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
        objtablecell.Style.Add("color", "black");
        objtablecell.Style.Add("border-color", "black");
      
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void Grddar_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //for (int i = 5, j = 0; i < e.Row.Cells.Count; i++)
            //{
            //    if (e.Row.Cells[i].Text != "0")
            //    {
                    int iInx = e.Row.RowIndex;
                    int k = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                    e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[k][15].ToString()));
                     e.Row.Cells[10].Attributes.Add("align", "center");
            e.Row.Cells[13].Attributes.Add("align", "center");
            e.Row.Cells[12].Attributes.Add("align", "center");
            e.Row.Cells[11].Attributes.Add("align", "center");
            //    }
            //}

        }
        }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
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

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=DCRView.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        form1.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {

    }
}