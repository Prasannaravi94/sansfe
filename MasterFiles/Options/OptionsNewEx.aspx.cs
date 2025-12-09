using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using DBase_EReport;

public partial class OptionsNewEx : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    string div_code = string.Empty;
    DataSet dsDivision = null;
    DataSet dsState = null;
    string sState = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;

    int  iDoctorEx = 1;
    int  iDoctorNew = 1;
    int iDoctorExD = 1;
    int iDoctorAExD = 1;
    int iDoctorANewD = 1;
    int icatEdit = 1;
    private bool p;
    DB_EReporting db_ER = new DB_EReporting();
    string Sqry = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        btnGo.Focus();
        if (!Page.IsPostBack)
        {
            FillManagers();
            FillColor();

            menu1.Title = this.Page.Title;
            menu1.FindControl("btnBack").Visible = false;
        }
        FillColor();
    }

    private void FillColor()
    {
        int j = 0;


        foreach (ListItem ColorItems in ddlSF.Items)
        {
            
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

            j = j + 1;

        }
    }

    private void FillManagers()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
    }
    private void FillSalesForce()
    {
        AdminSetup adm = new AdminSetup();
        dsSalesForce = adm.sp_get_NVacMR_VacMGR(ddlFieldForce.SelectedValue.ToString(), div_code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            btnSubmit.Visible = true;
            btnClear.Visible = true;
            grdOptionNewEx.Visible = true;
            grdOptionNewEx.DataSource = dsSalesForce;
            grdOptionNewEx.DataBind();
        }
        else
        {
            btnSubmit.Visible = false;
            btnClear.Visible = false;
            grdOptionNewEx.Visible = true;
            grdOptionNewEx.DataSource = null;
            grdOptionNewEx.DataBind();


        }
    }
    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillManagers();
        FillColor();
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string cur_sf_code = string.Empty;
        string cur_sf_name = string.Empty;
        int iReturn = -1;

        foreach (GridViewRow gridRow in grdOptionNewEx.Rows)
        {
            Label lblsf_code = (Label)gridRow.Cells[0].FindControl("lblsf_code");
            cur_sf_code = lblsf_code.Text;
            Label lblsf_name = (Label)gridRow.Cells[0].FindControl("lblsf_name");
            cur_sf_name = lblsf_name.Text;

            iDoctorEx = 1; 
             iDoctorNew = 1;
            iDoctorExD = 1;
            iDoctorAExD = 1;
            iDoctorANewD = 1;
            icatEdit = 1;

            CheckBox chkDoctorEx = (CheckBox)gridRow.Cells[2].FindControl("chkDoctorEx");
            CheckBox chkDoctorNew = (CheckBox)gridRow.Cells[3].FindControl("chkDoctorNew");
            CheckBox chkDoctorExD = (CheckBox)gridRow.Cells[4].FindControl("chkDoctorExD");
            CheckBox chkDoctorAExD = (CheckBox)gridRow.Cells[5].FindControl("chkDoctorAExD");
            CheckBox chkDoctorANewD = (CheckBox)gridRow.Cells[6].FindControl("chkDoctorANewD");
            CheckBox chkCatEdit = (CheckBox)gridRow.Cells[6].FindControl("chkCatEdit");

            if (cur_sf_code != "")
            {
                if (chkDoctorEx.Checked)
                    iDoctorEx = 0;

                if (chkDoctorNew.Checked)
                    iDoctorNew = 0;
                if (chkDoctorExD.Checked)
                    iDoctorExD = 0;

                if (chkDoctorAExD.Checked)
                    iDoctorAExD = 0;
                if (chkDoctorANewD.Checked)
                    iDoctorANewD = 0;
          
                if (chkCatEdit.Checked)
                    icatEdit = 0;
                AdminSetup adm = new AdminSetup();
                //iReturn = adm.New_Ex_FieldForce_setup(cur_sf_code, cur_sf_name, div_code, iDoctorEx, iDoctorNew, iDoctorExD, iDoctorAExD);
                iReturn = adm.New_Ex_FieldForce_setup_Dev(cur_sf_code, cur_sf_name, div_code, iDoctorEx, iDoctorNew, iDoctorExD, iDoctorAExD, iDoctorANewD, icatEdit);
            }
        }
        if (iReturn > 0)
        {
    
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Drs Addition Lock have been updated successfully');</script>");
        }

    }

 

    protected void grdOptionNewEx_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblsf_code = (Label)e.Row.FindControl("lblsf_code");
            CheckBox chkDoctorEx = (CheckBox)e.Row.FindControl("chkDoctorEx");
            CheckBox chkDoctorNew = (CheckBox)e.Row.FindControl("chkDoctorNew");
            CheckBox chkDoctorExD = (CheckBox)e.Row.FindControl("chkDoctorExD");
            CheckBox chkDoctorAExD = (CheckBox)e.Row.FindControl("chkDoctorAExD");
            CheckBox chkDoctorANewD = (CheckBox)e.Row.FindControl("chkDoctorANewD");
            CheckBox chkCatEdit = (CheckBox)e.Row.FindControl("chkCatEdit");
            AdminSetup adm = new AdminSetup();
            Sqry = "select sf_code, sf_name , div_code, ExistingLock, NewLock, Created_Data,DeactLock,AddDeactLock,isnull(AddDeactNewLock,1) as AddDeactNewLock,isnull(EditCatvisitLock,1) as EditCatvisitLock from Options_DrsExeNew_Lock  where sf_code = '" + lblsf_code.Text + "' and div_code='" + div_code + "' ";

            dsSalesForce = db_ER.Exec_DataSet(Sqry);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                iDoctorEx = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                iDoctorNew = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(4).ToString());
                iDoctorExD = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(6).ToString());
                iDoctorAExD = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0].ItemArray.GetValue(7).ToString());
                iDoctorANewD = Convert.ToInt16(dsSalesForce.Tables[0].Rows[0]["AddDeactNewLock"].ToString());
                icatEdit= Convert.ToInt16(dsSalesForce.Tables[0].Rows[0]["EditCatvisitLock"].ToString());
                if (iDoctorEx == 0)
                    chkDoctorEx.Checked = true;

                if (iDoctorNew == 0)
                    chkDoctorNew.Checked = true;

                if (iDoctorExD == 0)
                    chkDoctorExD.Checked = true;

                if (iDoctorAExD == 0)
                    chkDoctorAExD.Checked = true;
                if (iDoctorANewD == 0)
                    chkDoctorANewD.Checked = true;
                if (icatEdit == 0)
                    chkCatEdit.Checked = true;
            }

        }
        if (e.Row.RowType == DataControlRowType.Header)
        {

        }
    }



    protected void btnGo_Click(object sender, EventArgs e)
    {
        if (ddlFieldForce.SelectedValue.ToString().Trim().Length > 0)
        {
            FillSalesForce();
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {

        //foreach (GridViewRow row in grdOptionNewEx.Rows)
        //{
        //    CheckBox chkcheck = (CheckBox)row.FindControl("chkDoctorEx");
        //    CheckBox chkchecks = (CheckBox)row.FindControl("chkDoctorNew");
        //    chkcheck.Checked = p;
        //    chkchecks.Checked = p;
        //}
    
    }

    

   
   
}