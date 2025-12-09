using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using AjaxControlToolkit;
public partial class MasterFiles_AnalysisReports_Induction_Format_View_RSM_To_DTM_Status : System.Web.UI.Page
{
    DataSet dsSalesForce = new DataSet();
    DataSet dsSalesForce1 = new DataSet();
    DataSet dsListedDR = null;
    string Sf_Code = string.Empty;
    string Sf_Name = string.Empty;
    string Sf_Name1 = string.Empty;
    string div_code = string.Empty;
    string Sf_Type = string.Empty;
    string var = string.Empty;
    int request_type = -1;
    DataSet dsAdminSetup = null;
    string Created_Date = string.Empty;
    string Updated_Date = string.Empty;
    string Trans_Date = string.Empty;
    string Trans_Month = string.Empty;
    string Trans_Year = string.Empty;
    string MGR_Code = string.Empty;
    string MGR_Name = string.Empty;
    string sf_desig = string.Empty;
    string sf_hq = string.Empty;
    string emp_id = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
         Sf_Code = Session["Sf_Code"].ToString();
        Sf_Name = Session["Sf_name"].ToString();
        sf_desig = Session["Designation_Short_Name"].ToString();
        sf_hq = Session["sf_hq"].ToString();
        //emp_id = Session["sf_emp_id"].ToString();
        div_code = Session["div_code"].ToString();  
        Sf_Type = Session["Sf_Type"].ToString();
         Sf_Name1 = Sf_Name + " - " + sf_desig + " - " + sf_hq ;
            if (!Page.IsPostBack)
            {
                if (Session["Sf_Type"].ToString() == "1")
                {
                    UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;

                }
                else if (Session["Sf_Type"].ToString() == "2")
                {
                    UserControl_MGR_TP_Menu c1 =
                   (UserControl_MGR_TP_Menu)LoadControl("~/UserControl/MGR_TP_Menu.ascx");

                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;


                     FillMRManagers();
                     SalesForce sf = new SalesForce();
                     // DataTable aa = sf.sales_coaching(ddlFieldForce.SelectedValue.ToString());
                     getmonth_year();

                }
                else if (Session["Sf_Type"].ToString() == "" || Session["Sf_Type"].ToString() == "3")
                {
                    div_code = Session["div_code"].ToString();
                    if (div_code.Contains(','))
                    {
                        div_code = div_code.Remove(div_code.Length - 1);
                    }
                    UserControl_MenuUserControl_TP c1 =
                      (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
                    Divid.Controls.Add(c1);
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;
               
                    lblFieldForceName.Visible = false;
                    ddlFieldForce.Visible = false;
                    btn_go.Visible = false;
                    btngo.Visible = true;
                    ddlFF.Visible = false;
                    btnclear.Visible = false;
                    getmonth_year();
               
                }



            }
            else
            {
                if (Session["Sf_Type"].ToString() == "1")
                {
                    UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;
                }
                else if (Session["Sf_Type"].ToString() == "2")
                {
                    UserControl_MGR_TP_Menu c1 =
                   (UserControl_MGR_TP_Menu)LoadControl("~/UserControl/MGR_TP_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;
                }
                else if (Session["Sf_Type"].ToString() == "" || Session["Sf_Type"].ToString() == "3")
                {
                    div_code = Session["div_code"].ToString();
                    if (div_code.Contains(','))
                    {
                        div_code = div_code.Remove(div_code.Length - 1);
                    }
                    UserControl_MenuUserControl_TP c1 =
                 (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
                    Divid.Controls.Add(c1);
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;
                
                }
        }
        
    }

    private void getmonth_year()
    {
        //DateTime theDate = DateTime.Now;
        //DateTime yearInTheFuture = theDate.AddYears(1);
        //var next_year = yearInTheFuture.Year;

        //for (int i = 3; i >= 0; i--)
        //{
        //    ddlyear.Items.Add((next_year - i).ToString());
        //}

        //ddlyear.Items.Insert(0, "--Select--");

        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlyear.Items.Add(k.ToString());
                //ddlToYear.Items.Add(k.ToString());
            }

            ddlyear.Text = DateTime.Now.Year.ToString();
            //ddlToYear.Text = DateTime.Now.Year.ToString();

            ddlmonth.SelectedValue = DateTime.Now.Month.ToString();
            //ddlToMonth.SelectedValue = DateTime.Now.Month.ToString();
        }
    }
    protected void ddlFF_OnCheckedChanged(object sender, EventArgs e)
    {
        if (chkVacant.Checked)
        {
            FillVacantMRManagers();
        }
        else
        {
            FillMRManagers();
        }

    }
    private void FillVacantMRManagers()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet_vacantDTM(Sf_Code, div_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
        else
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet_DTM_SelfRSM(Sf_Code, div_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    protected void btngo_click(object sender, EventArgs e)
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGetDTMInduction(div_code, ddlmonth.SelectedValue, ddlyear.SelectedValue);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFF.DataTextField = "sf_name";
            ddlFF.DataValueField = "sf_code";
            ddlFF.DataSource = dsSalesForce;
            ddlFF.DataBind();
        }
        ddlFF.Visible = true;
        lblffname.Visible = true;
        ddlmonth.Enabled = false;
        ddlyear.Enabled = false;
        btnclear.Visible = true;
        btnclick.Visible = true;
        btngo.Visible = false;

    }
    protected void btnclear_click(object sender, EventArgs e)
    {
        ddlFF.Visible = false;
        lblffname.Visible = false;
        ddlmonth.Enabled = true;
        ddlyear.Enabled = true;
        btnclear.Visible = false;
        btngo.Visible = true;
        btnclick.Visible = false;

    }

}