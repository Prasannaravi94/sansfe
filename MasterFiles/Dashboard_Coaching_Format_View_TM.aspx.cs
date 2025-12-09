using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bus_EReport;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using DBase_EReport;

public partial class MasterFiles_Dashboard_Coaching_Format_View_TM : System.Web.UI.Page
{
    #region Declaration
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
    DataSet dsAdminSetup1 = null;
    DataSet dsAdminSetup2 = null;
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
    string sf_type = string.Empty;
    #endregion

    #region Page_Events
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();
        //Session["div_code"] = Request.QueryString["div"].ToString();
        try
        {
            Sf_Code = Request.QueryString["SF"].ToString();
            div_code = Request.QueryString["Div_Code"].ToString();
            sf_type = Request.QueryString["SFTyp"].ToString();
        }
        catch
        {
            div_code = Request.QueryString["div_Code"].ToString();
            Sf_Code = Request.QueryString["sfcode"].ToString();
            // sf_type = Request.QueryString["sf_type"].ToString();
            //Sf_Name = Request.QueryString["Sf_name"].ToString();
        }
        div_code = div_code.Replace(",", "");
        if (Sf_Code.Contains("MR"))
        {
            sf_type = "1";
             
        }
        else if (Sf_Code.Contains("MGR"))
        {
            sf_type = "2";
        }
        else
        {
            sf_type = "3";
        }

        if (!Page.IsPostBack)
        {
            if (sf_type == "1")
            {
                FillMRManagers();
                ddlFieldForce.SelectedValue = Sf_Code;
                ddlFieldForce.Enabled = false;
                table2.Visible = false;
                tblrateTm.Visible = false;
                tblupdaterateTm.Visible = false;
                btnsave.Visible = false;
            }
            else if (sf_type == "2")
            {
                FillMRManagers();
               
                //ddlFieldForce.SelectedIndex = 2;
            }
            else
            {
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                FillMRManagers();
                ddlFieldForce.SelectedIndex = 2;
            }

            getmonth_year();
            //FillReport();
        }
        else
        {
            if (sf_type == "1" || sf_type == "MR")
            {

            }
            else if (sf_type == "2")
            {

            }
            else
            {
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
            }
        }
    }
    #endregion
    protected void btn_go_Click(object sender, EventArgs e)
    {
        //DataSet dscoach = null;
        AdminSetup ds = new AdminSetup();


        dsAdminSetup = ds.FetchCoaching(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
        dsAdminSetup1 = ds.FetchCoaching1(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
        dsAdminSetup2 = ds.FetchCoaching2(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
        if (dsAdminSetup.Tables[0].Rows.Count > 0)
        {
            if (dsAdminSetup.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; } else { rdoNo1.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; } else { rdoNo2.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; } else { rdoNo3.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; } else { rdoNo4.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; } else { rdoNo5.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; } else { rdoNo6.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; } else { rdoNo7.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; } else { rdoNo8.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; } else { rdoNo9.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; } else { rdoNo10.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; } else { rdoNo11.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; } else { rdoNo12.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; } else { rdoNo13.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; } else { rdoNo14.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; } else { rdoNo15.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; } else { rdoNo16.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; } else { rdoNo17.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; } else { rdoNo18.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; } else { rdoNo19.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; } else { rdoNo20.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; } else { rdoNo21.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; } else { rdoNo22.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; } else { rdoNo23.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; } else { rdoNo24.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; } else { rdoNo25.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; } else { rdoNo26.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; } else { rdoNo27.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; } else { rdoNo28.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; } else { rdoNo29.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; } else { rdoNo30.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; } else { rdoNo31.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; } else { rdoNo32.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; } else { rdoNo33.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; } else { rdoNo34.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; } else { rdoNo35.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; } else { rdoNo36.Checked = true; }
            if (dsAdminSetup.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; } else { rdoNo37.Checked = true; }

            if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; }
            else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; }
            else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; }
            else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; }
            else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; }
            //txtareaImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["Improvement"].ToString();
            txtindstartdate.Text = dsAdminSetup.Tables[0].Rows[0]["Induction_Starting_Date"].ToString();
            txtindenddate.Text = dsAdminSetup.Tables[0].Rows[0]["Induction_End_Date"].ToString();

            lblindstart.Visible = true;
            txtindstartdate.Visible = true;
            lblindend.Visible = true;
            txtindenddate.Visible = true;
            txtindstartdate.Enabled = false;
            txtindenddate.Enabled = false;

            table2.Visible = true;
            tblrateTm.Visible = true;
            tblupdaterateTm.Visible = true;
            btnsave.Visible = true;
        }
        else if (dsAdminSetup1.Tables[0].Rows.Count > 0)
        {
            dsAdminSetup = ds.FetchCoachingget(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {
                if (dsAdminSetup.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; } else { rdoNo1.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; } else { rdoNo2.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; } else { rdoNo3.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; } else { rdoNo4.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; } else { rdoNo5.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; } else { rdoNo6.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; } else { rdoNo7.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; } else { rdoNo8.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; } else { rdoNo9.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; } else { rdoNo10.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; } else { rdoNo11.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; } else { rdoNo12.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; } else { rdoNo13.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; } else { rdoNo14.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; } else { rdoNo15.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; } else { rdoNo16.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; } else { rdoNo17.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; } else { rdoNo18.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; } else { rdoNo19.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; } else { rdoNo20.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; } else { rdoNo21.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; } else { rdoNo22.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; } else { rdoNo23.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; } else { rdoNo24.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; } else { rdoNo25.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; } else { rdoNo26.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; } else { rdoNo27.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; } else { rdoNo28.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; } else { rdoNo29.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; } else { rdoNo30.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; } else { rdoNo31.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; } else { rdoNo32.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; } else { rdoNo33.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; } else { rdoNo34.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; } else { rdoNo35.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; } else { rdoNo36.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; } else { rdoNo37.Checked = true; }

                if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; }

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
                //txtareaImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["Improvement"].ToString();
            }
            table2.Visible = true;
            tblrateTm.Visible = true;
            tblupdaterateTm.Visible = true;
            txtareaselfImprove.Disabled = true;
            lblImprove.Visible = false;
            txtareaImprove.Visible = false;
            rdoextrem.Enabled = false;
            rdosomewht.Enabled = false;
            rdonotsatis.Enabled = false;
            btnsave.Visible = false;
            lblnorec.Visible = true;


        }
        else if (dsAdminSetup2.Tables[0].Rows.Count > 0)
        {
            dsAdminSetup = ds.FetchCoachingget1(ddlFieldForce.SelectedValue, ddlmonth.SelectedValue, ddlyear.SelectedValue, div_code);
            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {
                if (dsAdminSetup.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; } else { rdoNo1.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; } else { rdoNo2.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; } else { rdoNo3.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; } else { rdoNo4.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; } else { rdoNo5.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; } else { rdoNo6.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; } else { rdoNo7.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; } else { rdoNo8.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; } else { rdoNo9.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; } else { rdoNo10.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; } else { rdoNo11.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; } else { rdoNo12.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; } else { rdoNo13.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; } else { rdoNo14.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; } else { rdoNo15.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; } else { rdoNo16.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; } else { rdoNo17.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; } else { rdoNo18.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; } else { rdoNo19.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; } else { rdoNo20.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; } else { rdoNo21.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; } else { rdoNo22.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; } else { rdoNo23.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; } else { rdoNo24.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; } else { rdoNo25.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; } else { rdoNo26.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; } else { rdoNo27.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; } else { rdoNo28.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; } else { rdoNo29.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; } else { rdoNo30.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; } else { rdoNo31.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; } else { rdoNo32.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; } else { rdoNo33.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; } else { rdoNo34.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; } else { rdoNo35.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; } else { rdoNo36.Checked = true; }
                if (dsAdminSetup.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; } else { rdoNo37.Checked = true; }

                if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; }
                else if (dsAdminSetup.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; }
                txtareaImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["Improvement"].ToString();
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
            }
            table2.Visible = true;
            tblrateTm.Visible = true;
            tblupdaterateTm.Visible = true;
            lblImprove.Visible = false;
            txtareaselfImprove.Visible = true;
            txtareaselfImprove.Disabled = true;
            txtareaImprove.Visible = false;
            rdoextrem.Enabled = false;
            rdosomewht.Enabled = false;
            rdonotsatis.Enabled = false;
            btnsave.Visible = false;
            lblnorec.Visible = false;
            lblnorecdtm.Visible = false;
        }
        else
        {
            table2.Visible = false;
            tblrateTm.Visible = false;
            tblupdaterateTm.Visible = false;
            btnsave.Visible = false;
            lblnorec.Visible = false;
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
        SalesForce sf1 = new SalesForce();
        string constr = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(constr))
        {
            SqlCommand command = connection.CreateCommand();
            string NewSl_No = string.Empty;
            DataSet ds_NewSl_No = new DataSet();
            command.CommandText = " select distinct(b.Trans_Sl_No) from Trans_Induction_Head_DTM_To_TM a inner join Trans_Induction_detail_DTM_To_TM b on a.trans_sl_no=b.trans_sl_no " +
                                   " where a.To_Sf_Code = '" + ddlFieldForce.SelectedValue + "' and a.Month = '" + ddlmonth.SelectedValue + "' and a.year = '" + ddlyear.SelectedValue + "' ";
            SqlDataAdapter daNewSl_No = new SqlDataAdapter(command);
            daNewSl_No.Fill(ds_NewSl_No);
            if (ds_NewSl_No.Tables[0].Rows.Count > 0)
            {
                NewSl_No = ds_NewSl_No.Tables[0].Rows[0]["Trans_Sl_No"].ToString();
            }

            string SatisfiedScore = string.Empty;
            if (rdoextrem.Checked) { SatisfiedScore = "Extremely Satisfied"; }
            else if (rdosomewht.Checked) { SatisfiedScore = "SomeWhat Satisfied"; }
            else if (rdonotsatis.Checked) { SatisfiedScore = "Not Satisfied"; }
            string txtselfImprove = txtareaselfImprove.InnerText;

            iReturn = sf1.InsertCoaching_update(NewSl_No, div_code, ddlmonth.SelectedValue, ddlyear.SelectedValue, SatisfiedScore, txtselfImprove);
        }
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.location ='Induction_Format_View_TM.aspx';</script>");
    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/MasterFiles/Dashboard_Menu.aspx?sfcode=" + Sf_Code + "&cMnth=" + DateTime.Now.Month.ToString().Trim() + "&cYr=" + DateTime.Now.Year.ToString().Trim() + "&div_code=" + div_code + "&sf_type=" + sf_type + "");
    }
}