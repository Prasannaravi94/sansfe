using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;
using System.Collections;
public partial class MasterFiles_MR_LeaveForm : System.Web.UI.Page
{
    DataSet dsListedDR = null;
    DataSet dsTerritory = null;
    DataSet dsAdminSetup = null;

    DataSet dsPolicy = new DataSet();
    DataSet dsHoliday = new DataSet();
    DataSet dsLev = new DataSet();
    string sf_code = string.Empty;
    string sfcode = string.Empty;
    string div_code = string.Empty;
    int request_type = -1;
    string Leave_code = string.Empty;
    string Leave_Id = string.Empty;
    string div_name = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsLeave = new DataSet();
    DataSet dsSal = new DataSet();
    int time;
    string sf_emp_id = string.Empty;
    string mgr_code = string.Empty;
    string mgr_emp_id = string.Empty;
    string state_code = string.Empty;
    string EntryMode = string.Empty;
    DataSet dsMaxCl = new DataSet();
    DataSet dsMaxCl2 = new DataSet();
    DataSet dsMaxCl3 = new DataSet();
    string mx_date = string.Empty;
    string mx_date2 = string.Empty;
    string mx_date3 = string.Empty;
    DataSet dsDCR = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        //  sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();

        if (!Page.IsPostBack)
        {
            // menu1.Title = this.Page.Title;
            // menu1.FindControl("btnBack").Visible = false;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            AdminSetup adm = new AdminSetup();
            dsAdminSetup = adm.FillLeave_Type(div_code);
            ddltype.DataTextField = "Leave_SName";
            ddltype.DataValueField = "Leave_code";
            ddltype.DataSource = dsAdminSetup;
            ddltype.DataBind();

            if (Session["sf_type"].ToString() == "1")
            {
                menu1.Visible = true;
                menu1.Title = this.Page.Title;
                menu1.FindControl("btnBack").Visible = false;
                GetHQ();
                pnlmr.Visible = true;
                btnBack.Visible = false;

            }
            else if (Session["sf_type"].ToString() == "2")
            {
                menu1.Visible = false;

                GetHQ();
                pnlmgr.Visible = true;
                btnBack.Visible = true;
                pnlHead.Visible = true;

            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null)
            {
                menu1.Visible = false;

                GetHQ();
                pnlmgr.Visible = true;
                btnBack.Visible = true;
                pnlHead.Visible = true;
            }
            else if (Session["sf_type"].ToString() == "3")
            {
                menu1.Visible = false;

                GetHQ();
                pnlmgr.Visible = true;
                btnBack.Visible = true;
                pnlHead.Visible = true;

            }
            if (Request.QueryString["LeaveFrom"] != null)
            {
                menu1.Visible = false;
                pnlleaveback.Visible = true;
                pnltit.Visible = true;
                string Leavedate = Request.QueryString["LeaveFrom"];
                txtLeave.Text = Leavedate.Substring(3, 2) + "/" + Leavedate.Substring(0, 2) + "/" + Leavedate.Substring(6, 4);
                Leavedate = "";
                txtLeave.Enabled = false;
                imgPopup.Enabled = false;
            }

            if (Request.QueryString["sfcode"] != null)
            {
                sfcode = Request.QueryString["sfcode"].ToString();
            }
            if (Request.QueryString["Leave_Id"] != null)
            {
                Leave_Id = Request.QueryString["Leave_Id"].ToString();
            }
            if (Request.QueryString["status"] == "")
            {
                btnApprove.Visible = false;
                btnApproved.Visible = false;
                btnReject.Visible = false;
            }
            LeaveBalance_Det();
            if (sfcode != null)
            {
                AdminSetup adm1 = new AdminSetup();
                dsAdminSetup = adm1.getLeave(sfcode, Leave_Id);
                if (dsAdminSetup.Tables[0].Rows.Count > 0)
                {
                    GetHQ();
                    Leave_Id = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    ddltype.SelectedValue = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                    txtLeave.Text = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
                    txtLeaveto.Text = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();
                    txtreason.Text = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(4).ToString();
                    txtAddr.Text = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
                    lblDaysCount.Text = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(6).ToString();
                    chkmanager.SelectedValue = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(7).ToString();
                    lblValidreason.Text = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(8).ToString();
                    chkho.SelectedValue = dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(9).ToString();
                    ddltype.Enabled = false;
                    txtLeave.Enabled = false;
                    txtLeaveto.Enabled = false;
                    txtreason.Enabled = false;
                    txtAddr.Enabled = false;
                    lblDaysCount.Enabled = false;
                    imgPop.Enabled = false;
                    imgPopup.Enabled = false;
                    chkmanager.Enabled = false;
                    chkho.Enabled = false;
                    lblValidreason.Enabled = false;
                }

            }


        }
    }
    private void LeaveBalance_Det()
    {
        int c_cnt = 0;
        int p_cnt = 0;
        int s_cnt = 0;
        int lo_cnt = 0;
        int t_cnt = 0;
        AdminSetup adm = new AdminSetup();
        dsAdminSetup = adm.Get_Leave_Bal(div_code, sfcode);
        if (dsAdminSetup.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < dsAdminSetup.Tables[0].Rows.Count; i++)
            {
                if (dsAdminSetup.Tables[0].Rows[i]["Leave_Type_Code"].ToString() == "CL")
                {
                    lblCLL.Text = dsAdminSetup.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblBCL.Text = dsAdminSetup.Tables[0].Rows[i]["Leave_Balance_Days"].ToString();
                }
                if (dsAdminSetup.Tables[0].Rows[i]["Leave_Type_Code"].ToString() == "PL")
                {
                    lblPLL.Text = dsAdminSetup.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblBPL.Text = dsAdminSetup.Tables[0].Rows[i]["Leave_Balance_Days"].ToString();
                }
                if (dsAdminSetup.Tables[0].Rows[i]["Leave_Type_Code"].ToString() == "SL")
                {
                    lblSLL.Text = dsAdminSetup.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblBSL.Text = dsAdminSetup.Tables[0].Rows[i]["Leave_Balance_Days"].ToString();
                }
                if (dsAdminSetup.Tables[0].Rows[i]["Leave_Type_Code"].ToString() == "LOP")
                {
                    lblLLL.Text = dsAdminSetup.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblBLL.Text = dsAdminSetup.Tables[0].Rows[i]["Leave_Balance_Days"].ToString();
                }
                if (dsAdminSetup.Tables[0].Rows[i]["Leave_Type_Code"].ToString() == "TL")
                {
                    lblTLL.Text = dsAdminSetup.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblBTL.Text = dsAdminSetup.Tables[0].Rows[i]["Leave_Balance_Days"].ToString();
                }
            }

        }
        if (lblBCL.Text == "" || lblBCL.Text == "NULL")
        {
            lblBCL.Text = "0";
        }
        if (lblBPL.Text == "" || lblBPL.Text == "NULL")
        {
            lblBPL.Text = "0";
        }
        if (lblBSL.Text == "" || lblBSL.Text == "NULL")
        {
            lblBSL.Text = "0";
        }
        if (lblBLL.Text == "" || lblBLL.Text == "NULL")
        {
            lblBLL.Text = "0";
        }
        if (lblBTL.Text == "" || lblBTL.Text == "NULL")
        {
            lblBTL.Text = "0";
        }
        AdminSetup ad = new AdminSetup();
        dsLeave = ad.Leave_App_Pending_Days(div_code, sfcode);
        if (dsLeave.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < dsLeave.Tables[0].Rows.Count; i++)
            {
                if (dsLeave.Tables[0].Rows[i]["Leave_SName"].ToString() == "CL")
                {
                    //   lblACL.Text = dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    c_cnt += Convert.ToInt32(dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString());

                    lblACL.Text = Convert.ToString(c_cnt);
                }
                if (dsLeave.Tables[0].Rows[i]["Leave_SName"].ToString() == "PL")
                {
                    //lblAPL.Text = dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    p_cnt += Convert.ToInt32(dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString());

                    lblAPL.Text = Convert.ToString(p_cnt);
                }
                if (dsLeave.Tables[0].Rows[i]["Leave_SName"].ToString() == "SL")
                {
                    //lblASL.Text = dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    s_cnt += Convert.ToInt32(dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString());

                    lblASL.Text = Convert.ToString(s_cnt);
                }
                if (dsLeave.Tables[0].Rows[i]["Leave_SName"].ToString() == "LOP")
                {
                    lo_cnt += Convert.ToInt32(dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString());
                    // lblALL.Text = dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblALL.Text = Convert.ToString(lo_cnt);
                }
                if (dsLeave.Tables[0].Rows[i]["Leave_SName"].ToString() == "TL")
                {
                    t_cnt += Convert.ToInt32(dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString());
                    // lblALL.Text = dsLeave.Tables[0].Rows[i]["No_Of_Days"].ToString();
                    lblATL.Text = Convert.ToString(t_cnt);
                }
            }


        }
        if (lblACL.Text == "" || lblACL.Text == "NULL")
        {
            lblACL.Text = "0";
        }
        if (lblAPL.Text == "" || lblAPL.Text == "NULL")
        {
            lblAPL.Text = "0";
        }
        if (lblASL.Text == "" || lblASL.Text == "NULL")
        {
            lblASL.Text = "0";
        }
        if (lblALL.Text == "" || lblALL.Text == "NULL")
        {
            lblALL.Text = "0";
        }
        if (lblATL.Text == "" || lblATL.Text == "NULL")
        {
            lblATL.Text = "0";
        }
    }
    protected override void OnLoadComplete(EventArgs e)
    {

        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;

    }
    private void GetHQ()
    {
        if (Session["sf_type"].ToString() == "1")
        {
            sfcode = Session["sf_code"].ToString();
        }
        else
        {
            sfcode = Request.QueryString["sfcode"];
        }
        Territory terr = new Territory();
        dsTerritory = terr.getSfname_Desig(sfcode, div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            lblemp.Text =
                 "<span style='font-weight: bold;color:BlueViolet; font-size:12px; font-names:Calibri'>  " + dsTerritory.Tables[0].Rows[0]["Sf_Name"].ToString() + "</span>";
            //Session["Sf_Name"] = dsTerritory.Tables[0].Rows[0]["Sf_Name"].ToString();
            lbldesig.Text =
               "<span style='font-weight: bold;color:BlueViolet; font-size:12px; font-names:Calibri '>  " + dsTerritory.Tables[0].Rows[0]["Designation_Name"].ToString() + "</span>";
            lblSfhq.Text =
                "<span style='font-weight: bold;color:BlueViolet; font-size:12px; font-names:Calibri '>  " + dsTerritory.Tables[0].Rows[0]["Sf_HQ"].ToString() + "</span>";
            lblempcode.Text =
                   "<span style='font-weight: bold;color:BlueViolet; font-size:12px; font-names:Calibri'>  " + dsTerritory.Tables[0].Rows[0]["sf_emp_id"].ToString() + "</span>";

            lbldivi.Text =
                   "<span style='font-weight: bold;color:BlueViolet; font-size:12px; font-names:Calibri '>  " + dsTerritory.Tables[0].Rows[0]["Division_Name"].ToString() + "</span>";



        }
    }
    DataTable lv = new DataTable();
    AdminSetup adm = new AdminSetup();
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        btnApprove.Visible = false;
        DateTime dold = Convert.ToDateTime(txtLeave.Text);
        DateTime dnew = Convert.ToDateTime(txtLeaveto.Text);
        int iReturn = -1;
        if (Session["sf_type"].ToString() == "1")
        {
            sfcode = Session["sf_code"].ToString();
        }
        else
        {
            sfcode = Request.QueryString["sfcode"];
        }
        SalesForce sf = new SalesForce();
        dsSal = sf.Leave_Sf_Emp_id(sfcode);
        if (dsSal.Tables[0].Rows.Count > 0)
        {
            sf_emp_id = dsSal.Tables[0].Rows[0]["sf_emp_id"].ToString();
            mgr_code = dsSal.Tables[0].Rows[0]["mgr_code"].ToString();
            mgr_emp_id = dsSal.Tables[0].Rows[0]["mgr_emp_id"].ToString();
        }
        if (Request.Browser.IsMobileDevice)
        {
            EntryMode = "Mobile";
        }
        else
        {
            EntryMode = "Desktop";
        }
        if (txtLeave.Text != "" && txtLeaveto.Text != "")
        {
            DataSet ds = new DataSet();
            DCR dcr = new DCR();
            List<DateTime> dates = GetDatesBetween(dold, dnew);

            ArrayList arrlst = new ArrayList();
            for (var i = 0; i < dates.Count; i++)
            {
                ds = dcr.getLeave_Mr(sfcode, Convert.ToDateTime(dates[i]));


                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    arrlst.Add(row);
                }


            }

            if (arrlst.Count > 0)
            {

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Leave already applied for the selected Date');</script>");
                txtAddr.Text = "";
                txtLeave.Text = "";
                txtLeaveto.Text = "";
                txtreason.Text = "";
                ddltype.SelectedIndex = -1;
                lblDaysCount.Text = "";
                btnApprove.Visible = true;
            }
            else
            {
                DCR dc = new DCR();

                dsDCR = dc.get_All_dcr_Date_Leave(sfcode, div_code, dold.ToString("MM/dd/yyyy"), dnew.ToString("MM/dd/yyyy"));
                if (dsDCR.Tables[0].Rows.Count > 0)
                {
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('DCR Already Posted');</script>");
                    txtAddr.Text = "";
                    txtLeave.Text = "";
                    txtLeaveto.Text = "";
                    txtreason.Text = "";
                    ddltype.SelectedIndex = -1;
                    lblDaysCount.Text = "";
                    btnApprove.Visible = true;
                }
                else
                {
                    iReturn = adm.Insert_Leave(ddltype.SelectedValue, Convert.ToDateTime(txtLeave.Text), Convert.ToDateTime(txtLeaveto.Text), txtreason.Text, txtAddr.Text, lblDaysCount.Text, chkmanager.SelectedValue, lblValidreason.Text, sfcode, div_code, chkho.SelectedValue, ddltype.SelectedItem.Text.Trim(), sf_emp_id, mgr_code, mgr_emp_id, EntryMode);
                    if (iReturn > 0)
                    {
                        if (Request.QueryString["LeaveFrom"] != null)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location='../../DCR/DCR_Entry.aspx';</script>");
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location='../../MasterFiles/MR/LeaveForm.aspx';</script>");
                            LeaveBalance_Det();
                        }

                    }
                }
            }
        }
       
        txtAddr.Text = "";
        txtLeave.Text = "";
        txtLeaveto.Text = "";
        txtreason.Text = "";
        ddltype.SelectedIndex = -1;
        lblDaysCount.Text = "";
    }

    protected void txtLeaveto_TextChanged(object sender, EventArgs e)
    {
        if (txtLeave.Text != "" && txtLeaveto.Text != "")
        {

            DateTime dold = Convert.ToDateTime(txtLeave.Text);
            DateTime dnew = Convert.ToDateTime(txtLeaveto.Text);
            TimeSpan daydif = (dnew - dold);
            double dayd = (daydif.TotalDays) + 1;
            if (dold > dnew)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('To Date must be greater than From date');</script>");
                txtLeaveto.Text = "";
                txtLeaveto.Focus();
                lblDaysCount.Text = "";
            }
            lblDaysCount.Text = dayd.ToString();
            lblDaysCount.Style.Add("color", "Red");
            lblDaysCount.Style.Add("Font-Size", "16px");


            if (Session["sf_type"].ToString() == "1")
            {
                sfcode = Session["sf_code"].ToString();
            }
            else
            {
                sfcode = Request.QueryString["sfcode"];
            }
            Territory terr = new Territory();
            dsTerritory = terr.getSfname_Desig(sfcode, div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                state_code = dsTerritory.Tables[0].Rows[0]["state_code"].ToString();
            }

            double typecnt = 0;
            int maxcont = 0;
            int Holi = 0;
            AdminSetup adm = new AdminSetup();
            dsPolicy = adm.Leave_Policy_Setup(div_code, ddltype.SelectedItem.Text.Trim());
            if (dsPolicy.Tables[0].Rows.Count > 0)
            {
                if (ddltype.SelectedItem.Text.Trim() == "CL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "CL")
                {
                    typecnt = Convert.ToInt32(lblBCL.Text) - Convert.ToInt32(lblACL.Text);
                    if (dayd > typecnt || typecnt <= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                    maxcont = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Max_Continuation_Days"].ToString());
                    Holi = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Holi_Sun_As_Leave"].ToString());
                    if (dayd > maxcont && maxcont >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + maxcont + " days available for Continuation');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";

                    }
                    if (Holi == 0)
                    {

                        List<DateTime> dates = GetDatesBetween(dold, dnew);
                        List<DateTime> dates_week = GetDatesBetween_Week(dold, dnew);


                        Holiday hol = new Holiday();

                        dsHoliday = hol.getHolidays_Mr_Leave(state_code, div_code, DateTime.Now.Year.ToString());
                        //if (dsHoliday.Tables[0].Rows.Count > 0)
                        //{
                        var results = from myRow in dsHoliday.Tables[0].AsEnumerable()

                                      select myRow.Field<DateTime>("Holiday_Date");

                        List<DateTime> selectedCollection = results.ToList();

                        var mergedItems = selectedCollection.Concat(dates_week);
                        List<DateTime> duplicates = dates.Intersect(mergedItems).ToList();
                        if (duplicates.Count > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Between Days have Holiday & Sunday. Make it as two Leave Applications');</script>");
                            txtLeaveto.Text = "";
                            txtLeaveto.Focus();
                            lblDaysCount.Text = "";
                        }
                        //}
                    }

                }
                else if (ddltype.SelectedItem.Text.Trim() == "PL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "PL")
                {
                    int mincnt = 0;
                    typecnt = Convert.ToInt32(lblBPL.Text) - Convert.ToInt32(lblAPL.Text);
                    if (dayd > typecnt || typecnt <= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                    mincnt = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["No_Mini_Days"].ToString());
                    if (mincnt > dayd)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert(' " + ddltype.SelectedItem.Text + " Should be availed for minimum " + mincnt + " days');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";

                    }
                    Holiday holi = new Holiday();
                    string FR_date2 = string.Empty;
                    DataSet dsg = new DataSet();
                    FR_date2 = dnew.Month + "-" + dnew.Day + "-" + dnew.Year;
                    Territory terr2 = new Territory();
                    dsTerritory = terr2.getSfname_Desig(sfcode, div_code);
                    if (dsTerritory.Tables[0].Rows.Count > 0)
                    {
                        state_code = dsTerritory.Tables[0].Rows[0]["state_code"].ToString();
                    }
                    dsg = holi.getHolidays_Mr_Leave_From(state_code, div_code, DateTime.Now.Year.ToString(), FR_date2);
                    if (dsg.Tables[0].Rows.Count > 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Should not End on Holiday');</script>");
                        txtLeave.Text = "";
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                    if (dnew.DayOfWeek == DayOfWeek.Sunday)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Should not End on Sunday');</script>");
                        txtLeaveto.Text = "";
                        txtLeave.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "SL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "SL")
                {
                    typecnt = Convert.ToInt32(lblBSL.Text) - Convert.ToInt32(lblASL.Text);
                   if (dayd > typecnt || typecnt <= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                    int Holicnt = 0;
                    AdminSetup adm2 = new AdminSetup();
                    dsPolicy = adm2.Leave_Policy_Setup(div_code, ddltype.SelectedItem.Text.Trim());
                    if (dsPolicy.Tables[0].Rows.Count > 0)
                    {
                        Holicnt = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Holi_Sun_As_Leave"].ToString());
                    }
                    if (Holicnt == 0)
                    {

                        List<DateTime> dates = GetDatesBetween(dold, dnew);
                        List<DateTime> dates_week = GetDatesBetween_Week(dold, dnew);


                        Holiday hol = new Holiday();

                        dsHoliday = hol.getHolidays_Mr_Leave(state_code, div_code, DateTime.Now.Year.ToString());
                        //if (dsHoliday.Tables[0].Rows.Count > 0)
                        //{
                        var results = from myRow in dsHoliday.Tables[0].AsEnumerable()

                                      select myRow.Field<DateTime>("Holiday_Date");

                        List<DateTime> selectedCollection = results.ToList();

                        var mergedItems = selectedCollection.Concat(dates_week);
                        List<DateTime> duplicates = dates.Intersect(mergedItems).ToList();
                        if (duplicates.Count > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Between Days have Holiday & Sunday. Make it as two Leave Applications');</script>");
                            txtLeaveto.Text = "";
                            txtLeaveto.Focus();
                            lblDaysCount.Text = "";
                        }
                        //}
                    }

                }
                else if (ddltype.SelectedItem.Text.Trim() == "LOP")
                {
                    typecnt = Convert.ToInt32(lblBLL.Text) - Convert.ToInt32(lblALL.Text);
                    if (dayd > typecnt || typecnt <= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "TL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "TL")
                {
                    typecnt = Convert.ToInt32(lblBTL.Text) - Convert.ToInt32(lblATL.Text);
                    if (dayd > typecnt || typecnt <= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto.Text = "";
                        txtLeaveto.Focus();
                        lblDaysCount.Text = "";
                    }
                }
                //if (dayd > typecnt && typecnt >= 0)
                //{
                //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                //    txtLeaveto.Text = "";
                //    txtLeaveto.Focus();
                //    lblDaysCount.Text = "";
                //}
            }

        }
        if (Session["sf_type"].ToString() == "1")
        {
            sfcode = Session["sf_code"].ToString();
        }
        else
        {
            sfcode = Request.QueryString["sfcode"];
        }
        DCR dcr = new DCR();
        DataSet ds = new DataSet();
        if (txtLeaveto.Text != "")
        {
            ds = dcr.getLeave_Mr(sfcode, Convert.ToDateTime(txtLeaveto.Text));
            if (ds.Tables[0].Rows.Count > 0)
            {

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Leave already applied for the selected Date');</script>");
                txtLeaveto.Text = "";
                txtLeaveto.Focus();
            }
        }
    }
    protected void ddltype_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        txtLeave.Text = "";
        txtLeaveto.Text = "";
        lblDaysCount.Text = "";
    }
    protected void txtLeave_TextChanged(object sender, EventArgs e)
    {
        txtLeaveto.Text = "";
        lblDaysCount.Text = "";
      
        if (txtLeave.Text != "" && txtLeaveto.Text != "")
        {
            DateTime dold = Convert.ToDateTime(txtLeave.Text);
            DateTime dnew = Convert.ToDateTime(txtLeaveto.Text);
            TimeSpan daydif = (dnew - dold);
            double dayd = (daydif.TotalDays) + 1;
            if (dold > dnew)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('To Date must be greater than From date');</script>");
                txtLeaveto.Text = "";
                txtLeaveto.Focus();
                lblDaysCount.Text = "";
            }
            lblDaysCount.Text = dayd.ToString();
            lblDaysCount.Style.Add("color", "Red");
            lblDaysCount.Style.Add("Font-Size", "16px");
            
        }
        if (Session["sf_type"].ToString() == "1")
        {
            sfcode = Session["sf_code"].ToString();
        }
        else
        {
            sfcode = Request.QueryString["sfcode"];
        }
        DCR dcr = new DCR();
        DataSet ds = new DataSet();
        ds = dcr.getLeave_Mr(sfcode, Convert.ToDateTime(txtLeave.Text));
        if (ds.Tables[0].Rows.Count > 0)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Leave already applied for the selected Date');</script>");
            txtLeave.Text = "";
            txtLeave.Focus();
        }
        AdminSetup adm = new AdminSetup();
        dsPolicy = adm.Leave_Policy_Setup(div_code, ddltype.SelectedItem.Text.Trim());
        int leave_before;
        int com_allow;
        int PL_com_allow;
        string type = string.Empty;
        string lt_date = string.Empty;
        if (dsPolicy.Tables[0].Rows.Count > 0)
        {
            if (ddltype.SelectedItem.Text.Trim() == "PL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "PL")
            {
                if (txtLeave.Text != "")
                {
                    DateTime Fromdate = Convert.ToDateTime(txtLeave.Text);
                    DateTime Curdate = DateTime.Today;
                    TimeSpan daydif_dt = (Fromdate - Curdate);
                    double day_Dif = (daydif_dt.TotalDays) + 1;
                    leave_before = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Leave_take_before"].ToString());
                    com_allow = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Combination_Allow_CL"].ToString());
                    //if (leave_before > day_Dif)
                    //{
                    //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert(' " + ddltype.SelectedItem.Text + " Should be applied before " + leave_before + " days in advance.');</script>");
                    //    txtLeave.Text = "";

                    //    ddltype.SelectedValue = "0";
                    //    ddltype.Focus();
                    //    lblDaysCount.Text = "";
                    //}
                    if (com_allow == 0)
                    {
                        type = "CL";
                        DateTime LastDate = Fromdate.AddDays(-1);
                        lt_date = LastDate.Month + "-" + LastDate.Day + "-" + LastDate.Year;
                        AdminSetup admin = new AdminSetup();
                        dsLev = adm.getLast_date_Policy(sfcode, lt_date, type);
                        if (dsLev.Tables[0].Rows.Count > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Cannot Combine with CL');</script>");
                            txtLeave.Text = "";
                            ddltype.SelectedValue = "0";
                            ddltype.Focus();
                        }
                    }
                    Holiday holi = new Holiday();
                    string FR_date = string.Empty;
                    DataSet dsg = new DataSet();
                    FR_date = Fromdate.Month + "-" + Fromdate.Day + "-" + Fromdate.Year;
                    Territory terr = new Territory();
                    dsTerritory = terr.getSfname_Desig(sfcode, div_code);
                    if (dsTerritory.Tables[0].Rows.Count > 0)
                    {
                        state_code = dsTerritory.Tables[0].Rows[0]["state_code"].ToString();
                    }
                    dsg = holi.getHolidays_Mr_Leave_From(state_code, div_code, DateTime.Now.Year.ToString(), FR_date);
                    if (dsg.Tables[0].Rows.Count > 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Should not Start on Holiday');</script>");
                        txtLeave.Text = "";
                        ddltype.SelectedValue = "0";
                        ddltype.Focus();
                    }
                    if (Fromdate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Should not Start on Sunday');</script>");
                        txtLeave.Text = "";
                        ddltype.SelectedValue = "0";
                        ddltype.Focus();
                    }
                }


            }
            else if (ddltype.SelectedItem.Text.Trim() == "CL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "CL")
            {

                if (txtLeave.Text != "")
                {
                    DateTime Fromdate = Convert.ToDateTime(txtLeave.Text);
                    DateTime LastDate2 = Fromdate.AddDays(-1);
                    mx_date = LastDate2.Month + "-" + LastDate2.Day + "-" + LastDate2.Year;
                    AdminSetup admin = new AdminSetup();
                    dsMaxCl = adm.getLast_date_Policy_New(sfcode, mx_date, ddltype.SelectedItem.Text.Trim());
                    if (dsMaxCl.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToInt32(dsMaxCl.Tables[0].Rows[0]["No_of_days"]) >= 3)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than 3  " + ddltype.SelectedItem.Text + " in continuation');</script>");
                            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " days');</script>");
                            txtLeave.Text = "";
                        }
                        else
                        {
                            DateTime LastDate3 = Fromdate.AddDays(-2);
                            mx_date2 = LastDate3.Month + "-" + LastDate3.Day + "-" + LastDate3.Year;

                            dsMaxCl2 = adm.getLast_date_Policy_New(sfcode, mx_date2, ddltype.SelectedItem.Text.Trim());
                            if (dsMaxCl2.Tables[0].Rows.Count > 0)
                            {
                                if ((Convert.ToInt32(dsMaxCl.Tables[0].Rows[0]["No_of_days"]) + Convert.ToInt32(dsMaxCl2.Tables[0].Rows[0]["No_of_days"])) >= 3)
                                {
                                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than 3  " + ddltype.SelectedItem.Text + " in continuation');</script>");
                                    txtLeave.Text = "";
                                }
                                else
                                {
                                    DateTime LastDate4 = Fromdate.AddDays(-3);
                                    mx_date3 = LastDate4.Month + "-" + LastDate4.Day + "-" + LastDate4.Year;

                                    dsMaxCl3 = adm.getLast_date_Policy_New(sfcode, mx_date3, ddltype.SelectedItem.Text.Trim());
                                    if (dsMaxCl3.Tables[0].Rows.Count > 0)
                                    {
                                        if ((Convert.ToInt32(dsMaxCl.Tables[0].Rows[0]["No_of_days"]) + Convert.ToInt32(dsMaxCl2.Tables[0].Rows[0]["No_of_days"]) + Convert.ToInt32(dsMaxCl3.Tables[0].Rows[0]["No_of_days"])) >= 3)
                                        {
                                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than 3  " + ddltype.SelectedItem.Text + " in continuation');</script>");
                                            txtLeave.Text = "";
                                        }

                                    }
                                }

                            }

                        }


                    }
                    PL_com_allow = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Combination_Allow_PL"].ToString());
                    if (PL_com_allow == 0)
                    {
                        type = "PL";
                        DateTime LastDate = Fromdate.AddDays(-1);
                        lt_date = LastDate.Month + "-" + LastDate.Day + "-" + LastDate.Year;
                        // AdminSetup admin = new AdminSetup();
                        dsLev = adm.getLast_date_Policy(sfcode, lt_date, type);
                        if (dsLev.Tables[0].Rows.Count > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Cannot Combine with PL');</script>");
                            txtLeave.Text = "";
                            ddltype.SelectedValue = "0";
                            ddltype.Focus();
                        }
                    }
                }
            }
        }
    }

    public List<DateTime> GetDatesBetween(DateTime startDate, DateTime endDate)
    {
        List<DateTime> allDates = new List<DateTime>();
        for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            allDates.Add(date);
        return allDates;

    }

    public List<DateTime> GetDatesBetween_Week(DateTime startDate, DateTime endDate)
    {
        List<DateTime> allDates_wo = new List<DateTime>();
        for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                allDates_wo.Add(date);
            }

        return allDates_wo;

    }
    protected void btnApproved_Click(object sender, EventArgs e)
    {
        btnApproved.Visible = false;
        int iReturn = -1;
        sfcode = Request.QueryString["sfcode"];
        Leave_Id = Request.QueryString["Leave_Id"].ToString();
        if (Request.Browser.IsMobileDevice)
        {
            EntryMode = "Mobile";
        }
        else
        {
            EntryMode = "Desktop";
        }
        //if (sfcode != null)
        //{
        //    AdminSetup adm = new AdminSetup();
        //    iReturn = adm.Leave_Appprove_Mode(sfcode, Leave_Id, lblDaysCount.Text, ddltype.SelectedItem.Text.Trim(), Session["sf_Name"].ToString().Trim(), EntryMode);

        //    if (iReturn > 0)
        //    {
        //        //     ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../MGR/MGR_Index.aspx';</script>");
        //        if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
        //        {

        //            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
        //        }
        //        else
        //        {
        //            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
        //        }



        //    }
        //}

        // new code
        if (sfcode != null)
        {

            double typecnt = 0;
            AdminSetup adm = new AdminSetup();
            dsPolicy = adm.Leave_Policy_Setup(div_code, ddltype.SelectedItem.Text.Trim());
            if (dsPolicy.Tables[0].Rows.Count > 0)
            {
                DateTime dold = Convert.ToDateTime(txtLeave.Text);
                DateTime dnew = Convert.ToDateTime(txtLeaveto.Text);
                TimeSpan daydif = (dnew - dold);
                double dayd = (daydif.TotalDays) + 1;
                if (ddltype.SelectedItem.Text.Trim() == "CL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "CL")
                {

                    // typecnt = Convert.ToInt32(lblBCL.Text) - Convert.ToInt32(lblACL.Text);
                    if (dayd > Convert.ToInt32(lblBCL.Text))
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Balance is not Available Kindly Reject');</script>");
                    }
                    else
                    {
                        iReturn = adm.Leave_Appprove_Mode(sfcode, Leave_Id, lblDaysCount.Text, ddltype.SelectedItem.Text.Trim(), Session["sf_Name"].ToString().Trim(), EntryMode);

                        if (iReturn > 0)
                        {
                            //     ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../MGR/MGR_Index.aspx';</script>");
                            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
                            {

                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
                            }



                        }
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "PL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "PL")
                {
                    //int mincnt = 0;
                    //  typecnt = Convert.ToInt32(lblBPL.Text) - Convert.ToInt32(lblAPL.Text);
                    if (dayd > Convert.ToInt32(lblBPL.Text))
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Balance is not Available Kindly Reject');</script>");
                    }
                    else
                    {
                        iReturn = adm.Leave_Appprove_Mode(sfcode, Leave_Id, lblDaysCount.Text, ddltype.SelectedItem.Text.Trim(), Session["sf_Name"].ToString().Trim(), EntryMode);

                        if (iReturn > 0)
                        {
                            //     ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../MGR/MGR_Index.aspx';</script>");
                            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
                            {

                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
                            }



                        }
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "SL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "SL")
                {
                    //typecnt = Convert.ToInt32(lblBSL.Text) - Convert.ToInt32(lblASL.Text);
                    if (dayd > Convert.ToInt32(lblBSL.Text))
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Balance is not Available Kindly Reject');</script>");
                    }
                    else
                    {
                        iReturn = adm.Leave_Appprove_Mode(sfcode, Leave_Id, lblDaysCount.Text, ddltype.SelectedItem.Text.Trim(), Session["sf_Name"].ToString().Trim(), EntryMode);

                        if (iReturn > 0)
                        {
                            //     ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../MGR/MGR_Index.aspx';</script>");
                            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
                            {

                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
                            }



                        }
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "LOP")
                {
                    //typecnt = Convert.ToInt32(lblBLL.Text) - Convert.ToInt32(lblALL.Text);
                    if (dayd > Convert.ToInt32(lblBLL.Text))
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Balance is not Available Kindly Reject');</script>");
                    }
                    else
                    {
                        iReturn = adm.Leave_Appprove_Mode(sfcode, Leave_Id, lblDaysCount.Text, ddltype.SelectedItem.Text.Trim(), Session["sf_Name"].ToString().Trim(), EntryMode);

                        if (iReturn > 0)
                        {
                            //     ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../MGR/MGR_Index.aspx';</script>");
                            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
                            {

                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
                            }



                        }
                    }
                }



                else
                {
                    iReturn = adm.Leave_Appprove_Mode(sfcode, Leave_Id, lblDaysCount.Text, ddltype.SelectedItem.Text.Trim(), Session["sf_Name"].ToString().Trim(), EntryMode);

                    if (iReturn > 0)
                    {
                        //     ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../MGR/MGR_Index.aspx';</script>");
                        if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
                        {

                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Approved Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
                        }



                    }
                }
            }

        }
        // */
    }
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {

        if ((Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3") && Request.QueryString["status"] != "")
        {
            Response.Redirect("~/BasicMaster.aspx");
        }
        else if (Request.QueryString["status"] == "")
        {
            Response.Redirect("~/MasterFiles/MR/Leave_Status.aspx");
        }
        else
        {
            Response.Redirect("~/MasterFiles/MGR/MGR_Index.aspx");
        }
    }
    protected void btnReject_Click(object sender, EventArgs e)
    {
        try
        {
            txtreject.Visible = true;
            btnSubmit.Visible = true;
            btnReject.Visible = false;

            btnApproved.Visible = false;
            lblRejectReason.Visible = true;
            txtreject.Focus();
        }
        catch (Exception ex)
        {

        }

    }
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    int iReturn = -1;
    //    sfcode = Request.QueryString["sfcode"];
    //    Leave_Id = Request.QueryString["Leave_Id"].ToString();
    //    if (sfcode != null)
    //    {
    //        AdminSetup adm = new AdminSetup();
    //        iReturn = adm.Leave_Reject_Mgr(sfcode, Session["sf_Name"].ToString(), Leave_Id, txtreject.Text);
    //        if (iReturn > 0)
    //        {
    //            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
    //            {
    //                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Rejected Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
    //            }
    //            else
    //            {
    //                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Rejected Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
    //            }

    //        }
    //    }
    //}
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;
        sfcode = Request.QueryString["sfcode"];
        Leave_Id = Request.QueryString["Leave_Id"].ToString();
        DateTime dtFrom = new DateTime();
        DateTime dtTo = new DateTime();
        DateTime dtFromTo = new DateTime();
        string From_date = "";
        string to_date = "";
        string all_dates = string.Empty;
        if (sfcode != null)
        {
            AdminSetup adm = new AdminSetup();
            dsAdminSetup = adm.GetLeaveDates(div_code, sfcode, Leave_Id);

            if (dsAdminSetup.Tables[0].Rows.Count > 0)
            {

                dtFrom = Convert.ToDateTime(dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                From_date = dtFrom.Month + "-" + dtFrom.Day + "-" + dtFrom.Year;
                dtTo = Convert.ToDateTime(dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());
                to_date = dtTo.Month + "-" + dtTo.Day + "-" + dtTo.Year;
                dsTerritory = adm.getAllDaysBetweenTwoDate(From_date, to_date);
                if (dsTerritory.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dsTerritory.Tables[0].Rows)
                    {
                        dtFromTo = Convert.ToDateTime(dr["AllDays"].ToString());
                        string dates = dtFromTo.Month + "-" + dtFromTo.Day + "-" + dtFromTo.Year;

                        all_dates += dates + "','";
                        //   strSf_Code = strSf_Code.Replace(SfCode + ',',''',''');
                        //strSf_Code += replace(SfCode,',',''','''); 
                    }
                    all_dates = "'" + all_dates;
                    all_dates = all_dates.Remove(all_dates.Length - 2);
                    DataSet dslev = new DataSet();
                    AdminSetup ad = new AdminSetup();
                    dslev = ad.Max_activity_date(sfcode, div_code);
                    using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
                    {
                        connection.Open();

                        SqlCommand command = connection.CreateCommand();
                        SqlTransaction transaction;

                        // Start a local transaction.
                        transaction = connection.BeginTransaction("SampleTransaction");

                        // Must assign both transaction object and connection
                        // to Command object for a pending local transaction
                        command.Connection = connection;
                        command.Transaction = transaction;

                        try
                        {
                            command.CommandText =

                                 " update mas_Leave_Form set Leave_Active_Flag = 1 ,LastUpdt_Date= getdate(), Leave_App_Mgr ='" + Session["sf_Name"].ToString() + "', Rejected_Reason = '" + txtreject.Text + "' " +
                                  " where sf_code = '" + sfcode + "' and Leave_Active_Flag=2 and Leave_Id='" + Leave_Id + "' ";

                            command.ExecuteNonQuery();
                            command.CommandText =

                                 " update DCRMain_Temp set confirmed = 2, ReasonforRejection= '" + txtreject.Text + "' where Activity_Date in ( " + all_dates + " ) and Sf_Code = '" + sfcode + "' ";

                            command.ExecuteNonQuery();

                            //if (dslev.Tables[0].Rows.Count > 0)
                            //{
                            //    if (dslev.Tables[0].Rows[0]["MaxDate"].ToString() == dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(1).ToString())
                            //    {
                            //        command.CommandText =

                            //      " update Mas_Salesforce_DCRTPdate set Last_DCR_Date='" + dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().Substring(6, 4) + "-" + dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().Substring(3, 2) + "-" + dsAdminSetup.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().Substring(0, 2) + "'  where Sf_Code = '" + sfcode + "' ";

                            //        command.ExecuteNonQuery();
                            //    }
                            //}
                            // Attempt to commit the transaction.
                            transaction.Commit();
                            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == null || Session["sf_type"].ToString() == "3")
                            {
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Rejected Successfully');window.location='../../MasterFiles/Leave_Admin_Approval.aspx';</script>");
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Rejected Successfully');window.location='../../MasterFiles/MGR/MGR_Index.aspx';</script>");
                            }

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
                            Console.WriteLine("  Message: {0}", ex.Message);

                            // Attempt to roll back the transaction.
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception ex2)
                            {
                                Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                                Console.WriteLine("  Message: {0}", ex2.Message);
                            }
                        }
                    }



                }
            }

        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtLeave.Text = "";
        txtLeaveto.Text = "";
        lblDaysCount.Text = "";
        txtreason.Text = "";

        txtAddr.Text = "";
        ddltype.SelectedValue = "0";
        lblValidreason.Text = "";
    }
    protected void btnleavedcr_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/DCR/DCR_Entry.aspx");
    }
}