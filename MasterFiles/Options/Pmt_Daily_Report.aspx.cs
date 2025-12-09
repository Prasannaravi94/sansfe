using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using DBase_EReport;

public partial class MasterFiles_Options_Pmt_Daily_Report : System.Web.UI.Page
{
    SqlCommand cmd1;
    string str1 = "", psf="", phsf_name="";
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

    public int prolen = 0;
    public int pstate = 0;
    public int grdvwrnt = 0;
    DataSet dsFld = null;
    DataSet dsWorkType = null;
    DataSet dsProduct = null;
    DataSet dsComData = null;
    string div_code = string.Empty;
    DataSet dsDivision = null;
    DataSet dsState = null;
    string sState = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    int lastday = 0;
    string curmon = string.Empty;
    string curyr = string.Empty;
    string ppmt = string.Empty;
    string phoid = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["div_code"]!=null)
        {
            phoid =  Session["HO_ID"].ToString();
            ppmt = Session["ID_Type"].ToString();
            div_code = Session["div_code"].ToString();
            psf = Session["sf_code"].ToString();
            phsf_name = Session["sf_name"].ToString() +" - " + Session["Designation_Short_Name"].ToString() + " - " + Session["Sf_HQ"].ToString();
            hdiv.Value = div_code;
            hsf.Value = psf;
            hsf_name.Value = phsf_name;
            hsftype.Value = Session["sf_type"].ToString();
        }

        if (div_code==null || div_code=="")
        {
            div_code = hdiv.Value;
            psf = hsf.Value;
            phsf_name = hsf_name.Value;
            Session["sf_code"] = psf;
            Session["div_code"] = div_code;
            Session["sf_type"] = hsftype.Value;
        }

        btnGo.Focus();
        if (!Page.IsPostBack)
        {
            FillManagers();
            FillColor();
             FillYear();
            FillDate();

            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            if (Session["sf_type"].ToString() == "1")
            {
                ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                //ddlFieldForce_SelectedIndexChanged(null, null);
            }
        }
        FillColor();
        hHeading.InnerText = Page.Title;

        //sfdiv = hsfdiv.Value;
       // if (sfdiv == "" || sfdiv == null)
       // {
         //   btndivback.Visible = true;
       // }
        if (Session["sf_type"].ToString() == "1")
        {
            UserControl_MR_Menu c1 =
                (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;

           
            //ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            // ddlFieldForce.Enabled = false;
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            UserControl_MGR_Menu c1 =
            (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            Divid.Controls.Add(c1);
            c1.FindControl("btnBack").Visible = false;
            c1.Title = this.Page.Title;
            Session["backurl"] = "Pmt_Daily_Entry.aspx";

            // Fill_MGR_Rpt();
        }
        else
        {
            if (Session["div_code"] != null)
            {
                UserControl_MenuUserControl c1 =
            (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
            else if (Session["div_code"] == null)
            {
                UserControl_pnlMenu c1 =
            (UserControl_pnlMenu)LoadControl("~/UserControl/pnlMenu.ascx");
                Divid.Controls.Add(c1);
                //c1.FindControl("btnBack").Visible = true;
                c1.Title = this.Page.Title;
            }
        }
    }
    public static DateTime LastDayOfMonth(DateTime dt)
    {
        DateTime ss = new DateTime(dt.Year, dt.Month, 1);
        return ss.AddMonths(1).AddDays(-1);
    }
    private void FillColor()
    {
        int j = 0;
        foreach (ListItem ColorItems in ddlSF.Items)
        {
            //ddlFieldForce.Items[j].Selected = true;
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
         
            j = j + 1;

        }
    }
    
    private void FillManagers()
    {
        string div = div_code.ToString() + ",";
        //str1 = "select '' Sf_Code,'---select---' sf_desig_hq union select sf_code,sf_desig_hq from fn_Sf_Det('" + div + "', '"+ psf + "') where sf_type=1";
        if(ppmt=="pmt")
        { 
            str1 = "select HO_ID,Name from Mas_HO_ID_Creation where Division_Code like '%"+div+ "%' and HO_ID='"+ phoid + "'";
        } else
        {
            str1 = "select '' HO_ID,'---select---' Name union select HO_ID,Name from Mas_HO_ID_Creation where Division_Code like '%" + div + "%' and ID_Type='pmt'";
        }
        dsFld = db_ER.Exec_DataSet(str1);
        ddlFieldForce.DataValueField = "HO_ID";
        ddlFieldForce.DataTextField = "Name";
        ddlFieldForce.DataSource = dsFld;
        ddlFieldForce.DataBind();
    }
 
     
    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillManagers();
        FillColor();
    }
     
    protected void btnClear_Click(object sender, EventArgs e)
    {
        //ddlFieldForce.SelectedValue = "";
        //ddlFieldForce_SelectedIndexChanged(null, null);
        ddlFieldForce.SelectedValue = "";
        ddldate.SelectedValue = "";
        ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
        ddlFYear.SelectedValue = DateTime.Now.Year.ToString();
        
    }
    
    private void FillYear()
    {
        try
        {
            TourPlan tp = new TourPlan();
            DataSet dsYear = tp.Get_TP_Edit_Year(div_code); // Get the Year for the Division
            //ddlFYear.Items.Insert(0, new ListItem("---Select---", "-1"));
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsYear.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;
                    
                    ddlFYear.Items.Add(k.ToString());
                    
                }
            }
            string CurYear = DateTime.Now.Year.ToString() + "-" + (Convert.ToInt32(DateTime.Now.Year.ToString()) + 1);
             
            ddlFYear.Items.FindByText(DateTime.Now.Year.ToString()).Selected = true;
           
            //ddlTMonth.Items.FindByText(DateTime.Now.Month.ToString()).Selected = true;
            ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
            

        }
        catch (Exception ex)
        {
            //ErrorLog err = new ErrorLog();
            // iErrReturn = err.LogError(Convert.ToInt32(div_code), ex.Message.ToString().Trim(), "Sec Sales Entry", "FillYear()");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unknown error exists. Please contact customer care for support');</script>");
        }
    }
      
    private void FillDate()
    {
        try
        {
            ddldate.Items.Clear();
            if (ddlFMonth.SelectedValue!="" && ddlFYear.SelectedValue!="")
            { 
                DateTime d = new DateTime(Convert.ToInt32(ddlFYear.SelectedValue.ToString()), Convert.ToInt32(ddlFMonth.SelectedValue), 1);
                //lastdate = LastDayOfMonth(d).ToString("MM/dd/yyyy");
                lastday = Convert.ToInt32(LastDayOfMonth(d).ToString("dd"));

                for (int k = 1; k <= lastday; k++)
                {
                    int Year = k + 1;
                    string F_Year = k + "-" + Year;

                    ddldate.Items.Add(k.ToString());
                }
            }
            ddldate.Items.Insert(0, new ListItem("---Select---", ""));
        }
        catch (Exception ex)
        {

        }
    }
    
    protected void ddlFMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillDate();
    }
    protected void ddlFYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillDate();
    }
    protected void ddldate_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
}