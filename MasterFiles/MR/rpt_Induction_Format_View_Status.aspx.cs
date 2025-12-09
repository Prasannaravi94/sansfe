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
public partial class MasterFiles_MR_rpt_Induction_Format_View_Status : System.Web.UI.Page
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
    DataSet dsAdminSetup1 = null;
    DataSet dsAdminSetup2 = null;
    string Created_Date = string.Empty;
    string Updated_Date = string.Empty;
    string Trans_Date = string.Empty;
    string month = string.Empty;
    string year = string.Empty;
   // int month = -1;
    string MGR_Name = string.Empty;
    string sf_desig = string.Empty;
    string sf_hq = string.Empty;
    string emp_id = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        AdminSetup dd = new AdminSetup();
        if (!Page.IsPostBack)
        {
            Sf_Code = Request.QueryString["Sf_Code"].ToString();
            Sf_Name = Request.QueryString["Sf_name"].ToString();
            month = Request.QueryString["month1"].ToString();
            year = Request.QueryString["year"].ToString();
            div_code = Request.QueryString["div_code"].ToString();
            //string sMonth = getMonthName(month) + " " + year.ToString();
            lblHead.Text = lblHead.Text + " For " + Sf_Name + " for the " + month + " Of - " + year;

                if (Session["Sf_Type"].ToString() == "1")
                {
                    

                }
                else if (Session["Sf_Type"].ToString() == "2")
                {
                       dsAdminSetup2 = dd.Fetchdetails(Sf_Code);
                      
                       lbltpfieldforcenames.Text = Sf_Name;
                       lblHQValue.Text = dsAdminSetup2.Tables[0].Rows[0]["sf_hq"].ToString();
                       lblDesgnValue.Text = dsAdminSetup2.Tables[0].Rows[0]["sf_Designation_Short_Name"].ToString();
                       lblsfempid.Text = dsAdminSetup2.Tables[0].Rows[0]["sf_emp_id"].ToString();
                       lblsfjoindate.Text = dsAdminSetup2.Tables[0].Rows[0]["Sf_Joining_Date"].ToString();
                       lblrepname.Text = dsAdminSetup2.Tables[0].Rows[0]["Repname"].ToString();
                       fillcoach();
                }
                else if (Session["Sf_Type"].ToString() == "" || Session["Sf_Type"].ToString() == "3")
                {
                    dsAdminSetup2 = dd.Fetchdetails(Sf_Code);
                
                    lbltpfieldforcenames.Text = Sf_Name;
                    lblHQValue.Text = dsAdminSetup2.Tables[0].Rows[0]["sf_hq"].ToString();
                    lblDesgnValue.Text = dsAdminSetup2.Tables[0].Rows[0]["sf_Designation_Short_Name"].ToString();
                    lblsfempid.Text = dsAdminSetup2.Tables[0].Rows[0]["sf_emp_id"].ToString();
                    lblsfjoindate.Text = dsAdminSetup2.Tables[0].Rows[0]["Sf_Joining_Date"].ToString();
                    lblrepname.Text = dsAdminSetup2.Tables[0].Rows[0]["Repname"].ToString();
                    fillcoach();
                }


        }           
        
    }
    private string getMonthName(int iMonth)
    {
        string sReturn = string.Empty;

        if (iMonth == 1)
        {
            sReturn = "Jan";
        }
        else if (iMonth == 2)
        {
            sReturn = "Feb";
        }
        else if (iMonth == 3)
        {
            sReturn = "Mar";
        }
        else if (iMonth == 4)
        {
            sReturn = "Apr";
        }
        else if (iMonth == 5)
        {
            sReturn = "May";
        }
        else if (iMonth == 6)
        {
            sReturn = "June";
        }
        else if (iMonth == 7)
        {
            sReturn = "July";
        }
        else if (iMonth == 8)
        {
            sReturn = "Aug";
        }
        else if (iMonth == 9)
        {
            sReturn = "Sep";
        }
        else if (iMonth == 10)
        {
            sReturn = "Oct";
        }
        else if (iMonth == 11)
        {
            sReturn = "Nov";
        }
        else if (iMonth == 12)
        {
            sReturn = "Dec";
        }
        return sReturn;
    }
    private void fillcoach()
    {

        AdminSetup ds = new AdminSetup();
        dsAdminSetup = ds.FetchCoaching(Sf_Code, month, year, div_code);
        dsAdminSetup1 = ds.FetchCoaching1(Sf_Code, month, year, div_code);
        dsAdminSetup2 = ds.checkupdatemr2(Sf_Code, div_code, month, year);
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
            lblImprove.Visible = false;
            txtareaImprove.Visible = false;
            tblrateTm.Visible = true;
            tblupdaterateTm.Visible = false;
            rdoextrem.Enabled = false;
            rdosomewht.Enabled = false;
            rdonotsatis.Enabled = false;
            txtareaselfImprove.Disabled = true;



        }
        else if (dsAdminSetup1.Tables[0].Rows.Count > 0)
        {
            if (dsAdminSetup1.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; } else { rdoNo1.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; } else { rdoNo2.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; } else { rdoNo3.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; } else { rdoNo4.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; } else { rdoNo5.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; } else { rdoNo6.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; } else { rdoNo7.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; } else { rdoNo8.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; } else { rdoNo9.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; } else { rdoNo10.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; } else { rdoNo11.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; } else { rdoNo12.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; } else { rdoNo13.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; } else { rdoNo14.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; } else { rdoNo15.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; } else { rdoNo16.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; } else { rdoNo17.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; } else { rdoNo18.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; } else { rdoNo19.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; } else { rdoNo20.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; } else { rdoNo21.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; } else { rdoNo22.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; } else { rdoNo23.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; } else { rdoNo24.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; } else { rdoNo25.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; } else { rdoNo26.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; } else { rdoNo27.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; } else { rdoNo28.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; } else { rdoNo29.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; } else { rdoNo30.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; } else { rdoNo31.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; } else { rdoNo32.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; } else { rdoNo33.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; } else { rdoNo34.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; } else { rdoNo35.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; } else { rdoNo36.Checked = true; }
            if (dsAdminSetup1.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; } else { rdoNo37.Checked = true; }

            if (dsAdminSetup1.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; }
            else if (dsAdminSetup1.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; }
            else if (dsAdminSetup1.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; }
            else if (dsAdminSetup1.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; }
            else if (dsAdminSetup1.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; }

            if (dsAdminSetup1.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Extremely Satisfied") { rdoextrem.Checked = true; }
            else if (dsAdminSetup1.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "SomeWhat Satisfied") { rdosomewht.Checked = true; }
            else if (dsAdminSetup1.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Not Satisfied") { rdonotsatis.Checked = true; }
            txtareaselfImprove.InnerText = dsAdminSetup1.Tables[0].Rows[0]["MR_Self_Improvement"].ToString();
            //txtareaImprove.InnerText = dsAdminSetup.Tables[0].Rows[0]["Improvement"].ToString();
            txtindstartdate.Text = dsAdminSetup1.Tables[0].Rows[0]["Induction_Starting_Date"].ToString();
            txtindenddate.Text = dsAdminSetup1.Tables[0].Rows[0]["Induction_End_Date"].ToString();

            lblindstart.Visible = true;
            txtindstartdate.Visible = true;
            lblindend.Visible = true;
            txtindenddate.Visible = true;
            txtindstartdate.Enabled = false;
            txtindenddate.Enabled = false;
            lbldtmimp.Visible = true;
            lblmrupdate.Visible = false;
            table2.Visible = true;
            tblrateTm.Visible = true;
            tblupdaterateTm.Visible = true;
            lblImprove.Visible = false;
            txtareaImprove.Visible = false;

        }
        else if (dsAdminSetup2.Tables[0].Rows.Count > 0)
        {

            if (dsAdminSetup2.Tables[0].Rows[0]["Status"].ToString() == "Yes") { rdoYes1.Checked = true; } else { rdoNo1.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[1]["Status"].ToString() == "Yes") { rdoYes2.Checked = true; } else { rdoNo2.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[2]["Status"].ToString() == "Yes") { rdoYes3.Checked = true; } else { rdoNo3.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[3]["Status"].ToString() == "Yes") { rdoYes4.Checked = true; } else { rdoNo4.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[4]["Status"].ToString() == "Yes") { rdoYes5.Checked = true; } else { rdoNo5.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[5]["Status"].ToString() == "Yes") { rdoYes6.Checked = true; } else { rdoNo6.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[6]["Status"].ToString() == "Yes") { rdoYes7.Checked = true; } else { rdoNo7.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[7]["Status"].ToString() == "Yes") { rdoYes8.Checked = true; } else { rdoNo8.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[8]["Status"].ToString() == "Yes") { rdoYes9.Checked = true; } else { rdoNo9.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[9]["Status"].ToString() == "Yes") { rdoYes10.Checked = true; } else { rdoNo10.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[10]["Status"].ToString() == "Yes") { rdoYes11.Checked = true; } else { rdoNo11.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[11]["Status"].ToString() == "Yes") { rdoYes12.Checked = true; } else { rdoNo12.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[12]["Status"].ToString() == "Yes") { rdoYes13.Checked = true; } else { rdoNo13.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[13]["Status"].ToString() == "Yes") { rdoYes14.Checked = true; } else { rdoNo14.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[14]["Status"].ToString() == "Yes") { rdoYes15.Checked = true; } else { rdoNo15.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[15]["Status"].ToString() == "Yes") { rdoYes16.Checked = true; } else { rdoNo16.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[16]["Status"].ToString() == "Yes") { rdoYes17.Checked = true; } else { rdoNo17.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[17]["Status"].ToString() == "Yes") { rdoYes18.Checked = true; } else { rdoNo18.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[18]["Status"].ToString() == "Yes") { rdoYes19.Checked = true; } else { rdoNo19.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[19]["Status"].ToString() == "Yes") { rdoYes20.Checked = true; } else { rdoNo20.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[20]["Status"].ToString() == "Yes") { rdoYes21.Checked = true; } else { rdoNo21.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[21]["Status"].ToString() == "Yes") { rdoYes22.Checked = true; } else { rdoNo22.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[22]["Status"].ToString() == "Yes") { rdoYes23.Checked = true; } else { rdoNo23.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[23]["Status"].ToString() == "Yes") { rdoYes24.Checked = true; } else { rdoNo24.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[24]["Status"].ToString() == "Yes") { rdoYes25.Checked = true; } else { rdoNo25.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[25]["Status"].ToString() == "Yes") { rdoYes26.Checked = true; } else { rdoNo26.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[26]["Status"].ToString() == "Yes") { rdoYes27.Checked = true; } else { rdoNo27.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[27]["Status"].ToString() == "Yes") { rdoYes28.Checked = true; } else { rdoNo28.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[28]["Status"].ToString() == "Yes") { rdoYes29.Checked = true; } else { rdoNo29.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[29]["Status"].ToString() == "Yes") { rdoYes30.Checked = true; } else { rdoNo30.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[30]["Status"].ToString() == "Yes") { rdoYes31.Checked = true; } else { rdoNo31.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[31]["Status"].ToString() == "Yes") { rdoYes32.Checked = true; } else { rdoNo32.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[32]["Status"].ToString() == "Yes") { rdoYes33.Checked = true; } else { rdoNo33.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[33]["Status"].ToString() == "Yes") { rdoYes34.Checked = true; } else { rdoNo34.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[34]["Status"].ToString() == "Yes") { rdoYes35.Checked = true; } else { rdoNo35.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[35]["Status"].ToString() == "Yes") { rdoYes36.Checked = true; } else { rdoNo36.Checked = true; }
            if (dsAdminSetup2.Tables[0].Rows[36]["Status"].ToString() == "Yes") { rdoYes37.Checked = true; } else { rdoNo37.Checked = true; }

            if (dsAdminSetup2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Outstanding") { rdoutstand.Checked = true; }
            else if (dsAdminSetup2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Excellent") { rdoexct.Checked = true; }
            else if (dsAdminSetup2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Very Good") { rdovgd.Checked = true; }
            else if (dsAdminSetup2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Good") { rdogd.Checked = true; }
            else if (dsAdminSetup2.Tables[0].Rows[0]["Induction_Rate"].ToString() == "Average") { rdoaverg.Checked = true; }

            if (dsAdminSetup2.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Extremely Satisfied") { rdoextrem.Checked = true; }
            else if (dsAdminSetup2.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "SomeWhat Satisfied") { rdosomewht.Checked = true; }
            else if (dsAdminSetup2.Tables[0].Rows[0]["MR_Satisfaction_Score"].ToString() == "Not Satisfied") { rdonotsatis.Checked = true; }
            txtareaselfImprove.InnerText = dsAdminSetup2.Tables[0].Rows[0]["MR_Self_Improvement"].ToString();
            txtareaImprove.InnerText = dsAdminSetup2.Tables[0].Rows[0]["Improvement"].ToString();
            txtindstartdate.Text = dsAdminSetup2.Tables[0].Rows[0]["Induction_Starting_Date"].ToString();
            txtindenddate.Text = dsAdminSetup2.Tables[0].Rows[0]["Induction_End_Date"].ToString();

            lblindstart.Visible = true;
            txtindstartdate.Visible = true;
            lblindend.Visible = true;
            txtindenddate.Visible = true;
            txtindstartdate.Enabled = false;
            txtindenddate.Enabled = false;

            lblmrupdate.Visible = false;
            table2.Visible = true;
            tblrateTm.Visible = true;
            tblupdaterateTm.Visible = true;
        }
        else
        {
            table2.Visible = false;
            tblrateTm.Visible = false;
            tblupdaterateTm.Visible = false;


        }

    }

}