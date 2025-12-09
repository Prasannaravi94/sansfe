using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using DBase_EReport;
using System.Data.SqlClient;
public partial class MasterFiles_Unique_DR_Unique_DR_Dup_Remove : System.Web.UI.Page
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
    string[] strUni;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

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
        FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlspec.Text, ddldiv.Text, ddlHQ.Text.Trim());
    }
    private void FindSalesForce(string Doc_Name, string city, string mob, string st, string unino, string spec, string div, string HQ)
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
            //sFind += " and ([C_Doctor_Mobile] like '%" + mob.Trim() + "%')";
            sFind += " and (([C_Doctor_Mobile] like '%" + mob.Trim() + "%') or ([C_Doctor_Mobile_2] like '%" + mob.Trim() + "%') or ([C_Doctor_Mobile_3] like '%" + mob.Trim() + "%'))";
        }
        if (!string.IsNullOrWhiteSpace(spec))
        {
            sFind += " and ([C_Doctor_Spl_Name] = '" + spec.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(unino))
        {
            string FinalUni = string.Empty;
            string[] spl_dr = unino.Trim().Split('&');
            foreach (string str in spl_dr)
            {
                if (str != "")
                {
                    FinalUni += "'" + str + "'" + ',';

                }
            }
            FinalUni = FinalUni.Remove(FinalUni.Length - 1);
            sFind += " and ([Unique_No] in ("+FinalUni+"))";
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
                lbltick.Visible = true;
                btnProcess.Visible = true;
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

        FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlspec.Text, ddldiv.Text, ddlHQ.Text);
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
    protected void btnProcess_Click(object sender, EventArgs e)
    {
        string Dup_Uni = string.Empty;
        string main_Uni = string.Empty;
        string main_C_code = string.Empty;
        string Common_dr_Name = string.Empty;
        foreach (GridViewRow gridRow in grdDoctor.Rows)
        {
            CheckBox ChkSelect = (CheckBox)gridRow.Cells[0].FindControl("ChkSelect");
            bool bCheck = ChkSelect.Checked;
            Label lblDR = (Label)gridRow.Cells[2].FindControl("lblcom");
            string ComDR = lblDR.Text.ToString();
            Label lbluni = (Label)gridRow.Cells[3].FindControl("lblunique");
            string Uni_number = lbluni.Text.ToString();
            Label lbldocname = (Label)gridRow.Cells[4].FindControl("lblDocName");
          
            if (bCheck == true)
            {
                main_Uni = lbluni.Text.Trim();
                Common_dr_Name = lbldocname.Text.Trim();
                main_C_code= lblDR.Text.ToString();
            }
            else
            {
                Dup_Uni = Dup_Uni + lbluni.Text + ",";
            }

        }
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {

            connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;

            transaction = connection.BeginTransaction();

            command.Connection = connection;

            command.Transaction = transaction;

            try
            {
                int iReturn = -1;
                if (Dup_Uni != "" && main_Uni != "")
                {
                    strUni = Dup_Uni.Split(',');
                    foreach (string str in strUni)
                    {
                        if (str != "")
                        {
                            command.CommandText = " insert into mas_listeddr_Uninumber_Changed " +
                                                   " select * from mas_listeddr where Uni_Number = '" + str + "'  ";
                            command.ExecuteNonQuery();

                            command.CommandText = " update Mas_ListedDr set Uni_Number='" + main_Uni + "',C_Doctor_Code='" + main_C_code + "',ListedDr_Name='" + Common_dr_Name + "',  " +
                                " Existing_Uninumber='"+str+"',Uninumber_Changed_Dt=getdate(),Uninumber_Changed_By='"+Session["sf_name"].ToString()+ "', IP_Address='" + Request.ServerVariables["REMOTE_ADDR"].ToString() + "'" +
                            "  where Uni_Number ='" + str + "'  ";
                            command.ExecuteNonQuery();

                            command.CommandText = " insert into Mas_Common_Drs_Uninumber_Changed " +
                                                  " select * from mas_common_drs where Unique_No = '" + str + "'  ";
                            command.ExecuteNonQuery();

                            command.CommandText = " delete from mas_common_drs  where Unique_No ='" + str + "'  ";
                            command.ExecuteNonQuery();
                        }
                    }
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Processed Successfully');</script>");
                }
                transaction.Commit();
                connection.Close();
            }

            catch (Exception ex)
            {

                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                Console.WriteLine("Message: {0}", ex.Message);


                // Attempt to roll back the transaction.
                try
                {

                    transaction.Rollback();

                }

                catch (Exception ex2)
                {

                    // This catch block will handle any errors that may have occurred
                    // on the server that would cause the rollback to fail, such as
                    // a closed connection.
                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                    Console.WriteLine("  Message: {0}", ex2.Message);

                }
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');</script>");

            }
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
               
            Response.Redirect("~/BasicMaster.aspx");
       
    }
}