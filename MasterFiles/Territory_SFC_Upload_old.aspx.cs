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
public partial class MasterFiles_Territory_SFC_Upload : System.Web.UI.Page
{
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsProduct = null;
    DataSet dslstSpec = new DataSet();
    DataSet dslstCat = new DataSet();
    DataSet dslstCls = new DataSet();
    string sfCode = string.Empty;
    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;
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

   
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {

            Response.ContentType = "application/vnd.ms-excel";
            string fileName = Server.MapPath("~\\Document\\UPL_Territory_SFC_Master.xlsx");
            Response.AppendHeader("Content-Disposition", "attachment; filename=UPL_Territory_SFC_Master.xlsx");
            Response.TransmitFile(fileName);
            Response.End();

        }

        catch (Exception ex)
        {

            throw ex;
        }
    }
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
                string fileLocation = Server.MapPath("~/Terr_SFC_Upload/" + fileName);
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
              



            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void InsertData()
    {
       
        
        DataSet dspsfc = new DataSet();
        DataSet dspterr = new DataSet();
        DataSet dssfcode = new DataSet();
        
        string territory_code = string.Empty;
        string sfcode = string.Empty;
        string terrcodecnt = string.Empty;
        string sfccodecnt = string.Empty;
        string frmhq = string.Empty;
        string tohq = string.Empty;
       
        for (int i = 0; i < Dt.Rows.Count; i++)
        {
            DataRow row = Dt.Rows[i];
            int columnCount = Dt.Columns.Count;
            string[] columns = new string[columnCount];
            for (int j = 0; j < columnCount; j++)
            {
                columns[j] = row[j].ToString();
            }

            int terrcnt = 0;
            int sfccnt = 0;

            Distance_calculation TerrSFC = new Distance_calculation();

            dssfcode=TerrSFC.GetSFCsfcodeUPL(columns[8].Trim(),div_code);
            if (dssfcode.Tables[0].Rows.Count > 0)
            {
                sfcode = dssfcode.Tables[0].Rows[0][0].ToString();
            }

            dspterr = TerrSFC.GetTerritoryUPL(columns[1].Trim(), columns[2].Trim(), sfcode, div_code);
            if (dspterr.Tables[0].Rows.Count > 0)
            {
                terrcnt = 1;
                terrcodecnt = dspterr.Tables[0].Rows[0][0].ToString();
            }
            dspsfc = TerrSFC.GetSFCUPL(columns[3].Trim(), columns[4].Trim(), sfcode, div_code);

            if (dspsfc.Tables[0].Rows.Count > 0)
            {
                sfccnt = 1;
               
            }

           
            int TerrSlNO = TerrSFC.GetTerrCode();

            territory_code = TerrSlNO.ToString();

            conn.Open();
            if (dssfcode.Tables[0].Rows.Count > 0)
            {
                if (dssfcode.Tables[0].Rows.Count > 0 && terrcnt == 0 && columns[1].Trim() != "")
                {

                    string sql = "INSERT INTO Mas_Territory_Creation(Territory_Code,Territory_Name,Alias_Name,Territory_Cat,Division_Code," +
                                    " SF_Code,Territory_Active_Flag,Created_date,OS_Distance,OSEX_Distance) " +
                                    " VALUES('" + territory_code + "', '" + columns[1].Trim() + "', '" + columns[2].Trim() + "', '" + columns[5] + "','" + div_code + "', " +
                                    " '" + sfcode + "', 0, getdate(),5,'" + columns[7].Trim() + "') ";




                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                }
                if (dssfcode.Tables[0].Rows.Count > 0 && sfccnt == 0 && columns[6].Trim() != "0" && columns[6].Trim() != "")
                {
                    string sql1 = "INSERT INTO mas_distance_Fixation(sf_code,town_cat,Distance_In_Kms,division_code,from_hq,to_hq,created_Date,uplflg,flag,from_code,to_code)" +
                                                   " VALUES('" + sfcode + "', '" + columns[5].Trim() + "', '" + columns[6].Trim() + "', '" + div_code + "', " +
                                                   " '" + columns[3].Trim() + "', '" + columns[4].Trim() + "', getdate(),1,0,'F','T') ";
                    SqlCommand cmd1 = new SqlCommand(sql1, conn);
                    cmd1.ExecuteNonQuery();
                }
                dspsfc = TerrSFC.GetSFCUPL(columns[3].Trim(), columns[4].Trim(), sfcode, div_code);

                if (dspsfc.Tables[0].Rows.Count > 0)
                {

                    frmhq = dspsfc.Tables[0].Rows[0][0].ToString();
                    tohq = dspsfc.Tables[0].Rows[0][1].ToString();
                    int iReturn = -1;
                    iReturn = TerrSFC.updateFromtoCode(sfcode, div_code);
                    int iReturn1 = -1;
                    iReturn1 = TerrSFC.updateFromtoCodeHQ(sfcode, div_code);
                  
                }

                

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Territory/SFC Uploaded Sucessfully');</script>");
                conn.Close();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Unable to Upload');</script>");
                conn.Close();
            }
        }
    }
}