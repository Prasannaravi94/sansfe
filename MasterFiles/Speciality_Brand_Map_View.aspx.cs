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

using System.Collections;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;
public partial class MasterFiles_AnalysisReports_Speciality_Brand_Map_View : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsdcr = null;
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
    string Join_Date = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDoc = null;
    string tot_docSeen = "";
    string tot_Mor = "";
    string tot_Eve = "";
    string tot_Both = "";
    string tot_fldwrkDays = "";
    string strFieledForceName = string.Empty;
    string mode = string.Empty;
    string Sf_CodeMGR = string.Empty;
    DataTable dtrowClr = new DataTable();
    DataTable dtrowClr2 = new DataTable();
    List<int> iLstMonth = new List<int>();
    List<int> iLstYear = new List<int>();
    int seen = 0;
    int Fw = 0;

    int Tot_Count = 0;
    ArrayList Values = new ArrayList();

    DataSet dsts = new DataSet();
    string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();



    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            div_code = Session["div_code"].ToString();
            ////sMode = Request.QueryString["cMode"].ToString();
            //sf_code = Request.QueryString["sfcode"].ToString();
            //FMonth = Request.QueryString["FMnth"].ToString();
            //FYear = Request.QueryString["FYear"].ToString();

            lblHead.Text = "Product Promotion - Grid  ";
            FillReport();
        }
    }


    private void FillReport()
    {
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        sProc_Name = "Speciality_Brand_Map_Report";  
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Order", "ASC");
        cmd.CommandTimeout = 150;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();
     
        if (dsts.Tables[0].Rows.Count > 0)
        {
            GrdFixation.DataSource = dsts;
            GrdFixation.DataBind();
        }
    }


    protected void LinkBtn_Click(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        SqlConnection con = new SqlConnection(strConn);

        string sProc_Name = "";
        //if ((lblMonthExc.Text) == "Territory")
        {
            sProc_Name = "Speciality_Brand_Map_Report";  //rptMgr_Coverage_Detail
            SqlCommand cmd = new SqlCommand(sProc_Name, con);

            if (dir1 == SortDirection.Ascending)
            {
                dir1 = SortDirection.Descending;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Order", "DSC");
            }
            else
            {
                dir1 = SortDirection.Ascending;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Order", "ASC");
            }

            cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));           
            cmd.CommandTimeout = 600;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dsts);
            dtrowClr = dsts.Tables[0].Copy();
        }

        if (dsts.Tables[0].Rows.Count > 0)
        {
            GrdFixation.DataSource = dsts;
            GrdFixation.DataBind();
            //this.FillReport();
        }
    }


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

    public override void VerifyRenderingInServerForm(Control txt_salutaion)
    {
        /* Verifies that the control is rendered */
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


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            HyperLink hlink = new HyperLink();

            #region Merge cells

            DB_EReporting db = new DB_EReporting();
            string strQry = "";

            strQry = " select  c.Product_Grp_Name,count(distinct(Product_Brand_Sl_No)) as maxcount" +
                 " from Map_Splty_Brand a, Mas_Product_Brand b,Mas_Product_Group c,Mas_Doctor_Speciality d  " +
                 " where a.Division_Code=b.Division_Code and b.Division_Code=c.Division_Code and c.Division_Code=d.Division_Code " +
                 "and a.Doc_Special_Code=d.Doc_Special_Code and a.Product_Cat_Code=c.Product_Grp_Code  " +
                 "and a.Product_Brd_Code=b.Product_Brd_Code and Doc_Special_Active_Flag=0 and Product_Grp_Active_Flag=0 " +
                 "and c.Product_Grp_Name='Optional Promotion'" +
                 " and Product_Brd_Active_Flag=0 and a.Division_Code='" + div_code + "' group by c.Product_Grp_Name  ";
               
                dsDoctor = db.Exec_DataSet(strQry);


                string strQry1 = "";

                strQry1 = " select  c.Product_Grp_Name,count(distinct(Product_Brand_Sl_No)) as maxcount" +
                " from Map_Splty_Brand a, Mas_Product_Brand b,Mas_Product_Group c,Mas_Doctor_Speciality d  " +
                " where a.Division_Code=b.Division_Code and b.Division_Code=c.Division_Code and c.Division_Code=d.Division_Code " +
                "and a.Doc_Special_Code=d.Doc_Special_Code and a.Product_Cat_Code=c.Product_Grp_Code  " +
                "and a.Product_Brd_Code=b.Product_Brd_Code and Doc_Special_Active_Flag=0 and Product_Grp_Active_Flag=0 " +
                "and c.Product_Grp_Name='Compulsory Promotion'" +
                " and Product_Brd_Active_Flag=0 and a.Division_Code='" + div_code + "' group by c.Product_Grp_Name  ";

                dsdcr = db.Exec_DataSet(strQry1);

                int iCnt = 0;
                int iCnt1 = 0;
                if (dsDoctor.Tables[0].Rows.Count > 0)
                {
                    iCnt = Convert.ToInt32(dsDoctor.Tables[0].Rows[0]["maxcount"]);
                }
                if (dsdcr.Tables[0].Rows.Count > 0)
                {
                    iCnt1 = Convert.ToInt32(dsdcr.Tables[0].Rows[0]["maxcount"]);
                }

            AddMergedCells(objgridviewrow, objtablecell, 2, 0, "S.No", "#0097AC", true);
            AddMergedCellsLink(objgridviewrow, objtablecell, hlink, 2, 0, "Speciality", "#0097AC", true);
           

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();

            //AddMergedCells(objgridviewrow2, objtablecell2, 0, 1, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
            //AddMergedCells(objgridviewrow, objtablecell, 2, 0, "POB Amount", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell,  0, iCnt1, "Compulsary Promotion", "#0097AC", true);
            for (int j = 1; j <= iCnt1; j++)
            {
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, (j.ToString()), "#0097AC", true);
            }

            AddMergedCells(objgridviewrow, objtablecell,  0, iCnt, "Optional Promotion", "#0097AC", true);
            for (int j1 = 1; j1 <= iCnt; j1++)
            {
                AddMergedCells(objgridviewrow2, objtablecell2, 0, 0, (j1.ToString()), "#0097AC", true);
            }

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);

            #endregion
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 12;
        objtablecell.Font.Bold = true;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }

    protected void AddMergedCellsLink(GridViewRow objgridviewrow, TableCell objtablecell, HyperLink hlink, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        hlink = new HyperLink();
        objtablecell.Text = celltext;
        hlink.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 12;
        objtablecell.Style.Add("background-color", backcolor);
        hlink.Font.Underline = true;
        hlink.Font.Bold = true;
        hlink.Attributes.Add("style", "cursor:pointer");
        hlink.Attributes.Add("onClick", "callServerButtonEvent('" + celltext + "','" + "" + "')");
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objtablecell.Controls.Add(hlink);
        objgridviewrow.Cells.Add(objtablecell);

    }


    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;
            e.Row.Cells[0].Text = (indx + 1).ToString();
            e.Row.Cells[0].Attributes.Add("align", "center");
            //
            //#region Calculations
            //e.Row.Cells[0].Text = (indx + 1).ToString();

            //if (e.Row.Cells[7].Text != "" && e.Row.Cells[7].Text != "&nbsp;")
            //{
            //    Tot_Count = Tot_Count + Convert.ToInt32(e.Row.Cells[7].Text);
            //}
            //e.Row.Cells[0].Attributes.Add("align", "center");
            //e.Row.Cells[6].Attributes.Add("align", "center");
            //e.Row.Cells[7].Attributes.Add("align", "center");

            //int RowSpan = 7;

            //if (e.Row.Cells[1].Text == "zzz") //if (e.Row.RowIndex == dtrowClr.Rows.Count - 1)
            //{
            //    int Ass = 0;
            //    e.Row.Cells[0].Visible = false;
            //    e.Row.Cells[1].ColumnSpan = RowSpan;
            //    e.Row.Cells[1].Text = "Total Amount :";
            //    e.Row.Cells[2].Text = (Tot_Count).ToString();


            //    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            //    e.Row.Cells[2].Height = 30;
            //    e.Row.Cells[2].Attributes.Add("style", "font-weight:bold;");
            //    e.Row.Cells[2].Style.Add("font-size", "12pt");

            //    e.Row.Cells[3].Visible = false;
            //    e.Row.Cells[4].Visible = false;
            //    e.Row.Cells[5].Visible = false;
            //    e.Row.Cells[6].Visible = false;
            //    e.Row.Cells[7].Visible = false;


            //    e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Center;
            //    e.Row.Cells[1].Height = 30;
            //    e.Row.Cells[1].Attributes.Add("style", "font-weight:bold;");
            //    e.Row.Cells[1].Style.Add("font-size", "12pt");

            //    //RowSpan++;
            //}

            //#endregion

        }
    }



    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }

    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }

    public SortDirection dir1
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
}