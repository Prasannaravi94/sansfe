using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Bus_EReport;

public partial class MasterFiles_Options_Delayed_Release : System.Web.UI.Page
{
    DataSet dsadmin = null;
    DataSet dsadm = null;
    DataSet dsTP = null;
    DataSet dsDCR = null;
    DataSet dsState = null;
    DataSet dsDivision = null;
    DataSet dsVisit = null;
    DataSet dsDCR_New = null;
    DataSet dsTerritory = null;
    DataSet dsLeave = new DataSet();
    DataSet dsPolicy = new DataSet();
    DataSet dsHoliday = new DataSet();
    string sState = string.Empty;
    string search = string.Empty;
    string state_cd = string.Empty;
    string[] statecd;
    string div_code = string.Empty;
    string Sf_Code = string.Empty;
    string txtLeave = string.Empty;
    string txtLeaveto = string.Empty;
    string state_code = string.Empty;
    string lblDaysCount = string.Empty;
    int time;
    DCR dc = new DCR();
    DataSet dsAdminSetup = null;
    DataSet dsAdminSetup2 = null;
    string LockSystem = string.Empty;
    string LockSystem2 = string.Empty;
    DataSet dsLock = null;
    string strSf_Code = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        Sf_Code = Session["sf_code"].ToString();
        if (!Page.IsPostBack)
        {
            AdminSetup ad = new AdminSetup();
            AdminSetup adm = new AdminSetup();
            dsAdminSetup = adm.FillLeave_Type(div_code);
            ddltype.DataTextField = "Leave_SName";
            ddltype.DataValueField = "Leave_code";
            ddltype.DataSource = dsAdminSetup;
            ddltype.DataBind();
            ddlYear.Visible = true;
            ddlMonth.Visible = true;
           
            SearchBy.Visible = false;
            ddlFields.Visible = false;
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
            TourPlan tp = new TourPlan();
            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    ddlYear.Items.Add(k.ToString());
                    ddlYear.SelectedValue = DateTime.Now.Year.ToString();
                    ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                    FillDays();
                }
            }
            FillMRManagers();
            tbl.Visible = false;
            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = this.Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
            if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu c1 =
                      (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
            //if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            //{
            //    UserControl_MenuUserControl c1 =
            //(UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    //c1.FindControl("btnBack").Visible = false;

            //    dsDCR = dc.get_Release_Sf(div_code, DateTime.Now.Month.ToString(), DateTime.Now.Year.ToString());
            //    if (dsDCR.Tables[0].Rows.Count > 0)
            //    {
            //        ddlFieldForce.DataTextField = "sf_name";
            //        ddlFieldForce.DataValueField = "sf_code";
            //        ddlFieldForce.DataSource = dsDCR;
            //        ddlFieldForce.DataBind();
            //    }                
            //}
            //else if (Session["sf_type"].ToString() == "2")
            //{
            //    UserControl_MGR_Menu c1 =
            //   (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            //    Divid.Controls.Add(c1);
            //    c1.Title = Page.Title;
            //    //c1.FindControl("btnBack").Visible = false;

            //    SalesForce sf = new SalesForce();
            //    dsDCR = sf.SalesForceListMgrGet(div_code, Sf_Code);

            //    if (dsDCR.Tables[0].Rows.Count > 0)
            //    {
            //        dsDCR.Tables[0].Rows[0].Delete();
            //        ddlFieldForce.DataTextField = "sf_name";
            //        ddlFieldForce.DataValueField = "sf_code";
            //        ddlFieldForce.DataSource = dsDCR;
            //        ddlFieldForce.DataBind();
            //    }
            //}
        }
        else
        {
            if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                c1.Title = this.Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
            if (Session["sf_type"].ToString() == "2")
            {
                UserControl_MGR_Menu c1 =
                      (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;
            }
        }
        //fillcolor();
    }

    private void FillMRManagers()
    {
        SalesForce sf = new SalesForce();
        dsDCR = sf.Hirarchy_UserList_All(div_code, "admin");
        if (dsDCR.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsDCR;
            ddlFieldForce.DataBind();

        }

        fillcolor();
    }

    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillDays();
        }
        catch (Exception ex)
        {

        }
    }
    private void Leavecheck()
    {
        txtLeave = ddlFrmdt.SelectedValue + '-' + ddlMonth.SelectedValue + '-' + ddlYear.SelectedValue;
        txtLeaveto = ddlTodt.SelectedValue + '-' + ddlMonth.SelectedValue + '-' + ddlYear.SelectedValue;
        if (txtLeave != "" && txtLeaveto != "")
        {

            DateTime dold = Convert.ToDateTime(txtLeave);
            DateTime dnew = Convert.ToDateTime(txtLeaveto);
            TimeSpan daydif = (dnew - dold);
            double dayd = (daydif.TotalDays) + 1;
            if (dold > dnew)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('To Date must be greater than From date');</script>");
                txtLeaveto = "";
                lblDaysCount = "";
            }
            lblDaysCount = dayd.ToString();

            Territory terr = new Territory();
            dsTerritory = terr.getSfname_Desig(ddlFieldForce.SelectedValue, div_code);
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
                    typecnt = Convert.ToDouble(lblBCL.Text) - Convert.ToDouble(lblACL.Text);
                    if (dayd > typecnt && typecnt >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";
                    }
                    maxcont = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Max_Continuation_Days"].ToString());
                    Holi = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["Holi_Sun_As_Leave"].ToString());
                    if (dayd > maxcont && maxcont >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + maxcont + " days available for Continuation');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";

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
                            txtLeaveto = "";
                            lblDaysCount = "";
                        }
                        //}
                    }

                }
                else if (ddltype.SelectedItem.Text.Trim() == "PL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "PL")
                {
                    int mincnt = 0;
                    typecnt = Convert.ToDouble(lblBPL.Text) - Convert.ToDouble(lblAPL.Text);
                    if (dayd > typecnt && typecnt >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";
                    }
                    mincnt = Convert.ToInt32(dsPolicy.Tables[0].Rows[0]["No_Mini_Days"].ToString());
                    if (mincnt > dayd)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert(' " + ddltype.SelectedItem.Text + " Should be availed for minimum " + mincnt + " days');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";

                    }
                    Holiday holi = new Holiday();
                    string FR_date2 = string.Empty;
                    DataSet dsg = new DataSet();
                    FR_date2 = dnew.Month + "-" + dnew.Day + "-" + dnew.Year;
                    Territory terr2 = new Territory();
                    dsTerritory = terr2.getSfname_Desig(ddlFieldForce.SelectedValue, div_code);
                    if (dsTerritory.Tables[0].Rows.Count > 0)
                    {
                        state_code = dsTerritory.Tables[0].Rows[0]["state_code"].ToString();
                    }
                    dsg = holi.getHolidays_Mr_Leave_From(state_code, div_code, DateTime.Now.Year.ToString(), FR_date2);
                    if (dsg.Tables[0].Rows.Count > 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Should not End on Holiday');</script>");
                        txtLeave = "";
                        txtLeaveto = "";
                        lblDaysCount = "";
                    }
                    if (dnew.DayOfWeek == DayOfWeek.Sunday)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('" + ddltype.SelectedItem.Text + " Should not End on Sunday');</script>");
                        txtLeaveto = "";
                        txtLeave = "";
                        lblDaysCount = "";
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "SL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "SL")
                {
                    typecnt = Convert.ToDouble(lblBSL.Text) - Convert.ToDouble(lblASL.Text);
                    if (dayd > typecnt && typecnt >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";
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
                            txtLeaveto = "";
                            lblDaysCount = "";
                        }
                        //}
                    }

                }
                else if (ddltype.SelectedItem.Text.Trim() == "LOP")
                {
                    typecnt = Convert.ToInt32(lblBLL.Text) - Convert.ToInt32(lblALL.Text);
                    if (dayd > typecnt && typecnt >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";
                    }
                }
                else if (ddltype.SelectedItem.Text.Trim() == "TL" && dsPolicy.Tables[0].Rows[0]["Type"].ToString() == "TL")
                {
                    typecnt = Convert.ToInt32(lblBTL.Text) - Convert.ToInt32(lblATL.Text);
                    if (dayd > typecnt && typecnt >= 0)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Not Possible to take more than " + ddltype.SelectedItem.Text + " " + typecnt + " days');</script>");
                        txtLeaveto = "";
                        lblDaysCount = "";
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
        DCR dcr = new DCR();
        DataSet ds = new DataSet();
        if (txtLeaveto != "")
        {
            ds = dcr.getLeave_Mr(ddlFieldForce.SelectedValue, Convert.ToDateTime(txtLeaveto));
            if (ds.Tables[0].Rows.Count > 0)
            {

                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Leave already applied for the selected Date');</script>");
                txtLeaveto = "";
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

    private void LeaveBalance_Det()
    {
        tbl.Visible = true;
        int c_cnt = 0;
        int p_cnt = 0;
        int s_cnt = 0;
        int lo_cnt = 0;
        int t_cnt = 0;
        AdminSetup adm = new AdminSetup();
        dsAdminSetup = adm.Get_Leave_Bal(div_code, ddlFieldForce.SelectedValue);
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
        dsLeave = ad.Leave_App_Pending_Days(div_code, ddlFieldForce.SelectedValue);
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

    public void FillDays()
    {
        ddlFrmdt.Items.Clear();
        ddlTodt.Items.Clear();
        //getting numbner of days in selected month & year
        int noofdays = DateTime.DaysInMonth(Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(ddlMonth.SelectedValue));
      
        //Fill days
        for (int i = 1; i <= noofdays; i++)
        {
            ddlFrmdt.Items.Add(i.ToString());
            ddlTodt.Items.Add(i.ToString());
        }
        ddlFrmdt.Items.FindByValue(System.DateTime.Now.Day.ToString()).Selected = true;// Set current date as selected
        ddlTodt.Items.FindByValue(System.DateTime.Now.Day.ToString()).Selected = true;
    }

    private void GetDCRdt()
    {
        if ((ddlMonth.SelectedIndex > 0) && (ddlYear.SelectedIndex > 0))
        {
            DCR dc = new DCR();
            dsDCR = dc.getleavedetails(div_code, ddlFieldForce.SelectedValue.ToString(), ddlMonth.SelectedValue.ToString(), ddlYear.SelectedValue.ToString(), ddlFrmdt.SelectedValue.ToString(), ddlTodt.SelectedValue.ToString(), ddltype.SelectedItem.Text.Trim());
            if (dsDCR.Tables[0].Rows.Count > 0)
            {
                btnSearch.Visible = false;
                ddlSrc.Visible = false;
                SearchBy.Visible = false;
                ddlFields.Visible = false;
                //grdRelease.Columns[8].Visible = true;
                //grdRelease.Columns[10].Visible = false;
                btnSubmit.Visible = true;
                grdRelease.Visible = true;
                grdRelease.DataSource = dsDCR;
                grdRelease.DataBind();
            }
            else
            {
                btnSubmit.Visible = false;
                grdRelease.DataSource = dsDCR;
                grdRelease.DataBind();
            }
        }
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
      LeaveBalance_Det();
      Leavecheck();
      GetDCRdt();   
    
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        tbl.Visible = true;
        Leavecheck();
        int iReturn = -1;
        DCR dcr = new DCR();
        if(ddlFieldForce.SelectedValue!="" || ddlFieldForce.SelectedValue!=null)
        {
            iReturn = dcr.Delete_DCR_Insert_Leave(ddlFieldForce.SelectedValue, ddlMonth.SelectedValue.ToString(), ddlYear.SelectedValue.ToString(), ddlFrmdt.SelectedValue.ToString(), ddlTodt.SelectedValue.ToString(), div_code, ddltype.SelectedItem.Text.Trim(), lblDaysCount);
        }
        if (iReturn > 0)
        {
            //Response.Write("DCR Edit Dates have been created successfully");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Leave Posted successfully');window.location='../../MasterFiles/Options/Leave_AutoPost.aspx';</script>");           
        }
    }

    protected void grdSalesForce_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            
        }        
    }
    private void fillcolor()
    {

        foreach (ListItem item in ddlFieldForce.Items)
        {
            if (item.Value == "0")
            {
                item.Attributes.Add("style", "background-color:" + "yellow"); ;
            }

        }
    }
    private void FillState(string div_code)
    {
        Division dv = new Division();
        dsDivision = dv.getStatePerDivision(div_code);
        if (dsDivision.Tables[0].Rows.Count > 0)
        {
            int i = 0;
            state_cd = string.Empty;
            sState = dsDivision.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            statecd = sState.Split(',');
            foreach (string st_cd in statecd)
            {
                if (i == 0)
                {
                    state_cd = state_cd + st_cd;
                }
                else
                {
                    if (st_cd.Trim().Length > 0)
                    {
                        state_cd = state_cd + "," + st_cd;
                    }
                }
                i++;
            }

            State st = new State();
            dsState = st.getState(state_cd);
            ddlSrc.DataTextField = "statename";
            ddlSrc.DataValueField = "state_code";
            ddlSrc.DataSource = dsState;
            ddlSrc.DataBind();
        }
    }

    protected void ddlFields_SelectedIndexChanged(object sender, EventArgs e)
    {
        search = ddlFields.SelectedValue.ToString();
        grdRelease.PageIndex = 0;

        if (search == "StateName")
        {
            ddlSrc.Visible = true;
            btnSearch.Visible = true;
            FillState(div_code);
            ddlSrc.Focus();
        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Session["GetCmdArgChar"] = string.Empty;
        grdRelease.PageIndex = 0;
        Search();

    }

    private void Search()
    {
        search = ddlFields.SelectedValue.ToString();

        if (search == "StateName")//changes in query
        {
            DCR dc = new DCR();
            dsDCR_New = dc.get_Release_All_fieldforce_Search(div_code, ddlMonth.SelectedValue, ddlYear.SelectedValue, ddlSrc.SelectedValue);//done by resh in query
            if (dsDCR_New.Tables[0].Rows.Count > 0)
            {
                grdRelease.Visible = true;
                grdRelease.DataSource = dsDCR_New;
                grdRelease.DataBind();

            }
            else
            {
                grdRelease.DataSource = dsDCR_New;
                grdRelease.DataBind();
            }
        }
    }

    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillDays();
        }
        catch (Exception ex)
        {

        }
    }    
}