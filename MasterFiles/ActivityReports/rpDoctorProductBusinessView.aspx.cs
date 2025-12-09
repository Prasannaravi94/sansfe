using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Text;
using Bus_EReport;
using System.Net;
using DBase_EReport;
using System.Data.SqlClient;
using System.IO;
using System.Data.Sql;
using ClosedXML;

public partial class MIS_Reports_dcview : System.Web.UI.Page
{
    string sfCode = string.Empty;
    string sfname = string.Empty;
    string divcode = string.Empty;
    decimal iTotLstCount1 = 0;
    decimal iTotLstCount2 = 0;
    int iMonth = -1;
    int iYear = -1;
    DataSet dsDoctor = null;
    string sMode = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string Prod = string.Empty;
    string Prod_Name = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = new DataSet();
    DataSet dsmgrsf = new DataSet();
    DataSet dsDoc = null;
    int fldwrk_total = 0;
    int doctor_total = 0;
    int Chemist_total = 0;
    int Stock_toatal = 0;
    int Stock_calls_Seen_Total = 0;
    int ChemistPOB_total = 0;
    int UnListDoc = 0;
    int doc_met_total = 0;
    int doc_calls_seen_total = 0;
    int CSH_calls_seen_total = 0;
    int Dcr_Sub_days = 0;
    int Dcr_Leave = 0;
    double dblCoverage = 0.00;
    int UnLstdoc_calls_seen_total = 0;
    double dblaverage = 0.00;
    DateTime dtCurrent;
    string tot_fldwrk = string.Empty;
    string ChemistPOB_visit = string.Empty;
    string tot_Sub_days = string.Empty;
    string tot_dr = string.Empty;
    string Chemist_visit = string.Empty;
    string Stock_Visit = string.Empty;
    string tot_Stock_Calls_Seen = string.Empty;
    string tot_Dcr_Leave = string.Empty;
    string UnlistVisit = string.Empty;
    string tot_dcr_dr = string.Empty;
    string tot_doc_met = string.Empty;
    string tot_doc_calls_seen = string.Empty;
    string tot_doc_Unlstcalls_seen = string.Empty;
    string tot_CSH_calls_seen = string.Empty;
    string Monthsub = string.Empty;
    string strSf_Code = string.Empty;
    string MultiSf_Code = string.Empty;
    DataSet dsprd = new DataSet();
    string MultiProd_Code = string.Empty;
    string Multi_Prod = string.Empty;

    string strQry = string.Empty;
    DataSet dsDes = new DataSet();
    DB_EReporting db_ER = new DB_EReporting();
    DataTable dt = new DataTable();
    string basedOn = string.Empty;

    DataTable dtrowClr = new DataTable();
    DB_EReporting db = new DB_EReporting();
    string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
    string sProc_Name = "";


    string sCurrentDate = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        divcode = Session["div_code"].ToString();
        sfCode = Request.QueryString["sfcode"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        TMonth = Request.QueryString["TMonth"].ToString();
        TYear = Request.QueryString["TYear"].ToString();
        sfname = Request.QueryString["sf_name"].ToString();
        basedOn = Request.QueryString["basedOn"].ToString();
        lblRegionName.Text = sfname;

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        string strFMonthName = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        string strTMonthName = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

        lblHead.Text = "Doctor_Productwise_Business_for_" + strFMonthName + "_" + FYear + "_" + "To" + "_" + strTMonthName + "_" + TYear;

        lblIDMonth.Visible = false;
        lblIDYear.Visible = false;
        FillReport();
    }

    #region GrdFixation
    private void FillReport()
    {
        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(FMonth);
        int cyear = Convert.ToInt32(FYear);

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
        //
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();

        SqlConnection con = new SqlConnection(strConn);
        DataSet dsts = new DataSet();

        //sProc_Name = "spDocBusLstDrwise";
        sProc_Name = "spDocBusLstDrwise_Dev";

        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(divcode));
        cmd.Parameters.AddWithValue("@Msf_code", sfCode);
        cmd.Parameters.AddWithValue("@basedOn", basedOn);
        cmd.Parameters.AddWithValue("@MnthTbl", dtMnYr);

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dsts);
        dtrowClr = dsts.Tables[0].Copy();

        dsts.Tables[0].Columns.Remove("Sf_Code");
        dsts.Tables[0].Columns.Remove("sf_type");
        dsts.Tables[0].Columns.Remove("Division_Code");
        dsts.Tables[0].Columns.Remove("des_color");
        dsts.Tables[0].Columns.Remove("Sf_Code1");

        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }


    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        SalesForce sf = new SalesForce();
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();
            HyperLink hlink = new HyperLink();

            #region Merge cells

            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Sl No", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Employee ID", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "FieldForce Name", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Designation", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "HQ", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "LVL1", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "LVL2", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "LVL3", "#0097AC", true);
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "DOJ", "#0097AC", true);



            FMonth = Request.QueryString["FMonth"].ToString();
            FYear = Request.QueryString["FYear"].ToString();
            TMonth = Request.QueryString["TMonth"].ToString();
            TYear = Request.QueryString["TYear"].ToString();


            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);
            //AddMergedCells(objgridviewrow, objtablecell, 0, months1 + 1, "Visit Date", "#0097AC", true);

            ViewState["months"] = months1;
            ViewState["cmonth"] = cmonth1;
            ViewState["cyear"] = cyear1;
            GridViewRow objgridviewrow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);
            GridViewRow objgridviewrow3 = new GridViewRow(3, 0, DataControlRowType.Header, DataControlRowState.Insert);
            SecSale ss = new SecSale();
            TableCell objtablecell2 = new TableCell();
            TableCell objtablecell3 = new TableCell();
            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 1, 0, sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1, "#0097AC", true);
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }
            AddMergedCells(objgridviewrow, objtablecell, 1, 0, "Total", "#0097AC", true);
            //Lastly add the gridrow object to the gridview object at the 0th position
            //Because, the header row position is 0.

            objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
            //objGridView.Controls[0].Controls.AddAt(1, objgridviewrow2);
            #endregion
        }
    }



    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int rowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = rowSpan;
        objtablecell.Font.Size = 8;
        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objtablecell.VerticalAlign = VerticalAlign.Middle;
        objtablecell.Wrap = false;
        objgridviewrow.Cells.Add(objtablecell);
    }



    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            int qty = 0;

            e.Row.Cells[0].Text = (indx + 1).ToString();

            #region Calculations
            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth);
            #endregion
            string a1 = e.Row.Cells[1].Text;
            if (a1 == "ZZZZ")
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                // e.Row.Cells[4].Visible = false;
                e.Row.Cells[4].ColumnSpan = 5;
                e.Row.Cells[4].Text = "Total";
                for (int n = 0; n <= e.Row.Cells.Count - 1; n++)
                {
                    e.Row.Cells[n].HorizontalAlign = HorizontalAlign.Center;
                    e.Row.Cells[n].Height = 20;
                    e.Row.Cells[n].Attributes.Add("style", "font-weight:bold;");
                    e.Row.Cells[n].Style.Add("font-size", "10pt");
                    //e.Row.Cells[n].Style.Add("font-size", "12pt");

                    e.Row.Cells[n].Style.Add("color", "Red");
                    e.Row.Cells[n].Style.Add("border-color", "black");
                }

                int a = 9;
                months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                int cmonth1 = Convert.ToInt32(FMonth);
                int cyear1 = Convert.ToInt32(FYear);
                if (months1 >= 0)
                {
                    for (int j1 = 1; j1 <= months1 + 1; j1++, a++)
                    {
                        if (e.Row.Cells[a].Text != "&nbsp;" && e.Row.Cells[a].Text != "0" && e.Row.Cells[a].Text != "-")
                        {
                            if (e.Row.Cells[a].Text != "&nbsp;" && e.Row.Cells[a].Text != "0" && e.Row.Cells[a].Text != "-")
                            {
                                HyperLink hLink = new HyperLink();
                                hLink.Text = e.Row.Cells[a].Text;
                                hLink.Attributes.Add("class", "btnDrSn");
                                hLink.Attributes.Add("onClick", "callServerButtonEvent('" + cmonth1 + "','" + cyear1 + "')");
                                hLink.ToolTip = "Click here";
                                hLink.Attributes.Add("style", "cursor:pointer");
                                hLink.Font.Underline = true;
                                hLink.ForeColor = System.Drawing.Color.Blue;
                                e.Row.Cells[a].Controls.Add(hLink);
                                e.Row.Cells[a].Attributes.Add("align", "center");

                                //j = j + 1;
                            }
                        }
                        cmonth1 = cmonth1 + 1;
                        if (cmonth1 == 13)
                        {
                            cmonth1 = 1;
                            cyear1 = cyear1 + 1;
                        }
                    }

                    //if (e.Row.Cells[e.Row.Cells.Count - 1].Text != "&nbsp;" && e.Row.Cells[e.Row.Cells.Count - 1].Text != "0" && e.Row.Cells[e.Row.Cells.Count - 1].Text != "-")
                    //{
                    //    if (e.Row.Cells[a].Text != "&nbsp;" && e.Row.Cells[a].Text != "0" && e.Row.Cells[a].Text != "-")
                    //    {
                    //        HyperLink hLink = new HyperLink();
                    //        hLink.Text = e.Row.Cells[e.Row.Cells.Count - 1].Text;
                    //        hLink.Attributes.Add("class", "btnDrSn");
                    //        hLink.Attributes.Add("onClick", "callServerButtonEvent('" + FMonth + "','" + FYear + "','" + TMonth + "','" + TYear + "')");
                    //        hLink.ToolTip = "Click here";
                    //        hLink.Attributes.Add("style", "cursor:pointer");
                    //        hLink.Font.Underline = true;
                    //        hLink.ForeColor = System.Drawing.Color.Blue;
                    //        e.Row.Cells[e.Row.Cells.Count - 1].Controls.Add(hLink);
                    //        e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("align", "center");

                    //        //j = j + 1;
                    //    }
                    //}
                }

            }
            else
            {
                for (int i1 = 0; i1 < e.Row.Cells.Count; i1++)
                {
                    e.Row.Cells[i1].Style.Add("font-size", "8pt");
                    if (i1 >= 9)
                    {
                        if (e.Row.Cells[i1].Text == "&nbsp;" || e.Row.Cells[i1].Text == "0" || e.Row.Cells[i1].Text == "0.00")
                        {
                            e.Row.Cells[i1].Text = "-";
                        }

                        e.Row.Cells[i1].Attributes.Add("align", "center");
                        e.Row.Cells[i1].Style.Add("background-color", "White");
                        e.Row.Cells[i1].Style.Add("color", "black");
                        e.Row.Cells[i1].Style.Add("border-color", "black");
                        //e.Row.Cells[i1].Attributes.Add("style", "font-weight:bold;");
                        e.Row.Cells[i1].Style.Add("font-size", "8pt");
                    }
                }

                int a = 9;
                months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                int cmonth1 = Convert.ToInt32(FMonth);
                int cyear1 = Convert.ToInt32(FYear);
                if (months1 >= 0)
                {
                    for (int j1 = 1; j1 <= months1 + 1; j1++, a++)
                    {
                        if (e.Row.Cells[a].Text != "&nbsp;" && e.Row.Cells[a].Text != "0" && e.Row.Cells[a].Text != "-")
                        {
                            HyperLink hLink = new HyperLink();
                            hLink.Text = e.Row.Cells[a].Text;
                            hLink.Attributes.Add("class", "btnDrSn");
                            hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Convert.ToString(dtrowClr.Rows[indx][3].ToString()) + "', '" + cmonth1 + "', '" + cyear1 + "', '" + cmonth1 + "','" + cyear1 + "','" + basedOn + "' )");
                            hLink.ToolTip = "Click here";
                            hLink.Attributes.Add("style", "cursor:pointer");
                            hLink.Font.Underline = true;
                            hLink.ForeColor = System.Drawing.Color.Blue;
                            e.Row.Cells[a].Controls.Add(hLink);
                            e.Row.Cells[a].Attributes.Add("align", "center");

                            //j = j + 1;
                        }

                        cmonth1 = cmonth1 + 1;
                        if (cmonth1 == 13)
                        {
                            cmonth1 = 1;
                            cyear1 = cyear1 + 1;
                        }
                    }
                }

                if (e.Row.Cells[e.Row.Cells.Count - 1].Text != "&nbsp;" && e.Row.Cells[e.Row.Cells.Count - 1].Text != "0" && e.Row.Cells[e.Row.Cells.Count - 1].Text != "-")
                {
                    HyperLink hLink = new HyperLink();
                    hLink.Text = e.Row.Cells[e.Row.Cells.Count - 1].Text;
                    hLink.Attributes.Add("class", "btnDrSn");
                    hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Convert.ToString(dtrowClr.Rows[indx][3].ToString()) + "', '" + FMonth + "', '" + FYear + "', '" + TMonth + "','" + TYear + "','" + basedOn + "' )");
                    hLink.ToolTip = "Click here";
                    hLink.Attributes.Add("style", "cursor:pointer");
                    hLink.Font.Underline = true;
                    hLink.ForeColor = System.Drawing.Color.Blue;
                    e.Row.Cells[e.Row.Cells.Count - 1].Controls.Add(hLink);
                    e.Row.Cells[e.Row.Cells.Count - 1].Attributes.Add("align", "center");

                    //j = j + 1;
                }
            }
            e.Row.Cells[0].Attributes.Add("align", "center");
            e.Row.Cells[1].Attributes.Add("align", "center");
            e.Row.Cells[3].Attributes.Add("align", "center");
            e.Row.Cells[5].Attributes.Add("align", "center");

            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = true;
            e.Row.Cells[3].Wrap = true;
            e.Row.Cells[4].Wrap = true;
            e.Row.Cells[5].Wrap = true;
        }
    }
    #endregion

    //private void FillSF()
    //{
    //    string sURL = string.Empty;

    //    tbl.Rows.Clear();
    //    doctor_total = 0;

    //    SalesForce sf = new SalesForce();
    //    ListedDR dr = new ListedDR();
    //    if (sfCode.Contains("MR"))
    //    {
    //        strQry = "select sf_code, Sf_Name +' - '+sf_Designation_Short_Name + ' - ' + sf_hq as sf_Name,Sf_HQ,sf_Designation_Short_Name,sf_emp_id from Mas_Salesforce where sf_code='" + sfCode + "'  ";
    //        dsSalesForce = db_ER.Exec_DataSet(strQry);
    //    }
    //    else
    //    {
    //        dsSalesForce = sf.sp_get_Rep_access_HQ_EmpCode(divcode, sfCode);
    //    }
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        TableRow tr_header = new TableRow();
    //        tr_header.BorderStyle = BorderStyle.Solid;
    //        tr_header.BorderWidth = 1;
    //        tr_header.BackColor = System.Drawing.Color.FromName("#0097AC");
    //        tr_header.Style.Add("Color", "White");
    //        tr_header.BorderColor = System.Drawing.Color.Black;

    //        TableCell tc_SNo = new TableCell();
    //        tc_SNo.BorderStyle = BorderStyle.Solid;
    //        tc_SNo.BorderWidth = 1;
    //        tc_SNo.Width = 50;
    //        tc_SNo.RowSpan = 1;
    //        Literal lit_SNo = new Literal();
    //        lit_SNo.Text = "S.No";
    //        tc_SNo.BorderColor = System.Drawing.Color.Black;
    //        tc_SNo.Controls.Add(lit_SNo);
    //        tc_SNo.Attributes.Add("Class", "rptCellBorder");
    //        tr_header.Cells.Add(tc_SNo);

    //        TableCell tc_DR_Code = new TableCell();
    //        tc_DR_Code.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Code.BorderWidth = 1;
    //        tc_DR_Code.Width = 400;
    //        tc_DR_Code.RowSpan = 1;
    //        Literal lit_DR_Code = new Literal();
    //        lit_DR_Code.Text = "<center>SF Code</center>";
    //        tc_DR_Code.Controls.Add(lit_DR_Code);
    //        tc_DR_Code.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Code.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Code.Visible = false;
    //        tr_header.Cells.Add(tc_DR_Code);

    //        TableCell tc_Emp_Code = new TableCell();
    //        tc_Emp_Code.BorderStyle = BorderStyle.Solid;
    //        tc_Emp_Code.BorderWidth = 1;
    //        tc_Emp_Code.Width = 50;
    //        tc_Emp_Code.RowSpan = 1;
    //        Literal lit_Emp_Code = new Literal();
    //        lit_Emp_Code.Text = "<center>Emp Code</center>";
    //        tc_Emp_Code.Controls.Add(lit_Emp_Code);
    //        tc_Emp_Code.Attributes.Add("Class", "rptCellBorder");
    //        tc_Emp_Code.BorderColor = System.Drawing.Color.Black;
    //        tr_header.Cells.Add(tc_Emp_Code);

    //        TableCell tc_DR_Name = new TableCell();
    //        tc_DR_Name.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Name.BorderWidth = 1;
    //        tc_DR_Name.Width = 200;
    //        tc_DR_Name.RowSpan = 1;
    //        Literal lit_DR_Name = new Literal();
    //        lit_DR_Name.Text = "<center>Fieldforce&nbspName / Month</center>";
    //        tc_DR_Name.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Name.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Name.Controls.Add(lit_DR_Name);
    //        tr_header.Cells.Add(tc_DR_Name);


    //        TableCell tc_DR_HQ = new TableCell();
    //        tc_DR_HQ.BorderStyle = BorderStyle.Solid;
    //        tc_DR_HQ.BorderWidth = 1;
    //        tc_DR_HQ.Width = 100;
    //        tc_DR_HQ.RowSpan = 1;
    //        Literal lit_DR_HQ = new Literal();
    //        lit_DR_HQ.Text = "<center>HQ</center>";
    //        tc_DR_HQ.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_HQ.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_HQ.Controls.Add(lit_DR_HQ);
    //        tr_header.Cells.Add(tc_DR_HQ);


    //        TableCell tc_DR_Des = new TableCell();
    //        tc_DR_Des.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Des.BorderWidth = 1;
    //        tc_DR_Des.Width = 80;
    //        tc_DR_Des.RowSpan = 1;
    //        Literal lit_DR_Des = new Literal();
    //        lit_DR_Des.Text = "<center>Designation</center>";
    //        tc_DR_Des.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Des.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Des.Controls.Add(lit_DR_Des);
    //        tr_header.Cells.Add(tc_DR_Des);

    //        int months = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
    //        int cmonth = Convert.ToInt32(FMonth);
    //        int cyear = Convert.ToInt32(FYear);

    //        ViewState["months"] = months;
    //        ViewState["cmonth"] = cmonth;
    //        ViewState["cyear"] = cyear;

    //        SalesForce sal = new SalesForce();

    //        if (months >= 0)
    //        {
    //            for (int j = 1; j <= months + 1; j++)
    //            {
    //                TableCell tc_month = new TableCell();
    //                tc_month.ColumnSpan = 1;
    //                Literal lit_month = new Literal();
    //                Monthsub = sf.getMonthName(cmonth.ToString()) + "-" + cyear;
    //                lit_month.Text = Monthsub.Substring(0, 3) + "-" + cyear;
    //                tc_month.Attributes.Add("Class", "rptCellBorder");
    //                tc_month.BorderStyle = BorderStyle.Solid;
    //                tc_month.BorderWidth = 1;
    //                tc_month.HorizontalAlign = HorizontalAlign.Center;
    //                //tc_month.Width = 200;
    //                tc_month.Controls.Add(lit_month);
    //                tr_header.Cells.Add(tc_month);
    //                cmonth = cmonth + 1;
    //                if (cmonth == 13)
    //                {
    //                    cmonth = 1;
    //                    cyear = cyear + 1;
    //                }
    //            }
    //        }

    //        TableCell tc_DR_Des1 = new TableCell();
    //        tc_DR_Des1.BorderStyle = BorderStyle.Solid;
    //        tc_DR_Des1.BorderWidth = 1;
    //        tc_DR_Des1.Width = 80;
    //        tc_DR_Des1.RowSpan = 1;
    //        Literal lit_DR_Des1 = new Literal();
    //        lit_DR_Des1.Text = "<center>Total</center>";
    //        tc_DR_Des1.BorderColor = System.Drawing.Color.Black;
    //        tc_DR_Des1.Attributes.Add("Class", "rptCellBorder");
    //        tc_DR_Des1.Controls.Add(lit_DR_Des1);
    //        tr_header.Cells.Add(tc_DR_Des1);
    //        tbl.Rows.Add(tr_header);
    //        //Sub Header
    //        months = Convert.ToInt16(ViewState["months"].ToString());
    //        cmonth = Convert.ToInt16(ViewState["cmonth"].ToString());
    //        cyear = Convert.ToInt16(ViewState["cyear"].ToString());

    //        if (dsSalesForce.Tables[0].Rows.Count > 0)
    //            ViewState["dsSalesForce"] = dsSalesForce;

    //        int iCount = 0;
    //        decimal iTotLstCount = 0;
    //        dsSalesForce = (DataSet)ViewState["dsSalesForce"];

    //        foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
    //        {
    //            TableRow tr_det = new TableRow();
    //            iCount += 1;
    //            strSf_Code += "'" + drFF["sf_code"].ToString() + "'" + ",";

    //            //S.No
    //            TableCell tc_det_SNo = new TableCell();
    //            Literal lit_det_SNo = new Literal();
    //            lit_det_SNo.Text = "<center>" + iCount.ToString() + "</center>";
    //            tc_det_SNo.BorderStyle = BorderStyle.Solid;
    //            tc_det_SNo.BorderWidth = 1;
    //            tc_det_SNo.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_SNo.Controls.Add(lit_det_SNo);
    //            tr_det.Cells.Add(tc_det_SNo);
    //            tr_det.BackColor = System.Drawing.Color.White;

    //            //SF_code
    //            TableCell tc_det_usr = new TableCell();
    //            Literal lit_det_usr = new Literal();
    //            lit_det_usr.Text = "&nbsp;" + drFF["Sf_Code"].ToString();
    //            tc_det_usr.BorderStyle = BorderStyle.Solid;
    //            tc_det_usr.BorderWidth = 1;
    //            tc_det_usr.Visible = false;
    //            tc_det_usr.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_usr.Controls.Add(lit_det_usr);
    //            tr_det.Cells.Add(tc_det_usr);


    //            //sf_emp_id
    //            TableCell tc_det_Emp = new TableCell();
    //            Literal lit_det_Emp = new Literal();
    //            lit_det_Emp.Text = "&nbsp;" + drFF["sf_emp_id"].ToString();
    //            tc_det_Emp.BorderStyle = BorderStyle.Solid;
    //            tc_det_Emp.BorderWidth = 1;
    //            tc_det_Emp.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_Emp.Controls.Add(lit_det_Emp);
    //            tr_det.Cells.Add(tc_det_Emp);

    //            //SF Name
    //            TableCell tc_det_FF = new TableCell();
    //            Literal lit_det_FF = new Literal();
    //            lit_det_FF.Text = "&nbsp;" + drFF["sf_name"].ToString();
    //            tc_det_FF.BorderStyle = BorderStyle.Solid;
    //            tc_det_FF.BorderWidth = 1;
    //            tc_det_FF.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_FF.Controls.Add(lit_det_FF);
    //            tr_det.Cells.Add(tc_det_FF);

    //            //hq
    //            TableCell tc_det_hq = new TableCell();
    //            Literal lit_det_hq = new Literal();
    //            lit_det_hq.Text = "&nbsp;" + drFF["sf_hq"].ToString();
    //            tc_det_hq.BorderStyle = BorderStyle.Solid;
    //            tc_det_hq.BorderWidth = 1;
    //            tc_det_hq.Attributes.Add("Class", "rptCellBorder");
    //            tc_det_hq.Controls.Add(lit_det_hq);
    //            tr_det.Cells.Add(tc_det_hq);

    //            //SF Designation Short Name
    //            TableCell tc_det_Designation = new TableCell();
    //            Literal lit_det_Designation = new Literal();
    //            lit_det_Designation.Text = "&nbsp;" + drFF["sf_Designation_Short_Name"].ToString();
    //            tc_det_Designation.BorderStyle = BorderStyle.Solid;
    //            tc_det_Designation.BorderWidth = 1;
    //            tc_det_Designation.Controls.Add(lit_det_Designation);
    //            tc_det_Designation.Attributes.Add("Class", "rptCellBorder");
    //            tr_det.Cells.Add(tc_det_Designation);

    //            months = Convert.ToInt16(ViewState["months"].ToString());
    //            cmonth = Convert.ToInt16(ViewState["cmonth"].ToString());
    //            cyear = Convert.ToInt16(ViewState["cyear"].ToString());


    //            if (months >= 0)
    //            {
    //                for (int j = 1; j <= months + 1; j++)
    //                {
    //                    if (cmonth == 12)
    //                    {
    //                        sCurrentDate = "01-01-" + (cyear + 1);
    //                    }
    //                    else
    //                    {
    //                        sCurrentDate = (cmonth + 1) + "-01-" + cyear;
    //                    }
    //                    dtCurrent = Convert.ToDateTime(sCurrentDate);

    //                    dsDoc = dr.rpListedDrBus_value(drFF["sf_code"].ToString(), divcode, cmonth, cyear, basedOn);

    //                    if (dsDoc.Tables[0].Rows.Count > 0)
    //                        tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //                    TableCell tc_lst_month = new TableCell();
    //                    HyperLink hyp_lst_month = new HyperLink();

    //                    if (tot_dr != "0" && tot_dr != "")
    //                    {
    //                        hyp_lst_month.Text = Convert.ToDecimal(tot_dr).ToString("0.00");
    //                        if (tot_dr != "")
    //                        {
    //                            iTotLstCount1 += decimal.Parse(tot_dr);
    //                            iTotLstCount2 += decimal.Parse(tot_dr);
    //                        }
    //                        hyp_lst_month.Attributes.Add("href", "javascript:showModalPopUp('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + " - " + drFF["sf_Designation_Short_Name"] + " - " + drFF["sf_hq"] + "', '" + cmonth + "', '" + cyear + "', '" + cmonth + "', '" + cyear + "','" + basedOn + "')");
    //                        hyp_lst_month.NavigateUrl = "#";
    //                    }
    //                    else
    //                    {
    //                        hyp_lst_month.Text = "";
    //                    }

    //                    tc_lst_month.BorderStyle = BorderStyle.Solid;
    //                    tc_lst_month.BorderWidth = 1;
    //                    tc_lst_month.BackColor = System.Drawing.Color.White;
    //                    tc_lst_month.Width = 200;
    //                    tc_lst_month.HorizontalAlign = HorizontalAlign.Center;
    //                    tc_lst_month.VerticalAlign = VerticalAlign.Middle;
    //                    tc_lst_month.Controls.Add(hyp_lst_month);
    //                    tc_lst_month.Attributes.Add("Class", "rptCellBorder");
    //                    tr_det.Cells.Add(tc_lst_month);

    //                    tot_dr = "0";

    //                    cmonth = cmonth + 1;
    //                    if (cmonth == 13)
    //                    {
    //                        cmonth = 1;
    //                        cyear = cyear + 1;
    //                    }
    //                }
    //                if (iTotLstCount1 != 0)
    //                {
    //                    TableCell tc_tot_month12 = new TableCell();
    //                    HyperLink hyp_lst_month12 = new HyperLink();
    //                    tc_tot_month12.BorderStyle = BorderStyle.Solid;
    //                    tc_tot_month12.BorderWidth = 1;
    //                    tc_tot_month12.BackColor = System.Drawing.Color.White;
    //                    tc_tot_month12.Width = 200;
    //                    tc_tot_month12.Style.Add("font-family", "Calibri");
    //                    hyp_lst_month12.Text = Convert.ToString(iTotLstCount1.ToString("0.00"));
    //                    tc_tot_month12.HorizontalAlign = HorizontalAlign.Center;
    //                    tc_tot_month12.VerticalAlign = VerticalAlign.Middle;
    //                    tc_tot_month12.Controls.Add(hyp_lst_month12);
    //                    tc_tot_month12.Attributes.Add("style", "font-weight:bold;");
    //                    tc_tot_month12.Attributes.Add("Class", "rptCellBorder");
    //                    hyp_lst_month12.Attributes.Add("href", "javascript:showModalPopUp('" + drFF["sf_code"].ToString() + "', '" + drFF["sf_name"] + " - " + drFF["sf_Designation_Short_Name"] + " - " + drFF["sf_hq"] + "', '" + FMonth + "', '" + FYear + "', '" + TMonth + "', '" + TYear + "','" + basedOn + "')");
    //                    hyp_lst_month12.NavigateUrl = "#";
    //                    tc_tot_month12.Controls.Add(hyp_lst_month12);
    //                    tr_det.Cells.Add(tc_tot_month12);
    //                }
    //                else
    //                {
    //                    TableCell tc_tot_month12 = new TableCell();
    //                    HyperLink hyp_lst_month12 = new HyperLink();
    //                    tc_tot_month12.BorderStyle = BorderStyle.Solid;
    //                    tc_tot_month12.BorderWidth = 1;
    //                    tc_tot_month12.BackColor = System.Drawing.Color.White;
    //                    tc_tot_month12.Width = 200;
    //                    tc_tot_month12.Style.Add("font-family", "Calibri");
    //                    hyp_lst_month12.Text = "";
    //                    tc_tot_month12.HorizontalAlign = HorizontalAlign.Center;
    //                    tc_tot_month12.VerticalAlign = VerticalAlign.Middle;
    //                    tc_tot_month12.Controls.Add(hyp_lst_month12);
    //                    tc_tot_month12.Attributes.Add("style", "font-weight:bold;");
    //                    tc_tot_month12.Attributes.Add("Class", "rptCellBorder");
    //                    tr_det.Cells.Add(tc_tot_month12);
    //                }
    //                iTotLstCount1 = 0;
    //            }

    //            tbl.Rows.Add(tr_det);

    //        }
    //        TableRow tr_total = new TableRow();

    //        TableCell tc_Count_Total = new TableCell();
    //        tc_Count_Total.BorderStyle = BorderStyle.Solid;
    //        tc_Count_Total.BorderWidth = 1;

    //        Literal lit_Count_Total = new Literal();
    //        lit_Count_Total.Text = "<center>Total</center>";
    //        tc_Count_Total.Attributes.Add("style", "color:Red;font-weight:bold;");
    //        tc_Count_Total.Controls.Add(lit_Count_Total);
    //        tc_Count_Total.Font.Bold.ToString();
    //        tc_Count_Total.BackColor = System.Drawing.Color.White;
    //        tc_Count_Total.Attributes.Add("Class", "tbldetail_main");
    //        tc_Count_Total.ColumnSpan = 5;
    //        tc_Count_Total.Style.Add("text-align", "left");
    //        tc_Count_Total.Style.Add("font-family", "Calibri");
    //        tc_Count_Total.Attributes.Add("Class", "rptCellBorder");
    //        tc_Count_Total.Style.Add("font-size", "10pt");
    //        tr_total.Cells.Add(tc_Count_Total);


    //        Session["Sf_Code_multiple"] = strSf_Code.Remove(strSf_Code.Length - 1);

    //        months = Convert.ToInt16(ViewState["months"].ToString());
    //        cmonth = Convert.ToInt16(ViewState["cmonth"].ToString());
    //        cyear = Convert.ToInt16(ViewState["cyear"].ToString());

    //        if (months >= 0)
    //        {
    //            for (int j = 1; j <= months + 1; j++)
    //            {
    //                if (cmonth == 12)
    //                {
    //                    sCurrentDate = "01-01-" + (cyear + 1);
    //                }
    //                else
    //                {
    //                    sCurrentDate = (cmonth + 1) + "-01-" + cyear;
    //                }

    //                dtCurrent = Convert.ToDateTime(sCurrentDate);

    //                TableCell tc_tot_month = new TableCell();
    //                HyperLink hyp_month = new HyperLink();

    //                foreach (DataRow drFF in dsSalesForce.Tables[0].Rows)
    //                {
    //                    dsDoc = dr.rpListedDrBus_value(drFF["sf_code"].ToString(), divcode, cmonth, cyear, basedOn);
    //                    if (dsDoc.Tables[0].Rows.Count > 0)
    //                        tot_dr = dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

    //                    if (tot_dr != "")
    //                    {
    //                        iTotLstCount += decimal.Parse(tot_dr);

    //                        hyp_month.Text = iTotLstCount.ToString("0.00");
    //                    }
    //                }

    //                tc_tot_month.BorderStyle = BorderStyle.Solid;
    //                tc_tot_month.BorderWidth = 1;
    //                tc_tot_month.BackColor = System.Drawing.Color.White;
    //                tc_tot_month.Width = 200;
    //                tc_tot_month.Style.Add("font-family", "Calibri");
    //                tc_tot_month.Style.Add("font-size", "10pt");
    //                tc_tot_month.HorizontalAlign = HorizontalAlign.Center;
    //                tc_tot_month.VerticalAlign = VerticalAlign.Middle;
    //                tc_tot_month.Controls.Add(hyp_month);                   
    //                tc_tot_month.Attributes.Add("style", "font-weight:bold;");
    //                tc_tot_month.Attributes.Add("Class", "rptCellBorder");


    //                //hyp_month.Click += new System.EventHandler(btnExcel_Click);


    //                //hyp_month.Attributes.Add("onclick", "btnExcel_Click");
    //                //hyp_month.Attributes.Add("href", "onclick:btnExcel_Click");
    //                //hyp_month.Attributes.Add("href", "javascript:showModalPopUp('" + FMonth + "', '" + FYear + "', '" + TMonth + "', '" + TYear + "','" + basedOn + "')");
    //                //hyp_month.NavigateUrl = "http://google.com";
    //                hyp_month.Attributes.Add("onClick", "callServerButtonEvent('" + cmonth + "','" + cyear + "')"); 
    //                hyp_month.NavigateUrl = "#";

    //                tr_total.Cells.Add(tc_tot_month);
    //                iTotLstCount = 0;                    

    //                cmonth = cmonth + 1;
    //                if (cmonth == 13)
    //                {
    //                    cmonth = 1;
    //                    cyear = cyear + 1;
    //                }
    //            }
    //            TableCell tc_tot_monthq = new TableCell();
    //            HyperLink hyp_monthq = new HyperLink();
    //            hyp_monthq.Text = iTotLstCount2.ToString("0.00");
    //            tc_tot_monthq.BorderStyle = BorderStyle.Solid;
    //            tc_tot_monthq.BorderWidth = 1;
    //            tc_tot_monthq.BackColor = System.Drawing.Color.White;
    //            tc_tot_monthq.Width = 200;
    //            tc_tot_monthq.Style.Add("font-family", "Calibri");
    //            tc_tot_monthq.Style.Add("font-size", "10pt");
    //            tc_tot_monthq.HorizontalAlign = HorizontalAlign.Center;
    //            tc_tot_monthq.VerticalAlign = VerticalAlign.Middle;
    //            //tc_tot_monthq.Attributes.Add("href", "");
    //            tc_tot_monthq.Controls.Add(hyp_monthq);
    //            tc_tot_monthq.Attributes.Add("style", "font-weight:bold;");
    //            tc_tot_monthq.Attributes.Add("Class", "rptCellBorder");
    //            tr_total.Cells.Add(tc_tot_monthq);
    //        }

    //        tbl.Rows.Add(tr_total);
    //    }
    //}
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }
    public static void PrintWebControl(Control ControlToPrint)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ControlToPrint is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage);
            ((WebControl)ControlToPrint).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ControlToPrint);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=" + lblHead.Text + ".xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        form1.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {

    }


    //RP 
    protected void btnExcelGrid_Click(object sender, EventArgs e)
    {
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        //SqlCommand cmd = new SqlCommand("spDocBusLstDrwise_Excel", con);
        SqlCommand cmd = new SqlCommand("spDocBusLstDrwise_Excel_Dev", con);//productwise
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@basedOn", basedOn);
        cmd.Parameters.AddWithValue("@div_code", divcode);
        cmd.Parameters.AddWithValue("@Sf_Code", sfCode);
        cmd.Parameters.AddWithValue("@FMonth", Convert.ToInt32(lblMonthExc.Text));
        cmd.Parameters.AddWithValue("@FYear", Convert.ToInt32(lblYearExc.Text));
        //cmd.Parameters.AddWithValue("@dtdes", dtSpec);

        cmd.CommandTimeout = 8000;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        SalesForce sf = new SalesForce();
        da.Fill(ds);
        ds.Tables[0].Columns.Remove("listeddrcode");
        ds.Tables[0].Columns.Remove("Product_Code");
        ds.Tables[0].Columns.Remove("Trans_Month");
        ds.Tables[0].Columns.Remove("Trans_Year");
       // ds.Tables[0].Columns.Remove("Product_Sale_Unit");
        //ds.Tables[0].Columns.Remove("listeddrcode1");

        dt = ds.Tables[0];


        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
        wbook.Worksheets.Add(dt, "tab1");
        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Doctor Bussiness View.xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }
        httpResponse.End();
    }
    //RP 
}