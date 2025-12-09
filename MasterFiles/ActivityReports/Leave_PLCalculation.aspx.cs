using Bus_EReport;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class MasterFiles_ActivityReports_Leave_PLCalculation : System.Web.UI.Page
{
    #region "Declaration"
    string div_code = string.Empty;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    DataSet dsSalesForce = null;
    DataSet dsLeave = null;
    DataSet dsLeaveYear = null;
    int iReturn = -1;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            menu1.Title = this.Page.Title;
            menu1.FindControl("btnBack").Visible = false;
            FillReporting();
            FillYear();

        }
        FillColor();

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
    private void FillReporting()
    {
        SalesForce sf = new SalesForce();
        dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFilter.DataTextField = "sf_name";
            ddlFilter.DataValueField = "sf_code";
            ddlFilter.DataSource = dsSalesForce;
            ddlFilter.DataBind();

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


        foreach (ListItem ColorItems in ddlSF.Items)
        {
            string bcolor = "#" + ColorItems.Text;
            ddlFilter.Items[j].Attributes.Add("style", "background-color:" + bcolor);

            j = j + 1;

        }
    }
    private void FillYear()
    {
        //TourPlan tp = new TourPlan();
        //DataSet dsTP = new DataSet();
        //dsTP = tp.Get_TP_Edit_Year(div_code);
        //if (dsTP.Tables[0].Rows.Count > 0)
        //{
        //    for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
        //    {
        //        ddlYear.Items.Add(k.ToString());
        //        ddlYear.SelectedValue = DateTime.Now.Year.ToString();
        //    }
        //}
        ddlYear.Items.Clear();
        for (int Year = 2021; Year <= DateTime.Now.Year + 1; Year++)
        {
            ddlYear.Items.Add(Year.ToString());
            ddlYear.Items.Remove("2021");

        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        if (ddlFilter.SelectedIndex > 0)
        {
            FillLeaveCalculation();
            tblLeaveCalculation.Visible = true;
            pnlbutton.Visible = true;

            SalesForce sf = new SalesForce();
            dsLeaveYear = sf.GetLeaveCalculationYear(div_code, ddlYear.SelectedValue.ToString());
            if (dsLeaveYear.Tables[0].Rows.Count == 0 && DateTime.Now.Year == Convert.ToInt32(ddlYear.SelectedValue))
            {
                btnUpdate.Visible = true;
                lblMsg.Visible = false;
            }
            else if (dsLeaveYear.Tables[0].Rows.Count > 0)
            {
                btnUpdate.Visible = false;
                lblMsg.Visible = true;
            }
            else
            {
                btnUpdate.Visible = false;
                lblMsg.Visible = false;
            }



        }

    }
    private void FillLeaveCalculation()
    {
        string sReport = ddlFilter.SelectedValue.ToString();
        SalesForce sf = new SalesForce();
        dsLeave = sf.FillLeaveCalculation(div_code, sReport, ddlYear.SelectedValue.ToString());
        if (dsLeave.Tables[0].Rows.Count > 0)
        {
            grdLeaveCalculation.DataSource = dsLeave;
            grdLeaveCalculation.DataBind();
        }

    }

    protected void grdLeaveCalculation_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label Sf_Code = (Label)e.Row.Cells[1].FindControl("lblSFCode");

            Label FieldWorkDays = (Label)e.Row.Cells[12].FindControl("lblFW_Days");
            Label PL_Count = (Label)e.Row.Cells[13].FindControl("lblPL_Count");
            Label ExPL_Count = (Label)e.Row.Cells[11].FindControl("lblExPL_Count");
            Label TotalPL_Count = (Label)e.Row.Cells[14].FindControl("lblTotalPL_Count");
            Label Status = (Label)e.Row.Cells[6].FindControl("lblStatus");
            Label ActualPL_Count = (Label)e.Row.Cells[15].FindControl("lblActualPL_Count");

            Label lblConfirm_Date = (Label)e.Row.Cells[8].FindControl("lblSF_DOW");
            Label lblJoining_Date = (Label)e.Row.Cells[7].FindControl("lblSf_Joining_Date");

           



            e.Row.Cells[9].BackColor = System.Drawing.Color.LightBlue;
            e.Row.Cells[10].BackColor = System.Drawing.Color.LightBlue;
            e.Row.Cells[17].BackColor = System.Drawing.Color.LightBlue;

            int totalcount = 0;

            if (FieldWorkDays.Text != "" && FieldWorkDays.Text != "0" && FieldWorkDays.Text != null && Status.Text == "Confirmed" && Sf_Code.Text.Contains("MR"))
            {
                double FWDays = Math.Round(Convert.ToDouble(FieldWorkDays.Text) / 11, MidpointRounding.AwayFromZero);
                PL_Count.Text = FWDays.ToString();
            }
            if (Sf_Code.Text.Contains("MGR") && Status.Text == "Confirmed")
            {
                PL_Count.Text = "25";
                
            }
           if(lblConfirm_Date.Text!="" && lblConfirm_Date.Text != null)
            {
                string Confirm_Date = lblConfirm_Date.Text.ToString();
                string[] confirm_date22 = Confirm_Date.Split('/');
                string confirm_month = confirm_date22[1];
                string confirm_year = confirm_date22[2];

                string Joining_Date = lblJoining_Date.Text.ToString();
                string[] joining_date22 = Joining_Date.Split('/');
                string joining_month = joining_date22[1];
                string joining_year = joining_date22[2];

                int Previousyear = Convert.ToInt32(ddlYear.SelectedValue) - 1;
                if (Sf_Code.Text.Contains("MGR") && Status.Text == "Confirmed" && confirm_year == Previousyear.ToString() && joining_year == Previousyear.ToString())
                {

                    double PL = Math.Round(Convert.ToDouble(25) / 12 * (13 - Convert.ToInt32(joining_month)), MidpointRounding.AwayFromZero);
                    PL_Count.Text = PL.ToString();


                    //PL_Count.Text = "25";

                }
            }
           
            //if (Sf_Code.Text.Contains("MGR"))
            //{
            //    FieldWorkDays.Text = "";
            //}
            if ((FieldWorkDays.Text == "" || FieldWorkDays.Text == null) && Sf_Code.Text.Contains("MR"))
            {
                FieldWorkDays.Text = "0";
            }
            if (ExPL_Count.Text == "" || ExPL_Count.Text == null)
            {
                ExPL_Count.Text = "0";
            }
            if (Status.Text == "Confirmed")
            {
                totalcount = Convert.ToInt32(PL_Count.Text) + Convert.ToInt32(ExPL_Count.Text);
            }
            TotalPL_Count.Text = totalcount.ToString();
            if (totalcount > 90)
            {
                ActualPL_Count.Text = "90";

            }
            else
            {
                ActualPL_Count.Text = TotalPL_Count.Text;
            }

        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow gridRow in grdLeaveCalculation.Rows)
        {
            Label SFCode = (Label)gridRow.FindControl("lblSFCode");
            Label sf_emp_id = (Label)gridRow.FindControl("lblsf_emp_id");
            Label SL_Count = (Label)gridRow.FindControl("lblSL_Count");
            Label CL_Count = (Label)gridRow.FindControl("lblCL_Count");
            Label LWP_Count = (Label)gridRow.FindControl("lblLWP_Count");
            Label ML_Count = (Label)gridRow.FindControl("lblML_Count");
            //Label PL_Count = (Label)gridRow.FindControl("lblTotalPL_Count");
            Label PL_Count = (Label)gridRow.FindControl("lblActualPL_Count");

            SalesForce sf = new SalesForce();
            iReturn = sf.Leave_Entitle_Calculation(SFCode.Text, div_code, ddlYear.SelectedValue.ToString(), sf_emp_id.Text, SL_Count.Text, CL_Count.Text, LWP_Count.Text, ML_Count.Text, PL_Count.Text);


            if (iReturn > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully'); </script>");
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exist'); </script>");
            }
        }
    }

    protected void grdLeaveCalculation_DataBound(object sender, EventArgs e)
    {
        int PreviousYear = int.Parse(ddlYear.SelectedValue) - 1;
        grdLeaveCalculation.HeaderRow.Cells[13].Text = PreviousYear + " " + "PL Balance";
        grdLeaveCalculation.HeaderRow.Cells[14].Text = PreviousYear + " " + "FieldWork Days";
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        HtmlForm frm = new HtmlForm();
        pnlContents.Parent.Controls.Add(frm);
        frm.Attributes["runat"] = "server";
        frm.Controls.Add(pnlContents);
        frm.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
}