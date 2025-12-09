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
public partial class UserControl_MR_Menu : System.Web.UI.UserControl
{
    string _isErr;
    string _sURL;
    string div_code = string.Empty;
    
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    DataSet dsTerritory = null;
    DataSet dsdiv = null;
    string menu_name = string.Empty;
    int time;
    protected void Page_Load(object sender, EventArgs e)
    {

        div_code = Session["div_code"].ToString();
        LblUser.Text = "Welcome " + Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"];
        LblDiv.Text = Session["div_name"].ToString();
        if (Session["div_name"] != null)
        {
            //LblDiv.Text = Session["div_name"].ToString();
        }
        if (!Page.IsPostBack)
        {
         
            //ServerStartTime = DateTime.Now;
            //base.OnPreRender(e);
            //Session["Reset"] = true;            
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
                lblTerritory.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                lblTerritory1.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }
            DataSet ds = new DataSet();
            UserLogin ul = new UserLogin();
            ds = ul.MR_Menu_View_Div(Session["div_code"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                menu_name = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
            string[] menu;

            menu = menu_name.Split(',');
            foreach (string st in menu)
            {

                validateMenuItem(ul_Inf, st);
                validateMenuItem(ul_Act, st);
                //validateMenuItem(ul_Mis, st);
                validateMenuItem(ul_Opt, st);

                //if (LiDiv.ID == st)
                //{
                //    LiDiv.Visible = false;
                //}
            }


            if (div_code == "15")
            {
               // lblChange.Visible = false;
                liMRIn14.Visible = true;
            }
            if (div_code == "35" || div_code == "47" || div_code == "46")
            {
                liaimil.Visible = true;
                liMrOpt8.Visible = false;

            }
            ulliBus.Visible = true;
            liMrAct15.Visible = true;
            if (div_code != "9")
            {
                //ulliSamDes.Visible = false;
                liA9.Visible = false;
                ulliInDes.Visible = false;
            }
            //if (div_code != "2")
            //{
            //    liunique.Visible = true;
               
            //}
            //if (div_code == "8" || div_code == "9" || div_code == "10")
            //{
            //    liMrAct8.Visible = false;
            //}
            //if (div_code != "2")
            //{
            //    ulliDoc.Visible = false;
            //}
            //else
            //{
            //    ulliDoc.Visible = true;
            //}
            //if (div_code != "43")
            //{
               
            //    lblpay.Visible = false;
            //    lipay.Visible = false;
            //}
            DataTable DCExp = new DataTable();
            Distance_calculation Exp = new Distance_calculation();
            DCExp = Exp.osCalcRwwisestpCnt(div_code);

            if ("1".Equals(DCExp.Rows[0]["rwwise_calc"].ToString()))
                {
                    liMRRwExp.Visible = true;
                }
                else
                {
                    liMrAct12.Visible = true;
                }
            Get_unique();
            
        }
        Get_CrmMgr_Status();
    }
    private void Get_unique()
    {
        AdminSetup adm = new AdminSetup();
        DataSet dsadmin = new DataSet();
        dsadmin = adm.getSetup_forTargetFix(div_code);
        if (dsadmin.Tables[0].Rows.Count > 0)
        {
            string Unique_dr = dsadmin.Tables[0].Rows[0]["Unique_DRs_Needed"].ToString();
            //string Unique_chem = dsadmin.Tables[0].Rows[0]["Unique_Chem_Needed"].ToString();
            string Unique_hsptl = dsadmin.Tables[0].Rows[0]["Unique_Hsptl_Needed"].ToString();

            if (Unique_dr == "Y")
            {
                liunique.Visible = true;
                li2.Visible = false;
                ulliDoc.Visible = false;
            }
            else
            {
                liunique.Visible = false;
                ulliDoc.Visible = true;
            }

            if (Unique_hsptl == "Y")
            {
                liuniqueH.Visible = true;
                ulliHos.Visible = false;
            }
            else
            {
                liuniqueH.Visible = false;
                ulliHos.Visible = true;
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

            if (Status == "Y" || Status == "N" || Status == "AB")
            {
                ululCRM.Visible = true;
                ulliCRM.Visible = true;
                liMrCRM101.Visible = true;
            }
            else
            {
                ululCRM.Visible = false;
                ulliCRM.Visible = false;
                liMrCRM101.Visible = false;
            }
        }
        else
        {
            ululCRM.Visible = false;
            ulliCRM.Visible = false;
            liMrCRM101.Visible = false;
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
        System.Threading.Thread.Sleep(time);
        Response.Redirect(Session["backurl"].ToString());
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        AdminSetup adm = new AdminSetup();
        int iReturn = adm.AddQuery(ddlProb.SelectedItem.Text, txtQuery.Text, div_code, Session["sf_code"].ToString());

        if (iReturn > 0)
        {    
           
   
            
        }
        ddlProb.SelectedIndex = -1;
        txtQuery.Text = "";


    }

  
}