using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;

public partial class MasterFiles_InputProcess : System.Web.UI.Page
{

    #region "Declaration"
    DataSet dsEffDate = null;
    DataSet dsGift = null;
    DataSet dsDivision = null;
    DataSet dsState = null;

    string[] statecd;
    string SL_No = string.Empty;
    string Input_code = string.Empty;
    string Input_Name = string.Empty;
    string Input_SName = string.Empty;
    string Type = string.Empty;
    string Effective_From = string.Empty;
    string Effective_To = string.Empty;
    string Process_Month = string.Empty;
    string Process_Year = string.Empty;
    string Process_Activ_Flag = string.Empty;
    string Division_code = string.Empty;
    string Creation_date = string.Empty;
    string Input_value = string.Empty;
    string div_code = string.Empty;
    string from = string.Empty;
    string frm = string.Empty;
    string to = string.Empty;
    string[] Dt;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {
            Session["GetcmdArgChar"] = "All";
            Input_New pv = new Input_New();
            dsEffDate = pv.getEffDate(div_code);
            menu1.Title = this.Page.Title;
            menu1.FindControl("btnBack").Visible = false;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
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
    protected void btnReactivate_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Response.Redirect("Reactivate_Gifts.aspx");
    }


    private void Fillds()
    {
        Input_New dv = new Input_New();
        //int daysinmonth = DateTime.DaysInMonth(Convert.ToInt32(ddlYear.SelectedItem.Value), Convert.ToInt32(ddlMonth.SelectedItem.Value));
        from = "01/" + ddlMonth.SelectedItem.Value.ToString() + "/" + ddlYear.SelectedItem.Value.ToString();
        DateTime dt = Convert.ToDateTime(from).AddMonths(+2);
        int daysinmonth = DateTime.DaysInMonth(Convert.ToInt32(dt.Year), Convert.ToInt32(dt.Month));
        frm = ddlMonth.SelectedItem.Value.ToString() + "/01/" + ddlYear.SelectedItem.Value.ToString();
        to = dt.Month.ToString() + "/" + daysinmonth + "/" + dt.Year.ToString();
        dsGift = dv.getGiftAgainstEffective(div_code, frm, to);
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        Fillds();
        if (dsGift.Tables[0].Rows.Count > 0)
        {
            grdGift.Visible = true;
            grdGift.DataSource = dsGift;
            grdGift.DataBind();
            btnProcess.Visible = true;
        }
        else
        {
            grdGift.DataSource = dsGift;
            grdGift.DataBind();
            btnProcess.Visible = false;
        }
    }
    protected void btnProcess_Click(object sender, EventArgs e)
    {
        Fillds();

        if (dsGift.Tables[0].Rows.Count > 0)
        {
            using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                SqlTransaction transaction;
                transaction = connection.BeginTransaction();
                command.Connection = connection;
                command.Transaction = transaction;
                try
                {
                    for (int i = 0; i < dsGift.Tables[0].Rows.Count; i++)
                    {
                        Input_code = dsGift.Tables[0].Rows[i]["Gift_Code"].ToString();
                        Input_Name = dsGift.Tables[0].Rows[i]["Gift_Name"].ToString();
                        Input_SName = dsGift.Tables[0].Rows[i]["Gift_SName"].ToString();
                        Input_value = dsGift.Tables[0].Rows[i]["Gift_Value"].ToString();
                        Effective_From = dsGift.Tables[0].Rows[i]["Gift_Effective_From"].ToString();
                        Effective_To = dsGift.Tables[0].Rows[i]["Gift_Effective_To"].ToString();
                        Type = dsGift.Tables[0].Rows[i]["Type"].ToString();

                        command.CommandText = " select count(*) from Mas_Input_Process where input_code='" + Input_code + "' and Division_code='" + Session["div_code"].ToString() + "' " +
                                              " and Process_Activ_Flag=0 and Process_Month='" + ddlMonth.SelectedItem.Value + "' and Process_Year='" + ddlYear.SelectedItem.Value + "'";
                        Int32 count = (Int32)command.ExecuteScalar();

                        if (count == 0)
                        {
                            command.CommandText = " insert into Mas_Input_Process (SL_No,Input_code,Input_Name,Input_SName,Input_Value,Type,Effective_From,Effective_To, " +
                                                  " Process_Month,Process_Year,Process_Activ_Flag,Division_code,Creation_date)   " +
                                                  " SELECT (SELECT ISNULL(MAX(SL_No),0)+1 FROM Mas_Input_Process) ,'" + Input_code + "','" + Input_Name + "','" + Input_SName + "','" + Input_value + "'," +
                                                  " '" + Type + "', CONVERT(datetime, '" + Effective_From + "',103), " +
                                                  " CONVERT(datetime,  '" + Effective_To + "',103),'" + ddlMonth.SelectedItem.Value + "','" + ddlYear.SelectedItem.Value + "'," +
                                                  " '0','" + Session["div_code"].ToString() + "',getdate()";
                            command.ExecuteNonQuery();
                        }
                        else
                        {
                            command.CommandText = " update Mas_Input_Process set " +
                                                  " Input_Name='" + Input_Name + "', " +
                                                  " Input_SName='" + Input_SName + "', " +
                                                  " Input_Value='" + Input_value + "', " +
                                                  " Type='" + Type + "', " +
                                                  " Effective_From=CONVERT(datetime, '" + Effective_From + "',103), " +
                                                  " Effective_To=CONVERT(datetime,  '" + Effective_To + "',103), " +
                                                  " Process_Month='" + ddlMonth.SelectedItem.Value + "', " +
                                                  " Process_Year='" + ddlYear.SelectedItem.Value + "', " +
                                                  " Creation_date=getdate() where Input_code='" + Input_code + "' and  Division_code='" + Session["div_code"].ToString() + "' " +
                                                  " and Process_Activ_Flag=0 and Process_Month='" + ddlMonth.SelectedItem.Value + "' and Process_Year='" + ddlYear.SelectedItem.Value + "' ";


                            command.ExecuteNonQuery();
                        }
                    }


                    //do calc

                    transaction.Commit();
                    connection.Close();

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Input Processed Successfully');window.location='InputProcess.aspx'</script>");
                }
                catch (Exception ex)
                {

                    Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
                    Console.WriteLine("Message: {0}", ex.Message);
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception ex2)
                    {
                        Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                        Console.WriteLine("  Message: {0}", ex2.Message);

                    }

                    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Eror Exist .Kindly resubmit again');window.location='InputProcess.aspx'</script>");
                }
            }
        }
    }
}