using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Web.UI.HtmlControls;
using System.Web.Security;
using Bus_EReport;
using DBase_EReport;
using System.Text.RegularExpressions;
using System.Text;
using System.Web.Services;
using System.Web.Script.Services;
using DBase_EReport;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
public partial class MasterFiles_MGR_MGR_TP_Entry : System.Web.UI.Page
{
    string sf_code = string.Empty;
    string div_code = string.Empty;
    string sf_type = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    DataSet dsWrktype = new DataSet();
    DataSet dsMR = new DataSet();
    DataSet dsTP = new DataSet();
    string state_code = string.Empty;
    string TP_Date = string.Empty;
    string TP_Day = string.Empty;
    string TP_Terr_Value = string.Empty;
    string TP_Terr_Name = string.Empty;
    string wrktype_code = string.Empty;
    string ddlWwrktype_name = string.Empty;
    string TP_Objective = string.Empty;
    string ccp = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();
        sf_type = Session["sf_type"].ToString();
        string strQry2 = string.Empty;
        DataSet dswrk = new DataSet();
        if (!Page.IsPostBack)
        {
            menu.Title = this.Page.Title;
            menu.FindControl("btnBack").Visible = false;

            BindDate();
            getmgrDet();
            getTp();
            strQry2 = "SELECT wrktype = STUFF(( SELECT distinct ',' + Worktype_Name_M " +
                        " FROM Mas_WorkType_Mgr where  division_code='" + div_code + "' and  Worktype_Name_M='Field Work'  " +
                         " FOR XML PATH('') ), 1, 1, '') ";
            dswrk = db_ER.Exec_DataSet(strQry2);

            hdnwrktype.Value = dswrk.Tables[0].Rows[0]["wrktype"].ToString();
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
                ddlYear.Items.Add(k.ToString());
            }
            ddlYear.Text = DateTime.Now.Year.ToString();
            ddlMonth.SelectedValue = DateTime.Today.AddMonths(1).Month.ToString();
            if (ddlMonth.SelectedValue == "1")
            {
                int yr = Convert.ToInt32(ddlYear.SelectedValue) + 1;
                ddlYear.Text = yr.ToString();
            }


        }
    }
    private void getmgrDet()
    {
        string strQry = string.Empty;
        DataSet dsDet = new DataSet();
        strQry = " select a.Sf_Name +' - ' +sf_Designation_Short_Name+' - '+a.Sf_HQ as sf_name,sf_emp_id, CONVERT(varchar,Sf_Joining_Date,103) as Sf_Joining_Date, " +

                " (select Sf_Name +' - ' + sf_Designation_Short_Name + ' - '+Sf_HQ  from Mas_Salesforce v where v.Sf_Code=b.TP_AM) as Reporting_to_tp,  " +
                " (select last_tp_date from mas_salesforce where sf_code='" + sf_code + "') last_tp_date " +
                " from Mas_Salesforce a , Mas_Salesforce_AM b where a.Sf_Code='" + sf_code + "' " +
                " and a.Sf_Code=b.Sf_Code";

        dsDet = db_ER.Exec_DataSet(strQry);

        if (dsDet.Tables[0].Rows.Count > 0)
        {
            lblsf_name.Text = dsDet.Tables[0].Rows[0]["sf_name"].ToString();
            lblempid.Text = dsDet.Tables[0].Rows[0]["sf_emp_id"].ToString();
            lbldoj2.Text = dsDet.Tables[0].Rows[0]["Sf_Joining_Date"].ToString();
            lblreportname.Text = dsDet.Tables[0].Rows[0]["Reporting_to_tp"].ToString();
        }
    }
    protected void btngo_Click(object sender, EventArgs e)
    {

        getTp();
    }
    private void getTp()
    {
        ddlMonth.Enabled = false;
        ddlYear.Enabled = false;
        DataSet dsSlno = new DataSet();
        string str = string.Empty;
        string strQry = string.Empty;

        str = "select SF_Code from trans_tp where sf_code='" + sf_code + "' and tour_month='" + ddlMonth.SelectedValue + "' and tour_year='" + ddlYear.SelectedValue + "'";
        dsSlno = db_ER.Exec_DataSet(str);

        if (dsSlno.Tables[0].Rows.Count > 0)
        {
            strQry = " select CONVERT(varchar,Tour_Date,103) as date,DATENAME(dw,Tour_Date) as day_name,'' Holiday,'' weekoff,'' Field_Work,Objective,Worked_With_SF_Code " +
                       "  as territory_code, WorkType_Code_B as WorkType_Code_M ,Worktype_Name_B as WorkType_Name_M,Tour_Schedule2 as days_check,Worked_With_SF_Code as sf_code,Worked_With_SF_Name as sf_name " +
                      " from Trans_TP where SF_Code='" + sf_code + "' and month(Tour_Date)='" + ddlMonth.SelectedValue + "' and year(Tour_Date)='" + ddlYear.SelectedValue + "' and confirmed=1 and change_status=1 order by Tour_Date  ";
            dsTP = db_ER.Exec_DataSet(strQry);

            if (dsTP.Tables[0].Rows.Count > 0)
            {
                grdTP.Visible = true;
                btnSave.Visible = true;
                grdTP.DataSource = dsTP;
                grdTP.DataBind();

            }
            else
            {
                grdTP.DataSource = dsTP;
                grdTP.DataBind();
            }


        }
        else
        {
            strQry = "EXEC MGR_TP_Entry '" + div_code + "','" + sf_code + "','" + ddlMonth.SelectedValue + "','" + ddlYear.SelectedValue + "'";
            dsTP = db_ER.Exec_DataSet(strQry);

            if (dsTP.Tables[0].Rows.Count > 0)
            {
                grdTP.Visible = true;
                btnSave.Visible = true;
                grdTP.DataSource = dsTP;
                grdTP.DataBind();
            }
            else
            {
                grdTP.DataSource = dsTP;
                grdTP.DataBind();
            }
        }
    }

    protected DataSet FillWorkType()
    {
        TP_New tp = new TP_New();
        dsWrktype = tp.getWorkType_Select(div_code);
        return dsWrktype;
    }
    protected DataSet FillSf()
    {
        DCR dc = new DCR();
        dsMR = dc.getTerrHQ_DCR_ALL(sf_code);
        if (dsMR.Tables[0].Rows.Count > 0)
        {
            dsMR.Tables[0].Rows[0].Delete();
        }
        return dsMR;
    }
    protected void grdTP_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblSNo = (Label)e.Row.FindControl("lblSNo");
            Label lblDate = (Label)e.Row.FindControl("lblDate");
            Label lblDay_name = (Label)e.Row.FindControl("lblDay_name");

            HiddenField hdnholiday = (HiddenField)e.Row.FindControl("hdnholiday");
            HiddenField hdnweekoff = (HiddenField)e.Row.FindControl("hdnweekoff");
            DropDownList ddlwrktype = (DropDownList)e.Row.FindControl("ddlwrktype");

            TextBox txtObjective = (TextBox)e.Row.FindControl("txtObjective");
            HiddenField hdnField_Work = (HiddenField)e.Row.FindControl("hdnField_Work");
            HiddenField hdnworkwith_code = (HiddenField)e.Row.FindControl("hdnworkwith_code");
            HiddenField hdnwrktype_code = (HiddenField)e.Row.FindControl("hdnwrktype_code");
            ListBox ddlSf = (ListBox)e.Row.FindControl("ddlSf");
            //if (ddlwrktype != null)
            //{
            //    DataRowView row = (DataRowView)e.Row.DataItem;
            //    ddlwrktype.SelectedIndex = ddlwrktype.Items.IndexOf(ddlwrktype.Items.FindByText(row["Worktype_Name_M"].ToString()));
            //}
            //if (ddlwrktype != null)
            //{


            //    string lblWk = lblwkof.Text;

            //    sf = (lblWk).Split(',');
            //    foreach (string wof in sf)
            //    {
            //        if (wof != "")
            //        {
            //            listboxes.Items[Convert.ToInt32(wof)].Selected = true;
            //        }
            //    }
            //}

            //   HiddenField hdnweekday = (HiddenField)e.Row.FindControl("hdnweekday");

            // DropDownList ddlstp = (DropDownList)e.Row.FindControl("ddlstp");
            string workw_code = string.Empty;

            for (int i = 0; i < ddlSf.Items.Count; i++)
            {
                if (hdnworkwith_code.Value.Contains(ddlSf.Items[i].Value))
                {
                    ddlSf.Items[i].Selected = true;
                    workw_code += ddlSf.Items[i].Text + ",";
                }
            }
            ddlwrktype.SelectedValue = hdnwrktype_code.Value;

            ddlSf.Text = workw_code.TrimEnd(',');

            if (hdnweekoff.Value != "")
            {
                ddlwrktype.SelectedValue = hdnweekoff.Value;
            }
            if (hdnholiday.Value != "")
            {
                ddlwrktype.SelectedValue = hdnholiday.Value;

            }
            if (hdnweekoff.Value == "" && hdnholiday.Value == "")
            {
                ddlwrktype.SelectedValue = hdnField_Work.Value;

            }
            if (ddlwrktype.SelectedItem.Text != "Field Work")
            {
                ddlSf.Enabled = false;
                ddlSf.SelectedValue = "0";
            }
            if (ddlwrktype.SelectedValue == "0")
            {
                ddlwrktype.SelectedItem.Text = "Weekly Off";
            }
            if (ddlwrktype.SelectedItem.Text == "Holiday")
            {
                ddlSf.Enabled = false;
                ddlSf.SelectedValue = "0";

                lblSNo.BackColor = System.Drawing.Color.Aquamarine;
                lblDate.BackColor = System.Drawing.Color.Aquamarine;
                lblDay_name.BackColor = System.Drawing.Color.Aquamarine;
            }

            else if (ddlwrktype.SelectedItem.Text == "Weekly Off")
            {
              //  ddlwrktype.Enabled = false;
                ddlSf.SelectedValue = "0";
                ddlwrktype.SelectedValue = hdnweekoff.Value;
                ddlSf.Enabled = false;

                txtObjective.Text = "Weekly Off";
                // ddlTerr.SelectedValue = "0";

                lblSNo.BackColor = System.Drawing.Color.Pink;
                lblDate.BackColor = System.Drawing.Color.Pink;
                lblDay_name.BackColor = System.Drawing.Color.Pink;
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[19]
        {
            new DataColumn("SF_Code", typeof(string)),
            new DataColumn("Tour_Month", typeof(int)),
            new DataColumn("Tour_Year",typeof(int)) ,
            new DataColumn("Submission_date",typeof(string)) ,
            new DataColumn("Tour_Date", typeof(string)),
            new DataColumn("WorkType_Code_M", typeof(string)),
            new DataColumn("Worktype_Name_M",typeof(string)) ,
            new DataColumn("Tour_Schedule1",typeof(string)) ,
             new DataColumn("Tour_Schedule2",typeof(string)) ,
             new DataColumn("Worked_With_SF_Code",typeof(string)) ,
             new DataColumn("Worked_With_SF_Name",typeof(string)) ,
            new DataColumn("Objective",typeof(string)) ,
            new DataColumn("Division_Code", typeof(int)),
            new DataColumn("Confirmed", typeof(int)),

            new DataColumn("Change_Status",typeof(int)) ,

            new DataColumn("Territory_Code1", typeof(string)),

            new DataColumn("TP_Sf_Name", typeof(string)),
            new DataColumn("TP_Approval_MGR",typeof(string)) ,
            new DataColumn("Entry_mode",typeof(string))



        }
        );


        TP_New tp = new TP_New();
        foreach (GridViewRow row in grdTP.Rows)
        {


            Label lblDate = (Label)row.FindControl("lblDate");
            TP_Date = lblDate.Text.ToString();

            DateTime tpdate = Convert.ToDateTime(TP_Date);
            DropDownList ddlwrktype = (DropDownList)row.FindControl("ddlwrktype");
            CheckBoxList chkTerritory = (CheckBoxList)row.FindControl("chkTerritory");
            wrktype_code = ddlwrktype.SelectedValue.ToString();

            ListBox ddlSf = (ListBox)row.FindControl("ddlSf");


            string mr_code = string.Empty;
            string mr_name = string.Empty;

            string territory_code = string.Empty;
            string territory_name = string.Empty;
            string iday = string.Empty;

            string Final_code = string.Empty;

            if (wrktype_code == "0")
            {
                ddlWwrktype_name = "0";
            }
            else
            {
                ddlWwrktype_name = ddlwrktype.SelectedItem.Text;
            }


            TextBox txtObjective = (TextBox)row.FindControl("txtObjective");



            TP_Objective = txtObjective.Text.ToString().Trim().Replace("'", "");


            DateTime dt_TourPlan = Convert.ToDateTime(TP_Date);

            Label lblDay_name = (Label)row.FindControl("lblDay_name");




            int Change_Status = 0;
            int Confirmed = 0;


            TP_New dr = new TP_New();
            DataSet dsccp = new DataSet();
            DataSet dsc = new DataSet();
            ccp = "";
            dsccp = dr.CCp_View_New(tpdate.Month.ToString(), tpdate.Year.ToString());
            if (dsccp.Tables[0].Rows.Count > 0)
            {
                dsccp.Tables[0].DefaultView.RowFilter = "date = '" + tpdate.Day.ToString() + "'";
                DataTable dt2 = (dsccp.Tables[0].DefaultView).ToTable();
                dsc.Tables.Add(dt2);
                ccp = dsc.Tables[0].Rows[0]["days_check"].ToString().Trim();

            }
            Final_code = "";
            territory_code = "";
            territory_name = "";
            for (int i = 0; i < ddlSf.Items.Count; i++)
            {

                if (ddlSf.Items[i].Selected)
                {
                    mr_code += ddlSf.Items[i].Value + ",";
                    mr_name += ddlSf.Items[i].Text + ",";
                    dsTP = tp.GetTerritory_Mgr_CCP(ddlSf.Items[i].Value.ToString(), ccp.Trim());//New correction
                    if (dsTP.Tables[0].Rows.Count > 0)
                    {
                        territory_name += dsTP.Tables[0].Rows[0]["Territory_Name"] + ",";
                        territory_code += dsTP.Tables[0].Rows[0]["Territory_Code"] + "/";
                        iday = dsTP.Tables[0].Rows[0]["day"].ToString();
                    }

                    /*

                    dsTP = tp.FetchTerritory_Chkbox_new(ddlSf.Items[i].Value.ToString());//New correction
              
                    chkTerritory.Items.Clear();
                    if (dsTP.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dataRow in dsTP.Tables[0].Rows)
                        {
                            ListItem liTerr = new ListItem();
                            liTerr.Value = dataRow["Territory_Code"].ToString();
                            liTerr.Text = dataRow["Territory_Name"].ToString();
                            chkTerritory.Items.Add(liTerr);

                            if (chkTerritory.Items.Contains(liTerr))
                            {

                            }
                            else
                            {
                                chkTerritory.Items.Add(liTerr);
                            } 
                        }


                        for (int j = 0; j < chkTerritory.Items.Count; j++)
                        {
                            if (ccp.Trim() != " ")
                            {
                                if (chkTerritory.Items[j].Text.Contains(ccp))
                                {
                                    chkTerritory.Items[j].Selected = true;
                                    territory_code = chkTerritory.Items[j].Text.Trim() + ",";
                                    break;
                                }
                            }
                            
                        }
                     Final_code += territory_code;
                    
                    }
                     * */
                }

            }

            if (territory_name != "")
            {
                territory_name = territory_name.Remove(territory_name.Length - 1);
            }
            if (territory_code != "")
            {
                territory_code = territory_code.Remove(territory_code.Length - 1);
            }
            if (mr_code != "")
            {
                mr_code = mr_code.Remove(mr_code.Length - 1);
            }
            if (mr_name != "")
            {
                mr_name = mr_name.Remove(mr_name.Length - 1);
            }
            if (ddlWwrktype_name == "Field Work")
            {
                DateTime submit_date = DateTime.Now;
                if (TP_Objective.Trim() == "Weekly Off")
                {
                    TP_Objective = "";
                }

                dt.Rows.Add(sf_code, dt_TourPlan.Month, dt_TourPlan.Year, submit_date, dt_TourPlan.ToString("MM/dd/yyyy"), wrktype_code, ddlWwrktype_name, territory_name, iday, mr_code, mr_name, TP_Objective.Trim(), div_code,
                  1, 1, territory_code, lblsf_name.Text, lblreportname.Text, "Web"
                    );

            }
            else
            {
                if (ddlWwrktype_name != "Weekly Off")
                {
                    if (TP_Objective.Trim() == "Weekly Off")
                    {
                        TP_Objective = "";
                    }
                }
                DateTime submit_date = DateTime.Now;               

                dt.Rows.Add(sf_code, dt_TourPlan.Month, dt_TourPlan.Year, submit_date, dt_TourPlan.ToString("MM/dd/yyyy"), wrktype_code, ddlWwrktype_name, "", "", "", "", TP_Objective.Trim(), div_code,
                  1, 1, "", lblsf_name.Text, lblreportname.Text, "Web"
                    );
            }
           




        }


        string constr = ConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();
            //   using (SqlTransaction sqlTransaction = con.BeginTransaction())
            //{

            SqlTransaction transaction;

            transaction = con.BeginTransaction();


            using (SqlCommand cmd = new SqlCommand("TP_MGR_Entry"))
            {
                cmd.Connection = con;

                cmd.Transaction = transaction;

                cmd.CommandType = CommandType.StoredProcedure;
                // cmd.Connection = con;



                try
                {
                    cmd.Parameters.AddWithValue("@TP_Entry", dt);

                    cmd.ExecuteNonQuery();

                    transaction.Commit();



                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('TourPlan Submitted Successfully')</script>");
                    getTp();
                }
                catch
                {
                    transaction.Rollback();
                }






            }
            con.Close();


        }

    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlMonth.Enabled = true;
        ddlYear.Enabled = true;
        ddlMonth.SelectedIndex = -1;
        ddlYear.SelectedIndex = -1;
        grdTP.Visible = false;
        btnSave.Visible = false;

    }
}