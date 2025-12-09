using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Data.Common;
using System.Collections;
using System.Text;
using DBase_EReport;
using System.Globalization;
using DBase_EReport;

public partial class MasterFiles_Options_Rpt_Activity_Report_View : System.Web.UI.Page
{
    string dspstr = string.Empty;
    string div_code = string.Empty;
    DataSet dsSalesForce = new DataSet();
    bool errupl = true;
    string sfall = string.Empty;
    public string sfCode = string.Empty;
    public string sfstr = string.Empty;
    string Username = string.Empty;
    string fmon = string.Empty;
    public string fyr = string.Empty;
    public string pmonstr = string.Empty;
    string fmon_pre = string.Empty;
    string fyr_pre = string.Empty;
    string strwwith;
    int dt, jv;
    public string dtstr = string.Empty;
    public string strdcrdetails = string.Empty;
    DataSet dscomdata = new DataSet();
    DataTable dtcomdata = new DataTable();
    string getval = string.Empty;
    string pname = string.Empty;
    string phq = string.Empty;
    string fmon_next, fyr_next;

    DataSet dsDoc = null;
    SqlCommand cmd1;
    string str1 = "";
    int fldwrk = 0;
    int met_list = 0;
    double covg = 0;
    DataSet dsdoccat = new DataSet();
    DB_EReporting db_ER = new DB_EReporting();

    SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    DataSet ds;
    DataTable Dt;

    DataTable dtclass = new DataTable();

    
    protected void Page_Load(object sender, EventArgs e)
    {
        sfall = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        sfCode = Request.QueryString["fld"];
        fmon = Request.QueryString["mon"];
        fyr = Request.QueryString["yr"];
         

        DateTimeFormatInfo mfi = new DateTimeFormatInfo();
        pmonstr = mfi.GetMonthName(Convert.ToInt32(fmon)).ToString();
        if(Convert.ToInt32(fmon)==1)
        {
            fmon_pre = "12";
            fyr_pre = (Convert.ToInt32(fyr) - 1).ToString();
        } else
        {
            fmon_pre = (Convert.ToInt32(fmon)-1).ToString();
            fyr_pre = (Convert.ToInt32(fyr)).ToString();
        }
        if (Convert.ToInt32(fmon) == 12)
        {
            fmon_next = "1";
            fyr_next = (Convert.ToInt32(fyr) + 1).ToString();
        }
        else
        {
            fmon_next = (Convert.ToInt32(fmon) + 1).ToString();
            fyr_next = (Convert.ToInt32(fyr)).ToString();
        }
        if (!Page.IsPostBack)
        {
            //menu1.Title = this.Page.Title;
            //menu1.FindControl("btnBack").Visible = false;
             
        }

        if (Session["sf_type"].ToString() == "1")
        {
            //UserControl_MR_Menu c1 =
            //    (UserControl_MR_Menu)LoadControl("~/UserControl/MR_Menu.ascx");
            //Divid.Controls.Add(c1);
            //c1.FindControl("btnBack").Visible = false;
            //c1.Title = this.Page.Title;


            ////ddlFieldForce.SelectedValue = Session["sf_code"].ToString();
            //// ddlFieldForce.Enabled = false;
        }
        else if (Session["sf_type"].ToString() == "2")
        {
            //UserControl_MGR_Menu c1 =
            //(UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
            //Divid.Controls.Add(c1);
            //c1.FindControl("btnBack").Visible = false;
            //c1.Title = this.Page.Title;
            //Session["backurl"] = "Rpt_Hospital_Wise_Visit.aspx";

            //// Fill_MGR_Rpt();
        }
        else
        {
            if (Session["div_code"] != null)
            {
            //    UserControl_MenuUserControl c1 =
            //(UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
            //    Divid.Controls.Add(c1);
            //    //c1.FindControl("btnBack").Visible = true;
            //    c1.Title = this.Page.Title;
            }
            else if (Session["div_code"] == null)
            {
            //    UserControl_pnlMenu c1 =
            //(UserControl_pnlMenu)LoadControl("~/UserControl/pnlMenu.ascx");
            //    Divid.Controls.Add(c1);
            //    //c1.FindControl("btnBack").Visible = true;
            //    c1.Title = this.Page.Title;
            }
        }

                string strQry = "";
                strQry = "Select Sf_Name+' - '+sf_Designation_Short_Name+' - '+Sf_HQ sff,Sf_Name,Sf_HQ from Mas_Salesforce where Sf_Code='" + sfCode + "' ";
                dscomdata = db_ER.Exec_DataSet(strQry);
                if(dscomdata.Tables[0].Rows.Count>0)
                {
                    spn1.InnerText = dscomdata.Tables[0].Rows[0]["sff"].ToString();
                    pname= dscomdata.Tables[0].Rows[0]["Sf_Name"].ToString();
                    phq = dscomdata.Tables[0].Rows[0]["Sf_HQ"].ToString();
                }

                 
                //span_serv_year_tot.InnerText = "0.00";
                decimal serv_year_tot = 0;

                if(sfCode.Substring(0,2)=="MR")
                { 
                    strQry = "Select Work_Type, Worktype_Name_B WtypNm from DCRMain_Trans H inner join Mas_WorkType_BaseLevel L on H.Work_Type = L.WorkType_Code_B and Sf_Code = '" + sfCode + "' and Month(Activity_Date)= '" + fmon + "' and Year(Activity_Date)= '" + fyr + "'  and H.Division_Code=L.Division_Code";
                }
                else { 

                    strQry = "Select Work_Type, Worktype_Name_M WtypNm from DCRMain_Trans H inner join Mas_WorkType_Mgr L on H.Work_Type = L.WorkType_Code_M and Sf_Code = '" + sfCode + "' and Month(Activity_Date)= '" + fmon + "' and Year(Activity_Date)= '" + fyr + "'  and H.Division_Code=L.Division_Code";
                }
                dtcomdata = db_ER.Exec_DataTable(strQry);
        

                strQry = "Select Doc_Cat_Code, Doc_Cat_Name from Mas_Doctor_Category where Doc_Cat_Active_Flag = 0 and Division_Code = '"+ div_code +"' order by Doc_Cat_Name";
                dsdoccat = db_ER.Exec_DataSet(strQry);

        //strQry = "Select count(trans_slno) from DCRMain_Trans where Sf_Code = '" + sfCode + "' and Month(Activity_Date)= '" + fmon + "' and Year(Activity_Date)= '" + fyr + "'";
        strQry = "exec Activity_Report '" + sfCode + "','" + fmon + "','" + fyr + "','"+ div_code + "'";
                dscomdata = db_ER.Exec_DataSet(strQry);
        if (dscomdata.Tables[0].Rows.Count > 0)
        {
            // for (jv = 0; jv < dscomdata.Tables[0].Rows.Count; jv++)
            //  {

            // if (dscomdata.Tables[0].Rows[jv]["Worktype_Name_M"].ToString()=="Field Work")
            // {
            strdcrdetails = strdcrdetails + "<table style='width:80%;border-collapse:collapse' border=1 align=center  >";

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
            "<td align=\"left\" style=\"width:40%\"><font class=\"Spn1\" ><b>Name</b></font></td>" +
                "<td align=\"left\"><font class=\"Spn1\" >" + pname.ToString() + "</font></td>" +
            " </tr>";


            strdcrdetails = strdcrdetails + "<tr height=25px>" +
            "<td align=\"left\"><font class=\"Spn1\" ><b>HQ</b></font></td>" +
                "<td align=\"left\"><font class=\"Spn1\" >" + phq.ToString() + "</font></td>" +
            " </tr>";

            getval = "";
            string filter = "WtypNm <> 'Holiday'  and WtypNm <> 'Sunday'  and WtypNm <> 'Weekly Off'  and WtypNm <> 'Leave' ";
            DataRow[] rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                       "<td align=\"left\"><font class=\"Spn1\" ><b>NO.OF WORKNIG DAYS</b></font></td>" +
                           "<td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["workday"].ToString() + "</font></td>" +
                       " </tr>";
            getval = "";
            filter = "WtypNm = 'Holiday' or WtypNm = 'Sunday' or WtypNm = 'Weekly Off' ";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }
            DateTime today = DateTime.Today;

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                       "<td align=\"left\"><font class=\"Spn1\" ><b>SUNDAYS / HOLIDAYS</b></font></td>" +
                           "<td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td>" +
                       " </tr>";

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                           //"<td align=\"left\"><font class=\"Spn1\" ><b>REPORTS RECEIVED AS ON 01." + fmon_next.ToString() + "." + fyr_next + "</b></font></td>" +
                           "<td align=\"left\"><font class=\"Spn1\" ><b>REPORTS RECEIVED AS ON " + DateTime.Today.ToString("dd-MM-yyyy")+"</b></font></td>" +
                               "<td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["rpt_rec"].ToString() + "</font></td>" +
                           " </tr>";


            getval = "";
            filter = "WtypNm = 'Leave' ";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }


            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                           "<td align=\"left\"><font class=\"Spn1\" ><b>LEAVE</b></font></td>" +
                               "<td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td>" +
                           " </tr>";
            getval = "";
            filter = "WtypNm = 'Camp Work' or WtypNm = 'Drs Survey' ";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                           "<td align=\"left\"><font class=\"Spn1\" ><b>CAMP / DRS.CONFERENCE</b></ font></td>" +
                               "<td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td>" +
                           " </tr>";

            getval = "";
            filter = "WtypNm = 'Cycle Meeting' or WtypNm = 'Review Meeting' or WtypNm = 'Product Launch' ";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }


            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                          "<td align=\"left\"><font class=\"Spn1\" ><b>CYCLE MEET/ LAUNCH MEET / REVIEW MEET / BUDGET MEETING</b></font></td>" +
                              "<td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td>" +
                          " </tr>";
            getval = "";
            filter = "WtypNm = 'Training' or WtypNm = 'Induction Work' ";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                              "<td align=\"left\"><font class=\"Spn1\" ><b>TRAINING / INDUCTION</b></ font></td>" +
                                  "<td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td>" +
                              " </tr>";

            getval = "";
            filter = "WtypNm = 'No Field Work'";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
                              "<td align=\"left\"><font class=\"Spn1\" ><b>NO FIELD WORK</b></font></td>" +
                                  "<td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td>" +
                              " </tr>";

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
              "<td align=\"left\"><font class=\"Spn1\" ><b>SALES CLOSING / STOCKIST VISIT / DEPOT WORK (C.F)</b></font></td>" +
                  "<td align=\"left\"><font class=\"Spn1\" ></font></td>" +
              " </tr>";

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
             "<td align=\"left\"><font class=\"Spn1\" ><b>LEGAL WORK / STRIKE / ELECTION</b></font></td>" +
                 "<td align=\"left\"><font class=\"Spn1\" ></font></td>" +
             " </tr>";

            strdcrdetails = strdcrdetails + "<tr height=25px>" +
            "<td align=\"left\"><font class=\"Spn1\" ><b>INTERVIEW</b></font></td>" +
                "<td align=\"left\"><font class=\"Spn1\" ></font></td>" +
            " </tr>";

            getval = "";
            filter = "WtypNm = 'Transit'";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>TRANSIT</b></td><td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td></tr>";

            getval = "";
            filter = "WtypNm = 'Admin Work'";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>ADMIN DAY</b></td><td align=\"left\"><font class=\"Spn1\" >" + getval.ToString() + "</font></td></tr>";


            fldwrk = 0;
            getval = "";
            filter = "WtypNm = 'Field Work'";
            rw_stat = dtcomdata.Select(filter);
            if (rw_stat.Count() > 0)
            {
                getval = rw_stat.Count().ToString();
            }

            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>NO.OF DAYS FIELD WORK DONE</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["fld"].ToString() + "</font></td></tr>";
            if(dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["fld"]!=null)
            { 
                if(dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["fld"].ToString() != "" && dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["fld"].ToString() != "&nbsp;")
                { 
                    fldwrk = Convert.ToInt32(dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["fld"].ToString());
                }
            }


            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>DRS.MET</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["drmet"].ToString() + "</font></td></tr>";

                met_list = 0;
                if (dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["drmet"] != null)
                { 
                    if (dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["drmet"].ToString() != "" && dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["drmet"].ToString() != "&nbsp;")
                    {
                        met_list = Convert.ToInt32(dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["drmet"]);
                    }
                }
                covg = 0;
                if (fldwrk>0 && met_list>0)
                {
                    covg = Math.Round((Convert.ToDouble(met_list) / Convert.ToDouble(fldwrk)), 2);
                }


                            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>DRS.AVERAGE</b></td><td align=\"left\"><font class=\"Spn1\" >" + covg.ToString() + "</font></td></tr>";

                            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>CHEMISTS MET</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["chmmet"].ToString() + "</font></td></tr>";

            met_list = 0;
            if (dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["chmmet"] != null)
            {
                if (dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["chmmet"].ToString() != "" && dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["chmmet"].ToString() != "&nbsp;")
                {
                    met_list = Convert.ToInt32(dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["chmmet"]);
                }
            }
            covg = 0;
            if (fldwrk > 0 && met_list > 0)
            {
                covg = Math.Round((Convert.ToDouble(met_list) / Convert.ToDouble(fldwrk)), 2);
            }

            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>CHEMISTS AVERAGE</b></td><td align=\"left\"><font class=\"Spn1\" >" + covg.ToString() + "</font></td></tr>";

                            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>STOCKIST MET</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["stkmet"].ToString() + "</font></td></tr>";


                        if(dsdoccat.Tables[0].Rows.Count>0)
                        {
                            strQry = "Select count(Trans_Detail_Info_Code)cnt,Cat.Doc_Cat_Code from DCRMain_Trans Dcr WITH(INDEX = Dcr_Index),DCRDetail_Lst_Trans det, Mas_ListedDr Lst,Mas_Doctor_Category Cat where dcr.Trans_SlNo = det.Trans_SlNo and Dcr.sf_code = '" + sfCode +"' and Month(activity_date)= '"+fmon+"' and Year(activity_date)= '"+fyr+ "' and det.Trans_Detail_Info_Code = Lst.ListedDrCode and Trans_Detail_Info_Type = '1' and Lst.Doc_Cat_Code=Cat.Doc_Cat_Code and Lst.Division_Code=Cat.Division_Code group by Cat.Doc_Cat_Code ";
                            dtclass = db_ER.Exec_DataTable(strQry);

                            for (int kv=0; kv < dsdoccat.Tables[0].Rows.Count; kv++)
                            {
                                    getval = "0";
                                    filter = "Doc_Cat_Code = '"+ dsdoccat.Tables[0].Rows[Convert.ToInt32(kv)]["Doc_Cat_Code"].ToString() + "'";
                                    rw_stat = dtclass.Select(filter);
                                    if (rw_stat.Count() > 0)
                                    {
                                        getval = rw_stat.Count().ToString();
                                        if (rw_stat[0][0] != null)
                                        {
                                            getval = rw_stat[0][0].ToString();
                                        }
                                    }


                                 strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>" + dsdoccat.Tables[0].Rows[Convert.ToInt32(kv)]["Doc_Cat_Name"].ToString() + "</b></td><td align=\"left\"><font class=\"Spn1\" >" + getval + "</font></td></tr>";
                            }
                        }

                            


                     strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>NO.OF ZSM WORKED WITH</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["wrkwidth_mgr_three"].ToString() + "</font></td></tr>";

                        strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>NO.OF RSM WORKED WITH</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables      [0].Rows[Convert.ToInt32(jv)]["wrkwidth_mgr_two"].ToString() + "</font></td></tr>";


                        strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>NO.OF DTM WORKED WITH</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["wrkwidth_mgr"].ToString() + "</font></td></tr>";

                            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>NO.OF TM WORKED WITH</b></td><td align=\"left\"><font class=\"Spn1\" >" + dscomdata.Tables[0].Rows[Convert.ToInt32(jv)]["wrkwidth_mr"].ToString() + "</font></td></tr>";

                            strdcrdetails = strdcrdetails + "<tr height=25px><td align=\"left\"><font class=\"Spn1\" ><b>MARKET REPORT RECD UPTO</b></td><td align=\"left\"><font class=\"Spn1\" ></font></td></tr>";

                            strdcrdetails = strdcrdetails + "</table>";
                       // }
                        
                   // }
        }
        else
        {
            strdcrdetails = strdcrdetails + "<br><br><br><center><table><tr><td><font color=red size=4>No Record's Found</font></td></tr></table></center>";
        }
    }
      
}
