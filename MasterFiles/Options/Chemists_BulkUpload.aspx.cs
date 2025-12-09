using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;

public partial class MasterFiles_Options_Chemists_BulkUpload : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsListedDR = null;
    string sfCode = string.Empty;

    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
    DataSet dsCat = new DataSet();
    string Cat_code = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            menu1.FindControl("btnBack").Visible = false;
        }

    }

    private void ImportData()
    {
        try
        {
            if (FlUploadcsv.HasFile)
            {
                string FileName = FlUploadcsv.FileName;
                string path = string.Concat(Server.MapPath("~/Upload_Document/" + FlUploadcsv.FileName));
                OleDbConnection OleDbcon = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=Excel 12.0;");

                OleDbCommand cmd = new OleDbCommand("SELECT * FROM [Sheet1$]", OleDbcon);
                OleDbDataAdapter objAdapter1 = new OleDbDataAdapter(cmd);
                ds = new DataSet();
                objAdapter1.Fill(ds);
                Dt = ds.Tables[0];
            }
        }
        catch (Exception ex)
        {

        }
    }
    //private void Deactivate()
    //{
    //    if (chkDeact.Checked == true)
    //    {
    //        conn.Open();
    //        string sql = "update Mas_Chemists set Chemists_Active_Flag = 1 where Chemists_Active_Flag =0 and Division_Code = '" + div_code + "' and SF_Code = '" + ddlFilter.SelectedValue + "'";
    //        SqlCommand cmd = new SqlCommand(sql, conn);
    //        cmd.ExecuteNonQuery();
    //        conn.Close();
    //    }

    //}
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        ImporttoDatatable();
        InsertData();
    }

    private void ImporttoDatatable()
    {
        try
        {


            string connectionString = "";
            if (FlUploadcsv.HasFile)
            {
                string fileName = Path.GetFileName(FlUploadcsv.PostedFile.FileName);
                string fileExtension = Path.GetExtension(FlUploadcsv.PostedFile.FileName);
                string fileLocation = Server.MapPath("~/Upload_Document/" + fileName);
                FlUploadcsv.SaveAs(fileLocation);

                //Check whether file extension is xls or xslx 

                if (fileExtension == ".xls")
                {
                    connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (fileExtension == ".xlsx")
                {
                    connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                }

                //Create OleDB Connection and OleDb Command 

                OleDbConnection con = new OleDbConnection(connectionString);
                OleDbCommand cmd = new OleDbCommand();
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Connection = con;
                OleDbDataAdapter dAdapter = new OleDbDataAdapter(cmd);
                DataSet dtExcelRecords = new DataSet();
                con.Open();
                DataTable dtExcelSheetName = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string getExcelSheetName = dtExcelSheetName.Rows[0]["Table_Name"].ToString();
                cmd.CommandText = "SELECT * FROM [" + getExcelSheetName + "]";
                dAdapter.SelectCommand = cmd;
                dAdapter.Fill(dtExcelRecords);
                Dt = dtExcelRecords.Tables[0];
                con.Close();
                //GridView1.DataSource = dtExcelRecords;
                //GridView1.DataBind();



            }
        }
        catch (Exception ex)
        {

        }
    }

    private void InsertData()
    {
        string StrSpec_Code = string.Empty;
        string StrTerritory_Code = string.Empty;
        string StrCat_Code = string.Empty;
        string StrCls_Code = string.Empty;
        string strUsername = string.Empty;
        for (int i = 0; i < Dt.Rows.Count; i++)
        {
            DataRow row = Dt.Rows[i];
            int columnCount = Dt.Columns.Count;
            string[] columns = new string[columnCount];
            for (int j = 0; j < columnCount; j++)
            {
                columns[j] = row[j].ToString();
            }
            SalesForce sf = new SalesForce();
            dsSalesForce = sf.getSfCode_Upload(columns[1].Trim(), div_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                strUsername = dsSalesForce.Tables[0].Rows[0][0].ToString();
            }

            ListedDR lstDR = new ListedDR();
            //DataSet dslstDR = new DataSet();
            //dslstDR = lstDR.GetTerritory_Code(columns[8]);
            //if (dslstDR.Tables[0].Rows.Count > 0)
            //{
            //    StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
            //}
            DataSet dslstDR = new DataSet();
            dslstDR = lstDR.GetTerritory_Upload(columns[8].Trim(), strUsername, div_code);
            if (dslstDR.Tables[0].Rows.Count > 0)
            {
                StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
            }

            conn.Open();
            Territory terr = new Territory();
            int terrcode = terr.GetterrCode();

            if ((dsSalesForce.Tables[0].Rows.Count > 0))
            {
                if (dslstDR.Tables[0].Rows.Count == 0)
                {
                    string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
                        " SF_Code,Territory_Active_Flag,Created_date) " +
                        " VALUES('" + terrcode + "', '" + columns[8].Trim() + "' ,'1', null, " +
                        " '" + div_code + "', '" + strUsername + "', 0, getdate())";
                    SqlCommand cmd1 = new SqlCommand(strQry, conn);
                    cmd1.ExecuteNonQuery();

                    string strQry1 = "insert into Mas_Territory_Creation_one (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
                       " SF_Code,Territory_Active_Flag,Created_date) " +
                       " VALUES('" + terrcode + "', '" + columns[8].Trim() + "' ,'1', null, " +
                       " '" + div_code + "', '" + strUsername + "', 0, getdate())";
                    SqlCommand cmd2 = new SqlCommand(strQry1, conn);
                    cmd2.ExecuteNonQuery();
                }

                dslstDR = lstDR.GetTerritory_Upload(columns[8].Trim(), strUsername, div_code);
                if (dslstDR.Tables[0].Rows.Count > 0)
                {
                    StrTerritory_Code = dslstDR.Tables[0].Rows[0][0].ToString();
                }
                Chemist ch = new Chemist();
                dsCat = ch.getCCat_code(div_code, columns[14].Trim());
                if (dsCat.Tables[0].Rows.Count > 0)
                {
                    Cat_code = dsCat.Tables[0].Rows[0]["Cat_Code"].ToString();
                }
                Chemist chem = new Chemist();

                // columns[2] = columns[2].Replace("  ", " ");
                int Chemists_Code = chem.GetChemistCode();
                string sql = "insert into Mas_Chemists (Chemists_Code,SF_Code,Chemists_Name,Chemists_Address1,Chemists_Phone,Chemists_Mobile,Chemists_Contact,Cat_Code,Territory_Code,Chemists_Active_Flag, division_code,Created_Date,Chemists_address3,Cluster,City,State,Country,Chemists_PinCode) ";
                sql += "VALUES('" + Chemists_Code + "','" + strUsername + "','" + columns[2].Trim() + "', '" + columns[3].Trim() + "', '" + columns[4].Trim() + "','" + columns[5].Trim() + "','" + columns[6].Trim() + "','" + Cat_code + "', '" + StrTerritory_Code + "',0,'" + div_code + "',getdate(),'" + columns[7].Trim() + "','" + columns[9].Trim() + "','" + columns[10].Trim() + "','" + columns[11].Trim() + "','" + columns[12].Trim() + "','" + columns[13].Trim() + "')";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Chemists Uploaded Sucessfully');</script>");

            }
            conn.Close();
        }
    }
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {

            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~\\Document\\UPL_Chemist_Bulk.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Chemist_Bulk.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }

        catch (Exception ex)
        {

            // lblMessage.Text = ex.Message;

        }

    }
    //private void FillTerr()
    //{
    //    ListedDR lstDR = new ListedDR();
    //    dsListedDR = lstDR.Terr_doc(ddlFilter.SelectedValue.ToString(), div_code);
    //    if (dsListedDR.Tables[0].Rows.Count > 0)
    //    {
    //        rptTerr.DataSource = dsListedDR;
    //        rptTerr.DataBind();

    //    }

    //    else
    //    {
    //        rptTerr.DataSource = dsListedDR;
    //        rptTerr.DataBind();

    //    }
    //}
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

    }
    protected void chkDeact_CheckedChanged(object sender, EventArgs e)
    {

    }
}
