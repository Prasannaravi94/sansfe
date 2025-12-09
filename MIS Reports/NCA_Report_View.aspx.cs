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
    int Mnth = -1;
    int Yr = -1;
    int slno1 = 0;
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
       // Mnth = Request.QueryString["Mnth"].ToString();
       // Yr = Request.QueryString["yr"].ToString();
        Mnth = Convert.ToInt16(Request.QueryString["Mnth"].ToString());
        Yr = Convert.ToInt16(Request.QueryString["yr"].ToString());
        
   
        sfname = Request.QueryString["sf_name"].ToString();
       
        //lblRegionName.Text = sfname;
        //System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        //string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        //string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);


     
        string sMonth = getMonthName(Mnth) + " - " + Yr.ToString();

       // Fdate2 = Convert.ToDateTime(Fdate);



        lblHead.Text = "NCA Report For the Month " + "<span style='color:red'>" + sMonth + " </span>";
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
    private string getMonthName(int iMonth)
    {
        string sReturn = string.Empty;

        if (iMonth == 1)
        {
            sReturn = "January";
        }
        else if (iMonth == 2)
        {
            sReturn = "February";
        }
        else if (iMonth == 3)
        {
            sReturn = "March";
        }
        else if (iMonth == 4)
        {
            sReturn = "April";
        }
        else if (iMonth == 5)
        {
            sReturn = "May";
        }
        else if (iMonth == 6)
        {
            sReturn = "June";
        }
        else if (iMonth == 7)
        {
            sReturn = "July";
        }
        else if (iMonth == 8)
        {
            sReturn = "August";
        }
        else if (iMonth == 9)
        {
            sReturn = "September";
        }
        else if (iMonth == 10)
        {
            sReturn = "October";
        }
        else if (iMonth == 11)
        {
            sReturn = "November";
        }
        else if (iMonth == 12)
        {
            sReturn = "December";
        }
        return sReturn;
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

        cmd = new SqlCommand("NCA_Report", con);
        cmd.CommandTimeout = 80000;


        cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Sf_Code", sfCode);
            cmd.Parameters.AddWithValue("@div_Code", Convert.ToInt32(divcode));
            
            cmd.Parameters.AddWithValue("@M", Mnth);
            cmd.Parameters.AddWithValue("@Y", Yr);
            
            cmd.CommandTimeout = 150;
      
       
           
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dsts = new DataSet();
            da.Fill(dsts);
            con.Close();
            dtrowClr = dsts.Tables[0].Copy();
            //dsts.Tables[0].Columns.RemoveAt(17); 
            //dsts.Tables[0].Columns.RemoveAt(16);
            // dsts.Tables[0].Columns.RemoveAt(15);
            //dsts.Tables[0].Columns.RemoveAt(14);
           
            
                     
            //dsts.Tables[0].Columns.RemoveAt(2);
            dsts.Tables[0].Columns.RemoveAt(1);
            dsts.Tables[0].Columns.RemoveAt(0);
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

            // AddMergedCells(objgridviewrow, objtablecell, 0, 0, "S.No", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Division Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 3 Mgr", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 2 Mgr", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 1 Mgr", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FieldForce Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "HQ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Designation", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Employee Id", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Position No", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Doj", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Status", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Transaction Date", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Transaction Day", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Activity type", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "NCA type", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "NCA Day", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr Call Count(L+U)", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Chemist Call(L+U)", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Stockist Call(L)", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Remarks", "#0097AC", true);
                
        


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
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }


    protected void Grdprd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
        int RowSpan = 2;
       
        for (int i = Grdprd.Rows.Count - 2; i >= 0; i--)
        {
            GridViewRow currRow = Grdprd.Rows[i];
            GridViewRow prevRow = Grdprd.Rows[i + 1];
            if (currRow.Cells[4].Text == prevRow.Cells[4].Text)
            {

               // string val = prevRow.Cells[0].Text;
                //slno1 += 1;

                //currRow.Cells[0].Text = slno1.ToString();

                currRow.Cells[0].RowSpan = RowSpan;
                prevRow.Cells[0].Visible = false;
                currRow.Cells[1].RowSpan = RowSpan;
                prevRow.Cells[1].Visible = false;
                currRow.Cells[2].RowSpan = RowSpan;
                prevRow.Cells[2].Visible = false;
                currRow.Cells[3].RowSpan = RowSpan;
                prevRow.Cells[3].Visible = false;
                currRow.Cells[4].RowSpan = RowSpan;
                prevRow.Cells[4].Visible = false;
                currRow.Cells[5].RowSpan = RowSpan;
                prevRow.Cells[5].Visible = false;
                currRow.Cells[6].RowSpan = RowSpan;
                prevRow.Cells[6].Visible = false;
                currRow.Cells[7].RowSpan = RowSpan;
                prevRow.Cells[7].Visible = false;
                currRow.Cells[8].RowSpan = RowSpan;
                prevRow.Cells[8].Visible = false;
                currRow.Cells[9].RowSpan = RowSpan;
                prevRow.Cells[9].Visible = false;
                RowSpan++;
            }
            else
            {
                RowSpan = 2;
                //slno1 += 1;

                //currRow.Cells[0].Text = slno1.ToString();

                
               // currRow.Cells[0].Text = currRow.Cells[0].Text;
            }

        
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