using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using AjaxControlToolkit;
public partial class MasterFiles_Induction_DUMP : System.Web.UI.Page
{
    DataSet dsSalesForce = new DataSet();
    DataSet dsSalesForce1 = new DataSet();
    DataSet dsListedDR = null;
    DataTable dt = new DataTable();
    string Sf_Code = string.Empty;
    string Sf_Name = string.Empty;
    string Sf_Name1 = string.Empty;
    string div_code = string.Empty;
    string Sf_Type = string.Empty;
    string var = string.Empty;
    int request_type = -1;
    DataSet dsAdminSetup = null;
    string Created_Date = string.Empty;
    string Updated_Date = string.Empty;
    string Trans_Date = string.Empty;
    string Trans_Month = string.Empty;
    string Trans_Year = string.Empty;
    string MGR_Code = string.Empty;
    string MGR_Name = string.Empty;
    string sf_desig = string.Empty;
    string sf_hq = string.Empty;
    string emp_id = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
         Sf_Code = Session["Sf_Code"].ToString();
        Sf_Name = Session["Sf_name"].ToString();
        sf_desig = Session["Designation_Short_Name"].ToString();
        sf_hq = Session["sf_hq"].ToString();
        //emp_id = Session["sf_emp_id"].ToString();
        div_code = Session["div_code"].ToString();  
        Sf_Type = Session["Sf_Type"].ToString();
         Sf_Name1 = Sf_Name + " - " + sf_desig + " - " + sf_hq ;
            if (!Page.IsPostBack)
            {
                if (Session["Sf_Type"].ToString() == "1")
                {
                    UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;

                }
                else if (Session["Sf_Type"].ToString() == "2")
                {
                    UserControl_MGR_TP_Menu c1 =
                   (UserControl_MGR_TP_Menu)LoadControl("~/UserControl/MGR_TP_Menu.ascx");

                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;


                }
                else if (Session["Sf_Type"].ToString() == "" || Session["Sf_Type"].ToString() == "3")
                {
                    div_code = Session["div_code"].ToString();
                    if (div_code.Contains(','))
                    {
                        div_code = div_code.Remove(div_code.Length - 1);
                    }
                    UserControl_MenuUserControl_TP c1 =
                      (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
                    Divid.Controls.Add(c1);
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;
                     FillMRManagers();
                     getmonth_year();
               
                }



            }
            else
            {
                if (Session["Sf_Type"].ToString() == "1")
                {
                    UserControl_MR_Menu c1 =
                    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;
                }
                else if (Session["Sf_Type"].ToString() == "2")
                {
                    UserControl_MGR_TP_Menu c1 =
                   (UserControl_MGR_TP_Menu)LoadControl("~/UserControl/MGR_TP_Menu.ascx");
                    Divid.Controls.Add(c1);
                    c1.FindControl("btnBack").Visible = false;
                    c1.Title = Page.Title;
                }
                else if (Session["Sf_Type"].ToString() == "" || Session["Sf_Type"].ToString() == "3")
                {
                    div_code = Session["div_code"].ToString();
                    if (div_code.Contains(','))
                    {
                        div_code = div_code.Remove(div_code.Length - 1);
                    }
                    UserControl_MenuUserControl_TP c1 =
                 (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
                    Divid.Controls.Add(c1);
                    c1.Title = Page.Title;
                    c1.FindControl("btnBack").Visible = false;
                
                }
        }
        
    }

    private void getmonth_year()
    {

        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFYear.Items.Add(k.ToString());
                ddlTYear.Items.Add(k.ToString());
                //ddlToYear.Items.Add(k.ToString());
            }

            ddlFYear.Text = DateTime.Now.Year.ToString();
            ddlTYear.Text = DateTime.Now.Year.ToString();
            //ddlToYear.Text = DateTime.Now.Year.ToString();

            ddlFMonth.SelectedValue = DateTime.Now.Month.ToString();
            ddlTMonth.SelectedValue = DateTime.Now.Month.ToString();
            //ddlToMonth.SelectedValue = DateTime.Now.Month.ToString();
        }
    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGetInductiondump(Sf_Code, div_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
        }
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        int months = (Convert.ToInt32(ddlTYear.SelectedValue) - Convert.ToInt32(ddlFYear.SelectedValue)) * 12 + Convert.ToInt32(ddlTMonth.SelectedValue) - Convert.ToInt32(ddlFMonth.SelectedValue); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(ddlFMonth.SelectedValue);
        int cyear = Convert.ToInt32(ddlFYear.SelectedValue);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //
        while (months >= 0)
        {
            if (cmonth == 13)
            {
                cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
            }
            else
            {
                iMn = cmonth; iYr = cyear;
            }
            dtMnYr.Rows.Add(null, iMn, iYr);
            months--; cmonth++;
        }
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SalesForce sales5 = new SalesForce();
        SqlCommand cmd = new SqlCommand("Induction_DUMP", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@sf_code", "admin");
        //cmd.Parameters.AddWithValue("@div_code", div_code);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        //cmd.Parameters.AddWithValue("@fmonth", ddlFMonth.SelectedValue);
        //cmd.Parameters.AddWithValue("@fyear", ddlFYear.SelectedValue);
        //cmd.Parameters.AddWithValue("@tmonth", ddlTMonth.SelectedValue);
        //cmd.Parameters.AddWithValue("@tyear", ddlTYear.SelectedValue);
        cmd.CommandTimeout = 1000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        ds.Tables[0].Columns.Remove("From_Sf_Code");
        ds.Tables[0].Columns.Remove("To_Sf_Code");
        ds.Tables[0].Columns.Remove("Division_Code");


        dt = ds.Tables[0];
        con.Close();


        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        //  wbook.Worksheets.Add(dt, "Chemist");

        var ws = wbook.Worksheets.Add(dt, "Induction Dump");
        ws.Row(1).InsertRowsAbove(1);
        // ws.Cell(1, 1).Value = "Chemist Dump (  " + ddlFieldForce.SelectedItem.Text.Trim() + " )";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 15;
        //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
        ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        ws.Range("A1:K1").Row(1).Merge();
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Induction_Dump.xlsx\"");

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