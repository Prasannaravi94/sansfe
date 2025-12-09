using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class MasterFiles_Unique_DR_Unique_DR_Updation_View : System.Web.UI.Page
{
    string c_doctor_code = string.Empty;
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds = new DataSet();
    DataTable Dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        
        c_doctor_code = Request.QueryString["C_Doctor_Code"].ToString();
        if (!Page.IsPostBack)
        {
            Call_Date();
           // FillSpeciality();
            FillDR();
        }
    }
    protected void Call_Date()
    {
        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDobDate.Items.Add(i.ToString());
        //}

        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDowDate.Items.Add(i.ToString());
        //}

        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDobYear.Items.Add(k.ToString());
        }
        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDowYear.Items.Add(k.ToString());
        }
    }

    private void FillDR()
    {
        ListedDR lst = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lst.getCommonDr_List_Edit_Fdc(Convert.ToInt32(c_doctor_code));
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            //  Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
            txtName.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Name"].ToString();
            txtaddr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Address"].ToString();

            txtMobile.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Mobile"].ToString();
         //   txtHospital.Text = dsListedDR.Tables[0].Rows[0]["C_Doc_Hospital"].ToString();
         //   txthosadd.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Hos_Addr"].ToString();
            txtMail.Text = dsListedDR.Tables[0].Rows[0]["Email_ID"].ToString();
            ddlQua.SelectedValue = dsListedDR.Tables[0].Rows[0]["C_Doctor_Qual_Name"].ToString();

            txtReg.Text = dsListedDR.Tables[0].Rows[0]["Drs_Registration_No"].ToString();
            ddlst.SelectedItem.Text  = dsListedDR.Tables[0].Rows[0]["State"].ToString();
            ddlSpec.SelectedValue = dsListedDR.Tables[0].Rows[0]["C_Doctor_Spl_Name"].ToString();
            txtAddress1.Text = dsListedDR.Tables[0].Rows[0]["C_Doc_Hospital"].ToString();
            txtstreet.Text = dsListedDR.Tables[0].Rows[0]["Street_Name"].ToString();
            txtcity.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
            txtPin.Text = dsListedDR.Tables[0].Rows[0]["Pincode"].ToString();
            GetDOB();
            GetDOW();
        }
    }
    private void FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsspec = new DataSet();
        dsspec = lstDR.Common_Speciality_Med();
        ddlSpec.DataTextField = "Doc_Special_SName";
        ddlSpec.DataValueField = "Doc_Special_SName";
        ddlSpec.DataSource = dsspec;
        ddlSpec.DataBind();
    }
    private void GetDOB()
    {
        ListedDR lst = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lst.getCommonDr_List_Edit_Fdc(Convert.ToInt32(c_doctor_code));
        string strDate = dsListedDR.Tables[0].Rows[0]["DOB"].ToString();
        if (strDate != "")
        {
            for (int i = 0; i < ddlDobDate.Items.Count; i++)
            {
                if (ddlDobDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                {
                    ddlDobDate.SelectedValue = i.ToString();
                }
            }


            for (int i = 0; i < ddlDobMonth.Items.Count; i++)
            {
                if (ddlDobMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                {
                    ddlDobMonth.SelectedValue = i.ToString();
                }
            }


            for (int i = 0; i < ddlDobYear.Items.Count; i++)
            {
                if (ddlDobYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                {
                    ddlDobYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                }
            }
        }
        if (strDate == "01 Jan 1900")
        {
            ddlDobDate.SelectedValue = "01";
            ddlDobMonth.SelectedValue = "01";
        }

    }

    private void GetDOW()
    {
        ListedDR lst = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lst.getCommonDr_List_Edit_Fdc(Convert.ToInt32(c_doctor_code));
        string strDate = dsListedDR.Tables[0].Rows[0]["DOW"].ToString();
        if (strDate != "")
        {
            for (int i = 0; i < ddlDowDate.Items.Count; i++)
            {
                if (ddlDowDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                {
                    ddlDowDate.SelectedValue = i.ToString(); ;
                }

            }

            for (int i = 0; i < ddlDowMonth.Items.Count; i++)
            {
                if (ddlDowMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                {
                    ddlDowMonth.SelectedValue = i.ToString();
                }
            }

            for (int i = 0; i < ddlDowYear.Items.Count; i++)
            {
                if (ddlDowYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                {
                    ddlDowYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                }
            }
        }

        if (strDate == "01 Jan 1900")
        {
            ddlDowDate.SelectedValue = "01";
            ddlDowMonth.SelectedValue = "01";
        }

    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        DataSet dsSpec = new DataSet();
        string spec_short_name = string.Empty;
        string DR_Name = txtName.Text.Trim();
    
        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;

        string DR_Qual = ddlQua.SelectedValue;
        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
        string DR_Spec = ddlSpec.SelectedValue;
     
    
        string DR_Address1 = txtaddr.Text.Replace("'", "");

        string dr_hosp = txtAddress1.Text.Replace("'", "");

        string DR_Mobile = txtMobile.Text.Trim();
    
      //  string DR_Hospital = txtHospital.Text.Replace("'", "");
       // string DR_Hos_Addr = txthosadd.Text.Replace("'", "");
        string DR_State = ddlst.SelectedItem.Text.Trim();
        string DR_EMail = txtMail.Text.Trim();
        string DR_Reg = txtReg.Text.Trim();
        // string DR_Lane = txtland.Text.Trim();
        conn.Open();
        ListedDR lstDR = new ListedDR();
        string strQry = "UPDATE [dbo].[Mas_Common_Drs] SET C_Doctor_Name='"+ DR_Name + "',C_Doctor_Address='"+ DR_Address1 + "',C_Doc_Hospital='" + dr_hosp + "',"+
                        "C_Doctor_Mobile='"+DR_Mobile+"',C_Doctor_Qual_Name='"+ DR_Qual + "', C_Doctor_Spl_Name='"+DR_Spec+"', "+
                        "  DOB='"+DR_DOB+ "',DOW='" + DR_DOW + "',Email_ID='"+DR_EMail+ "',State='"+DR_State+ "',Drs_Registration_No='"+DR_Reg+"',User_Name ='"+Session["user"].ToString() + "',User_Upt_Date=getdate(),Pincode='"+txtPin.Text.Trim()+ "',Street_Name='"+txtstreet.Text.Trim()+ "',City='"+txtcity.Text.Trim()+"' where c_Doctor_Code ='" + c_doctor_code+"' ";
        SqlCommand cmd1 = new SqlCommand(strQry, conn);
        cmd1.CommandTimeout = 600;
        cmd1.ExecuteNonQuery();
       
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.close();</script>");
        conn.Close();
    }
}