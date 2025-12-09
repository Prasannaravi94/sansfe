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
using ClosedXML;


public partial class MIS_Reports_Visit_Summary_AM : System.Web.UI.Page
{

    string div_code = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsUserList = null;
    DataSet dsDoc = null;
    DataSet dsDCR = null;
    int product_total = 0;
    int FWD_total = 0;
    DateTime dtCurrent;
    DataSet dsProduct = null;
    DataSet dsCatg = null;
    DataTable dt = new DataTable();
    int MonColspan = 0;
    DataSet dsTP = null;
    string tot_dr = string.Empty;
    string tot_FWD = string.Empty;
    string tot_dcr_dr = string.Empty;
    int imissed_dr = -1;
    string sCurrentDate = string.Empty;
    string sf_code = string.Empty;
    DataSet dsSf = null;
    string sf_type = string.Empty;
    string MultiSf_Code = string.Empty;
    int mode = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    string strSf_Code = string.Empty;
    string Monthsub = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {

        sf_code = Session["sf_code"].ToString();
        sf_type = Session["sf_type"].ToString();

        if (sf_type == "3")
        {
            div_code = Session["div_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
        }
        if (div_code.Contains(','))
        {
            div_code = div_code.Remove(div_code.Length - 1);
        }

        if (!Page.IsPostBack)
        {
            menu1.Title = this.Page.Title;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            menu1.FindControl("btnBack").Visible = false;
            FillManagers();

            TourPlan tp = new TourPlan();
            DataSet dsTP = new DataSet();
            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    ddlYear.Items.Add(k.ToString());
                    ddlYear.SelectedValue = DateTime.Now.Year.ToString();
                }
            }
            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
            
           

        }
        //FillColor();

    }

  
    private void FillManagers()
    {
        SalesForce sf = new SalesForce();



        dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);

       

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "desig_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }
        //FillColor();

    }

   

    protected void ddlFFType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblFF.Text = "Field Force";
        FillManagers();
       // FillColor();
    }

    //private void FillColor()
    //{
    //    int j = 0;

    //    foreach (ListItem ColorItems in ddlSF.Items)
    //    {
           

    //        string bcolor = "#" + ColorItems.Text;
    //        ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);

    //        j = j + 1;

    //    }
    //}
    

    //protected void linkcheck_Click(object sender, EventArgs e)
    //{

    //    if (Session["sf_type"].ToString() == "2")
    //    {
            
    //    }
    //    else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
    //    {
    //        FillManagers();
    //    }
    //    ddlFieldForce.Visible = true;
    //    linkcheck.Visible = false;
    //    txtNew.Visible = true;
    //    btnGo.Enabled = true;

    //}


    protected void btnSubmit_Click(object sender, EventArgs e)
    {



        int cmonth = Convert.ToInt32(ddlMonth.SelectedValue.Trim());
        int cyear = Convert.ToInt32(ddlYear.SelectedValue.Trim());


        
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));



        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();

        SqlCommand cmd = new SqlCommand("Visit_Summary_Tm", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue);
        cmd.Parameters.AddWithValue("@month", cmonth);
        cmd.Parameters.AddWithValue("@year", cyear);
        cmd.CommandTimeout = 150;

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        //dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.RemoveAt(10);
        dsts.Tables[0].Columns.RemoveAt(9);
        dsts.Tables[0].Columns.RemoveAt(5);
        
        dt= dsts.Tables[0];
        int countRow = dt.Rows.Count;
        int countCol = dt.Columns.Count;
        for (int iCol = 0; iCol < countCol; iCol++)
        {
            DataColumn col = dt.Columns[iCol];
            if (col.ColumnName != "sno" && col.ColumnName != "division_name" && col.ColumnName != "sf_emp_id" && col.ColumnName != "sf_name" && col.ColumnName != "desg" && col.ColumnName != "hq")
            {
                if (col.ColumnName == "1")
                {
                    dt.Columns[iCol].ColumnName = "Call Avg";
                    dt.AcceptChanges();
                }
               else if (col.ColumnName == "2")
                {
                    dt.Columns[iCol].ColumnName = "FWD";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "3")
                {
                    dt.Columns[iCol].ColumnName = "Leave taken";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "4")
                {
                    dt.Columns[iCol].ColumnName = "NCA days";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "5")
                {
                    dt.Columns[iCol].ColumnName = "No of Chemist Met";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "6")
                {
                    dt.Columns[iCol].ColumnName = "Listed dr Visit";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "7")
                {
                    dt.Columns[iCol].ColumnName = "UL DR";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "8")
                {
                    dt.Columns[iCol].ColumnName = "A Category (VF)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "9")
                {
                    dt.Columns[iCol].ColumnName = "A PLUS Category (VF)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "10")
                {
                    dt.Columns[iCol].ColumnName = "V Category (VF)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "11")
                {
                    dt.Columns[iCol].ColumnName = "B Category (VF)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "13")
                {
                    dt.Columns[iCol].ColumnName = "A Category (DNM)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "14")
                {
                    dt.Columns[iCol].ColumnName = "A PLUS Category (DNM)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "15")
                {
                    dt.Columns[iCol].ColumnName = "V Category (DNM)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "16")
                {
                    dt.Columns[iCol].ColumnName = "B Category (DNM)";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "18")
                {
                    dt.Columns[iCol].ColumnName = "Chemist POB count";
                    dt.AcceptChanges();
                }
                else if (col.ColumnName == "19")
                {
                    dt.Columns[iCol].ColumnName = "LDR";
                    dt.AcceptChanges();
                }

            }
        }   
                
                //string des_code = string.Empty;
                //DataTable dtSpec = new DataTable();
                //dtSpec.Columns.Add("INX", typeof(int)).AutoIncrement = true;
                //dtSpec.Columns["INX"].AutoIncrementStep = 1;
                //dtSpec.Columns["INX"].AutoIncrementSeed = 1;
                //dtSpec.Columns.Add("SPECCIA", typeof(int));

                //string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
                //SqlConnection con = new SqlConnection(strConn);
                //con.Open();
                //SqlCommand cmd = new SqlCommand("Listeddr_Period_MGR_II_Level_new", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@Div_Code", div_code);
                //cmd.Parameters.AddWithValue("@Msf_code", ddlFieldForce.SelectedValue.Trim());
                //cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(ddlFrmMonth.SelectedValue.Trim()));
                //cmd.Parameters.AddWithValue("@cYr", Convert.ToInt32(ddlFrmYear.SelectedValue.Trim()));
                //cmd.Parameters.AddWithValue("@dtdes", dtSpec);

                //cmd.CommandTimeout = 8000;
                //SqlDataAdapter da = new SqlDataAdapter(cmd);

                //DataSet ds = new DataSet();
                //SalesForce sf = new SalesForce();
                //da.Fill(ds);
                //ds.Tables[0].Columns.Remove("listeddrcode");
                //ds.Tables[0].Columns.Remove("sf_code");
                //ds.Tables[0].Columns.Remove("listeddrcode1");

                //dt = ds.Tables[0];
                //con.Close();
                //int countRow = dt.Rows.Count;
                //int countCol = dt.Columns.Count;





                //for (int i = 5; i < dt.Columns.Count; i++)
                //{
                //    foreach (DataColumn c in dt.Columns)
                //    {

                //        if (c.ColumnName != "sno" && c.ColumnName != "sf_name" && c.ColumnName != "ListedDr_Name" && c.ColumnName != "Cat" && c.ColumnName != "Spec")
                //        {
                //            if (c.ColumnName == "0_0_AAT" || c.ColumnName == "0_0_ABT")
                //            {
                //                dt.Columns[i].ColumnName = "MR";
                //                dt.AcceptChanges();
                //            }
                //            else
                //            {
                //                des_code = c.ColumnName.Split('_').First();
                //                Designation des = new Designation();
                //                dsdes = des.getDesig_graph(des_code, div_code);
                //                dt.Columns[i].ColumnName = dsdes.Tables[0].Rows[0]["Designation_Short_Name"].ToString();
                //                dt.AcceptChanges();
                //            }
                //            break;
                //        }

                //    }

                //}
                //

                // ExportDataSetToExcel(ds);   
                /**   
                HttpResponse response = HttpContext.Current.Response;

                // first let's clean up the response.object
                response.Clear();
                response.Charset = "";

                // set the response mime type for excel
                response.ContentType = "application/vnd.ms-excel";
                response.AddHeader("Content-Disposition", "attachment;filename=\"Dump\"");

                // create a string writer
                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {
                        // instantiate a datagrid
                        DataGrid dg = new DataGrid();
                        dg.DataSource = ds.Tables[0];
                        dg.DataBind();
                        dg.HeaderStyle.Font.Bold = true;
                        dg.Font.Name = "Verdana";
                        dg.Font.Size = 10;
                        dg.BorderStyle = System.Web.UI.WebControls.BorderStyle.Solid;
                        dg.HeaderStyle.BackColor = System.Drawing.Color.Blue;
                        dg.HeaderStyle.ForeColor = System.Drawing.Color.White;

                        dg.RenderControl(htw);

                        response.Write(sw.ToString());
                        response.End();
                    }

                }
            **/
                ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        var ws=wbook.Worksheets.Add(dt, "Visit_Summary_AM");
        ws.Row(1).InsertRowsAbove(1);
        
            ws.Cell(1, 1).Value = "Visit Summary AM for the month of  " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue + " (  " + ddlFieldForce.SelectedItem.Text.Trim() + " )   " ;
       
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 15;
        //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
        ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        ws.Range("A1:P1").Row(1).Merge();
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Dump.xlsx\"");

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