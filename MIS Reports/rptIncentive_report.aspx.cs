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

public partial class MIS_Reports_rptIncentive_report : System.Web.UI.Page
{
    string divcode = string.Empty;
    string sfCode = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string sfname = string.Empty;
    DataSet dsSalesForce = new DataSet();
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    string type = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["sfcode"];
        FMonth = Request.QueryString["FMonth"];
        FYear = Request.QueryString["FYear"];
        sfname = Request.QueryString["sf_name"];
        type = Request.QueryString["type"];

        lblRegionName.Text = sfname;

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);

      


        if (!Page.IsPostBack)
        {
            if (type == "1")
            {
                lblHead.Text = "Incentive Report ( Base Level ) for the Month of " + strFMonthName + " " + FYear;
            }
            else
            {
                lblHead.Text = "Incentive Report ( Manager ) for the Month of " + strFMonthName + " " + FYear;
            }

            FillDr();
        }
    }

    private void FillDr()
    {
        if (type == "1")
        {
            strQry = "EXEC Incentive_Report '" + divcode + "', '" + sfCode + "', " + FMonth + "," + FYear + " ";
            //Incentive_Report_MGR
            dsSalesForce = db_ER.Exec_DataSet(strQry);
        }
        else
        {
            strQry = "EXEC Incentive_Report_MGR '" + divcode + "', '" + sfCode + "', " + FMonth + "," + FYear + " ";
            //Incentive_Report_MGR
            dsSalesForce = db_ER.Exec_DataSet(strQry);
        }

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {

            grdDr.DataSource = dsSalesForce;
            grdDr.DataBind();
        }
        else
        {
            grdDr.DataSource = dsSalesForce;
            grdDr.DataBind();
        }
    }
    protected void grdDr_RowDataBoud(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblIncentive = (Label)e.Row.FindControl("lblIncentive");

            if (type == "1")
            {

                if (lblIncentive.Text == "750")
                {
                    e.Row.BackColor = System.Drawing.Color.LightCyan;

                }

                else if (lblIncentive.Text == "1000")
                {
                    e.Row.BackColor = System.Drawing.Color.MistyRose;

                }
            }
            else
            {

                if (lblIncentive.Text == "1000")
                {
                    e.Row.BackColor = System.Drawing.Color.LightCyan;

                }

                else if (lblIncentive.Text == "1500")
                {
                    e.Row.BackColor = System.Drawing.Color.MistyRose;

                }
                else if (lblIncentive.Text == "2000")
                {
                    e.Row.BackColor = System.Drawing.Color.MistyRose;

                }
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