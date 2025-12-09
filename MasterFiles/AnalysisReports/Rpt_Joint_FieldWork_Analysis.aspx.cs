#region Assembly
using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.xml.simpleparser;
using iTextSharp.text.xml;
using iTextSharp.text.io;
using Bus_EReport;
using DBase_EReport;
using System.Net;
using System.Data;
using System.Data.SqlClient;
#endregion

public partial class MasterFiles_AnalysisReports_Rpt_Joint_FieldWork_Analysis : System.Web.UI.Page
{
    #region Variables
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string SFMonth = string.Empty;
    string SFYear = string.Empty;
    string SFJoin = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    DataTable dtrowdt = new System.Data.DataTable();
    SalesForce dcrdoc = new SalesForce();
    DataSet dsDoctor = new DataSet();
    string sHeading; int sReportType;
    string strCase = string.Empty;
    List<int> iLstVstmnt = new List<int>();
    List<int> iLstVstyr = new List<int>();
    List<string> iLstdes = new List<string>();
    List<DataTable> result = new List<System.Data.DataTable>();
    DataSet dsts = new DataSet();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["Frm_Month"].ToString();
        FYear = Request.QueryString["Frm_year"].ToString();
        SFMonth = Request.QueryString["sf_month"].ToString();
        SFYear = Request.QueryString["sf_yr"].ToString();
         SFJoin= Request.QueryString["sf_join"].ToString();
        strFieledForceName = Request.QueryString["sf_name"].ToString();

        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth.Trim());
        string strToMonth = sf.getMonthName(SFMonth.Trim());

       // lblHead.Text = "Field Manager Work Analysis - View for the month of  " + strFrmMonth + " " + FYear + "  To  " + strToMonth + " " + TYear;
        lblHead.Text = "Joint Field Manager Work Analysis - View for the month of  " + strFrmMonth + " " + FYear  ;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;
        FillReport();
    }
    private void FillReport()
    {
        int months = (Convert.ToInt32(FYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(FMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

        int iMn = 0, iYr = 0;

        string mnt = Convert.ToString(months);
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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        string sProc_Name = "";

        //sProc_Name = "Jointwork_Fieldwork_Analysis";
        sProc_Name = "Jointwork_Fieldwork_Analysis_New";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@sf_join", SFJoin);
        cmd.Parameters.AddWithValue("@sf_mnth", Convert.ToInt32(SFMonth));
        cmd.Parameters.AddWithValue("@sf_year", Convert.ToInt32(SFYear));
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);
        cmd.CommandTimeout = 2000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        
        da.Fill(dsts);
        dtrowClr =  dsts.Tables[0].Copy();
        dtrowdt = dsts.Tables[1].Copy();
        //  dtrowClr = dsts.Tables[dtMnYr.Rows.Count].Copy();


        //     result = dsts.Tables[1].AsEnumerable()
        //.GroupBy(row => row.Field<string>("VST"))
        //.Select(g => g.CopyToDataTable()).ToList();
        //  dtrowdt = dsts.Tables[1].Copy();

        // result = dsts.Tables[dtMnYr.Rows.Count-1].AsEnumerable()
        //.GroupBy(row => row.Field<string>("month"))
        //.Select(g => g.CopyToDataTable()).ToList();

        //dsts.Tables[dtMnYr.Rows.Count].Columns.RemoveAt(7);
        //dsts.Tables[dtMnYr.Rows.Count].Columns.RemoveAt(10);
        //dsts.Tables[dtMnYr.Rows.Count].Columns.RemoveAt(1);

       
        dsts.Tables[0].Columns.RemoveAt(11);
        dsts.Tables[0].Columns.RemoveAt(8);

        // GrdFixation.DataSource = dsts.Tables[dtMnYr.Rows.Count];
        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }

    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //
            #region Object
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;


            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell = new TableCell();

            #endregion
            //
            #region Merge cells


            AddMergedCells(objgridviewrow, objtablecell, 0, "S.No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Joining Date", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Field Force Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Desig", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Status", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Position No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "First Level Manager", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 0, "Second Level Manager", "#0097AC", true);
           
            int months1 = (Convert.ToInt32(FYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(FMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);

            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;

            string strQry = "";

            //  strQry = "select Feedback_Id,Feedback_Content,Division_Code,Act_Flag from Mas_App_CallFeedback where Division_Code = '" + div_code + "' and Act_Flag=0 ";

            strQry = " select Designation_Code,Designation_Short_Name,Designation_Name,type,Report_Level from Mas_SF_Designation " +
                     " where Division_Code='" + div_code + "'  order by Designation_Short_Name ";

            DB_EReporting db = new DB_EReporting();
            dsDoctor = db.Exec_DataSet(strQry);
            SalesForce sf = new SalesForce();

            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            if (months1 >= 0)
            {
                int iR = 0;
                for (int j = 1; j <= months1 + 1; j++)
                {
                    int iColSpan = 0;
                   
                    //  AddMergedCells(objgridviewrow, objtablecell, 2, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);

                    TableCell objtablecell2 = new TableCell();
                    foreach (DataRow dtRow in dsDoctor.Tables[0].Rows)
                    {
                        int iCnt = 0;
                        iColSpan = ((dsDoctor.Tables[0].Rows.Count)) * 2;
                        AddMergedCells(objgridviewrow2, objtablecell2, 2, dtRow["Designation_Short_Name"].ToString(), "#0097AC", false);
                        //if (iR == 0)
                        //    iLstdes.Add(dtRow["Designation_Short_Name"].ToString());

                        TableCell objtablecell3 = new TableCell();
                        AddMergedCells(objgridviewrow3, objtablecell3, 0, "Count", "#0097AC", false);
                        AddMergedCells(objgridviewrow3, objtablecell3, 0, "Date", "#0097AC", false);
                        
                        iLstVstmnt.Add(cmonth1);
                        iLstVstyr.Add(cyear1);


                    }
                    iR++;
                    iLstVstmnt.Add(cmonth1);
                    iLstVstyr.Add(cyear1);
                    AddMergedCells(objgridviewrow, objtablecell, iColSpan, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }

            }

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);


            objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            objGridView.Controls[0].Controls.AddAt(2, objgridviewrow3);

            //
            #endregion
            //
        }
    }
    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        if ((colspan == 0) && bRowspan)
        {
            objtablecell.RowSpan = 3;
        }
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("border-color", "black");
        objtablecell.Style.Add("color", "white");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }
    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        int slno = 0;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
//
            #region Calculations   
//
            List<int> sDate = new List<int>();
            int iDateList;
            for (int s = 0; s<dtrowdt.Rows.Count; s++)
            {
                if (e.Row.Cells[1].Text == dtrowdt.Rows[s][0].ToString())
                {
                    for (int i = 11, m = 1; i<e.Row.Cells.Count; i++)
                    {
                        e.Row.Cells[i].Text = dtrowdt.Rows[s][m].ToString().Replace("[", "").Replace("]", "");
                        e.Row.Cells[i].Wrap = false;
                        iDateList = 0;
                        sDate.Clear();
                        string[] strSplit = e.Row.Cells[i].Text.Split(',');
                        foreach (string str in strSplit)
                        {
                            if (str != "")
                            {
                                iDateList = Convert.ToInt32(str);
                                sDate.Add(iDateList);
                            }
                        }
                        string sDateList = "";
                    sDate.Sort();
                        foreach (int item in sDate)
                        {
                            sDateList += item.ToString() + ",";
                        }
                        //e.Row.Cells[i].Attributes.Add("align", "center");
                        //iDateList = Convert.ToInt32(e.Row.Cells[i].Text);
                        //sDate.Add(iDateList);
                        //sDate.Sort();
                        e.Row.Cells[i].Text = sDateList;
                        //e.Row.Cells[i].Attributes.Add("align", "center");
                        e.Row.Cells[i].Attributes.Add("style", "color:red;border-color:black;align:center");
                        e.Row.Cells[i - 1].Attributes.Add("align", "center");
                        i++;
                        m++;
                    }
                    break;
                }
            }        
            #endregion
            //
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
           e.Row.Cells[4].Wrap = false;
            e.Row.Cells[5].Wrap = false;
            e.Row.Cells[6].Wrap = false;
            e.Row.Cells[7].Wrap = false;
            e.Row.Cells[8].Wrap = false;
            e.Row.Cells[9].Wrap = false;


        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;

            if (dtrowClr.Rows.Count > 0)
            {
                if (e.Row.Cells[0].Text == dtrowClr.Rows[indx][0].ToString())
                {
                    slno += 1;
                    e.Row.Cells[0].Text = slno.ToString();
                }
            }
        }
    }
   }


