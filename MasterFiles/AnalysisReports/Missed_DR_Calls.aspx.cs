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

public partial class MasterFiles_AnalysisReports_Missed_DR_Calls : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    DataTable dt = new DataTable();
    string strQry = string.Empty;
    DataSet dsDoctor = new DataSet();
    DataSet dsDes = new DataSet();
    int search = 0;
    DataSet dsListedDR = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

                //FillColor();
                // FillMRManagers1();
                FillMR();
                BindDate();
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                FillMRManagers2();
                BindDate();

                ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                ddlFieldForce.Enabled = false;
                txtNew.Enabled = false;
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


                FillMRManagers();
                BindDate();
            }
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
                sf_code = Session["sf_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;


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


    }
    private void FillMR()
    {
        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();
        SalesForce sf = new SalesForce();
        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {

            dsSalesForce = sf.UserListVacant_getMR(div_code, sf_code);
        }
        else
        {

            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam_GetMR(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
        }
        // dsSalesForce = sf.UserListVacant_getMR(div_code, sf_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", "0"));
        }
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        // dsSalesForce = sf.UserList_getMR(div_code, sf_code);
        dsSalesForce = sf.getFieldForce_Transfer(div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
          //  ddlFieldForce.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
        }
    }
    protected void grdDocSpe_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDoctor.PageIndex = e.NewPageIndex;
        FillDoctor();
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
                ddlFrmYear.Items.Add(k.ToString());

            }

            ddlFrmYear.Text = DateTime.Now.Year.ToString();

            ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        FillDoctor();
		
    }
    protected void grdDoctor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            grdDoctor.PageIndex = e.NewPageIndex;
            FillDoctor();
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }
    protected void ddlSrch_SelectedIndexChanged(object sender, EventArgs e)
    {
        search = Convert.ToInt32(ddlSrch.SelectedValue);

        grdDoctor.PageIndex = 0;


        if (search == 1)
        {

            ddlSrc2.Visible = false;

            FillDoctor();

        }
        if (search == 2)
        {
            ddlSrc2.Visible = true;
            FillSpl();
        }

        if (search == 3)
        {
            ddlSrc2.Visible = true;
            FillClass();
        }
        if (search == 4)
        {
            ddlSrc2.Visible = true;
            FillVF();
        }
    }

    private void FillSpl()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Speciality(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Special_SName";
            ddlSrc2.DataValueField = "Doc_Special_Code";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
        }

    }

    private void FillClass()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Category(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Cat_SName";
            ddlSrc2.DataValueField = "Doc_Cat_Code";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();

        }

    }
    private void FillVF()
    {
        Doctor lstDR = new Doctor();
        dsListedDR = lstDR.getDoctorVisit(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "No_of_visit";
            ddlSrc2.DataValueField = "No_of_visit";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
            ddlSrc2.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", "0"));
        }

    }
    private void FillDoctor()
    {
        DateTime dtCurrent;
        string sCurrentDate = string.Empty;

        if (Convert.ToInt16(ddlFrmMonth.SelectedValue) == 12)
        {
            sCurrentDate = "01-01-" + (Convert.ToInt16(ddlFrmYear.SelectedValue) + 1);
        }
        else
        {
            sCurrentDate = (Convert.ToInt16(ddlFrmMonth.SelectedValue) + 1) + "-01-" + Convert.ToInt16(ddlFrmYear.SelectedValue);
        }

        dtCurrent = Convert.ToDateTime(sCurrentDate);
        Doctor dc = new Doctor();
        if (ddlSrch.SelectedValue == "1")
        {
            dsDoctor = dc.Missed_Dr_Calls(div_code, ddlFieldForce.SelectedValue, Convert.ToInt16(ddlFrmMonth.SelectedValue), Convert.ToInt16(ddlFrmYear.SelectedValue), dtCurrent);
        }
        else if (ddlSrch.SelectedValue == "2")
        {
            dsDoctor = dc.Missed_Dr_Calls_Spec(div_code, ddlFieldForce.SelectedValue, Convert.ToInt16(ddlFrmMonth.SelectedValue), Convert.ToInt16(ddlFrmYear.SelectedValue), dtCurrent, ddlSrc2.SelectedValue.Trim());
        }
        else if (ddlSrch.SelectedValue == "3")
        {
            dsDoctor = dc.Missed_Dr_Calls_Cls(div_code, ddlFieldForce.SelectedValue, Convert.ToInt16(ddlFrmMonth.SelectedValue), Convert.ToInt16(ddlFrmYear.SelectedValue), dtCurrent, ddlSrc2.SelectedValue.Trim());
        }
        else if (ddlSrch.SelectedValue == "4")
        {
            dsDoctor = dc.Missed_Dr_Calls_VF(div_code, ddlFieldForce.SelectedValue, Convert.ToInt16(ddlFrmMonth.SelectedValue), Convert.ToInt16(ddlFrmYear.SelectedValue), dtCurrent, ddlSrc2.SelectedValue.Trim());
        }
        if (dsDoctor.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsDoctor;
            grdDoctor.DataBind();
        }
        else
        {
            grdDoctor.DataSource = dsDoctor;
            grdDoctor.DataBind();

        }

    }
    //protected void grdDoctor_DataBound(object sender, EventArgs e)
    //{
    //    GridViewRow pagerRow = grdDoctor.BottomPagerRow;

    //    // Retrieve the DropDownList and Label controls from the row.

    //    Label pageLabel = (Label)pagerRow.Cells[0].FindControl("CurrentPageLabel");

    //    if (pageLabel != null)
    //    {

    //        // Calculate the current page number.
    //        int currentPage = grdDoctor.PageIndex + 1;

    //        // Update the Label control with the current page information.
    //        pageLabel.Text = "Page " + currentPage.ToString() +
    //          " of " + grdDoctor.PageCount.ToString();

    //    }    
    //}
    protected void btnlnk_Click(object sender, EventArgs e)
    {
        DateTime dtCurrent;
        string sCurrentDate = string.Empty;

        if (Convert.ToInt16(ddlFrmMonth.SelectedValue) == 12)
        {
            sCurrentDate = "01-01-" + (Convert.ToInt16(ddlFrmYear.SelectedValue) + 1);
        }
        else
        {
            sCurrentDate = (Convert.ToInt16(ddlFrmMonth.SelectedValue) + 1) + "-01-" + Convert.ToInt16(ddlFrmYear.SelectedValue);
        }

        dtCurrent = Convert.ToDateTime(sCurrentDate);
        SalesForce sf = new SalesForce();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand();
        // SqlCommand cmd = new SqlCommand("EXEC Doctor_Cov_Summary " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','"+ddlFrmMonth.SelectedValue+"','"+ddlFrmYear.SelectedValue+"','"+ddlDesig.SelectedValue+"'", con);
      

        if (ddlSrch.SelectedValue == "1")
        {
            cmd = new SqlCommand("EXEC Missed_Dr_Calls " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + Convert.ToInt16(ddlFrmMonth.SelectedValue) + "','" + Convert.ToInt16(ddlFrmYear.SelectedValue) + "','" + dtCurrent + "'", con);
           
        }
        else if (ddlSrch.SelectedValue == "2")
        {
            cmd = new SqlCommand("EXEC Missed_Dr_Calls_Spec " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + Convert.ToInt16(ddlFrmMonth.SelectedValue) + "','" + Convert.ToInt16(ddlFrmYear.SelectedValue) + "','" + dtCurrent + "', '"+ ddlSrc2.SelectedValue.Trim() + "'", con);
          
        }
        else if (ddlSrch.SelectedValue == "3")
        {
            cmd = new SqlCommand("EXEC Missed_Dr_Calls_Cls " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + Convert.ToInt16(ddlFrmMonth.SelectedValue) + "','" + Convert.ToInt16(ddlFrmYear.SelectedValue) + "','" + dtCurrent + "', '" + ddlSrc2.SelectedValue.Trim() + "'", con);
        }
        else if (ddlSrch.SelectedValue == "4")
        {
            cmd = new SqlCommand("EXEC Missed_Dr_Calls_VF " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + Convert.ToInt16(ddlFrmMonth.SelectedValue) + "','" + Convert.ToInt16(ddlFrmYear.SelectedValue) + "','" + dtCurrent + "', '" + ddlSrc2.SelectedValue.Trim() + "'", con);
        }
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();
        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
       var ws=  wbook.Worksheets.Add(dt, "tab1");
        ws.Row(1).InsertRowsAbove(1);
        if (ddlSrch.SelectedItem.Text.Trim() == "ALL")
        {
            ws.Cell(1, 1).Value = "Missed Dr Calls for the month of  " + ddlFrmMonth.SelectedItem.Text + " " + ddlFrmYear.SelectedValue + " (  " + ddlFieldForce.SelectedItem.Text.Trim() + " ) -  " + ddlSrch.SelectedItem.Text.Trim() + " ";
        }
        else
        {
            ws.Cell(1, 1).Value = "Missed Dr Calls for the month of  " + ddlFrmMonth.SelectedItem.Text + " " + ddlFrmYear.SelectedValue + " (  " + ddlFieldForce.SelectedItem.Text.Trim() + " ) -  " + ddlSrch.SelectedItem.Text.Trim() + "  " + ddlSrc2.SelectedItem.Text.Trim() + "";
        }
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 15;
        //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
        ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        ws.Range("A1:P1").Row(1).Merge();
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Missed_Calls.xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }

        httpResponse.End();
    }
    private void FillMRManagers2()
    {
        SalesForce sf = new SalesForce();

        DataSet DsAudit = sf.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0 || Session["sf_type"].ToString() == "1")
        {
            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();

                ddlSF.DataTextField = "Desig_Color";
                ddlSF.DataValueField = "sf_code";
                ddlSF.DataSource = dsSalesForce;
                ddlSF.DataBind();
            }
        }
        else
        {
            // Fetch Managers Audit Team
            DataSet dsmgrsf = new DataSet();
            DataSet dsTP = new DataSet();
            DataTable dt = sf.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsTP = dsmgrsf;

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsTP;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "Des_Color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsTP;
            ddlSF.DataBind();
        }
       // FillColor();
    }


}