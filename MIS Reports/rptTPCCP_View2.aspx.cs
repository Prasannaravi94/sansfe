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

public partial class MIS_Reports_rptTPCCP_View2 : System.Web.UI.Page
{

    string sf_code = string.Empty;
    string div_code = string.Empty;
    string sf_type = string.Empty;
    string day = string.Empty;
    string sf_name = string.Empty;
    DataSet dsDr = null;
      

    protected void Page_Load(object sender, EventArgs e)
    {

        sf_code = Request.QueryString["sf_code"];
        div_code = Request.QueryString["div_code"].ToString();
        //sf_type = Session["sf_type"].ToString();
        sf_name = Request.QueryString["sf_name"];
        day = Request.QueryString["day"];

        lblccp.Text = "CCP - View ";

         if (!Page.IsPostBack)
        {
            lblday.Text = "Day" + " " + "<span style='color:red'>" + day + "</span>";
           

            FillDr();
          
        }
    }

    private void FillDr()
    {
        TP_New dr = new TP_New();
        lblname.Text = sf_name;


        dsDr = dr.CCp_View_Drlist(sf_code, day);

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