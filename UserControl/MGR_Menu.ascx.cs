using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Configuration;
using System.Data;
using Bus_EReport;
using DBase_EReport;

public partial class UserControl_MGR_Menu : System.Web.UI.UserControl
{
    string _isErr;
    string _sURL;
    string div_code = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsdiv = null;
    string menu_name = string.Empty;
    int time;
    protected void Page_Load(object sender, EventArgs e)
    {
        LblUser.Text = "Welcome " + Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
        div_code = Session["div_code"].ToString();
        if (Session["div_name"] != null)
        {
            LblDiv.Text = Session["div_name"].ToString();
        }
        if (!Page.IsPostBack)
        {

            //ServerStartTime = DateTime.Now;
            //base.OnPreRender(e);
            //Session["Reset"] = true;
            ////Configuration config = WebConfigurationManager.AppSettings.Get("");
            //Configuration conf = WebConfigurationManager.OpenWebConfiguration(System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath);
            //SessionStateSection section = (SessionStateSection)conf.GetSection("system.web/sessionState");
            //int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            //string script = "<script language='JavaScript'>SessionExpireAlert(" + timeout + ");</script>";
            //Page.RegisterStartupScript("myscript", script);
            Division div = new Division();
            dsdiv = div.getLogo(div_code);

            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                img.Src = dsdiv.Tables[0].Rows[0]["div_logo"].ToString();
            }
            DataSet dsTerritory = new DataSet();
            Territory terr = new Territory();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                //menu1.Title = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"] + " " + "List";
               // lblTerritory.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                lblRoute.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }

            //if (div_code != "45")
            //{
            //    liOp43.Visible = false;
            //}
         

            DataSet ds = new DataSet();
            UserLogin ul = new UserLogin();
            ds = ul.MGR_Menu_View_Div(Session["div_code"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                menu_name = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            string[] menu;

            menu = menu_name.Split(',');
            foreach (string st in menu)
            {
                validateMenuItem(ul_MGRInf, st);
                validateMenuItem(ul_Act, st);
                validateMenuItem(ul_Mis, st);
                validateMenuItem(ul_Opt, st);

                //if (LiDiv.ID == st)
                //{
                //    LiDiv.Visible = false;
                //}
            }
           
            if (div_code == "35" || div_code == "47" || div_code == "46")
            {
               //liaimil.Visible = true;
               liMgrOpt8.Visible = false;
                //liaimil123.Visible = true;

            }
            if(Session["Designation_Short_Name"].ToString() == "DTM")
            {
                liindentry.Visible = true;
                liindview.Visible = true;
                lidtmupdation.Visible = true;
            }
            if (Session["Designation_Short_Name"].ToString() == "RSM")
            {
                liinrsmentry.Visible = true;
                lirsmstatus.Visible = true;
                lirsmupdation.Visible = true;
            }
            if (Session["Designation_Short_Name"].ToString() == "ZSM")
            {
                liinzsmentry.Visible = true;
                lizsmstatus.Visible = true;
            }
            
            //if (div_code != "2")
            //{
            //    liIn7.Visible = false;
            //    liIn8.Visible = false;
            //    //liMgrAct8.Visible = false;
            //}

            DataTable DCExp = new DataTable();
            Distance_calculation Exp = new Distance_calculation();
            DCExp = Exp.MGRstpCntMode(div_code, Session["Designation_Short_Name"].ToString());
            if (DCExp.Rows.Count > 0)
            {
                if ("A".Equals(DCExp.Rows[0]["Designation_Mode"].ToString()))
                {
                    liaimil123.Visible = true;
                }
                else if ("SA".Equals(DCExp.Rows[0]["Designation_Mode"].ToString()))
                {
                    liSemiAuto.Visible = true;
                }
                else
                {
                    lioths.Visible = true;
                }
            }
            else
            {
                lioths.Visible = true;
            }


            
        }
        Get_CrmMgr_Status();
        get_Coachingmenu();
    }
    private void get_Coachingmenu()
    {
        string squery = string.Empty;
        DataSet getcoach = new DataSet();
        DB_EReporting db_ER = new DB_EReporting();

        squery = "select Activity_sl_no,Activity_Name from Coaching_Activity_Master where division_code='" + div_code + "'";

        getcoach = db_ER.Exec_DataSet(squery);
        if (getcoach.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < getcoach.Tables[0].Rows.Count; i++)
            {
                ulcoachingForm.Controls.Add(new LiteralControl("<li id='licoform'" + i + "'><a class='dropdown - item' href='../../../../MasterFiles/Options/Coaching_Form.aspx?CoachID=" + getcoach.Tables[0].Rows[i]["Activity_sl_no"].ToString() + "' onclick = ShowProgress(); > " + getcoach.Tables[0].Rows[i]["Activity_Name"].ToString() + " </a></li>"));
                //ulcoachingForm.Controls.Add(new LiteralControl("<li id='licoform" + i + "'><a class='dropdown-item' href='../../../../MasterFiles/Options/Coaching_Form.aspx onclick=ShowProgress();>" + getcoach.Tables[0].Rows[i]["Activity_Name"].ToString() + " </a></li>"));
            }
        }


    }

    private void Get_CrmMgr_Status()
    {
        SecSale ss = new SecSale();
        DataSet dsCrm = ss.Get_CrmMgr_Status(div_code);
        if (dsCrm.Tables[0].Rows.Count > 0)
        {
            string Status = dsCrm.Tables[0].Rows[0]["Crm_Mgr"].ToString();
            

            if (Status == "Y" || Status == "M")
            {
                //liIn101.Visible = true;
                liDrCRMMgr.Visible = true;
                //liIn102.Visible = true;
            }
            else if (Status == "A")
            {
                //liIn102.Visible = false;
                liDrCRMMgr.Visible = false;
                //liIn101.Visible = false;
            }
            else
            {
                liDrCRMMgr.Visible = false;
            }
        }
    }

    private void validateMenuItem(System.Web.UI.HtmlControls.HtmlGenericControl ulMenu, string menuId)
    {
        foreach (Control element in ulMenu.Controls)
        {
            //  list.Add(element);
            if (element.ID != null)
            {
                if (element.ID == menuId || element.ID.Contains("ulli"))
                {
                    if (element.ID == menuId)
                    {
                        element.Visible = false;
                        break;
                    }
                    else
                    {
                        foreach (Control ulliMenu in FindControl(element.ID).Controls)
                        {
                            if (ulliMenu.ID != null)
                            {
                                if (ulliMenu.ID == menuId || ulliMenu.ID.Contains("ulul"))
                                {
                                    if (ulliMenu.ID == menuId)
                                    {
                                        ulliMenu.Visible = false;
                                        break;
                                    }
                                    else
                                    {
                                        foreach (Control ululMenu in FindControl(ulliMenu.ID).Controls)
                                        {
                                            if (ululMenu.ID == menuId && ululMenu.ID != null)
                                            {
                                                ululMenu.Visible = false;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    string _title;
    public string Title
    {
        get
        {
            return this._title;
        }
        set
        {
            this._title = value;
            lblHeading.Text = value;
        }
    }

    string _status;
    public string Status
    {
        get
        {
            return this._status;
        }
        set
        {
            this._status = value;
            lblStatus.Text = value;
            if (_isErr == "error")
                lblStatus.ForeColor = System.Drawing.Color.Red;
        }
    }


    public string isERR
    {
        get
        {
            return this._isErr;
        }
        set
        {
            this._isErr = value;
        }
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {

        ServerEndTime = DateTime.Now;
        TrackPageTime();//It will give you page load time  
    }
    public void TrackPageTime()
    {
        TimeSpan serverTimeDiff = ServerEndTime.Subtract(ServerStartTime);
        time = serverTimeDiff.Minutes;

    } 
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect(Session["backurl"].ToString());
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        AdminSetup adm = new AdminSetup();
        int iReturn = adm.AddQuery(ddlProb.SelectedItem.Text, txtQuery.Text, div_code, Session["sf_code"].ToString());
        if (txtQuery.Text != "")
        {
            if (iReturn > 0)
            {

                // ScriptManager.RegisterStartupScript(this.Page, typeof(System.Web.UI.Page), "ShowEmailPreview", "alert('Send Successfully');", true);

            }
        }
        ddlProb.SelectedIndex = -1;
        txtQuery.Text = "";


    }
}