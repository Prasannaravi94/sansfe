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
using System.Web.Services;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using System.IO;
using System.Data.Sql;
using DBase_EReport;
using ClosedXML;

public partial class MasterFiles_Unique_DR_Unique_DR_Dump : System.Web.UI.Page
{
    DataTable dt = new DataTable();
    string strQry = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["unique"].ToString() == "unique")
        {
            user.Visible = true;
        }
        else
        {
            user.Visible = false;
        }
        if(!Page.IsPostBack)
        {
            FillState_Doc();
        }
    }
    private void FillState_Doc()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetState_Doc();
        ddlst.DataTextField = "State";
        ddlst.DataValueField = "State";
        ddlst.DataSource = dsListedDR;
        ddlst.DataBind();
     //   ddlst.Items.Insert(0, "ALL");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        if (ddlst.SelectedItem.Text == "ALL")
        {
            //strQry = " SELECT   Row_Number() OVER (ORDER BY (state)) as 's.no' ,  C_Doctor_Name as 'Doctor Name' ,Unique_No,C_Doctor_Address as Address,C_Doc_Hospital as 'Hospital Name',C_Doctor_Hos_Addr as 'Hospital Address'," +
            //      " C_Doctor_Qual_Name as Qualification,C_Doctor_Spl_Name as Speciality, " +
            //    " C_Doctor_Mobile as Mobile, " +

            //            "C_Territory_Name as Town,Drs_Registration_No as RegNo " +
            //            " ,Drs_City as Cluster,Email_ID as Email,State,case isnull(DOB,null)" +
            //                " when '1900-01-01 00:00:00.000' then null  else  convert(char(10),DOB,103) end DOB,case isnull(DOW,null)" +
            //                " when '1900-01-01 00:00:00.000' then null  else  convert(char(10),DOW,103) end DOW " +
            //            "  from Mas_Common_Drs where C_Active_Flag=0 order by state,Unique_No ";


            string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
            SqlConnection con = new SqlConnection(strConn);
            con.Open();
            SqlCommand cmd = new SqlCommand("Common_DR_Dump", con);
            cmd.CommandType = CommandType.StoredProcedure;
          



            cmd.CommandTimeout = 8000;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            SalesForce sf = new SalesForce();
            da.Fill(ds);
       


            dt = ds.Tables[0];
            //con.Close();

            //ds = db_ER.Exec_DataSet(strQry);
            //dt = ds.Tables[0];
        }
        else
        {
            strQry = " SELECT   Row_Number() OVER (ORDER BY (C_Doctor_Name)) as 's.no' ,Remarks_3 as 'Saneforce Code', Remarks_1 as 'City',  C_Doctor_Name as 'Doctor Name' ,Unique_No,C_Doctor_Address as Address,Street_Name as 'Street Name',City,Pincode as 'Pin Code' ,C_Doc_Hospital as 'Hospital Name',C_Doctor_Hos_Addr as 'Hospital Address'," +
                  " C_Doctor_Qual_Name as Qualification,C_Doctor_Spl_Name as Speciality, " +
                " C_Doctor_Mobile as Mobile, " +

                        "C_Territory_Name as Town,Drs_Registration_No as RegNo " +
                        " ,Drs_City as Patch,Email_ID as Email,State,case isnull(DOB,null)" +
                            " when '1900-01-01 00:00:00.000' then null  else  convert(char(10),DOB,103) end DOB,case isnull(DOW,null)" +
                            " when '1900-01-01 00:00:00.000' then null  else  convert(char(10),DOW,103) end DOW " +
                       "  from Mas_Common_Drs where state='" +ddlst.SelectedItem.Text.Trim()+ "' and C_Active_Flag=0 order by state,Unique_No";



            ds = db_ER.Exec_DataSet(strQry);
            dt = ds.Tables[0];

       }
    
      
    
        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        wbook.Worksheets.Add(dt, "tab1");
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Common_DR_List.xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }

        httpResponse.End();
    }
}