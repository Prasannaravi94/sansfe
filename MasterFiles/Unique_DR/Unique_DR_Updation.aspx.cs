using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using DBase_EReport;
public partial class MasterFiles_Unique_DR_Unique_DR_Updation : System.Web.UI.Page
{
    DataSet dsD = new DataSet();
    DataSet dsR = new DataSet();

    DataSet dsDoc = null;
    DataSet dsTP = new DataSet();
    DataSet dsDcr = new DataSet();
    DataSet dsAdminSetup = null;
    string sfCode = string.Empty;
    string sf_code = string.Empty;
    string div_code = string.Empty;
    DataSet dsUnique = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["unique"].ToString() == "unique")
            {
                user.Visible = true;
            }
            else
            {
                user.Visible = false;
            }
            FillState_Doc();
            FillCity();
         //   Fillspec();
            Filldiv();
            DRHQ();
        }
    }
    protected void grdDoctor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
    }
    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }

    }
    private void FillCity()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetCity();
        cboCountry.DataTextField = "Drs_City";
        cboCountry.DataValueField = "Drs_City";
        cboCountry.DataSource = dsListedDR;
        cboCountry.DataBind();
        cboCountry.Items.Insert(0, "Patch");

    }
    private void DRHQ()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetDRHQ();
        ddlHQ.DataTextField = "C_Doctor_HQ";
        ddlHQ.DataValueField = "C_Doctor_HQ";
        ddlHQ.DataSource = dsListedDR;
        ddlHQ.DataBind();
        ddlHQ.Items.Insert(0, "HQ");

    }
    private void Fillspec()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetSpec();
        ddlspec.DataTextField = "C_Doctor_Spl_Name";
        ddlspec.DataValueField = "C_Doctor_Spl_Name";
        ddlspec.DataSource = dsListedDR;
        ddlspec.DataBind();
        ddlspec.Items.Insert(0, "Speciality");

    }
    private void Filldiv()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetDiv();
        ddldiv.DataTextField = "MR_HQ_Name";
        ddldiv.DataValueField = "MR_HQ_Name";
        ddldiv.DataSource = dsListedDR;
        ddldiv.DataBind();
        ddldiv.Items.Insert(0, "Division");

    }
    private void FillState_Doc()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetState_Doc();
        ddlstate.DataTextField = "State";
        ddlstate.DataValueField = "State";
        ddlstate.DataSource = dsListedDR;
        ddlstate.DataBind();
        ddlstate.Items.Insert(0, "State");
    }
    //private void FillDoc()
    //{
    //    ListedDR LstDoc = new ListedDR();
    //    dsDoc = LstDoc.getCommonDr_List(div_code);
    //    if (dsDoc.Tables[0].Rows.Count > 0)
    //    {
    //        grdDoctor.Visible = true;
    //        grdDoctor.DataSource = dsDoc;
    //        grdDoctor.DataBind();
    //    }
    //    else
    //    {
    //        grdDoctor.DataSource = dsDoc;
    //        grdDoctor.DataBind();
    //    }
    //}


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        FindSalesForce(txtDoctor.Text,  cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlspec.Text,ddldiv.Text,ddlHQ.Text.Trim());
    }
    private void FindSalesForce(string Doc_Name, string city, string mob, string st, string unino, string spec,string div,string HQ)
    {
        if (Doc_Name == "Doctor Name")
        {
            Doc_Name = "";
            txtDoctor.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            txtDoctor.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            txtDoctor.Font.Bold = false;
        }
        else
        {
            txtDoctor.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            txtDoctor.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            txtDoctor.Font.Bold = true;
        }
      
        
        if (city == "Patch")
        {
            city = "";
            cboCountry.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            cboCountry.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            cboCountry.Font.Bold = false;
        }
        else
        {
            cboCountry.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            cboCountry.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            cboCountry.Font.Bold = true;
        }
        if (mob == "Mobile")
        {
            mob = "";
            txtMob.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            txtMob.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            txtMob.Font.Bold = false;
        }
        else
        {
            txtMob.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            txtMob.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            txtMob.Font.Bold = true;
        }
        if (unino == "Unique No")
        {
            unino = "";
            txtunique.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            txtunique.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            txtunique.Font.Bold = false;
        }
        else
        {
            txtunique.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            txtunique.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            txtunique.Font.Bold = true;
        }
        if (spec == "Speciality")
        {
            spec = "";
            ddlspec.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddlspec.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddlspec.Font.Bold = false;
        }
        else
        {
            ddlspec.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddlspec.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddlspec.Font.Bold = true;
        }
        if (st == "State")
        {
            st = "";
            ddlstate.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddlstate.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddlstate.Font.Bold = false;
        }
        else
        {
            ddlstate.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddlstate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddlstate.Font.Bold = true;
        }
        if (div == "Division")
        {
            div = "";
            ddldiv.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddldiv.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddldiv.Font.Bold = false;
        }
        else
        {
            ddldiv.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddldiv.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddldiv.Font.Bold = true;
        }
        if (HQ == "HQ")
        {
            HQ = "";
            ddlHQ.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddlHQ.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddlHQ.Font.Bold = false;
        }
        else
        {
            ddlHQ.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddlHQ.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddlHQ.Font.Bold = true;
        }
        string sFind = string.Empty;
        string sFind1 = string.Empty;

        //  sFind = "  (C_Doctor_Name like '%" + Doc_Name + "%' and C_Doctor_Cat_Name like '% " + Cat + "%' and C_Doctor_HQ like '% " + Hq + "%' and C_Doctor_Qual_Name like '% " + Qual + "%' ) AND Division_Code in ('" + div_code + "') ";


        if (!string.IsNullOrWhiteSpace(Doc_Name))
        {
            sFind += " and ([C_Doctor_Name] like '%" + Doc_Name.Trim() + "%')";
        }


        
        if (!string.IsNullOrWhiteSpace(city))
        {
            sFind += "  and ([Drs_City] like '%" + city.Trim() + "%')";
        }
        if (!string.IsNullOrWhiteSpace(mob))
        {
            sFind += " and ([C_Doctor_Mobile] like '%" + mob.Trim() + "%')";
        }
        if (!string.IsNullOrWhiteSpace(spec))
        {
            sFind += " and ([C_Doctor_Spl_Name] = '" + spec.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(unino))
        {
            sFind += " and ([Unique_No] like '%" + unino.Trim() + "%')";
        }
        if (!string.IsNullOrWhiteSpace(st))
        {
            sFind += " and ([State] = '" + st.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(div))
        {
            sFind += " and ([MR_HQ_Name] = '" + div.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(HQ))
        {
            sFind += " and ([C_Doctor_HQ] = '" + HQ.Trim() + "')";
        }
        if (sFind != "")
        {

            ListedDR sf = new ListedDR();
            DataSet dsSalesForce = new DataSet();
            dsSalesForce = sf.FindCommonDr_ALL_Med(sFind);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsSalesForce;
                grdDoctor.DataBind();
            }
            else
            {
                grdDoctor.DataSource = dsSalesForce;
                grdDoctor.DataBind();
            }
        }



    }
    protected void grdDoctor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDoctor.PageIndex = e.NewPageIndex;

        FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlspec.Text,ddldiv.Text,ddlHQ.Text);
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtDoctor.Text = "Doctor Name";
        txtMob.Text = "Mobile";
        txtunique.Text = "Unique No";
        grdDoctor.Visible = false;
        ddlspec.SelectedIndex = 0;
        ddlstate.SelectedIndex = 0;
        cboCountry.SelectedIndex = 0;
        ddlHQ.SelectedIndex = 0;
    }
}