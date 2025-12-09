using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_Speciality_Brand_Map : System.Web.UI.Page
{
    DataSet dsDivision = null;
    DataSet dsState = null;
    DataSet dsProd = null;
    string sState = string.Empty;
    string div_code = string.Empty;
    string[] statecd;
    string state_cd = string.Empty;
    string prod_code = string.Empty;
    string prod_name = string.Empty;
    decimal mrp_amt;
    decimal ret_amt;
    decimal dist_amt;
    decimal nsr_amt;
    decimal target_amt;
    string effective_from = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            Fill_Spec(div_code);
            Fill_Pro_Cat(div_code);
            menu1.FindControl("btnBack").Visible = false;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            btnGo.Focus();

            lblHead.Visible = false;
            btnSubmit.Visible = false;
        }
    }

    protected override void OnLoadComplete(EventArgs e)
    {
        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }

    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;
    } 

    private void Fill_Spec(string div_code)
    {
        Division dv = new Division();
        dsDivision = dv.getSpec_PerDivision(div_code);
        if (dsDivision.Tables[0].Rows.Count > 0)
        {
            ddlSpcl.DataTextField = "Doc_Special_Name";
            ddlSpcl.DataValueField = "Doc_Special_Code";
            ddlSpcl.DataSource = dsDivision;
            ddlSpcl.DataBind();
        }
    }

    private void Fill_Pro_Cat(string div_code)
    {
        Division dv = new Division();
        dsDivision = dv.getPro_Cat_PerDivision(div_code);
        if (dsDivision.Tables[0].Rows.Count > 0)
        {
            ddlProd_Cat.DataTextField = "Product_Grp_Name";
            ddlProd_Cat.DataValueField = "Product_Grp_Code";
            ddlProd_Cat.DataSource = dsDivision;
            ddlProd_Cat.DataBind();
        }
    }

    private void Fill_Brand(string div_code)
    { 
        Division dv = new Division();
        dsDivision = dv.get_Brand_PerDivision(div_code); 
        if (dsDivision.Tables[0].Rows.Count > 0)
        {
            grdGift.DataSource = dsDivision;
            grdGift.DataBind();

            lblHead.Visible = true;
            btnSubmit.Visible = true;
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        int iReturnmain = -1;

        Division dsdcr = new Division();

        iReturnmain = dsdcr.Delete_Spcl_Brand_Map(div_code, ddlSpcl.SelectedValue, ddlProd_Cat.SelectedValue, ddlclr.SelectedItem.ToString());

        foreach (GridViewRow gridRow in grdGift.Rows)
        {
            CheckBox chkDR = (CheckBox)gridRow.Cells[0].FindControl("chkAppDCR");
            bool bCheck = chkDR.Checked;
            Label Brand = (Label)gridRow.Cells[2].FindControl("lblBrndCode");
            string Brand_Code = Brand.Text.ToString();
            Label Product = (Label)gridRow.Cells[1].FindControl("lblProductCode");
            string Product_Code = Product.Text.ToString();

            DropDownList Priority_Brand = (DropDownList)gridRow.Cells[5].FindControl("ddlBrand");
            string Priority = Priority_Brand.SelectedValue.ToString();

            string Color = string.Empty;
            string clr_SlNo = string.Empty;

            if (ddlclr.SelectedValue == "0") 
            {
                Color = "#fa2207";
                clr_SlNo = "1";
            }
            else if (ddlclr.SelectedValue == "1")
            {
                Color = "#81ea06";
                clr_SlNo = "2";
            }

            if ((bCheck == true))
            {
                iReturn = dsdcr.Create_Spcl_Brand_Map(div_code, ddlSpcl.SelectedValue, ddlProd_Cat.SelectedValue, Color, Brand_Code, Priority, clr_SlNo, Product_Code);
            }
        }

        if (iReturn != -1)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Saved Successfully');", true);

            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Rejected Successfully');</script>");
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Sucessfully');</script>");         
        }
    }


    protected void grdDCR_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Division dv = new Division();

            DataSet DsReturnchk = new DataSet();
            DataSet DsDdl = new DataSet();
            //DsReturnchk = dv.get_Brand_PerGrd(div_code, ddlSpcl.SelectedValue, ddlProd_Cat.SelectedValue);

            //if (DsReturnchk.Tables[0].Rows.Count > 0)
            {
                Label Brand = (Label)e.Row.Cells[2].FindControl("lblBrndCode");
                string BrandName = Brand.Text.ToString();

                Label Product = (Label)e.Row.Cells[1].FindControl("lblProductCode");
                string Product_Code = Product.Text.ToString();

                CheckBox chkDR = (CheckBox)e.Row.Cells[0].FindControl("chkAppDCR");
                DropDownList Priority_Brand = (DropDownList)e.Row.Cells[5].FindControl("ddlBrand");

                DsDdl = dv.get_ChkBrand_PerGrd(div_code, ddlSpcl.SelectedValue, ddlProd_Cat.SelectedValue, BrandName, Product_Code);

                if (DsDdl.Tables[0].Rows.Count > 0)
                {
                    chkDR.Checked = true;

                    string Priority = DsDdl.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    Priority_Brand.SelectedIndex = Convert.ToInt32(Priority);
                }
            }
        }
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
      Fill_Brand(div_code);
    }
}