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
using System.Net;
using System.Drawing;
using DBase_EReport;
using System.Data;
using System.Data.SqlClient;

public partial class MasterFiles_AnalysisReports_Rpt_Coaching_Master_Creation_Status : System.Web.UI.Page
{
    DataSet dsDoctor = null;
    DataSet dsDoctor_mode = null;
    DataSet dsMailCompose = null;
    string sMode = string.Empty;
    string sf_code = string.Empty;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string div_code = string.Empty;
    string sReturn = string.Empty;
    string sDay = string.Empty;
    string sCnt = string.Empty;
    string vMode = string.Empty;
    DataSet dsSalesForce = null;
    DataSet dsDocMet = null;
    DataSet dsCov = null;
    string strmode = string.Empty;
    string strFieledForceName = string.Empty;
    string sCurrentDate = string.Empty;
    DataSet dsFF = new DataSet();
    DataSet dsdoc = new DataSet();
    DataSet dsUndoc = new DataSet();
    DataSet dsFw = new DataSet();
    DataSet dsField = new DataSet();
    DataSet dsNoFW = new DataSet();
    DataSet dsleave = new DataSet();
    DataSet dsCall = new DataSet();
    DataSet dsworkday = new DataSet();
    DataSet dsJwMet = new DataSet();
    DataSet dsJwSeen = new DataSet();
    DataSet dsdocseen = new DataSet();
    SalesForce dcrdoc = new SalesForce();
    List<int> iLstVstCnt = new List<int>();
    DataSet dschem = new DataSet();
    DataTable dtrowClr = new System.Data.DataTable();
    int imissed_dr = 0;
    string Mode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Request.QueryString["div_code"].ToString().Trim(',');
        //sMode = Request.QueryString["cMode"].ToString();
        sf_code = Request.QueryString["sf_code"].ToString();
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["Fyear"].ToString();
        //Mode = Request.QueryString["Mode"].ToString();


        strFieledForceName = Request.QueryString["sf_name"].ToString();
        SalesForce sf = new SalesForce();
        string strFrmMonth = sf.getMonthName(FMonth);
        //string strToMonth = sf.getMonthName(TMonth);
        lblHead.Text = "Coaching - " + strFrmMonth + " " + FYear;
        LblForceName.Text = "Field Force Name : " + strFieledForceName;

        // txtsub.Text = "Coverage Analysis - " + strFrmMonth + " " + FYear;
        if (!Page.IsPostBack)
        {
            FillReport();
        }
    }
    private void FillReport()
    {
        SalesForce sf = new SalesForce();
        DCR dcc = new DCR();
        DB_EReporting db = new DB_EReporting();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        string sProc_Name = "";


        sProc_Name = "sp_DCR_Coaching_Status";
            //sProc_Name = "sp_DCR_Activity_Status";
        


        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", Convert.ToInt32(div_code));
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(FMonth));
        cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(FYear));

        cmd.CommandTimeout = 600;
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dsts = new DataSet();
        da.Fill(dsts);
        con.Close();
        dtrowClr = dsts.Tables[0].Copy();
        dsts.Tables[0].Columns.Remove("Sf_Code");
        dsts.Tables[0].Columns.Remove("clr");
        dsts.Tables[0].Columns.Remove("0");
        dsts.Tables[0].Columns.Remove("Sf_Code1");


        GrdFixation.DataSource = dsts;
        GrdFixation.DataBind();
    }

    protected void GrdFixation_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int k = e.Row.Cells.Count - 5;
            //
            #region Calculations
            int Act = 0;
            int Act_Mode = 1;
            for (int i = 6, j = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "0" || e.Row.Cells[i].Text == "" || e.Row.Cells[i].Text == "-" || e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "-";
                    e.Row.Cells[i].Attributes.Add("style", "color:black;font-weight:normal;");
                }
                e.Row.Cells[i].Attributes.Add("align", "center");

                    if (e.Row.Cells[i].Text != "&nbsp;" && e.Row.Cells[i].Text != "0" && e.Row.Cells[i].Text != "-")
                    {
                        string Act_SlNo = dsDoctor.Tables[0].Rows[Act].ItemArray.GetValue(0).ToString();
                        string Act_Name = dsDoctor.Tables[0].Rows[Act].ItemArray.GetValue(1).ToString();
                        HyperLink hLink = new HyperLink();
                        hLink.Text = e.Row.Cells[i].Text;
                        hLink.Attributes.Add("class", "btnDrSn");
                        hLink.Attributes.Add("onclick", "javascript:showModalPopUp('" + Convert.ToString(dtrowClr.Rows[indx][1].ToString()) + "', '" + Request.QueryString["FMonth"].ToString() + "', '" + Request.QueryString["Fyear"].ToString() + "', '" + Act_SlNo + "', '" + Act_Name + "', '" + Convert.ToString(dtrowClr.Rows[indx][2].ToString()) + "','" + "0" + "','" + div_code + "')");
                        hLink.ToolTip = "Click here";
                        hLink.Attributes.Add("style", "cursor:pointer");
                        hLink.Font.Underline = true;
                        hLink.ForeColor = System.Drawing.Color.Blue;
                        e.Row.Cells[i].Controls.Add(hLink);
                        e.Row.Cells[i].Attributes.Add("align", "center");
                        //j = j + 1;
                    }
                    Act = Act + 1;
            }
            try
            {
                int j = Convert.ToInt32(e.Row.Cells[0].Text) - 1;
                e.Row.Attributes.Add("style", "background-color:" + "#" + Convert.ToString(dtrowClr.Rows[j][7].ToString()));
            }
            catch
            {
                e.Row.Attributes.Add("style", "background-color:" + "#FFFFFF");
            }

            #endregion
            //
            e.Row.Cells[1].Wrap = false;
            e.Row.Cells[2].Wrap = false;
            e.Row.Cells[3].Wrap = false;
            e.Row.Cells[4].Wrap = false;
            e.Row.Cells[5].Wrap = false;
        }
    }
    protected void GrdFixation_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Creating a gridview object            
            GridView objGridView = (GridView)sender;

            //Creating a gridview row object
            GridViewRow objgridviewrow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);

            //Creating a table cell object
            TableCell objtablecell = new TableCell();

            GridViewRow objgridviewrow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell1 = new TableCell();

            GridViewRow objgridviewrow2 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell objtablecell2 = new TableCell();

            DB_EReporting db = new DB_EReporting();
            string strQry = "";
            string strQry1 = "";

            strQry = " select Distinct Activity_sl_no,Activity_Name from coaching_activity_master where division_code='" + div_code + "' and Activity_flag=0 order  by Activity_sl_no ";

            dsDoctor = db.Exec_DataSet(strQry);

            strQry1 = "select Distinct cast((Activity_sl_no)as varchar(20))Activity_SlNo,Activity_Name  from coaching_activity_master a, " +
                " (select 1 as Activity_For,'D' as Activity_ForMode union All select 2,'C' union All select 3,'S' union All select 4 ,'UL' union All select 5 ,'H' union All select 6 ,'CIP') b " +
                " where Division_Code='" + div_code + "' and Activity_flag=0 and charindex(','+cast(b.Activity_For as varchar)+',',','+ a.Activity_For) >0 order by Activity_SlNo";
            dsDoctor_mode = db.Exec_DataSet(strQry1);

            #region Merge cells
        
                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "S.No", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "FieldForce Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Designation Name", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "HQ", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "Emp.Code", "#0097AC", true);
                AddMergedCells(objgridviewrow, objtablecell, 2, 0, "DOJ", "#0097AC", true);

                if (dsDoctor.Tables[0].Rows.Count > 0)
                {
                    AddMergedCells(objgridviewrow, objtablecell, 0, (dsDoctor.Tables[0].Rows.Count), "Coaching Name", "#0097AC", true);
                }
                foreach (DataRow dtRow in dsDoctor.Tables[0].Rows)
                {
                    AddMergedCells(objgridviewrow1, objtablecell1, 0, 0, dtRow["Activity_Name"].ToString(), "#0097AC", true);
                }

                objGridView.Controls[0].Controls.AddAt(0, objgridviewrow);
                objGridView.Controls[0].Controls.AddAt(1, objgridviewrow1);
            
          

            #endregion
        }
    }


    protected void AddMergedCells(GridViewRow objgridviewrow, TableCell objtablecell, int RowSpan, int colspan, string celltext, string backcolor, bool bRowspan)
    {
        objtablecell = new TableCell();
        objtablecell.Text = celltext;
        objtablecell.ColumnSpan = colspan;
        objtablecell.RowSpan = RowSpan;

        objtablecell.Style.Add("background-color", backcolor);
        objtablecell.Style.Add("color", "white");
        objtablecell.Style.Add("border-color", "black");
        objtablecell.HorizontalAlign = HorizontalAlign.Center;
        objgridviewrow.Cells.Add(objtablecell);
    }
}