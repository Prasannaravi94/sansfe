using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;

public partial class MasterFiles_FVAddExpense_Parameter : System.Web.UI.Page
{
    string div_code = string.Empty;
    string sfCode = string.Empty;

    string level = string.Empty;
    string status = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();

        level = Request.QueryString["level"].ToString();
        
        if (level == "1")
        {
            tbl1.Visible = true;
            tbl2.Visible = false;
            status = "1";
        }
        else if (level == "2")
        {
            tbl1.Visible = false;
            tbl2.Visible = true;
            status = "2";


        }
        if (!Page.IsPostBack)
        {
            txtFixedAmount.Visible = false;
            lblFixedAmount.Visible = false;
            txtbse.Visible = false;
            txtmgr.Visible = false;
            txtrsm.Visible = false;
            txtzsm.Visible = false;
            Session["backurl"] = "FVExpense_Parameter.aspx";
            menu1.Title = Page.Title;
        }
    }

    private void clearData()
    {
        txtParameter.Text = "";
        ddlExpenseType.SelectedIndex = 0;
        ddlLevel.SelectedIndex = 0;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            int iReturn = -1;
            Territory terr = new Territory();
            int baselvl;
            int mgrlvl;
            int rsmlvl;
            int zsmlvl;
            if (chkbase.Checked)
            {
                baselvl = 1;
            }
            else
            {
                baselvl = 0;
            }
            if (chkmgr.Checked)
            {
                mgrlvl = 1;
            }
            else
            {
                mgrlvl = 0;
            }

            if (chkrsm.Checked)
            {
                rsmlvl = 1;
            }
            else
            {
                rsmlvl = 0;
            }
            if (chkzsm.Checked)
            {
                zsmlvl = 1;
            }
            else
            {
                zsmlvl = 0;
            }
            //iReturn = terr.ExpenseParameter_Insert(txtParameter.Text, ddlExpenseType.SelectedValue, div_code, txtbse.Text, "1", txtmgr.Text, baselvl.ToString(), mgrlvl.ToString(), rsmlvl.ToString(), zsmlvl.ToString());
            
            
            
            iReturn = terr.ExpenseParameter_Insert(txtParameter.Text, ddlExpenseType.SelectedValue, div_code, txtbse.Text, "1", txtmgr.Text, baselvl.ToString(), mgrlvl.ToString(), rsmlvl.ToString(), zsmlvl.ToString(),txtrsm.Text,txtzsm.Text,status);


            if (iReturn > 0)
            {
                //   menu1.Status = "Division Created Successfully ";
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');</script>");
               Server.Transfer("FVExpense_Parameter.aspx");
                // Resetall();
            }
            else if (iReturn == -2)
            {
                //  menu1.Status = "Division already Exist!!";
                ClientScript.RegisterStartupScript(GetType(), "TestAlert", "alert(\'Parameter Name already Exist.\');", true);
            }
            clearData();

        }
        catch (Exception ex)
        {

        }
    }

    protected void OnSelectedIndex_ddlExpenseType(object sender, EventArgs e)
    {
        if (ddlExpenseType.SelectedValue == "L")
        {
            
            txtbse.Visible = true;
            txtmgr.Visible = true;
            txtrsm.Visible = true;
            txtzsm.Visible = true;

        }
        else
        {
            
            txtbse.Visible = false;
            txtmgr.Visible = false;
            txtrsm.Visible = false;
            txtzsm.Visible = false;
           

        }
    }
}