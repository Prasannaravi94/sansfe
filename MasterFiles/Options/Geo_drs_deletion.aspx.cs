using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;

public partial class MasterFiles_Options_Geo_drs_deletion : System.Web.UI.Page
{
   

    DataSet dsGeodrs = null;
    
    string div_code = string.Empty;
    string Sf_Code = string.Empty;
  

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        Sf_Code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
           
           
            Fillcombo();
        
        }

        if (Session["sf_type"].ToString() != "1")
        {
            UserControl_MenuUserControl c1 =
           (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            Divid.Controls.Add(c1);
            c1.Title = this.Page.Title;
            c1.FindControl("btnBack").Visible = false;
        }
        else
        {
            UserControl_MR_Menu c2 =
           (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            Divid.Controls.Add(c2);
            c2.Title = this.Page.Title;
            c2.FindControl("btnBack").Visible = false;
        }
      
    }

    
  
    private void Fillcombo()
    {
        SalesForce sf = new SalesForce();
        DataSet dsSalesForce = new DataSet();
        dsSalesForce = sf.getSecSales_MR(div_code, Sf_Code);
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "Sf_Name";
            ddlFieldForce.DataValueField = "Sf_Code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

        }
    }
    
    private void FillGeodrs()
    {
        SalesForce sf = new SalesForce();
        
        dsGeodrs = sf.untagGeodrs(div_code, ddlFieldForce.SelectedValue);

        if (dsGeodrs.Tables[0].Rows.Count > 0)
        {
            Geodrs.Visible = true;
            Geodrs.DataSource = dsGeodrs;
            Geodrs.DataBind();
        }
        else
        {
            Geodrs.DataSource = dsGeodrs;
            Geodrs.DataBind();
        }

    }
   
    protected void btnGo_Click(object sender, EventArgs e)
    {
        FillGeodrs();
        btnSubmit.Visible = true;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        foreach (GridViewRow gridRow in Geodrs.Rows)
        {
            Label lblDR_Code = (Label)gridRow.Cells[0].FindControl("lblDR_Code");
            string lblDRCode = lblDR_Code.Text.ToString();
           
            CheckBox chkRelease = (CheckBox)gridRow.Cells[1].FindControl("chkRelease");
            bool bCheck = chkRelease.Checked;


            if ((lblDRCode.Trim().Length > 0) && (bCheck == true))
            {
                AdminSetup dcr = new AdminSetup();
                iReturn = dcr.Recorddelete_Untagdrs(lblDRCode, div_code);
            }
            if (iReturn > 0)
            {
               
                //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Geo Drs Deleted successfully');</script>");
               // Response.Redirect("Geo_drs_deletion.aspx");

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Geo Drs Deleted successfully');window.location='Geo_drs_deletion.aspx';</script>");

            }
        }
    }
    
}