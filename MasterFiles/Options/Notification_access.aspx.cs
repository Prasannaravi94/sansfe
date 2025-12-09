using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Collections;
using System.Configuration;
using Bus_EReport;
using DBase_EReport;

public partial class Notification_access : System.Web.UI.Page
{
    string sf_code = string.Empty;
    string div_code = string.Empty;
    string sf_Type = string.Empty;
    DataSet dsSalesForce = null;
    private bool chkSelectAll;
    private object command;
    private string strQry = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        sf_Type = Session["sf_type"].ToString();
        div_code = Convert.ToString(Session["div_code"]);

        if (!IsPostBack)
        {
            Bindgrdshow();
        }

    }
    private void Bindgrdshow()
    {
        //string connectionString = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        using (SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {
            string query = "select sf_code, sf_name, Sf_HQ, sf_Designation_short_name,(select flag from notification_access where sf_code=S.sf_code)flag from Mas_SalesForce S where (Division_Code like '" + div_code + ',' + "%'  or " +
                     " Division_Code like '%" + ',' + div_code + ',' + "%')  and SF_Status = '0' and sf_tp_active_flag = '0' and sf_type = '2'";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                grdRelease.DataSource = reader;
                grdRelease.DataBind();
            }
        }
    }
    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        // int flagValue;
        //if(chkSelectAll.)
        // {
        //     // Checkbox is checked, set the flag value to 1
        //     flagValue = 1;
        // }
        // else
        // {
        //     // Checkbox is not checked, set the flag value to 0
        //     flagValue = 0;
        // }

        CheckBox chkAll = (CheckBox)sender;

        // Loop through all the rows in the GridView and set their checkboxes accordingly
        foreach (GridViewRow row in grdRelease.Rows)
        {
            CheckBox chkRow = (CheckBox)row.FindControl("chkSelectAll");
            if (chkRow != null)
            {
                chkRow.Checked = chkAll.Checked;
            }
        }
    }

    //private void FillMRManagers()
    //{
    //    SalesForce sf = new SalesForce();
    //    dsSalesForce = sf.SalesForceListMgrGet(div_code, "admin");
    //    if (sf_type == "3")
    //    {
    //        dsSalesForce.Tables[0].Rows[0].Delete();
    //    }
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlFieldForce.DataTextField = "sf_name";
    //        ddlFieldForce.DataValueField = "sf_code";
    //        ddlFieldForce.DataSource = dsSalesForce;
    //        ddlFieldForce.DataBind();

    //        ddlSF.DataTextField = "Desig_Color";
    //        ddlSF.DataValueField = "sf_code";
    //        ddlSF.DataSource = dsSalesForce;
    //        ddlSF.DataBind();

    //    }


    protected void grdWTAllowance_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                Label lblwrktype = (Label)e.Row.FindControl("lblsf_code");
                CheckBox chkRelease = (CheckBox)e.Row.FindControl("chkRelease");
                HiddenField hdnflag = (HiddenField)e.Row.FindControl("hdnflg");
                if (hdnflag.Value == "1")
                {
                    chkRelease.Checked = true;
                }

            }
        }
        catch (Exception ex)
        {

        }
    }
    //protected void btnsave_Click(object sender, EventArgs e)
    //{

    //    int iReturn = -1;
    //    int a;
    //    //if(chkSelectAll.checked)
    //    //{
    //    //         a = 1;
    //    //}
    //    //    else{
    //    //        a = 0;
    //    //    }

    //    SalesForce sf = new SalesForce();
    //    foreach (GridViewRow gridRow in grdRelease.Rows)
    //    {
    //        Label lblsf_code = (Label)gridRow.Cells[0].FindControl("lblsf_code");
    //        string lblsfcode = lblsf_code.Text.ToString();
    //        Label lblsfName = (Label)gridRow.Cells[0].FindControl("lbllstdrName");
    //        string sfname = lblsfName.Text.ToString();
    //        Label lblHQ = (Label)gridRow.Cells[0].FindControl("lblHQ");
    //        string HQ = lblsfName.Text.ToString();

    //        Label lblDesi = (Label)gridRow.Cells[0].FindControl("lblDesi");
    //        string sf_Designation_Short_Name = lblsfName.Text.ToString();
    //        CheckBox chkRelease = (CheckBox)gridRow.Cells[1].FindControl("chkRelease");
    //        bool bCheck = chkRelease.Checked;
    //        string chkflag = "0";
    //        if (chkRelease.Checked)
    //        { chkflag = "1"; }
    //        else
    //        {
    //            chkflag = "0";
    //        }

    //        //if ((lblsfcode.Trim().Length > 0) && (bCheck == true))
    //        //{
    //        // Notification_access dcr = new Notification_access();

    //        Update_deviceid_insert(lblsfcode, chkflag);

    //        //if (iReturn > 0)
    //        //{
    //        //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated successfully');window.location='Notification_access.aspx';</script>");

    //        //}

    //        // }


    //        //if (iReturn > 0)
    //        //{

    //        //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Data added successfully');</script>");
    //        //    grdRelease.Visible = false;
    //        //    btnsave.Visible = false;
    //        //}
    //    }
    //}

    protected void btnsave_Click(object sender, EventArgs e)
    {

        int iReturn = -1;



        foreach (GridViewRow gridRow in grdRelease.Rows)
        {
            Label lblsf_code = (Label)gridRow.Cells[0].FindControl("lblsf_code");
            string lblsfcode = lblsf_code.Text.ToString();
            CheckBox chkRelease = (CheckBox)gridRow.Cells[1].FindControl("chkRelease");
            bool bCheck = chkRelease.Checked;

            string chkflag = "0";
            if (chkRelease.Checked)
            { chkflag = "1"; }
            else
            {
                chkflag = "0";
            }
            //if ((lblsfcode.Trim().Length > 0) && (bCheck == true))
            //{
                SalesForce dcr = new SalesForce();
                iReturn = dcr.Update_Notification_access(lblsf_code.Text, chkflag);
           // }


            if (iReturn > 0)
            {

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Data added successfully');</script>");
              
            }
        }
    }


    public void Update_deviceid_insert(string sf_code, string flag)
    {
        int iReturn = -1;
        DataSet dsDelay;
        int a;
        using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
        {

            connection.Open();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;

            transaction = connection.BeginTransaction();

            command.Connection = connection;

            command.Transaction = transaction;


            DB_EReporting db = new DB_EReporting();
            try
            {
                Int32 count1 = 0;
                command.CommandText = "SELECT COUNT(S_no) FROM Notification_access WHERE Sf_Code='" + sf_code + "' ";
                ////iReturn = db.ExecQry(strQry);
                count1 = (Int32)command.ExecuteScalar();
                if (count1>0)
                {
                    command.CommandText = "update notification_access set flag= chkflag  WHERE Sf_Code='" + sf_code + "' ";
                    command.ExecuteNonQuery();
                    //command.CommandText = " 
                    //command.ExecuteNonQuery();
                    //            }
                    //            else
                    {
                        ////command.CommandText = "delete from notification_access WHERE Sf_Code='" + sf_code + "'";
                        ////command.ExecuteNonQuery();
                        command.CommandText = " insert into Notification_access(sf_code,flag)" + "values ('" + sf_code + "' ,'" + flag + "')";
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    connection.Close();

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location='Notification_access.aspx'</script>");

                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                Console.WriteLine("Message: {0}", ex.Message);


                try
                {

                    transaction.Rollback();

                }

                catch (Exception ex2)
                {


                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                    Console.WriteLine("  Message: {0}", ex2.Message);

                }


                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Session Expired.Kindly resubmit again');window.location='RptAutoExpense_RowWise.aspx'</script>");



                //            }
                //        //return iReturn;
            }
        }
    }
}
   




