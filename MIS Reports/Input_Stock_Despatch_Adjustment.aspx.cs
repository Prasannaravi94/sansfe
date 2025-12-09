using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing;
using DBase_EReport;

public partial class MIS_Reports_Input_Stock_Despatch_Adjustment : System.Web.UI.Page
{
    string div_code = string.Empty; 
    DataSet dsSalesForce = null;
    DataSet dsUserList = null;
    DataSet dsDoc = null;
    DataSet dsDCR = null;
    int product_total = 0;
    int FWD_total = 0;
    DateTime dtCurrent;
    DataSet dsProduct = null;
    DataSet dsCatg = null;
    int MonColspan = 0;
    DataSet dsTP = null;
    string tot_dr = string.Empty;
    string tot_FWD = string.Empty;
    string tot_dcr_dr = string.Empty;
    int imissed_dr = -1;
    string sCurrentDate = string.Empty;
    string sf_code = string.Empty;
    DataSet dsSf = null;
    string sf_type = string.Empty;
    string MultiSf_Code = string.Empty;
    int mode = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;

    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    string Gift_Code = string.Empty;
    string Despatch_Qty1 = string.Empty; 
    string closing1 = string.Empty;
    string StckAdjust = string.Empty;
    int iReturn = -1;
    int month = 0;
    int year = 0;
    string Gift_Name = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {

        sf_code = Session["sf_code"].ToString();
        sf_type = Session["sf_type"].ToString(); 
        month =  DateTime.Now.Month;
        year = DateTime.Now.Year;

        if (sf_type == "3")
        {
            div_code = Session["div_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
        }
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            //menu1.FindControl("btnBack").Visible = false;
            //FillManagers();
            //FillYear();
            string date = DateTime.Now.ToString("dd-MM-yyyy");
            lbldatevalue.Text = date;
            lbldatevalue.Attributes["style"] = "color: red; font-size: 12px; font-bold: true;";

            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                this.FillMasterList();
                
                FillColor();
            }

            else if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                //ddlFFType.Visible = false;
                FillMGRLogin();

                //FillMRManagers1();
                // this.FillMasterList();
                
                FillColor();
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
                //FillManagers();
                //ddlFieldForce.SelectedIndex = 1;

                FillManagers();
                
            }
        }
        else
        {
            if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }

            else if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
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
        FillColor();
    }

    private void FillMRManagers1()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet_MgrOnly(div_code, sf_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            //ddlSF.DataTextField = "Desig_Color";
            //ddlSF.DataValueField = "sf_code";
            //ddlSF.DataSource = dsSalesForce;
            //ddlSF.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
        }
        FillColor();


    }

    private void FillManagers()
    {
        SalesForce sf = new SalesForce();  

        dsSalesForce = sf.SalesForceListMgrGet_MR_Only(div_code, sf_code);     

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
    private void FillDespatch_status()
    {
       
        strQry = "EXEC Input_Des_New_Stock '" + div_code + "', '" + ddlFieldForce.SelectedValue + "','" + month + "','" + year + "','" + month + "','" + year + "'";
        dsSalesForce = db_ER.Exec_DataSet(strQry);


        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            grdDespatch.DataSource = dsSalesForce;
            grdDespatch.DataBind();
            btnupdate.Visible = true;
            ddlFieldForce.Enabled = false;
            grdDespatch.Visible = true;
        }
        else
        {
            grdDespatch.DataSource = dsSalesForce;
            grdDespatch.DataBind();
            btnupdate.Visible = false;
        }
    }
    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblFF.Text = "Field Force";
        FillManagers();
        FillColor();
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
    protected void btnGo_Click(object sender, EventArgs e)
    {
        FillDespatch_status();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlFieldForce.Enabled = true;
        grdDespatch.Visible = false;
        btnupdate.Visible = false;
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow gridRow in grdDespatch.Rows)
        {
            int adjustQtyValue=0;
            Label lblGift_Code = (Label)gridRow.Cells[1].FindControl("lblGift_Code");
            Gift_Code = lblGift_Code.Text.ToString();

            Label lblGift_Name = (Label)gridRow.Cells[1].FindControl("lblGift_Name");
            Gift_Name= lblGift_Name.Text.ToString();

            Label lblDespatch = (Label)gridRow.Cells[1].FindControl("lblDespatch"); 
             Despatch_Qty1 = lblDespatch.Text.ToString();

            Label lblclosing = (Label)gridRow.Cells[1].FindControl("lblclosing");
            closing1 = lblclosing.Text.ToString();

            TextBox lblAdjustQty = (TextBox)gridRow.Cells[1].FindControl("lblAdjustQty");
            StckAdjust = lblAdjustQty.Text.ToString();

            int closingValue = int.Parse(closing1); // Convert string to int
            if(StckAdjust!="")
            {
                  adjustQtyValue = int.Parse(StckAdjust);
            }
            

            if (closingValue < adjustQtyValue)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Adjustment Qty equal or less than Closing Qty');</script>");
            }
            else
            {
                if(StckAdjust!="")
                {
                    InputDespatch Terr = new InputDespatch();
                    iReturn = Terr.RecordUpdate_Stock_Adjustment(div_code,ddlFieldForce.SelectedValue,ddlFieldForce.SelectedItem.Text, Gift_Code, Gift_Name, month, year, Despatch_Qty1, closing1, StckAdjust);

                }

            }

        }
        if (iReturn > 0)
        {
            // menu1.Status = "Doctor Category(s) have been updated Successfully";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.location='Input_Stock_Despatch_Adjustment.aspx'</script>");
        }
    }
    private void FillMasterList()
    {
    
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
        
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }

    private void FillMGRLogin()
    {
        SalesForce sf = new SalesForce();
        if (Session["sf_type"].ToString() == "2")
        {
            // chkDeactive.Visible = false;
            DataSet dsmgrsf = new DataSet();
            SalesForce ds = new SalesForce();

            // Check if the manager has a team
            DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
            if (DsAudit.Tables[0].Rows.Count > 0)
            {
                // dsSalesForce = sf.UserList_Hierarchy(div_code, sfCode);
                dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
            }
            else
            {
                // Fetch Managers Audit Team
                DataTable dt = ds.getAuditManagerTeam_GetMGR(div_code, sf_code, 0);
                dsmgrsf.Tables.Add(dt);
                dsSalesForce = dsmgrsf;
            }
        }
        if (dsSalesForce.Tables[0].Rows.Count > 1)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();


            ddlSF.DataTextField = "desig_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
            FillColor();
        }
        else
        {

            dsSalesForce = sf.sp_UserMGRLogin(div_code, sf_code);

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();


            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();
            FillColor();
            //ddlFFType.Visible = false;

            // ddlFFType.Visible = false;

        }
    }
}