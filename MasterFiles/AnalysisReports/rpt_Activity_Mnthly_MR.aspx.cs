//
#region Assembly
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
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using System.Net;
using System.Web.UI.DataVisualization.Charting;
using DBase_EReport;
using System.Data.SqlClient;
#endregion
//
#region MIS_Reports_Activity_Mnthly_MR
public partial class MasterFiles_AnalysisReports_rpt_Activity_Mnthly_MR : System.Web.UI.Page
{
    //
    #region variables
    DataSet dsDoctor = null;
    DataSet dsDCR = null;
    DataSet dsmgrsf = new DataSet();
    DataTable dtMnYr = new DataTable();
    SalesForce sf = new SalesForce();

    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    DataTable dtrowClr = new DataTable();
    List<int> iLstColCnt = new List<int>();

    int tot_miss = 0, TempValue = 0, iTtlMnth = 0, iTtl_Visit = 0;
    int fldwrk_total = 0;
    int doctor_total = 0;
    int doc_met_total = 0;
    int doc_calls_seen_total = 0;
    double dblCoverage = 0.00;
    double dblCatg = 0.00;
    double dblaverage = 0.00;
    DateTime dtCurrent;
    string tot_fldwrk = string.Empty;
    string tot_dr = string.Empty;
    string tot_dcr_dr = string.Empty;
    string tot_doc_met = string.Empty;
    string tot_doc_calls_seen = string.Empty;
    string sCurrentDate = string.Empty;
    string sType = string.Empty, sLvl = "";
    #endregion
    //
    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        string sf_name = Request.QueryString["sf_name"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["Frm_Month"].ToString();
        FYear = Request.QueryString["Frm_year"].ToString();
        TMonth = Request.QueryString["To_Month"].ToString();
        TYear = Request.QueryString["To_year"].ToString();

        string strFrmMonth = sf.getMonthName(FMonth.Trim());
        string strToMonth = sf.getMonthName(TMonth.Trim());


        lblHead.Text = "Rep Monthly Activity Summary Between  - " + strFrmMonth.Substring(0, 3) + " " + FYear + "  To  " + strToMonth.Substring(0, 3) + " " + TYear;
        LblForceName.Text = "Field Force Name : " + sf_name;
        FillCatg();
    }
    //
    #endregion
    //
    #region getMonthName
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
    #endregion
    //
    #region btnPrint_Click
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }
    #endregion
    //
    #region btnExcel_Click
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string Export = this.Page.Title;
        string attachment = "attachment; filename=" + Export + ".xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
    #endregion
    //
    #region btnPDF_Click
    protected void btnPDF_Click(object sender, EventArgs e)
    {
        string strFileName = "rptTPView";
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=" + strFileName + ".pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 4f);
        iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();
    }
    #endregion
    //
    #region PrintWebControl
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
    //
    #endregion
    //
    #region FillCatg
    private void FillCatg()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);
        iTtlMnth = months;

        int iMn = 0, iYr = 0;
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //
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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        //string sqry = "EXEC visit_fixation_Cat " + Convert.ToInt32(div_code) + ",'" + ddlFieldForce.SelectedValue.ToString() + "',"+dtMnYr+"";
        string sProc_Name = "";

        // sProc_Name = "Activity_mr_mnthly_final";
        //sProc_Name = "Activity_Mr_Mnthly_Final_Test";
        sProc_Name = "Activity_Mr_Mnthly_Final_Test_AddPosition";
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
        dtrowClr = dsts.Tables[0].Copy();
        //dsts.Tables[0].Columns.RemoveAt(10);
        dsts.Tables[0].Columns.RemoveAt(13);
        dsts.Tables[0].Columns.RemoveAt(11);

        dsts.Tables[0].Columns.RemoveAt(5);
        GrdFixationMode.DataSource = dsts;
        GrdFixationMode.DataBind();
    }
    #endregion
    //
    #region GrdFixationMode_RowCreated
    protected void GrdFixationMode_RowCreated(object sender, GridViewRowEventArgs e)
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

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell3 = new TableCell();
            #endregion
            //
            #region Merge cells
            //
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "S.No", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "BU", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 3 Mgr", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 2 Mgr", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Level 1 Mgr", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FieldForce Name", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "HQ", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Designation", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Emp Code", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "DOJ", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Position No", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Month", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Work Days", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Sunday & Holiday", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Leave", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "NCA", "#008080", true);
            // AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FWD", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "FDW", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr-Lca", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "CCP Calls", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "CCP %", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr-U", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "DrCA-L", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "DrCA-T", "#008080", true);


            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "%Dr Cvrg", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Actual Drs To be Met", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Actual Drs Met", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "%Dr Cvrg Prorate", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "%DrVF Cvrg", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr Calls as per Visit", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "%DRVF Cvrg as per Visit", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Missed Dr", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "MissDrCalls", "#008080", true);


            //AddMergedCells(objgridviewrow, objtablecell, 0, 0, "TP Calls", "#008080", true);
            //AddMergedCells(objgridviewrow, objtablecell, 0, 0, "TP (%)", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "CH L Calls", "#008080", true);


            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "CH U Calls", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "CH T", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "CH CA", "#008080", true);


            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "POB (DR + Ch)", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "POB Count", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "St L", "#008080", true);

            //  AddMergedCells(objgridviewrow, objtablecell, 0, 0, "St U", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "St T", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "St CA", "#008080", true);

            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Joint Calls", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr Added", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Dr Deleted", "#008080", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, 0, "Last Day Reported", "#008080", true);
            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);

            //
            #endregion
            //
        }
    }
    //
    #region AddMergedCells
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "#FFFFFF");
        objtablecell.Style.Add("font-size", "12px");
        objtablecell.Style.Add("border-color", "#000000");
        objtablecell.Style.Add("Height", "35px");

        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = true;
        objgridviewrow.Cells.Add(objtablecell);
    }
    #endregion
    //
    #endregion
    //    
    #region GrdFixationMode_RowDataBound
    protected void GrdFixationMode_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations            
            //int iEnd = e.Row.Cells.Count;
            //e.Row.Cells[iTtl_Visit + ((iTtl_Visit - 3) / 3) + 13].Text = (Convert.ToInt32(e.Row.Cells[8].Text == "&nbsp;" ? "0" : e.Row.Cells[8].Text) - Convert.ToInt32(e.Row.Cells[iEnd - 1].Text == "&nbsp;" ? "0" : e.Row.Cells[iEnd - 1].Text)).ToString();
            //e.Row.Cells[iEnd-1].Visible = false;
            //e.Row.Cells[iTtl_Visit + ((iTtl_Visit - 3) / 3) + 13].ForeColor = System.Drawing.Color.Red;
            //
            for (int i = 11, j = 0; i < e.Row.Cells.Count; i++)
            {
                e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0") ? "" : e.Row.Cells[i].Text;
            }
            //
            try
            {
                e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[indx][11].ToString()));
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }
            //
            #endregion
            //
            if (e.Row.Cells[11].Text != "&nbsp;")
            {
                var result = e.Row.Cells[11].Text.Aggregate("", (res, c) => res + ((byte)c).ToString("X"));
                if (Convert.ToInt32(result) > 40)
                {
                    e.Row.Cells[11].Text = (Convert.ToInt32(result) - 31).ToString();
                }
                if (e.Row.Cells[42].Text != "")
                {
                    e.Row.Cells[42].Text = e.Row.Cells[42].Text + " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["MNTH"].ToString() + " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["YR"].ToString();
                }
                else
                {
                    e.Row.Cells[42].Text = "";
                }
                if (e.Row.Cells[19].Text == "")
                {
                    e.Row.Cells[19].Text = "0";
                }
                if (e.Row.Cells[18].Text != "")
                {
                    e.Row.Cells[18].Text = "( " + e.Row.Cells[19].Text + " / " + e.Row.Cells[18].Text + " )";
                }
                else
                {
                    e.Row.Cells[18].Text = "";
                }


                int imet = Convert.ToInt32((e.Row.Cells[26].Text == "&nbsp;") || (e.Row.Cells[26].Text == "-") || (e.Row.Cells[26].Text == "") ? "0" : e.Row.Cells[26].Text);
                int idr = Convert.ToInt32((e.Row.Cells[27].Text == "&nbsp;") || (e.Row.Cells[27].Text == "-") || (e.Row.Cells[27].Text == "") ? "0" : e.Row.Cells[27].Text);
                if (idr != 0)
                {
                    e.Row.Cells[27].Text = (Decimal.Divide((imet * 100), idr)).ToString("0.##");
                }
                //if (e.Row.Cells[29].Text != "")
                //{
                //    int imiss = 250 - Convert.ToInt32(e.Row.Cells[29].Text);
                //    int miss = Convert.ToInt32(e.Row.Cells[29].Text);
                //    e.Row.Cells[26].Text = imiss.ToString();

                //    e.Row.Cells[27].Text = (Decimal.Divide((miss * 100), 250)).ToString("0.##");


                //}
                e.Row.Cells[11].Text = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["MNTH"].ToString()).Substring(0, 3) +
                    " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["YR"].ToString();

                e.Row.Cells[2].Attributes.Add("align", "left");
                e.Row.Cells[11].Attributes.Add("align", "left");
                e.Row.Cells[11].Attributes.Add("style", "color:#0000CD;");
                e.Row.Cells[11].Font.Bold = true;
                e.Row.Cells[1].Wrap = false;
                e.Row.Cells[2].Wrap = false;
                e.Row.Cells[3].Wrap = false;
                e.Row.Cells[4].Wrap = false;
                e.Row.Cells[5].Wrap = false;
                e.Row.Cells[6].Wrap = false;
                e.Row.Cells[7].Wrap = false;
                e.Row.Cells[8].Wrap = false;
                e.Row.Cells[9].Wrap = false;
                e.Row.Cells[11].Wrap = false;
                e.Row.Cells[42].Wrap = false;
                e.Row.Cells[19].Visible = false;
                e.Row.Cells[18].Wrap = false;

            }
            e.Row.Cells[1].Attributes.Add("align", "left");
            e.Row.Cells[2].Attributes.Add("align", "left");
            e.Row.Cells[3].Attributes.Add("align", "left");
            e.Row.Cells[4].Attributes.Add("align", "left");
            e.Row.Cells[5].Attributes.Add("align", "left");
            e.Row.Cells[6].Attributes.Add("align", "left");
            e.Row.Cells[7].Attributes.Add("align", "left");
            e.Row.Cells[8].Attributes.Add("align", "left");
            e.Row.Cells[9].Attributes.Add("align", "left");
            e.Row.Cells[11].Attributes.Add("align", "left");
        }
        //
        #region merge columns
        int RowSpan = 2;
        for (int i = GrdFixationMode.Rows.Count - 2; i >= 0; i--)
        {
            GridViewRow currRow = GrdFixationMode.Rows[i];
            GridViewRow prevRow = GrdFixationMode.Rows[i + 1];
            if (currRow.Cells[0].Text == prevRow.Cells[0].Text)
            {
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
                RowSpan += 1;
            }
            else
            {
                RowSpan = 2;
            }
        }



        #endregion
        //
    }
    #endregion
    //

    #region GrdFixationMode_RowDataBound
    protected void GrdFixationMode_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations            
            //int iEnd = e.Row.Cells.Count;
            //e.Row.Cells[iTtl_Visit + ((iTtl_Visit - 3) / 3) + 13].Text = (Convert.ToInt32(e.Row.Cells[8].Text == "&nbsp;" ? "0" : e.Row.Cells[8].Text) - Convert.ToInt32(e.Row.Cells[iEnd - 1].Text == "&nbsp;" ? "0" : e.Row.Cells[iEnd - 1].Text)).ToString();
            //e.Row.Cells[iEnd-1].Visible = false;
            //e.Row.Cells[iTtl_Visit + ((iTtl_Visit - 3) / 3) + 13].ForeColor = System.Drawing.Color.Red;
            //
            for (int i = 11, j = 0; i < e.Row.Cells.Count; i++)
            {
                e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0") ? "" : e.Row.Cells[i].Text;
            }
            //
            try
            {
                e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[indx][11].ToString()));
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }
            //
            #endregion
            //
            if (e.Row.Cells[11].Text != "&nbsp;")
            {
                var result = e.Row.Cells[11].Text.Aggregate("", (res, c) => res + ((byte)c).ToString("X"));
                if (Convert.ToInt32(result) > 40)
                {
                    e.Row.Cells[11].Text = (Convert.ToInt32(result) - 31).ToString();
                }
                if (e.Row.Cells[45].Text != "")
                {
                    e.Row.Cells[45].Text = e.Row.Cells[45].Text + " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["MNTH"].ToString() + " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["YR"].ToString();
                }
                else
                {
                    e.Row.Cells[45].Text = "";
                }
                if (e.Row.Cells[19].Text == "")
                {
                    e.Row.Cells[19].Text = "0";
                }
                if (e.Row.Cells[18].Text == "")
                {
                    e.Row.Cells[18].Text = "0";
                }
                string ccp = e.Row.Cells[18].Text;
                if (ccp == "")
                {
                    ccp = "0";
                }

                if (e.Row.Cells[18].Text != "")
                {
                    e.Row.Cells[18].Text = "( " + e.Row.Cells[19].Text + " / " + e.Row.Cells[18].Text + " )";
                }
                else
                {
                    e.Row.Cells[18].Text = "0";
                }
                if (ccp != "0")
                {
                    e.Row.Cells[19].Text = (Decimal.Divide((Convert.ToInt32(e.Row.Cells[19].Text) * 100), Convert.ToInt32(ccp))).ToString("0.##");
                }

                int imet = Convert.ToInt32((e.Row.Cells[29].Text == "&nbsp;") || (e.Row.Cells[29].Text == "-") || (e.Row.Cells[29].Text == "") ? "0" : e.Row.Cells[29].Text);
                int idr = Convert.ToInt32((e.Row.Cells[30].Text == "&nbsp;") || (e.Row.Cells[30].Text == "-") || (e.Row.Cells[30].Text == "") ? "0" : e.Row.Cells[30].Text);
                if (idr != 0)
                {
                    e.Row.Cells[30].Text = (Decimal.Divide((imet * 100), idr)).ToString("0.##");
                }
                //if (e.Row.Cells[29].Text != "")
                //{
                //    int imiss = 250 - Convert.ToInt32(e.Row.Cells[29].Text);
                //    int miss = Convert.ToInt32(e.Row.Cells[29].Text);
                //    e.Row.Cells[26].Text = imiss.ToString();

                //    e.Row.Cells[27].Text = (Decimal.Divide((miss * 100), 250)).ToString("0.##");


                //}
                e.Row.Cells[11].Text = sf.getMonthName(dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["MNTH"].ToString()).Substring(0, 3) +
                    " - " + dtMnYr.Rows[Convert.ToInt32(e.Row.Cells[11].Text) - 1]["YR"].ToString();

                e.Row.Cells[2].Attributes.Add("align", "left");
                e.Row.Cells[11].Attributes.Add("align", "left");
                e.Row.Cells[11].Attributes.Add("style", "color:#0000CD;");
                e.Row.Cells[11].Font.Bold = true;
                e.Row.Cells[1].Wrap = false;
                e.Row.Cells[2].Wrap = false;
                e.Row.Cells[3].Wrap = false;
                e.Row.Cells[4].Wrap = false;
                e.Row.Cells[5].Wrap = false;
                e.Row.Cells[6].Wrap = false;
                e.Row.Cells[7].Wrap = false;
                e.Row.Cells[8].Wrap = false;
                e.Row.Cells[9].Wrap = false;
                e.Row.Cells[11].Wrap = false;
                e.Row.Cells[45].Wrap = false;
                e.Row.Cells[20].Visible = false;
                e.Row.Cells[19].Wrap = false;

            }
            e.Row.Cells[1].Attributes.Add("align", "left");
            e.Row.Cells[2].Attributes.Add("align", "left");
            e.Row.Cells[3].Attributes.Add("align", "left");
            e.Row.Cells[4].Attributes.Add("align", "left");
            e.Row.Cells[5].Attributes.Add("align", "left");
            e.Row.Cells[6].Attributes.Add("align", "left");
            e.Row.Cells[7].Attributes.Add("align", "left");
            e.Row.Cells[8].Attributes.Add("align", "left");
            e.Row.Cells[9].Attributes.Add("align", "left");
            e.Row.Cells[11].Attributes.Add("align", "left");
        }
        //
        #region merge columns
        int RowSpan = 2;
        for (int i = GrdFixationMode.Rows.Count - 2; i >= 0; i--)
        {
            GridViewRow currRow = GrdFixationMode.Rows[i];
            GridViewRow prevRow = GrdFixationMode.Rows[i + 1];
            if (currRow.Cells[0].Text == prevRow.Cells[0].Text)
            {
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
                RowSpan += 1;
            }
            else
            {
                RowSpan = 2;
            }
        }



        #endregion
        //
    }
    #endregion
    //

}
//
#endregion