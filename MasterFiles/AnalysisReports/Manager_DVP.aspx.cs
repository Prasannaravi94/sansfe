using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;
using System.Drawing.Imaging;
using Bus_EReport;
using System.Data.SqlClient;
using DBase_EReport;
using ClosedXML;
using System.Web.Services;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using System.IO;

public partial class MasterFiles_AnalysisReports_Manager_DVP : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    DataSet dsListedDR = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
         sf_code = Session["sf_code"].ToString();
         if (!Page.IsPostBack)
         {
             FillClass();
             if (Session["sf_type"].ToString() == "2")
             {
                 div_code = Session["div_code"].ToString();
                 UserControl_MGR_Menu c1 =
                (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                 Divid.Controls.Add(c1);
                 c1.Title = Page.Title;
                 c1.FindControl("btnBack").Visible = false;
               
                 BindDate();
             }
             else if (Session["sf_type"].ToString() == "1")
             {
                 div_code = Session["div_code"].ToString();
                 UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                 Divid.Controls.Add(c1);
                 c1.Title = Page.Title;
                 c1.FindControl("btnBack").Visible = false;

                 BindDate();
             }
             else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
             {
                 div_code = Session["div_code"].ToString();
                 if (div_code.Contains(','))
                 {
                     div_code = div_code.Remove(div_code.Length - 1);
                 }
                 UserControl_MenuUserControl c1 =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                 Divid.Controls.Add(c1);
                 c1.Title = Page.Title;
                 c1.FindControl("btnBack").Visible = false;
                
                 BindDate();
             }
             FillMRManagers();
         }
         else
         {
             if (Session["sf_type"].ToString() == "2")
             {
                 div_code = Session["div_code"].ToString();
                 UserControl_MGR_Menu c1 =
                (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                 Divid.Controls.Add(c1);
                 c1.Title = Page.Title;
                 c1.FindControl("btnBack").Visible = false;

             }
             else if (Session["sf_type"].ToString() == "1")
             {
                 div_code = Session["div_code"].ToString();
                 UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                 Divid.Controls.Add(c1);
                 c1.Title = Page.Title;
                 c1.FindControl("btnBack").Visible = false;

                 BindDate();
             }
             else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
             {
                 div_code = Session["div_code"].ToString();
                 if (div_code.Contains(','))
                 {
                     div_code = div_code.Remove(div_code.Length - 1);
                 }
                 UserControl_MenuUserControl c1 =
                (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                 Divid.Controls.Add(c1);
                 c1.Title = Page.Title;
                 c1.FindControl("btnBack").Visible = false;

             }
         }

         FillColor();
    }
    private void FillColor()
    {
        int j = 0;


        foreach (System.Web.UI.WebControls.ListItem ColorItems in ddlSF.Items)
        {
            //ddlFieldForce.Items[j].Selected = true;
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

            j = j + 1;

        }
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();

        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();
        DataSet dsSalesForce = new DataSet();

        // Check if the manager has a team
        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {

            dsSalesForce = sf.UserList_Hierarchy(div_code, sf_code);
        }
        else
        {

            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam_GetMGR(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
        }


        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            if (Session["sf_type"].ToString() != "2" && (Session["sf_type"].ToString() != "1"))
            {
                dsSalesForce.Tables[0].Rows[1].Delete();
            }
            dsSalesForce.AcceptChanges();

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();


        }

        FillColor();

    }
    private void BindDate()
    {
        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlYear.Items.Add(k.ToString());
            }

            ddlYear.Text = DateTime.Now.Year.ToString();
            //ddlFrmMonth.SelectedValue = DateTime.Today.AddMonths(-1).Month.ToString();
          

        }
    }
    private void FillMR()
    {
         SalesForce sf = new SalesForce();
         dsSalesForce = sf.SalesForceList_New_GetMr(div_code, sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();
                ddlFieldForce.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", "0"));
            }
    }
    private void FillClass()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Category_doc(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlDocCat.DataTextField = "Doc_Cat_SName";
            ddlDocCat.DataValueField = "Doc_Cat_Code";
            ddlDocCat.DataSource = dsListedDR;
            ddlDocCat.DataBind();
            ddlDocCat.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--ALL--", "0"));
        }

    }
    protected void btnlnk_Click(object sender, EventArgs e)
    {
        SalesForce sf = new SalesForce();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand();
        // SqlCommand cmd = new SqlCommand("EXEC Doctor_Cov_Summary " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','"+ddlFrmMonth.SelectedValue+"','"+ddlFrmYear.SelectedValue+"','"+ddlDesig.SelectedValue+"'", con);


        cmd = new SqlCommand("EXEC Manager_DVP " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + ddlDocCat.SelectedValue.Trim() + "','" + ddlYear.SelectedValue.Trim() + "'", con);

        cmd.CommandTimeout = 900;

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();
        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        var ws= wbook.Worksheets.Add(dt, "tab1");
        ws.Row(1).InsertRowsAbove(1);
        ws.Cell(1, 1).Value = "Manager DVP - " + ddlYear.SelectedValue + " (  " + ddlFieldForce.SelectedItem.Text.Trim() + " ) Class -  " + ddlDocCat.SelectedItem.Text.Trim() + " ";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 15;
        //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
        ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        ws.Range("A1:AB1").Row(1).Merge();
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Manager_DVP.xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }

        httpResponse.End();
    }
}