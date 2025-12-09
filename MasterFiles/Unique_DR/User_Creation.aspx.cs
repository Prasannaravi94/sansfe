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
using System.Net;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using System.Data.Sql;
using DBase_EReport;
using ClosedXML;
using System.Drawing;
using System.Data.SqlClient;
public partial class MasterFiles_Unique_DR_User_Creation : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet ds = new DataSet();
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
            Filluser();
        }
    }
    protected void grdUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Edit")
        {
            string col_sno = e.CommandArgument.ToString();
            strQry = "select Sl_No,User_Name,Password,Confirm_Password,Active_flag from Common_Dr_Login where Active_flag=0 and Sl_No='" + col_sno + "' ";


            ds = db_ER.Exec_DataSet(strQry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtUser.Text = ds.Tables[0].Rows[0]["User_Name"].ToString();
                txtpass.Text = ds.Tables[0].Rows[0]["Password"].ToString();
                txtconfirm.Text = ds.Tables[0].Rows[0]["Confirm_Password"].ToString();
                btnAdd.Text = "Update";
                hidID.Value = col_sno.ToString();
                ViewState["hidID"] = hidID.Value;
            }
        }
        if (e.CommandName == "Deactivate")
        {
           
            string col_sno = e.CommandArgument.ToString();

            con.Open();
                string strQry = "UPDATE [dbo].[Common_Dr_Login] SET Active_flag=1 where Sl_No='" + col_sno + "' ";
                SqlCommand cmd1 = new SqlCommand(strQry, con);
                cmd1.CommandTimeout = 600;
                cmd1.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Deactivated Successfully');</script>");
            Filluser();
            con.Close();

        }
    }
    protected void grdUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    private void Filluser()
    {
        strQry = "select Sl_No,User_Name,Password,Confirm_Password,Active_flag from Common_Dr_Login where Active_flag=0";


        ds = db_ER.Exec_DataSet(strQry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            grdUser.Visible = true;
            grdUser.DataSource = ds;
            grdUser.DataBind();
        }
        else
        {
            grdUser.DataSource = ds;
            grdUser.DataBind();
        }
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (txtconfirm.Text == "" || txtpass.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Inserted Successfully');</script>");
        }
        else if (txtconfirm.Text != txtpass.Text)
        {

            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Confirm Password not matching with Passsword');</script>");
            txtconfirm.Focus();
            txtconfirm.Text = "";
        }
        else
        {
            con.Open();
            if (ViewState["hidID"] != null)
            {

                string strQry = "UPDATE [dbo].[Common_Dr_Login] SET  User_Name='" + txtUser.Text.Trim() + "', Password='" + txtpass.Text.Trim() + "', Confirm_Password='" + txtconfirm.Text.Trim() + "' where Sl_No='" + Convert.ToInt32(ViewState["hidID"].ToString().Trim()) + "' ";
                SqlCommand cmd1 = new SqlCommand(strQry, con);
                cmd1.CommandTimeout = 600;
                cmd1.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');</script>");
            }
            else
            {
                string strQry = "insert into Common_Dr_Login (User_Name,Password,Confirm_Password,Created_Date,Active_flag) values('" + txtUser.Text.Trim() + "','" + txtpass.Text.Trim() + "','" + txtconfirm.Text.Trim() + "',getdate(),0)  ";
                SqlCommand cmd1 = new SqlCommand(strQry, con);
                cmd1.CommandTimeout = 600;
                cmd1.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Inserted Successfully');</script>");
            }

            Filluser();
            ClearAll();
            con.Close();
        }
    }
    private void ClearAll()
    {
        ViewState["hidID"] = null;
        txtUser.Text = "";
        txtpass.Text = "";
        txtconfirm.Text = "";
        btnAdd.Text = "Submit";
    }

    protected void grdUser_RowEditing(object sender, GridViewEditEventArgs e)
    {
    }

    protected void grdUser_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
    }

    protected void grdUser_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
    }

    protected void TextBox1_TextChanged(object sender, EventArgs e)
    {


        con.Open();
        SqlCommand cmd = new SqlCommand("select  Sl_No,User_Name,Password,Confirm_Password,Active_flag from Common_Dr_Login where User_Name='" + txtUser.Text + "' and Active_flag=0", con);
        SqlDataReader dr = cmd.ExecuteReader();

        if (dr.Read())
        {
            lbluser.Text = "User Name is Already Exist";
            this.lbluser.ForeColor = Color.Red;
            txtUser.Text = "";
        }
        else
        {
            lbluser.Text = "";
        }
        con.Close();
    }


}