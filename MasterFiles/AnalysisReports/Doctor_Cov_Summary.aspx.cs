using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;
using System.Drawing.Imaging;
using Bus_EReport;
using System.Data.SqlClient;
using DBase_EReport;
using ClosedXML;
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
public partial class MasterFiles_AnalysisReports_Doctor_Cov_Summary : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    DataTable dt = new DataTable();
    string strQry = string.Empty;
    DataSet dsDoctor = new DataSet();
    DataSet dsDes = new DataSet();
    int search = 0;
    DataSet dsListedDR = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            FillClass();
            FillSpl();

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

                //FillColor();
                FillMRManagers();
                BindDate();
            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                FillMRManagers2();
                BindDate();

                ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
                ddlFieldForce.Enabled = false;
                txtNew.Enabled = false;
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;


                FillMRManagers();
                BindDate();
            }
            ddlDesig.Load += new EventHandler(ddlFieldForce_SelectedIndexChanged);
        }
        else
        {
            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }
            else if (Session["sf_type"].ToString() == "1")
            {
                div_code = Session["div_code"].ToString();
                sf_code = Session["sf_code"].ToString();
                UserControl_MR_Menu c1 =
               (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;


            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;

            }
        }
        FillColor();

    }
    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        //  dsSalesForce = sf.UserList_Hierarchy(div_code, sf_code);
        DataSet dsmgrsf = new DataSet();
        SalesForce ds = new SalesForce();

        DataSet DsAudit = ds.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {

            dsSalesForce = sf.UserList_Hierarchy(div_code, sf_code);
        }
        else
        {

            // Fetch Managers Audit Team
            DataTable dt = ds.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsSalesForce = dsmgrsf;
        }
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            //dsSalesForce.Tables[0].Rows[1].Delete();
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "des_color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsSalesForce;
            ddlSF.DataBind();

        }

        FillColor();
    }
    private void FillColor()
    {
        int j = 0;


        foreach (System.Web.UI.WebControls.ListItem ColorItems in ddlSF.Items)
        {
            string bcolor = "#" + ColorItems.Text;
            ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
            j = j + 1;

        }
    }

    private void BindDate()
    {
        TourPlan tp = new TourPlan();
        DataSet dsTP = new DataSet();

        dsTP = tp.Get_TP_Edit_Year(div_code);
        if (dsTP.Tables[0].Rows.Count > 0)
        {
            for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
            {
                ddlFrmYear.Items.Add(k.ToString());

            }

            ddlFrmYear.Text = DateTime.Now.Year.ToString();

            ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        FillDetails(div_code, ddlFieldForce.SelectedValue.Trim(), ddlFrmMonth.SelectedValue.Trim(), ddlFrmYear.SelectedValue, ddlDesig.SelectedValue.Trim());
        AuditReport();
    }

    #region Audit Report for Doctor coverage summary
    private void AuditReport()
    {
        string Monthdata = string.Empty;
        string Yeardata = string.Empty;
        string toName = string.Empty;
        string HeadingName = "Doctor Coverage Summary";
        toName = ddlFieldForce.SelectedItem.ToString();

        UserLogin astp = new UserLogin();
        int iRet = astp.Audit_Report_Details(Session["sf_code"].ToString(), Session["sf_name"].ToString(),
        Session["div_code"].ToString(), Session["div_name"].ToString(), Request.ServerVariables["REMOTE_ADDR"].ToString(),
        ddlFieldForce.SelectedValue.ToString(), toName, ddlFrmMonth.SelectedItem.ToString(),
        ddlFrmYear.SelectedItem.ToString(), Monthdata, Yeardata, HeadingName);
    }
    #endregion

    private void FillDetails(string div_code, string sf_code, string cMnth, string cYr, string desig)
    {
        SalesForce sf = new SalesForce();
        DB_EReporting db = new DB_EReporting();
        string cDate = (Convert.ToInt32(cMnth) + 1).ToString() + "-01-" + cYr;
        if (cMnth == "12")
        {
            cDate = "01-01-" + (Convert.ToInt32(cYr) + 1).ToString();
        }
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        //
        string sProc_Name = "";
        //if (sMode == "1")
        //{
        //    sProc_Name = "visit_details_Dr_Wise_Cat";
        //    GrdDoctor.HeaderStyle.BackColor = System.Drawing.Color.Pink;
        //}
        //else if (sMode == "2")
        //{
        //    sProc_Name = "visit_details_Dr_Wise_Spclty";
        //    GrdDoctor.HeaderStyle.BackColor = System.Drawing.Color.LightSkyBlue;
        //}
        //else if (sMode == "3")
        //{
        //    sProc_Name = "visit_details_Dr_Wise_Cls";

        //}
        if (ddlall.SelectedValue.Trim() == "0")
        {

            sProc_Name = "Doctor_Cov_Summary_Spec_Cls";

        }
        else
        {
            sProc_Name = "Doctor_Cov_Summary_MGR_Spec_Cls";
        }

        //
        SqlCommand cmd = new SqlCommand(sProc_Name, con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Div_Code", div_code);
        cmd.Parameters.AddWithValue("@Msf_code", sf_code);
        cmd.Parameters.AddWithValue("@cMnth", Convert.ToInt32(cMnth));
        cmd.Parameters.AddWithValue("@cYrs", Convert.ToInt32(cYr));
        cmd.Parameters.AddWithValue("@desig", desig);
        if (ddlall.SelectedValue != "0")
        {
            cmd.Parameters.AddWithValue("@mgr", ddlall.SelectedValue.Trim());
        }


        cmd.Parameters.AddWithValue("@spec", ddlDocSpec.SelectedItem.Text.Trim());
        cmd.Parameters.AddWithValue("@cat", ddlDocCat.SelectedItem.Text.Trim());

        cmd.CommandTimeout = 250;
        //
        DataSet dsts = new DataSet();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dsts);
        con.Close();

        //
        grdDoctor.DataSource = dsts;
        grdDoctor.DataBind();
    }
    protected void grdDocSpe_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDoctor.PageIndex = e.NewPageIndex;
        FillDetails(div_code, sf_code, ddlFrmMonth.SelectedValue.Trim(), ddlFrmYear.SelectedValue, ddlDesig.SelectedValue.Trim());
    }
    private void FillAllSF()
    {

        SalesForce sf = new SalesForce();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("EXEC ViewDetails_DrsTmp_Desig " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + ddlDesig.SelectedValue.Trim() + "'", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt2 = new DataTable();
        da.Fill(dt2);
        con.Close();

        ddlall.DataTextField = "Sf_Name";
        ddlall.DataValueField = "Sf_Code";
        ddlall.DataSource = dt2;
        ddlall.DataBind();
        ddlall.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--ALL--", "0"));
    }
    protected void ddlDesig_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillAllSF();
    }

    protected void ddlFieldForce_SelectedIndexChanged(object sender, EventArgs e)
    {
        SalesForce sf = new SalesForce();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand("EXEC ViewDetails_DrsTmpDr " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "'", con);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();

        var dataVal = dt.AsEnumerable().Select(row => new { Desg = row.Field<string>("sf_Designation_Short_Name"), }).Distinct().OrderBy(x => x.Desg);

        ddlDesig.DataTextField = "Desg";
        ddlDesig.DataValueField = "Desg";
        ddlDesig.DataSource = dataVal;
        ddlDesig.DataBind();
        foreach (System.Web.UI.WebControls.ListItem item in ddlDesig.Items)
        {
            if (item.Text.ToLower() == "admin")
            {
                ddlDesig.Items.Remove(item);
                break;
            }
        }
        FillColor();
        if (ddlDesig.Items.Count == 0)
        {
            btnSubmit.Visible = false;
            lnkbtn.Visible = false;
        }
        else
        {
            btnSubmit.Visible = true;
            lnkbtn.Visible = true;
            FillAllSF();
        }

    }
    private void FillSpl()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Speciality_doc(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlDocSpec.DataTextField = "Doc_Special_SName";
            ddlDocSpec.DataValueField = "Doc_Special_Code";
            ddlDocSpec.DataSource = dsListedDR;
            ddlDocSpec.DataBind();
            ddlDocSpec.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--ALL--", "0"));

        }

    }

    private void FillClass()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Category_doc(div_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlDocCat.DataTextField = "Doc_Cat_SName";
            ddlDocCat.DataValueField = "Doc_Cat_Code";
            ddlDocCat.DataSource = dsListedDR;
            ddlDocCat.DataBind();
            ddlDocCat.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--ALL--", "0"));
        }

    }
    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int indx = e.Row.RowIndex;
            int approved = 0;
            int vf = 0;
            int idle = 0;
            int one = 0;
            int two = 0;
            int three = 0;
            int four = 0;
            int five = 0;
            int calls = 0;
            //for (int l = 1, j = 0; l < e.Row.Cells.Count - 1; l++)
            //{


            //    double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);


            //    applied += appl;
            //    //  approved = approved + appr;


            //    j++;
            //}
            vf = (e.Row.Cells[8].Text == "") || (e.Row.Cells[8].Text == "&nbsp;") || (e.Row.Cells[8].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[8].Text);
            idle = (e.Row.Cells[9].Text == "") || (e.Row.Cells[9].Text == "&nbsp;") || (e.Row.Cells[9].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[9].Text);

            one = (e.Row.Cells[10].Text == "") || (e.Row.Cells[10].Text == "&nbsp;") || (e.Row.Cells[10].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[10].Text);
            two = (e.Row.Cells[11].Text == "") || (e.Row.Cells[11].Text == "&nbsp;") || (e.Row.Cells[11].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[11].Text);
            three = (e.Row.Cells[12].Text == "") || (e.Row.Cells[12].Text == "&nbsp;") || (e.Row.Cells[12].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[12].Text);
            four = (e.Row.Cells[13].Text == "") || (e.Row.Cells[13].Text == "&nbsp;") || (e.Row.Cells[13].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[13].Text);
            five = (e.Row.Cells[14].Text == "") || (e.Row.Cells[14].Text == "&nbsp;") || (e.Row.Cells[14].Text == "-") ? 0 : Convert.ToInt32(e.Row.Cells[14].Text);

            if (vf == 1)
            {
                e.Row.Cells[e.Row.Cells.Count - 4].Text = (one + two + three + four + five).ToString();
                int miss1 = idle - Convert.ToInt32(e.Row.Cells[e.Row.Cells.Count - 4].Text);
                e.Row.Cells[e.Row.Cells.Count - 3].Text = miss1.ToString();

                if (idle != 0)
                {
                    e.Row.Cells[e.Row.Cells.Count - 1].Text = (Decimal.Divide((((one + two + three + four + five) * vf) * 100), idle)).ToString("0.##");
                }
            }
            else if (vf == 2)
            {
                e.Row.Cells[e.Row.Cells.Count - 4].Text = (one + ((two + three + four + five) * vf)).ToString();
                int miss2 = idle - Convert.ToInt32(e.Row.Cells[e.Row.Cells.Count - 4].Text);
                e.Row.Cells[e.Row.Cells.Count - 3].Text = miss2.ToString();

                if (idle != 0)
                {
                    e.Row.Cells[e.Row.Cells.Count - 1].Text = (Decimal.Divide((((two + three + four + five) * vf) * 100), idle)).ToString("0.##");
                }
            }
            else if (vf == 3)
            {
                e.Row.Cells[e.Row.Cells.Count - 4].Text = (one + ((two) * 2) + ((three + four + five) * vf)).ToString();
                int miss3 = idle - Convert.ToInt32(e.Row.Cells[e.Row.Cells.Count - 4].Text);
                e.Row.Cells[e.Row.Cells.Count - 3].Text = miss3.ToString();
                if (idle != 0)
                {
                    e.Row.Cells[e.Row.Cells.Count - 1].Text = (Decimal.Divide((((three + four + five) * vf) * 100), idle)).ToString("0.##");
                }
            }
            else if (vf == 4)
            {
                e.Row.Cells[e.Row.Cells.Count - 4].Text = (one + ((two) * 2) + ((three) * 3) + ((four + five) * vf)).ToString();
                int miss4 = idle - Convert.ToInt32(e.Row.Cells[e.Row.Cells.Count - 4].Text);
                e.Row.Cells[e.Row.Cells.Count - 3].Text = miss4.ToString();
                if (idle != 0)
                {
                    e.Row.Cells[e.Row.Cells.Count - 1].Text = (Decimal.Divide((((four + five) * vf) * 100), idle)).ToString("0.##");
                }
            }
            else if (vf == 5)
            {
                e.Row.Cells[e.Row.Cells.Count - 4].Text = (one + ((two) * 2) + ((three) * 3) + ((four) * 4) + ((five) * vf)).ToString();
                int miss5 = idle - Convert.ToInt32(e.Row.Cells[e.Row.Cells.Count - 4].Text);
                e.Row.Cells[e.Row.Cells.Count - 3].Text = miss5.ToString();
                if (idle != 0)
                {
                    e.Row.Cells[e.Row.Cells.Count - 1].Text = (Decimal.Divide((((five) * vf) * 100), idle)).ToString("0.##");
                }
            }

        }
    }
    protected void grdDoctor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDoctor.PageIndex = e.NewPageIndex;
        FillDetails(div_code, sf_code, ddlFrmMonth.SelectedValue.Trim(), ddlFrmYear.SelectedValue, ddlDesig.SelectedValue.Trim());
    }


    protected void btnlnk_Click(object sender, EventArgs e)
    {
        SalesForce sf = new SalesForce();
        string strConn = System.Configuration.ConfigurationManager.ConnectionStrings["Ereportcon"].ToString();
        SqlConnection con = new SqlConnection(strConn);
        con.Open();
        SqlCommand cmd = new SqlCommand();
        // SqlCommand cmd = new SqlCommand("EXEC Doctor_Cov_Summary " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','"+ddlFrmMonth.SelectedValue+"','"+ddlFrmYear.SelectedValue+"','"+ddlDesig.SelectedValue+"'", con);
        if (ddlall.SelectedValue.Trim() == "0")
        {

            cmd = new SqlCommand("EXEC Doctor_Cov_Summary_Spec_Cls " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + ddlFrmMonth.SelectedValue + "','" + ddlFrmYear.SelectedValue + "','" + ddlDesig.SelectedValue + "','" + ddlDocSpec.SelectedItem.Text.Trim() + "','" + ddlDocCat.SelectedItem.Text.Trim() + "'", con);

        }
        else
        {
            cmd = new SqlCommand("EXEC Doctor_Cov_Summary_MGR_Spec_Cls " + div_code + ",'" + ddlFieldForce.SelectedValue.ToString() + "','" + ddlFrmMonth.SelectedValue + "','" + ddlFrmYear.SelectedValue + "','" + ddlDesig.SelectedValue + "','" + ddlall.SelectedValue.Trim() + "','" + ddlDocSpec.SelectedItem.Text.Trim() + "','" + ddlDocCat.SelectedItem.Text.Trim() + "'", con);
        }


        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow row = dt.Rows[i];
            //  DataRow ro = dtc.Rows[i];


            int columnCount = dt.Columns.Count;
            string[] columns = new string[columnCount];

            for (int j = 0; j < columnCount; j++)
            {
                columns[j] = row[j].ToString().Trim();
                DataColumn col = dt.Columns[j];
                //if (dt.Columns[j].ColumnName == "(%) VF Coverage")
                //{
                //dt.Rows[i][j] = strUsername;
                int vf = 0;
                int idle = 0;
                int one = 0;
                int two = 0;
                int three = 0;
                int four = 0;
                int five = 0;
                //for (int l = 1, j = 0; l < e.Row.Cells.Count - 1; l++)
                //{


                //    double appl = (e.Row.Cells[l].Text == "") || (e.Row.Cells[l].Text == "&nbsp;") || (e.Row.Cells[l].Text == "-") ? 0 : Convert.ToDouble(e.Row.Cells[l].Text);


                //    applied += appl;
                //    //  approved = approved + appr;


                //    j++;
                //}
                vf = Convert.ToInt32(dt.Rows[i]["VF"]);
                idle = Convert.ToInt32(dt.Rows[i]["Idle Drs"]);
                one = Convert.ToInt32(dt.Rows[i]["1"]);
                two = Convert.ToInt32(dt.Rows[i]["2"]);
                three = Convert.ToInt32(dt.Rows[i]["3"]);
                four = Convert.ToInt32(dt.Rows[i]["4"]);
                five = Convert.ToInt32(dt.Rows[i][">= 5"]);

                if (vf == 1)
                {
                    dt.Rows[i]["Total Calls"] = (one + two + three + four + five).ToString();
                    int miss1 = idle - Convert.ToInt32(dt.Rows[i]["Total Calls"]);
                    dt.Rows[i]["Missed Calls"] = miss1.ToString();
                    if (idle != 0)
                    {
                        dt.Rows[i]["(%) VF Coverage"] = (Decimal.Divide((((one + two + three + four + five) * vf) * 100), idle)).ToString("0.##");
                    }
                }
                else if (vf == 2)
                {
                    dt.Rows[i]["Total Calls"] = (one + ((two + three + four + five) * vf)).ToString();
                    int miss2 = idle - Convert.ToInt32(dt.Rows[i]["Total Calls"]);
                    dt.Rows[i]["Missed Calls"] = miss2.ToString();
                    if (idle != 0)
                    {
                        dt.Rows[i]["(%) VF Coverage"] = (Decimal.Divide((((two + three + four + five) * vf) * 100), idle)).ToString("0.##");
                    }
                }
                else if (vf == 3)
                {
                    dt.Rows[i]["Total Calls"] = (one + ((two) * 2) + ((three + four + five) * vf)).ToString();
                    int miss3 = idle - Convert.ToInt32(dt.Rows[i]["Total Calls"]);
                    dt.Rows[i]["Missed Calls"] = miss3.ToString();

                    if (idle != 0)
                    {
                        dt.Rows[i]["(%) VF Coverage"] = (Decimal.Divide((((three + four + five) * vf) * 100), idle)).ToString("0.##");
                    }
                }
                else if (vf == 4)
                {
                    dt.Rows[i]["Total Calls"] = (one + ((two) * 2) + ((three) * 3) + ((four + five) * vf)).ToString();
                    int miss4 = idle - Convert.ToInt32(dt.Rows[i]["Total Calls"]);
                    dt.Rows[i]["Missed Calls"] = miss4.ToString();
                    if (idle != 0)
                    {
                        dt.Rows[i]["(%) VF Coverage"] = (Decimal.Divide((((four + five) * vf) * 100), idle)).ToString("0.##");
                    }
                }
                else if (vf == 5)
                {
                    dt.Rows[i]["Total Calls"] = (one + ((two) * 2) + ((three) * 3) + ((four) * 4) + ((five) * vf)).ToString();
                    int miss5 = idle - Convert.ToInt32(dt.Rows[i]["Total Calls"]);
                    dt.Rows[i]["Missed Calls"] = miss5.ToString();
                    if (idle != 0)
                    {
                        dt.Rows[i]["(%) VF Coverage"] = (Decimal.Divide((((five) * vf) * 100), idle)).ToString("0.##");
                    }
                }

            }
            // }
        }
        con.Close();
        ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();

        var ws = wbook.Worksheets.Add(dt, "tab1");
        ws.Row(1).InsertRowsAbove(1);
        ws.Cell(1, 1).Value = "Doctor Coverage Summary for the month of  " + ddlFrmMonth.SelectedItem.Text + " " + ddlFrmYear.SelectedValue + " (  " + ddlFieldForce.SelectedItem.Text.Trim() + " ) Spec :" + ddlDocSpec.SelectedItem.Text.Trim() + " Cls :" + ddlDocCat.SelectedItem.Text.Trim() + "";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 15;
        //  ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
        ws.Row(1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
        ws.Range("A1:T1").Row(1).Merge();


        // Prepare the response
        HttpResponse httpResponse = Response;
        httpResponse.Clear();
        httpResponse.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Provide you file name here
        httpResponse.AddHeader("content-disposition", "attachment;filename=\"Doctor_Summary.xlsx\"");

        // Flush the workbook to the Response.OutputStream
        using (MemoryStream memoryStream = new MemoryStream())
        {
            wbook.SaveAs(memoryStream);
            memoryStream.WriteTo(httpResponse.OutputStream);
            memoryStream.Close();
        }

        httpResponse.End();
    }
    private void FillMRManagers2()
    {
        SalesForce sf = new SalesForce();

        DataSet DsAudit = sf.SF_Hierarchy(div_code, sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0 || Session["sf_type"].ToString() == "1")
        {
            dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                ddlFieldForce.DataTextField = "sf_name";
                ddlFieldForce.DataValueField = "sf_code";
                ddlFieldForce.DataSource = dsSalesForce;
                ddlFieldForce.DataBind();

                ddlSF.DataTextField = "Desig_Color";
                ddlSF.DataValueField = "sf_code";
                ddlSF.DataSource = dsSalesForce;
                ddlSF.DataBind();
            }
        }
        else
        {
            // Fetch Managers Audit Team
            DataSet dsmgrsf = new DataSet();
            DataSet dsTP = new DataSet();
            DataTable dt = sf.getAuditManagerTeam(div_code, sf_code, 0);
            dsmgrsf.Tables.Add(dt);
            dsTP = dsmgrsf;

            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsTP;
            ddlFieldForce.DataBind();

            ddlSF.DataTextField = "Des_Color";
            ddlSF.DataValueField = "sf_code";
            ddlSF.DataSource = dsTP;
            ddlSF.DataBind();
        }
        FillColor();
    }

}