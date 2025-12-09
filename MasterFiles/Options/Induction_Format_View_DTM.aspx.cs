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
public partial class MasterFiles_Options_Induction_Format_View_DTM : System.Web.UI.Page
{
    DataSet dsSalesForce = new DataSet();
    DataSet dsSalesForce1 = new DataSet();
    DataSet dsSalesForce2 = new DataSet();
    DataSet dsListedDR = null;
    string Sf_Code = string.Empty;
    string Sf_Name = string.Empty;
    string Sf_Name1 = string.Empty;
    string div_code = string.Empty;
    string Sf_Type = string.Empty;
    string var = string.Empty;
    int request_type = -1;
    DataSet dsAdminSetup = null;
    DataSet dsAdminSetup2 = null;
    string Created_Date = string.Empty;
    string Updated_Date = string.Empty;
    string Trans_Date = string.Empty;
    string Ind_StartDate = string.Empty;
    string Ind_EndDate = string.Empty;
    string Trans_Month = string.Empty;
    string Trans_Year = string.Empty;
    string MGR_Code = string.Empty;
    string MGR_Name = string.Empty;
    string sf_desig = string.Empty;
    string sf_hq = string.Empty;
    string emp_id = string.Empty;
    string mode = string.Empty;
    string MRSf_Code = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        Sf_Code = Session["Sf_Code"].ToString();
        Sf_Name = Session["Sf_name"].ToString();
        sf_desig = Session["Designation_Short_Name"].ToString();
        sf_hq = Session["sf_hq"].ToString();
        //emp_id = Session["sf_emp_id"].ToString();
        div_code = Session["div_code"].ToString();
        Sf_Type = Session["Sf_Type"].ToString();
        Sf_Name1 = Sf_Name + " - " + sf_desig + " - " + sf_hq;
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
                //getmonth_year();
                txt_date.Text = DateTime.Now.ToShortDateString();
                if (Session["Designation_Short_Name"].ToString() == "DTM")
                {
                    Sf_Code = Session["Sf_Code"].ToString();
                    Sf_Name = Session["Sf_name"].ToString();
                    sf_desig = Session["Designation_Short_Name"].ToString();
                    sf_hq = Session["sf_hq"].ToString();
                    //emp_id = Session["sf_emp_id"].ToString();
                    div_code = Session["div_code"].ToString();
                    Sf_Type = Session["Sf_Type"].ToString();
                    Sf_Name1 = Sf_Name + " - " + sf_desig + " - " + sf_hq;

                    UserControl_MGR_TP_Menu c1 =
               (UserControl_MGR_TP_Menu)LoadControl("~/UserControl/MGR_TP_Menu.ascx");

                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;

                    txt_date.Text = DateTime.Now.ToShortDateString();
                    table2.Visible = false;
                    tblrateTm.Visible = false;
                    btnsave.Visible = false;
                    FillMRManagers();
                    // DataTable aa = sf.sales_coaching(ddlFieldForce.SelectedValue.ToString());
                    getmonth_year();
                }
                else
                {
                    mode = Request.QueryString["mode"].ToString();
                    if (mode != "")
                    {
                        Sf_Code = Request.QueryString["Sf_Code"].ToString();
                        MRSf_Code = Request.QueryString["MRSf_Code"].ToString();
                        Sf_Name1 = Request.QueryString["repsfdetail"].ToString();
                        ddlmonth.SelectedValue = Request.QueryString["Month"].ToString();
                        ddlyear.SelectedValue = Request.QueryString["year"].ToString();
                        string selectedYear = Request.QueryString["year"].ToString();
                        ddlyear.Items.Add(selectedYear.ToString());
                        FillMR();
                        ddlmonth.Enabled = false;
                        ddlyear.Enabled = false;
                        btn_go_Click(sender, e);
                        btnclear.Visible = false;
                    }
                }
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
                if (Session["Designation_Short_Name"].ToString() == "DTM")
                {
                    UserControl_MGR_TP_Menu c1 =
                   (UserControl_MGR_TP_Menu)LoadControl("~/UserControl/MGR_TP_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;
                }
                else
                {

                }
            }
        }

    }
    protected void btnclear_Click(object sender, EventArgs e)
    {
        //btn_go.Visible = true;
        //btnclear.Visible = false;
        //table2.Visible = false;
        //tblrateTm.Visible = false;
        //ddlFieldForce.Enabled = true;
        //lblmrupdate.Visible = false;
        //lblupdt.Visible = false;
        //lblnorec.Visible = false;
        //btnsave.Visible = false;
        //ddlmonth.Enabled = true;
        //ddlyear.Enabled = true;
        //lblTMupdate.Visible = false;
        //tblupdaterateTm.Visible = false;
        //tbldtmimprove.Visible = false;
        Response.Redirect("~/MasterFiles/Options/Induction_Format_View_DTM.aspx");

    }
    private void FillMR()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet_Mr(MRSf_Code, div_code);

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
    protected void btn_go_Click(object sender, EventArgs e)
    {
        //DataSet dscoach = null;
        AdminSetup ds = new AdminSetup();
        dsSalesForce = ds.checkupdatemr(ddlFieldForce.SelectedValue, div_code, ddlmonth.SelectedValue, ddlyear.SelectedValue);
        dsSalesForce1 = ds.checkupdatemr1(ddlFieldForce.SelectedValue, div_code, ddlmonth.SelectedValue, ddlyear.SelectedValue);
        dsSalesForce2 = ds.checkupdatemr2(ddlFieldForce.SelectedValue, div_code, ddlmonth.SelectedValue, ddlyear.SelectedValue);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            dsAdminSetup = ds.FetchCoachingMr1(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {
                if (dsAdminSetup.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoNo1.Checked = false; rdoYes1.Checked = true; rdoNo1.Enabled = false; } else { rdoNo1.Checked = true; rdoYes1.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; rdoNo2.Enabled = false; } else { rdoNo2.Checked = true; rdoYes2.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; rdoNo3.Enabled = false; } else { rdoNo3.Checked = true; rdoYes3.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; rdoNo4.Enabled = false; } else { rdoNo4.Checked = true; rdoYes4.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; rdoNo5.Enabled = false; } else { rdoNo5.Checked = true; rdoYes5.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; rdoNo6.Enabled = false; } else { rdoNo6.Checked = true; rdoYes6.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; rdoNo7.Enabled = false; } else { rdoNo7.Checked = true; rdoYes7.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; rdoNo8.Enabled = false; } else { rdoNo8.Checked = true; rdoYes8.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; rdoNo9.Enabled = false; } else { rdoNo9.Checked = true; rdoYes9.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; rdoNo10.Enabled = false; } else { rdoNo10.Checked = true; rdoYes10.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; rdoNo11.Enabled = false; } else { rdoNo11.Checked = true; rdoYes11.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; rdoNo12.Enabled = false; } else { rdoNo12.Checked = true; rdoYes12.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; rdoNo13.Enabled = false; } else { rdoNo13.Checked = true; rdoYes13.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; rdoNo14.Enabled = false; } else { rdoNo14.Checked = true; rdoYes14.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; rdoNo15.Enabled = false; } else { rdoNo15.Checked = true; rdoYes15.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; rdoNo16.Enabled = false; } else { rdoNo16.Checked = true; rdoYes16.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; rdoNo17.Enabled = false; } else { rdoNo17.Checked = true; rdoYes17.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; rdoNo18.Enabled = false; } else { rdoNo18.Checked = true; rdoYes18.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; rdoNo19.Enabled = false; } else { rdoNo19.Checked = true; rdoYes19.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; rdoNo20.Enabled = false; } else { rdoNo20.Checked = true; rdoYes20.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; rdoNo21.Enabled = false; } else { rdoNo21.Checked = true; rdoYes21.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; rdoNo22.Enabled = false; } else { rdoNo22.Checked = true; rdoYes22.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; rdoNo23.Enabled = false; } else { rdoNo23.Checked = true; rdoYes23.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; rdoNo24.Enabled = false; } else { rdoNo24.Checked = true; rdoYes24.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; rdoNo25.Enabled = false; } else { rdoNo25.Checked = true; rdoYes25.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; rdoNo26.Enabled = false; } else { rdoNo26.Checked = true; rdoYes26.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; rdoNo27.Enabled = false; } else { rdoNo27.Checked = true; rdoYes27.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; rdoNo28.Enabled = false; } else { rdoNo28.Checked = true; rdoYes28.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; rdoNo29.Enabled = false; } else { rdoNo29.Checked = true; rdoYes29.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; rdoNo30.Enabled = false; } else { rdoNo30.Checked = true; rdoYes30.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; rdoNo31.Enabled = false; } else { rdoNo31.Checked = true; rdoYes31.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; rdoNo32.Enabled = false; } else { rdoNo32.Checked = true; rdoYes32.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; rdoNo33.Enabled = false; } else { rdoNo33.Checked = true; rdoYes33.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; rdoNo34.Enabled = false; } else { rdoNo34.Checked = true; rdoYes34.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; rdoNo35.Enabled = false; } else { rdoNo35.Checked = true; rdoYes35.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; rdoNo36.Enabled = false; } else { rdoNo36.Checked = true; rdoYes36.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; rdoNo37.Enabled = false; } else { rdoNo37.Checked = true; rdoYes37.Enabled = false; }

                if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; rdoexct.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; rdoutstand.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; rdoutstand.Enabled = false; rdovgd.Enabled = false; rdoaverg.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; rdoutstand.Enabled = false; rdoexct.Enabled = false; rdovgd.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; rdoexct.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoutstand.Enabled = false; }
                //txtareaImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["Improvement"].ToString();
                txtindstartdate.Text = dsAdminSetup.Tables[0].Rows[0]["Induction_Starting_Date"].ToString();
                txtindenddate.Text = dsAdminSetup.Tables[0].Rows[0]["Induction_End_Date"].ToString();

                lblindstart.Visible = true;
                txtindstartdate.Visible = true;
                lblindend.Visible = true;
                txtindenddate.Visible = true;
                txtindstartdate.Enabled = false;
                txtindenddate.Enabled = false;
                lblnorec.Visible = true;
                table2.Visible = true;
                tblrateTm.Visible = true;
                btnsave.Visible = false;
                btnupdate.Visible = true;
                lblupdt.Visible = false;
                lblmrupdate.Visible = false;
                btnupdate.Visible = false;
            }
        }
        else if (dsSalesForce1.Tables[0].Rows.Count > 0)
        {
            lblmrupdate.Visible = true;
            table2.Visible = true;
            tblrateTm.Visible = true;
            tbldtmimprove.Visible = true;
            lblImprove.Visible = true;
            txtareaImprove.Visible = true;
            lblTMupdate.Visible = true;
            btnsave.Visible = false;
            lblnorec.Visible = false;
            dsAdminSetup = ds.FetchCoachingMr(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {
                if (dsAdminSetup.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; rdoNo1.Enabled = false; } else { rdoNo1.Checked = true; rdoYes1.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; rdoNo2.Enabled = false; } else { rdoNo2.Checked = true; rdoYes2.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; rdoNo3.Enabled = false; } else { rdoNo3.Checked = true; rdoYes3.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; rdoNo4.Enabled = false; } else { rdoNo4.Checked = true; rdoYes4.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; rdoNo5.Enabled = false; } else { rdoNo5.Checked = true; rdoYes5.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; rdoNo6.Enabled = false; } else { rdoNo6.Checked = true; rdoYes6.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; rdoNo7.Enabled = false; } else { rdoNo7.Checked = true; rdoYes7.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; rdoNo8.Enabled = false; } else { rdoNo8.Checked = true; rdoYes8.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; rdoNo9.Enabled = false; } else { rdoNo9.Checked = true; rdoYes9.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; rdoNo10.Enabled = false; } else { rdoNo10.Checked = true; rdoYes10.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; rdoNo11.Enabled = false; } else { rdoNo11.Checked = true; rdoYes11.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; rdoNo12.Enabled = false; } else { rdoNo12.Checked = true; rdoYes12.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; rdoNo13.Enabled = false; } else { rdoNo13.Checked = true; rdoYes13.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; rdoNo14.Enabled = false; } else { rdoNo14.Checked = true; rdoYes14.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; rdoNo15.Enabled = false; } else { rdoNo15.Checked = true; rdoYes15.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; rdoNo16.Enabled = false; } else { rdoNo16.Checked = true; rdoYes16.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; rdoNo17.Enabled = false; } else { rdoNo17.Checked = true; rdoYes17.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; rdoNo18.Enabled = false; } else { rdoNo18.Checked = true; rdoYes18.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; rdoNo19.Enabled = false; } else { rdoNo19.Checked = true; rdoYes19.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; rdoNo20.Enabled = false; } else { rdoNo20.Checked = true; rdoYes20.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; rdoNo21.Enabled = false; } else { rdoNo21.Checked = true; rdoYes21.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; rdoNo22.Enabled = false; } else { rdoNo22.Checked = true; rdoYes22.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; rdoNo23.Enabled = false; } else { rdoNo23.Checked = true; rdoYes23.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; rdoNo24.Enabled = false; } else { rdoNo24.Checked = true; rdoYes24.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; rdoNo25.Enabled = false; } else { rdoNo25.Checked = true; rdoYes25.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; rdoNo26.Enabled = false; } else { rdoNo26.Checked = true; rdoYes26.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; rdoNo27.Enabled = false; } else { rdoNo27.Checked = true; rdoYes27.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; rdoNo28.Enabled = false; } else { rdoNo28.Checked = true; rdoYes28.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; rdoNo29.Enabled = false; } else { rdoNo29.Checked = true; rdoYes29.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; rdoNo30.Enabled = false; } else { rdoNo30.Checked = true; rdoYes30.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; rdoNo31.Enabled = false; } else { rdoNo31.Checked = true; rdoYes31.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; rdoNo32.Enabled = false; } else { rdoNo32.Checked = true; rdoYes32.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; rdoNo33.Enabled = false; } else { rdoNo33.Checked = true; rdoYes33.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; rdoNo34.Enabled = false; } else { rdoNo34.Checked = true; rdoYes34.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; rdoNo35.Enabled = false; } else { rdoNo35.Checked = true; rdoYes35.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; rdoNo36.Enabled = false; } else { rdoNo36.Checked = true; rdoYes36.Enabled = false; }
                if (dsAdminSetup.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; rdoNo37.Enabled = false; } else { rdoNo37.Checked = true; rdoYes37.Enabled = false; }

                if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; rdoexct.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; rdoutstand.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; rdoutstand.Enabled = false; rdovgd.Enabled = false; rdoaverg.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; rdoutstand.Enabled = false; rdoexct.Enabled = false; rdovgd.Enabled = false; rdoaverg.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; rdoexct.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
                //txtareaImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["Improvement"].ToString();
                if (dsAdminSetup.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Extremely Satisfied") { rdoextrem.Checked = true; rdosomewht.Enabled = false; rdonotsatis.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "SomeWhat Satisfied") { rdosomewht.Checked = true; rdoextrem.Enabled = false; rdonotsatis.Enabled = false; }
                else if (dsAdminSetup.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Not Satisfied") { rdonotsatis.Checked = true; rdoextrem.Enabled = false; rdosomewht.Enabled = false; }
                txtareaselfImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["MR_Self_Improvement"].ToString();
                txtindstartdate.Text = dsAdminSetup.Tables[0].Rows[0]["Induction_Starting_Date"].ToString();
                txtindenddate.Text = dsAdminSetup.Tables[0].Rows[0]["Induction_End_Date"].ToString();

                lblindstart.Visible = true;
                txtindstartdate.Visible = true;
                lblindend.Visible = true;
                txtindenddate.Visible = true;
                txtindstartdate.Enabled = false;
                txtindenddate.Enabled = false;
                txtareaselfImprove.Disabled = true;
                table2.Visible = true;
                tblrateTm.Visible = true;
                tblupdaterateTm.Visible = true;
                btnsave.Visible = false;
                btnupdate.Visible = true;
                lblupdt.Visible = false;
            }
        }
        else if (dsSalesForce2.Tables[0].Rows.Count > 0)
        {
            if (dsSalesForce2.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; rdoNo1.Enabled = false; } else { rdoNo1.Checked = true; rdoYes1.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; rdoNo2.Enabled = false; } else { rdoNo2.Checked = true; rdoYes2.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; rdoNo3.Enabled = false; } else { rdoNo3.Checked = true; rdoYes3.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; rdoNo4.Enabled = false; } else { rdoNo4.Checked = true; rdoYes4.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; rdoNo5.Enabled = false; } else { rdoNo5.Checked = true; rdoYes5.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; rdoNo6.Enabled = false; } else { rdoNo6.Checked = true; rdoYes6.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; rdoNo7.Enabled = false; } else { rdoNo7.Checked = true; rdoYes7.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; rdoNo8.Enabled = false; } else { rdoNo8.Checked = true; rdoYes8.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; rdoNo9.Enabled = false; } else { rdoNo9.Checked = true; rdoYes9.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; rdoNo10.Enabled = false; } else { rdoNo10.Checked = true; rdoYes10.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; rdoNo11.Enabled = false; } else { rdoNo11.Checked = true; rdoYes11.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; rdoNo12.Enabled = false; } else { rdoNo12.Checked = true; rdoYes12.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; rdoNo13.Enabled = false; } else { rdoNo13.Checked = true; rdoYes13.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; rdoNo14.Enabled = false; } else { rdoNo14.Checked = true; rdoYes14.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; rdoNo15.Enabled = false; } else { rdoNo15.Checked = true; rdoYes15.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; rdoNo16.Enabled = false; } else { rdoNo16.Checked = true; rdoYes16.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; rdoNo17.Enabled = false; } else { rdoNo17.Checked = true; rdoYes17.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; rdoNo18.Enabled = false; } else { rdoNo18.Checked = true; rdoYes18.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; rdoNo19.Enabled = false; } else { rdoNo19.Checked = true; rdoYes19.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; rdoNo20.Enabled = false; } else { rdoNo20.Checked = true; rdoYes20.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; rdoNo21.Enabled = false; } else { rdoNo21.Checked = true; rdoYes21.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; rdoNo22.Enabled = false; } else { rdoNo22.Checked = true; rdoYes22.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; rdoNo23.Enabled = false; } else { rdoNo23.Checked = true; rdoYes23.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; rdoNo24.Enabled = false; } else { rdoNo24.Checked = true; rdoYes24.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; rdoNo25.Enabled = false; } else { rdoNo25.Checked = true; rdoYes25.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; rdoNo26.Enabled = false; } else { rdoNo26.Checked = true; rdoYes26.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; rdoNo27.Enabled = false; } else { rdoNo27.Checked = true; rdoYes27.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; rdoNo28.Enabled = false; } else { rdoNo28.Checked = true; rdoYes28.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; rdoNo29.Enabled = false; } else { rdoNo29.Checked = true; rdoYes29.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; rdoNo30.Enabled = false; } else { rdoNo30.Checked = true; rdoYes30.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; rdoNo31.Enabled = false; } else { rdoNo31.Checked = true; rdoYes31.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; rdoNo32.Enabled = false; } else { rdoNo32.Checked = true; rdoYes32.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; rdoNo33.Enabled = false; } else { rdoNo33.Checked = true; rdoYes33.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; rdoNo34.Enabled = false; } else { rdoNo34.Checked = true; rdoYes34.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; rdoNo35.Enabled = false; } else { rdoNo35.Checked = true; rdoYes35.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; rdoNo36.Enabled = false; } else { rdoNo36.Checked = true; rdoYes36.Enabled = false; }
            if (dsSalesForce2.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; rdoNo37.Enabled = false; } else { rdoNo37.Checked = true; rdoYes37.Enabled = false; }

            if (dsSalesForce2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; rdoexct.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
            else if (dsSalesForce2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; rdoutstand.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
            else if (dsSalesForce2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; rdoutstand.Enabled = false; rdovgd.Enabled = false; rdoaverg.Enabled = false; rdoaverg.Enabled = false; }
            else if (dsSalesForce2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; rdoutstand.Enabled = false; rdoexct.Enabled = false; rdovgd.Enabled = false; rdoaverg.Enabled = false; }
            else if (dsSalesForce2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; rdoexct.Enabled = false; rdovgd.Enabled = false; rdogd.Enabled = false; rdoaverg.Enabled = false; }
            
            if (dsSalesForce2.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Extremely Satisfied") { rdoextrem.Checked = true; rdosomewht.Enabled = false; rdonotsatis.Enabled = false; }
            else if (dsSalesForce2.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "SomeWhat Satisfied") { rdosomewht.Checked = true; rdoextrem.Enabled = false; rdonotsatis.Enabled = false; }
            else if (dsSalesForce2.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Not Satisfied") { rdonotsatis.Checked = true; rdoextrem.Enabled = false; rdosomewht.Enabled = false; }
            txtareaselfImprove.InnerText = dsSalesForce2.Tables[0].Rows[0]["MR_Self_Improvement"].ToString();
            txtareaImprove.InnerText = dsSalesForce2.Tables[0].Rows[0]["Improvement"].ToString();
            txtindstartdate.Text = dsSalesForce2.Tables[0].Rows[0]["Induction_Starting_Date"].ToString();
            txtindenddate.Text = dsSalesForce2.Tables[0].Rows[0]["Induction_End_Date"].ToString();

            lblindstart.Visible = true;
            txtindstartdate.Visible = true;
            lblindend.Visible = true;
            txtindenddate.Visible = true;
            txtindstartdate.Enabled = false;
            txtindenddate.Enabled = false;
            txtareaImprove.Visible = true;
            txtareaImprove.Disabled = true;
            table2.Visible = true;
            tblrateTm.Visible = true;
            lblTMupdate.Visible = true;
            tblupdaterateTm.Visible = true;
            tbldtmimprove.Visible = true;
            lblImprove.Visible = true;
            txtareaselfImprove.Disabled = true;
            btnsave.Visible = false;
            btnupdate.Visible = false;
            lblmrupdate.Visible = false;
            lblupdt.Visible = true;
        }
        else
        {
            rdoNo1.Checked = true; rdoNo2.Checked = true; rdoNo3.Checked = true; rdoNo4.Checked = true; rdoNo5.Checked = true; rdoNo6.Checked = true;
            rdoNo7.Checked = true; rdoNo8.Checked = true; rdoNo9.Checked = true; rdoNo10.Checked = true; rdoNo11.Checked = true; rdoNo12.Checked = true;
            rdoNo13.Checked = true; rdoNo14.Checked = true; rdoNo15.Checked = true; rdoNo16.Checked = true; rdoNo17.Checked = true; rdoNo18.Checked = true;
            rdoNo19.Checked = true; rdoNo20.Checked = true; rdoNo21.Checked = true; rdoNo22.Checked = true; rdoNo23.Checked = true; rdoNo24.Checked = true;
            rdoNo25.Checked = true; rdoNo26.Checked = true; rdoNo27.Checked = true; rdoNo28.Checked = true; rdoNo29.Checked = true; rdoNo30.Checked = true;
            rdoNo31.Checked = true; rdoNo32.Checked = true; rdoNo33.Checked = true; rdoNo34.Checked = true; rdoNo35.Checked = true; rdoNo36.Checked = true;
            rdoNo37.Checked = true;

            table2.Visible = true;
            tblrateTm.Visible = true;
            btnsave.Visible = true;
            lblnorec.Visible = false;
            lblmrupdate.Visible = false;
            lblupdt.Visible = false;
            lblindstart.Visible = true;
            txtindstartdate.Visible = true;
            lblindend.Visible = true;
            txtindenddate.Visible = true;
        }
        btn_go.Visible = false;
        btnclear.Visible = true;
        ddlFieldForce.Enabled = false;
        ddlmonth.Enabled = false;
        ddlyear.Enabled = false;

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
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet_Mr(Sf_Code, div_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    protected void btnsave_click(object sender, EventArgs e)
    {
        int iReturn = -1;
        string Status0 = string.Empty; string Status18 = string.Empty;
        string Status1 = string.Empty; string Status19 = string.Empty;
        string Status2 = string.Empty; string Status20 = string.Empty;
        string Status3 = string.Empty; string Status21 = string.Empty;
        string Status4 = string.Empty; string Status22 = string.Empty;
        string Status5 = string.Empty; string Status23 = string.Empty;
        string Status6 = string.Empty; string Status24 = string.Empty;
        string Status7 = string.Empty; string Status25 = string.Empty;
        string Status8 = string.Empty; string Status26 = string.Empty;
        string Status9 = string.Empty; string Status27 = string.Empty;
        string Status10 = string.Empty; string Status28 = string.Empty;
        string Status11 = string.Empty; string Status29 = string.Empty;
        string Status12 = string.Empty; string Status30 = string.Empty;
        string Status13 = string.Empty; string Status31 = string.Empty;
        string Status14 = string.Empty; string Status32 = string.Empty;
        string Status15 = string.Empty; string Status33 = string.Empty;
        string Status16 = string.Empty; string Status34 = string.Empty;
        string Status17 = string.Empty; string Status35 = string.Empty;
        string Status36 = string.Empty;
        SalesForce sf1 = new SalesForce();
        string[] Labelida1 = new string[37];
        Labelida1[0] = Labelid1.Text.ToString();
        Labelida1[1] = Labelid2.Text.ToString();
        Labelida1[2] = Labelid3.Text.ToString();
        Labelida1[3] = Labelid4.Text.ToString();
        Labelida1[4] = Labelid5.Text.ToString();
        Labelida1[5] = Labelid6.Text.ToString();
        Labelida1[6] = Labelid7.Text.ToString();
        Labelida1[7] = Labelid8.Text.ToString();
        Labelida1[8] = Labelid9.Text.ToString();
        Labelida1[9] = Labelid10.Text.ToString();
        Labelida1[10] = Labelid11.Text.ToString();
        Labelida1[11] = Labelid12.Text.ToString();
        Labelida1[12] = Labelid13.Text.ToString();
        Labelida1[13] = Labelid14.Text.ToString();
        Labelida1[14] = Labelid15.Text.ToString();
        Labelida1[15] = Labelid16.Text.ToString();
        Labelida1[16] = Labelid17.Text.ToString();
        Labelida1[17] = Labelid18.Text.ToString();
        Labelida1[18] = Labelid19.Text.ToString();
        Labelida1[19] = Labelid20.Text.ToString();
        Labelida1[20] = Labelid21.Text.ToString();
        Labelida1[21] = Labelid22.Text.ToString();
        Labelida1[22] = Labelid23.Text.ToString();
        Labelida1[23] = Labelid24.Text.ToString();
        Labelida1[24] = Labelid25.Text.ToString();
        Labelida1[25] = Labelid26.Text.ToString();
        Labelida1[26] = Labelid27.Text.ToString();
        Labelida1[27] = Labelid28.Text.ToString();
        Labelida1[28] = Labelid29.Text.ToString();
        Labelida1[29] = Labelid30.Text.ToString();
        Labelida1[30] = Labelid31.Text.ToString();
        Labelida1[31] = Labelid32.Text.ToString();
        Labelida1[32] = Labelid33.Text.ToString();
        Labelida1[33] = Labelid34.Text.ToString();
        Labelida1[34] = Labelid35.Text.ToString();
        Labelida1[35] = Labelid36.Text.ToString();
        Labelida1[36] = Labelid37.Text.ToString();

        string[] Status = new string[37];

        if (rdoYes1.Checked) { Status0 = "Yes"; } else { Status0 = "No"; }
        Status[0] = Status0.ToString();
        if (rdoYes2.Checked) { Status1 = "Yes"; } else { Status1 = "No"; }
        Status[1] = Status1.ToString();
        if (rdoYes3.Checked) { Status2 = "Yes"; } else { Status2 = "No"; }
        Status[2] = Status2.ToString();
        if (rdoYes4.Checked) { Status3 = "Yes"; } else { Status3 = "No"; }
        Status[3] = Status3.ToString();
        if (rdoYes5.Checked) { Status4 = "Yes"; } else { Status4 = "No"; }
        Status[4] = Status4.ToString();
        if (rdoYes6.Checked) { Status5 = "Yes"; } else { Status5 = "No"; }
        Status[5] = Status5.ToString();
        if (rdoYes7.Checked) { Status6 = "Yes"; } else { Status6 = "No"; }
        Status[6] = Status6.ToString();
        if (rdoYes8.Checked) { Status7 = "Yes"; } else { Status7 = "No"; }
        Status[7] = Status7.ToString();
        if (rdoYes9.Checked) { Status8 = "Yes"; } else { Status8 = "No"; }
        Status[8] = Status8.ToString();
        if (rdoYes10.Checked) { Status9 = "Yes"; } else { Status9 = "No"; }
        Status[9] = Status9.ToString();
        if (rdoYes11.Checked) { Status10 = "Yes"; } else { Status10 = "No"; }
        Status[10] = Status10.ToString();
        if (rdoYes12.Checked) { Status11 = "Yes"; } else { Status11 = "No"; }
        Status[11] = Status11.ToString();
        if (rdoYes13.Checked) { Status12 = "Yes"; } else { Status12 = "No"; }
        Status[12] = Status12.ToString();
        if (rdoYes14.Checked) { Status13 = "Yes"; } else { Status13 = "No"; }
        Status[13] = Status13.ToString();
        if (rdoYes15.Checked) { Status14 = "Yes"; } else { Status14 = "No"; }
        Status[14] = Status14.ToString();
        if (rdoYes16.Checked) { Status15 = "Yes"; } else { Status15 = "No"; }
        Status[15] = Status15.ToString();
        if (rdoYes17.Checked) { Status16 = "Yes"; } else { Status16 = "No"; }
        Status[16] = Status16.ToString();
        if (rdoYes18.Checked) { Status17 = "Yes"; } else { Status17 = "No"; }
        Status[17] = Status17.ToString();
        if (rdoYes19.Checked) { Status18 = "Yes"; } else { Status18 = "No"; }
        Status[18] = Status18.ToString();
        if (rdoYes20.Checked) { Status19 = "Yes"; } else { Status19 = "No"; }
        Status[19] = Status19.ToString();
        if (rdoYes21.Checked) { Status20 = "Yes"; } else { Status20 = "No"; }
        Status[20] = Status20.ToString();
        if (rdoYes22.Checked) { Status21 = "Yes"; } else { Status21 = "No"; }
        Status[21] = Status21.ToString();
        if (rdoYes23.Checked) { Status22 = "Yes"; } else { Status22 = "No"; }
        Status[22] = Status22.ToString();
        if (rdoYes24.Checked) { Status23 = "Yes"; } else { Status23 = "No"; }
        Status[23] = Status23.ToString();
        if (rdoYes25.Checked) { Status24 = "Yes"; } else { Status24 = "No"; }
        Status[24] = Status24.ToString();
        if (rdoYes26.Checked) { Status25 = "Yes"; } else { Status25 = "No"; }
        Status[25] = Status25.ToString();
        if (rdoYes27.Checked) { Status26 = "Yes"; } else { Status26 = "No"; }
        Status[26] = Status26.ToString();
        if (rdoYes28.Checked) { Status27 = "Yes"; } else { Status27 = "No"; }
        Status[27] = Status27.ToString();
        if (rdoYes29.Checked) { Status28 = "Yes"; } else { Status28 = "No"; }
        Status[28] = Status28.ToString();
        if (rdoYes30.Checked) { Status29 = "Yes"; } else { Status29 = "No"; }
        Status[29] = Status29.ToString();
        if (rdoYes31.Checked) { Status30 = "Yes"; } else { Status30 = "No"; }
        Status[30] = Status30.ToString();
        if (rdoYes32.Checked) { Status31 = "Yes"; } else { Status31 = "No"; }
        Status[31] = Status31.ToString();
        if (rdoYes33.Checked) { Status32 = "Yes"; } else { Status32 = "No"; }
        Status[32] = Status32.ToString();
        if (rdoYes34.Checked) { Status33 = "Yes"; } else { Status33 = "No"; }
        Status[33] = Status33.ToString();
        if (rdoYes35.Checked) { Status34 = "Yes"; } else { Status34 = "No"; }
        Status[34] = Status34.ToString();
        if (rdoYes36.Checked) { Status35 = "Yes"; } else { Status35 = "No"; }
        Status[35] = Status35.ToString();
        if (rdoYes37.Checked) { Status36 = "Yes"; } else { Status36 = "No"; }
        Status[36] = Status36.ToString();

        Trans_Date = Convert.ToString(txt_date.Text);
        string constr = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(constr))
        {
            SqlCommand command = connection.CreateCommand();
            string NewSl_No = string.Empty;
            DataSet ds_NewSl_No = new DataSet();
            command.CommandText = " SELECT isnull(max(Trans_Sl_No)+1,'1') Trans_Sl_No from Trans_Induction_Head_DTM_To_TM";
            SqlDataAdapter daNewSl_No = new SqlDataAdapter(command);
            daNewSl_No.Fill(ds_NewSl_No);
            if (ds_NewSl_No.Tables[0].Rows.Count > 0)
            {
                NewSl_No = ds_NewSl_No.Tables[0].Rows[0]["Trans_Sl_No"].ToString();
            }

            string indrate = string.Empty;
            if (rdoutstand.Checked) { indrate = "Outstanding"; }
            else if (rdoexct.Checked) { indrate = "Excellent"; }
            else if (rdovgd.Checked) { indrate = "Very Good"; }
            else if (rdogd.Checked) { indrate = "Good"; }
            else if (rdoaverg.Checked) { indrate = "Average"; }
            string txtImprove = "";
            Ind_StartDate = Convert.ToString(txtindstartdate.Text);
            Ind_EndDate = Convert.ToString(txtindenddate.Text);
            if (Session["Designation_Short_Name"].ToString() != "DTM")
            {
                mode = Request.QueryString["mode"].ToString();
                if (mode != "")
                {
                    Sf_Code = Request.QueryString["Sf_Code"].ToString();
                    MRSf_Code = Request.QueryString["MRSf_Code"].ToString();
                    Sf_Name1 = Request.QueryString["repsfdetail"].ToString();

                }
            }

            iReturn = sf1.InsertCoaching_detail(NewSl_No, Sf_Code, ddlFieldForce.SelectedValue, div_code, Trans_Date, ddlmonth.SelectedValue, ddlyear.SelectedValue, indrate, txtImprove, Ind_StartDate, Ind_EndDate);

            for (int i = 0; i < 37; i++)
            {
                iReturn = sf1.InsertCoaching(NewSl_No, Sf_Code, Sf_Name1, ddlFieldForce.SelectedValue, ddlFieldForce.SelectedItem.ToString(), div_code, Trans_Date, Labelida1[i], Status[i], ddlmonth.SelectedValue, ddlyear.SelectedValue);
            }


           
        }

        if (Session["Designation_Short_Name"].ToString() == "DTM")
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location ='Induction_Format_View_DTM.aspx';</script>");

        }
        else
        {
            btnsave.Visible = false;
        }
    }
    protected void btnupdate_click(object sender, EventArgs e)
    {
        int iReturn = -1;
        SalesForce sf1 = new SalesForce();
        string constr = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(constr))
        {
            SqlCommand command = connection.CreateCommand();
            string NewSl_No = string.Empty;
            DataSet ds_NewSl_No = new DataSet();
            command.CommandText = " select distinct(b.Trans_Sl_No) from Trans_Induction_Head_DTM_To_TM a inner join Trans_Induction_Detail_DTM_To_TM b on a.trans_sl_no=b.trans_sl_no " +
                                   " where a.To_Sf_Code = '" + ddlFieldForce.SelectedValue + "' and a.Month = '" + ddlmonth.SelectedValue + "' and a.year = '" + ddlyear.SelectedValue + "' ";
            SqlDataAdapter daNewSl_No = new SqlDataAdapter(command);
            daNewSl_No.Fill(ds_NewSl_No);
            if (ds_NewSl_No.Tables[0].Rows.Count > 0)
            {
                NewSl_No = ds_NewSl_No.Tables[0].Rows[0]["Trans_Sl_No"].ToString();
            }
            string txtImprove = txtareaImprove.InnerText;
            iReturn = sf1.InsertCoaching_updateDTM(NewSl_No, div_code, ddlmonth.SelectedValue, ddlyear.SelectedValue, txtImprove);
        }
        if (Session["Designation_Short_Name"].ToString() == "DTM")
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.location ='Induction_Format_View_DTM.aspx';</script>");
        }
        else
        {
            btnupdate.Visible = false;
        }
    }
}