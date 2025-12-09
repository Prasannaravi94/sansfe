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


public partial class MIS_Reports_rptLeave_taken_Report : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    int iMonth = -1;
    int iYear = -1;
    DataSet dsDoctor = null;
    string sMode = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    int total = 0;
    string div_name = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {

        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["sfcode"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        div_name = Session["div_name"].ToString();

        lblRegionName.Text = sfname;

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);

        lblHead.Text = "Leave Taken Report for the month of " + "<span style=color:red>" + strFMonthName + " " + FYear + "</span>";

        if (!Page.IsPostBack)
        {
            Fillleave();
        }

    }

    private void Fillleave()
    {
        Doctor dr = new Doctor();
        dsDoctor = dr.Leave_taken_report(divcode, sfCode, Convert.ToInt16(FMonth), Convert.ToInt16(FYear));

        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            grdleave.DataSource = dsDoctor;
            grdleave.DataBind();
        }
        else
        {
            grdleave.DataSource = dsDoctor;
            grdleave.DataBind();
        }

        
    }


    protected void grdleave_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblSL = (Label)e.Row.FindControl("lblSL");
            Label lblCL = (Label)e.Row.FindControl("lblCL");
            Label lblPL = (Label)e.Row.FindControl("lblPL");
            Label lblML = (Label)e.Row.FindControl("lblML");
            Label lblcolor = (Label)e.Row.FindControl("lblcolor");
            Label lblLWP = (Label)e.Row.FindControl("lblLWP");


            Label lbldiv_name = (Label)e.Row.FindControl("lbldiv_name");

            lbldiv_name.Text = div_name;

            string bcolor = "#" + lblcolor.Text;
            e.Row.BackColor = System.Drawing.Color.FromName(bcolor);

            if (lblSL.Text == "0")
            {
                lblSL.Text ="";
            }

            if (lblCL.Text == "0")
            {
                lblCL.Text = "";
            }
            if (lblPL.Text == "0")
            {
                lblPL.Text = "";
            }

            if (lblML.Text == "0")
            {
                lblML.Text = "";
            }
            if(lblLWP.Text == "0")
            {
                lblLWP.Text = "";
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