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

public partial class MIS_Reports_rptDaily_activity_summ_Fast : System.Web.UI.Page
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
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();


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

        lblHead.Text = "Daily Activity Summary for the month of " + "<span style=color:red>" + strFMonthName + " " + FYear + "</span>";

        if (!Page.IsPostBack)
        {
            Fillday();
        }

    }

    private void Fillday()
    {

        //SalesForce sf = new SalesForce();
        //DCR dcc = new DCR();
        //DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon_Report"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";
        if (sfCode.Contains("MR"))
        {
            sProc_Name = "Daily_activity_Summ_New_test2";
        }
        else
        {
            sProc_Name = "Daily_activity_summ_MGR";
        }

        con.Open();
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", divcode);
        cmd.Parameters.AddWithValue("@sf_code", sfCode);
        cmd.Parameters.AddWithValue("@Year", Convert.ToInt16(FYear));
        cmd.Parameters.AddWithValue("@Month", Convert.ToInt16(FMonth));
        cmd.CommandTimeout = 1000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();

        grddr.DataSource = dsts;
        grddr.DataBind();




        //Doctor dr = new Doctor();
        //if (sfCode.Contains("MR"))
        //{
        //    //   dsDoctor = dr.Daily_activity_Summ(divcode, sfCode, Convert.ToInt16(FMonth), Convert.ToInt16(FYear));

        //    strQry = "EXEC Daily_activity_Summ_New_test2 '" + divcode + "', '" + sfCode + "','" + Convert.ToInt16(FYear) + "' ,'" + Convert.ToInt16(FMonth) + "'";
        //    dsDoctor = db_ER.Exec_DataSet(strQry);
        //}


        //else
        //{
        //    strQry = "EXEC Daily_activity_summ_MGR '" + divcode + "', '" + sfCode + "','" + Convert.ToInt16(FYear) + "' ,'" + Convert.ToInt16(FMonth) + "'";
        //    dsDoctor = db_ER.Exec_DataSet(strQry);
        //}

        //if (dsDoctor.Tables[0].Rows.Count > 0)
        //{
        //    grddr.DataSource = dsDoctor;
        //    grddr.DataBind();
        //}
        //else
        //{
        //    grddr.DataSource = dsDoctor;
        //    grddr.DataBind();
        //}


    }


    protected void grddr_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbldr_met = (Label)e.Row.FindControl("lbldr_met");
            Label lblccp_percentage = (Label)e.Row.FindControl("lblccp_percentage");
            Label lblUnlistdr_met = (Label)e.Row.FindControl("lblUnlistdr_met");
            Label lbltot_dr_met = (Label)e.Row.FindControl("lbltot_dr_met");
            Label lblchem_met = (Label)e.Row.FindControl("lblChem_listed");


            Label lblChem_pobcnt = (Label)e.Row.FindControl("lblChem_pobcnt");

            Label lblStockist_cnt = (Label)e.Row.FindControl("lblStockist_listed");

            Label lblChem_total = (Label)e.Row.FindControl("lblChem_total");
            Label lblStockist_total = (Label)e.Row.FindControl("lblStockist_total");

            Label lbldiv_name = (Label)e.Row.FindControl("lbldiv_name");

            lbldiv_name.Text = div_name;

            LinkButton lbldate = (LinkButton)e.Row.FindControl("lbldate");
            Label lblSNo = (Label)e.Row.FindControl("lblSNo");
            if (lbldate.Text == "Total")
            {
                lbldiv_name.Text = "";
                lblSNo.Text = "";
                lbldate.ForeColor = System.Drawing.Color.Red;
                lbldate.Font.Size = 14;
                lbldate.Font.Bold = true;
            }



            if (lbldr_met.Text == "0")
            {
                lbldr_met.Text = "";
            }

            if (lblccp_percentage.Text == "0")
            {
                lblccp_percentage.Text = "";
            }
            if (lblUnlistdr_met.Text == "0")
            {
                lblUnlistdr_met.Text = "";
            }

            if (lbltot_dr_met.Text == "0")
            {
                lbltot_dr_met.Text = "";
            }


            if (lblchem_met.Text == "0")
            {
                lblchem_met.Text = "";
            }

            if (lblChem_pobcnt.Text == "0")
            {
                lblChem_pobcnt.Text = "";
            }

            //if (lblStockist_cnt.Text == "0")
            //{
            //    lblStockist_cnt.Text = "";
            //}


            if (lblChem_total.Text == "0")
            {
                lblChem_total.Text = "";
            }

            if (lblStockist_total.Text == "0")
            {
                lblStockist_total.Text = "";
            }

            Label lblactivity_type = (Label)e.Row.FindControl("lblactivity_type");
            Label lblSubm = (Label)e.Row.FindControl("lblSubm");
            Label lblccp_calls = (Label)e.Row.FindControl("lblccp_calls");


            if (lblactivity_type.Text == "Holiday" || lblactivity_type.Text == "Weekly Off")
            {
                lblSubm.Text = "";
                lblccp_calls.Text = "( 0 / 0 )";
            }

            if (lblactivity_type.Text.Contains("Leave"))
            {
                lblccp_calls.Text = "( 0 / 0 )";
            }

            if (lblactivity_type.Text == "Holiday")
            {
                e.Row.BackColor = System.Drawing.Color.Wheat;
            }

            if (lblactivity_type.Text == "Weekly Off")
            {
                e.Row.BackColor = System.Drawing.Color.MistyRose;
            }
            //Label lblNCA = (Label)e.Row.FindControl("lblNCA");
            HiddenField hdnday = (HiddenField)e.Row.FindControl("hdnday");

            //if (sfCode.Contains("MR"))
            //{

            if (hdnday.Value == "29" || hdnday.Value == "30" || hdnday.Value == "31")
            {
                lblccp_calls.Text = "";
                lblccp_percentage.Text = "";

                Label lbllocation_planned = (Label)e.Row.FindControl("lbllocation_planned");

                if (sfCode.Contains("MGR"))
                {
                    lbllocation_planned.Text = "";
                }
                Label lbllocation_Workedwith = (Label)e.Row.FindControl("lbllocation_Workedwith");
            }
            // }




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