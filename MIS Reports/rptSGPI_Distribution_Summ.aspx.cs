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

public partial class MIS_Reports_rptSGPI_Distribution_Summ : System.Web.UI.Page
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
    string mode = string.Empty;
    string SGPICode = string.Empty;
    string SGPIName = string.Empty;
    string div_name = string.Empty;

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
        div_name = Session["div_name"].ToString();


        lblRegionName.Text = sfname;

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

        if (mode == "1")
        {

            lblHead.Text = "SGPI Distribution Summary (Sample) for the Month of " + "<span style=color:red>" + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear + "</span>";
            grddr.Columns[5].HeaderText = SGPIName;

        }
        else if(mode =="2")
        {

            lblHead.Text = "SGPI Distribution Summary (Input) for the Month of " + "<span style=color:red>" + strFMonthName + " " + FYear + " " + "To" + " " + strTMonthName + " " + TYear + "</span>";
            grddr.Columns[5].HeaderText = SGPIName;
        }

        if (!Page.IsPostBack)
        {
            Fillday();
        }

    }

    private void Fillday()
    {
        Doctor dr = new Doctor();
        dsDoctor = dr.SGPI_Distr_Summ(divcode, sfCode, Convert.ToInt16(FMonth), Convert.ToInt16(FYear), Convert.ToInt16(TMonth), Convert.ToInt16(TYear), mode, SGPICode);

        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            grddr.DataSource = dsDoctor;
            grddr.DataBind();
        }
        else
        {
            grddr.DataSource = dsDoctor;
            grddr.DataBind();
        }


    }


    protected void grddr_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Label lbldr_met = (Label)e.Row.FindControl("lbldr_met");
            //Label lblccp_percentage = (Label)e.Row.FindControl("lblccp_percentage");
            //Label lblUnlistdr_met = (Label)e.Row.FindControl("lblUnlistdr_met");
            //Label lbltot_dr_met = (Label)e.Row.FindControl("lbltot_dr_met");
            Label lblclr = (Label)e.Row.FindControl("lblclr");

            Label lbldiv_name = (Label)e.Row.FindControl("lbldiv_name");

            lbldiv_name.Text = div_name;

            string bcolor = "#" + lblclr.Text;
            e.Row.BackColor = System.Drawing.Color.FromName(bcolor);




            //Label lblChem_pobcnt = (Label)e.Row.FindControl("lblChem_pobcnt");

            //Label lblStockist_cnt = (Label)e.Row.FindControl("lblStockist_cnt");



            //if (lbldr_met.Text == "0")
            //{
            //    lbldr_met.Text = "";
            //}

            //if (lblccp_percentage.Text == "0")
            //{
            //    lblccp_percentage.Text = "";
            //}
            //if (lblUnlistdr_met.Text == "0")
            //{
            //    lblUnlistdr_met.Text = "";
            //}

            //if (lbltot_dr_met.Text == "0")
            //{
            //    lbltot_dr_met.Text = "";
            //}


            //if (lblchem_met.Text == "0")
            //{
            //    lblchem_met.Text = "";
            //}

            //if (lblChem_pobcnt.Text == "0")
            //{
            //    lblChem_pobcnt.Text = "";
            //}

            //if (lblStockist_cnt.Text == "0")
            //{
            //    lblStockist_cnt.Text = "";
            //}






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