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
using System.Text.RegularExpressions;

public partial class MIS_Reports_rptCCPView_Report : System.Web.UI.Page
{
    string sf_code = string.Empty;
    string div_code = string.Empty;
    string sf_type = string.Empty;
    string day = string.Empty;
    string sf_name = string.Empty;
    DataSet dsDr = null;
    string div_name = string.Empty;


    protected void Page_Load(object sender, EventArgs e)
    {

        sf_code = Request.QueryString["sfcode"];
        div_code = Session["div_code"].ToString();
        sf_type = Session["sf_type"].ToString();
        sf_name = Request.QueryString["sf_name"];
        div_name = Session["div_name"].ToString();


        lblccp.Text = "CCP - View ";

        if (!Page.IsPostBack)
        {

            FillDr();

        }
    }

    private void FillDr()
    {
        TP_New dr = new TP_New();
        lblname.Text = sf_name;


        dsDr = dr.CCpview_Report(sf_code, div_code);

        if (dsDr.Tables[0].Rows.Count > 0)
        {
            grddr.Visible = true;
            grddr.DataSource = dsDr;
            grddr.DataBind();
        }

        else
        {
            grddr.DataSource = dsDr;
            grddr.DataBind();
        }
    }

    protected void grddr_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblDay_name = (Label)e.Row.FindControl("lblDay_name");

            Label lbldiv_name = (Label)e.Row.FindControl("lbldiv_name");

            lbldiv_name.Text = div_name;

            if (lblDay_name.Text == "Day 1" || lblDay_name.Text == "Day 6" || lblDay_name.Text == "Day 11" || lblDay_name.Text == "Day 16" || lblDay_name.Text == "Day 21")
            {
                e.Row.BackColor = System.Drawing.Color.LavenderBlush;
            }

            else if (lblDay_name.Text == "Day 2" || lblDay_name.Text == "Day 7" || lblDay_name.Text == "Day 12" || lblDay_name.Text == "Day 17" || lblDay_name.Text == "Day 22")
            {
                e.Row.BackColor = System.Drawing.Color.PaleGoldenrod;
            }

            else if (lblDay_name.Text == "Day 3" || lblDay_name.Text == "Day 8" || lblDay_name.Text == "Day 13" || lblDay_name.Text == "Day 18" || lblDay_name.Text == "Day 23")
            {
                e.Row.BackColor = System.Drawing.Color.Honeydew;
            }

            else if (lblDay_name.Text == "Day 4" || lblDay_name.Text == "Day 9" || lblDay_name.Text == "Day 14" || lblDay_name.Text == "Day 19" || lblDay_name.Text == "Day 24")
            {
                e.Row.BackColor = System.Drawing.Color.Moccasin;
            }

            else if (lblDay_name.Text == "Day 5" || lblDay_name.Text == "Day 10" || lblDay_name.Text == "Day 15" || lblDay_name.Text == "Day 20" )
            {
                e.Row.BackColor = System.Drawing.Color.MistyRose;
            }
        }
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

    protected void btnClose_Click(object sender, EventArgs e)
    {

    }


}