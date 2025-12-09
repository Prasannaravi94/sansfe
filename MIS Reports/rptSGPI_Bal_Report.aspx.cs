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


public partial class MIS_Reports_rptSGPI_Bal_Report : System.Web.UI.Page
{
    int cmonth = -1;
    int cyear = -1;
    DataSet dsSalesForce = null;
    DataSet dsDCR = null;
    string sPending = string.Empty;
    string dcrdays = string.Empty;
    string SF_code = string.Empty;
    int tot_days = -1;
    string div_code = string.Empty;
    DateTime ldcrdate;
    int count = 0;
    DataTable dtrowClr = null;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string sf_name = string.Empty;
    string mode = string.Empty;
    string div_name = string.Empty;


    protected void Page_Load(object sender, EventArgs e)
    {

        div_code = Session["div_code"].ToString();
        SF_code = Request.QueryString["sfcode"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        TMonth = Request.QueryString["TMonth"].ToString();
        TYear = Request.QueryString["TYear"].ToString();
        sf_name = Request.QueryString["sf_name"].ToString();
        mode = Request.QueryString["mode"];
        div_name = Session["div_name"].ToString();



        //lblname.Text = sf_name;


        if (!Page.IsPostBack)
        {
            FillDespatch_status();

            System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
            string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
            string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

            lblname.Text = sf_name;

            if (mode == "1")
            {

                lblProd.Text = "SGPI Balance Report (Sample) for the Month of  " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;

            }
            else if (mode == "2")
            {
                lblProd.Text = "SGPI Balance Report (Input) for the Month of  " + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear;
            }
        }

    }
    private void FillDespatch_status()
    {

        SalesForce sf = new SalesForce();

        if (mode == "1")
        {
            dsSalesForce = sf.sample_Des_SGPI(div_code, SF_code, FMonth, FYear, TMonth, TYear);
            grdDespatch.Columns[2].HeaderText = "Product Name";
        }

        else if (mode == "2")
        {
            dsSalesForce = sf.Input_Des_SGPI(div_code, SF_code, FMonth, FYear, TMonth, TYear);
            grdDespatch.Columns[2].HeaderText = "Input Name";
        }

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
          

            grdDespatch.DataSource = dsSalesForce;
            grdDespatch.DataBind();
        }
        else
        {
            grdDespatch.DataSource = dsSalesForce;
            grdDespatch.DataBind();
        }
    }

    protected void grdDr_RowDataBoud(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblname = (Label)e.Row.FindControl("lblname");
            Label lblSNo = (Label)e.Row.FindControl("lblSNo");
            Label lblopening = (Label)e.Row.FindControl("lblopening");
            Label lblDes = (Label)e.Row.FindControl("lblDes");
            Label lblissued = (Label)e.Row.FindControl("lblissued");
            Label lblclosing = (Label)e.Row.FindControl("lblclosing");

            Label lbldiv_name = (Label)e.Row.FindControl("lbldiv_name");

            lbldiv_name.Text = div_name;


            if (lblname.Text == "Total")
            {
                lblname.Font.Bold = true;
                lblname.ForeColor = System.Drawing.Color.Red;
                lblSNo.Text = "";
                lblopening.Font.Bold = true;
                lblDes.Font.Bold = true;
                lblissued.Font.Bold = true;
                lblclosing.Font.Bold = true;
                lblname.Attributes.Add("align", "right");

            }
        }

    }

    protected void btnClose_Click(object sender, EventArgs e)
    {

    }


    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string strFileName = Page.Title;
        string attachment = "attachment; filename='" + strFileName + "'.xls";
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
  
}