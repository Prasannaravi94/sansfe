using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using System.Web.Script.Services;
using DBase_EReport;

public partial class MasterFiles_Options_Coaching_Form : System.Web.UI.Page
{
    DataSet dsSalesForce = null;
    DataSet dsDivision = null;
    DataSet dsdiv = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    string Act_Id = string.Empty;
    SqlDataAdapter da;
    DataSet ds;
    SqlCommand cmd;
    SqlConnection con;
    protected void Page_Load(object sender, EventArgs e)
    {
        Act_Id = Request.QueryString["CoachID"].ToString();
        if (!Page.IsPostBack)
        {

            if (Session["sf_type"].ToString() == "2")
            {
                div_code = Session["div_code"].ToString();
                sf_code = Session["Sf_Code"].ToString();
                UserControl_MGR_Menu c1 =
               (UserControl_MGR_Menu)LoadControl("~/UserControl/MGR_Menu.ascx");
                Divid.Controls.Add(c1);
                c1.Title = Page.Title;
                c1.FindControl("btnBack").Visible = false;
                FillActivityScreen();
               // FillColor();
               // FillMRManagers1();
               // BindDate();
            }
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["div_code"].ToString();
                sf_code = Session["Sf_Code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

                //FillColor();
                //FillMRManagers();
                //BindDate();
            }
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
            else if (Session["sf_type"].ToString() == "" || Session["sf_type"].ToString() == "3")
            {
                div_code = Session["division_code"].ToString();
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                UserControl_MenuUserControl c1 =
               (UserControl_MenuUserControl)LoadControl("~/UserControl/MenuUserControl.ascx");
                Divid.Controls.Add(c1);
                //c1.Title = Page.Title;
                //c1.FindControl("btnBack").Visible = false;

            }
        }
        //FillColor();
    }
    //private void FillMRManagers()
    //{
    //    SalesForce sf = new SalesForce();
    //    dsSalesForce = sf.UserList_Hierarchy(div_code, "admin");
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlFieldForce.DataTextField = "sf_name";
    //        ddlFieldForce.DataValueField = "sf_code";
    //        ddlFieldForce.DataSource = dsSalesForce;
    //        ddlFieldForce.DataBind();

    //        ddlSF.DataTextField = "des_color";
    //        ddlSF.DataValueField = "sf_code";
    //        ddlSF.DataSource = dsSalesForce;
    //        ddlSF.DataBind();
    //    }

    //    FillColor();
    //}
    //private void FillColor()
    //{
    //    int j = 0;


    //    foreach (ListItem ColorItems in ddlSF.Items)
    //    {
    //        string bcolor = "#" + ColorItems.Text;
    //        ddlFieldForce.Items[j].Attributes.Add("style", "background-color:" + bcolor);
    //        j = j + 1;

    //    }
    //}

    //private void FillMRManagers1()
    //{
    //    SalesForce sf = new SalesForce();



    //    dsSalesForce = sf.SalesForceListMgrGet_CoachingForm(div_code, sf_code, Act_Id);
    //    if (dsSalesForce.Tables[0].Rows.Count > 0)
    //    {
    //        ddlFieldForce.DataTextField = "sf_name";
    //        ddlFieldForce.DataValueField = "sf_code";
    //        ddlFieldForce.DataSource = dsSalesForce;
    //        ddlFieldForce.DataBind();

    //        //ddlSF.DataTextField = "des_color";
    //        //ddlSF.DataValueField = "sf_code";
    //        //ddlSF.DataSource = dsSalesForce;
    //        //ddlSF.DataBind();
    //    }
    //    FillColor();


    //}
    //private void BindDate()
    //{
    //    TourPlan tp = new TourPlan();
    //    DataSet dsTP = new DataSet();

    //    dsTP = tp.Get_TP_Edit_Year(div_code);
    //    if (dsTP.Tables[0].Rows.Count > 0)
    //    {
    //        for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
    //        {
    //            ddlFrmYear.Items.Add(k.ToString());
    //            ddlToYear.Items.Add(k.ToString());
    //        }

    //        ddlFrmYear.Text = DateTime.Now.Year.ToString();
    //        ddlToYear.Text = DateTime.Now.Year.ToString();

    //        ddlFrmMonth.SelectedValue = DateTime.Now.Month.ToString();
    //        ddlToMonth.SelectedValue = DateTime.Now.Month.ToString();

    //    }
    //}

    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    btnsumbit.Visible = true;
    //    FillActivityScreen();
    //}
    private void FillActivityScreen()
    {
        try
        {
            AdminSetup adm = new AdminSetup();
            DataSet dsAct = new DataSet();
            dsAct = adm.getActivity_Coachscreen(div_code, Act_Id);
            if (dsAct.Tables[0].Rows.Count > 0)
            {
                grdActivity.Visible = true;
                grdActivity.DataSource = dsAct;
                grdActivity.DataBind();
            }
            else
            {
                grdActivity.DataSource = dsAct;
                grdActivity.DataBind();
            }
        }
        catch (Exception ex)
        {
        }
    }
    public void grdActivity_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

            if (e.Row.DataItem != null)
            {
                int create_id = Convert.ToInt32(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[0]);
                int con_id = Convert.ToInt32(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[4]);
                string para = Convert.ToString(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[6]);
                string caption = Convert.ToString(((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[2]);
                System.Web.UI.WebControls.Panel pnl = (System.Web.UI.WebControls.Panel)e.Row.FindControl("pnlView");

                if (con_id == 1)
                {

                    System.Web.UI.WebControls.TextBox txt = new System.Web.UI.WebControls.TextBox();
                    //   txt.TextMode = TextBoxMode.MultiLine;

                   // TextBox txt = new TextBox();
                    txt.Attributes.Add("class", "input");

                    txt.ID = "txt_" + con_id;
                    //txt.MaxLength = Convert.ToInt32(contrlparameter);
                    txt.Style["width"] = "300px";
                    txt.Style["height"] = "78px";
                    txt.MaxLength = Convert.ToInt32(para);
                    pnl.Controls.Add(txt);
                }
                else if(con_id==0)
                {
                    System.Web.UI.WebControls.Label txtLabel = new System.Web.UI.WebControls.Label();
                    //   txt.TextMode = TextBoxMode.MultiLine;

                    // TextBox txt = new TextBox();
                    //txtLabel.Attributes.Add("class", "input");

                    txtLabel.ID = "txtLabel_" + con_id;
                    //txt.MaxLength = Convert.ToInt32(contrlparameter);
                    txtLabel.Style["width"] = "300px";
                    txtLabel.Style["height"] = "78px";
                    txtLabel.Text = caption;
                    pnl.Controls.Add(txtLabel);
                }
                else if(con_id==2)
                {
                    TextBox txt_numeric = new TextBox();
                    txt_numeric.Attributes.Add("class", "input");

                    txt_numeric.Attributes.Add("onkeypress", "return CheckNumeric(event)");

                    txt_numeric.ID = "txt_numeric_" + con_id;
                    txt_numeric.Style["width"] = "300px";
                    txt_numeric.Style["height"] = "78px";
                    txt_numeric.MaxLength = Convert.ToInt32(para);
                    pnl.Controls.Add(txt_numeric);
                }
                else if (con_id == 3)
                {

                    System.Web.UI.WebControls.TextBox txt = new System.Web.UI.WebControls.TextBox();
                    txt.TextMode = TextBoxMode.MultiLine;
                    txt.MaxLength = Convert.ToInt32(para);
                    txt.ID = "txtArea_" + con_id;
                    txt.Attributes.Add("class", "input");
                    txt.Attributes.Add("style","height:78px;width:300px");
                    pnl.Controls.Add(txt);
                }
                else if (con_id == 4)
                {


                    System.Web.UI.WebControls.TextBox txtDate = new System.Web.UI.WebControls.TextBox();
                    //txtd.ID = "txtid";
                    //txtDate.ID = "txtDate" + create_id;
                    //CalendarExtender myCalExt = new CalendarExtender();
                    //myCalExt.ID = "Calendar1";
                    //myCalExt.TargetControlID = "txtDate" + create_id;
                    //myCalExt.Format = "MM/dd/yyyy";
                    //myCalExt.PopupPosition = CalendarPosition.BottomLeft;
                    //pnl.Controls.Add(txtDate);
                    txtDate.ID = "txtDate_" + con_id;
                    txtDate.Width = 100;
                    txtDate.CssClass = "FDate";
                    pnl.Controls.Add(txtDate);
                }
                else if (con_id == 5)
                {
                    System.Web.UI.WebControls.TextBox txtDate = new System.Web.UI.WebControls.TextBox();
                    System.Web.UI.WebControls.TextBox txtDate2 = new System.Web.UI.WebControls.TextBox();
                    Label lbl = new Label();
                    lbl.Text = " : ";
                    txtDate.Width = 100;
                    txtDate.ID = "txtDate_" + con_id;
                    txtDate.CssClass = "FDate";
                    txtDate2.Width = 100;
                    txtDate2.ID = "txtDate2_" + con_id;
                    txtDate2.CssClass = "TDate";
                    pnl.Controls.Add(txtDate);
                    pnl.Controls.Add(lbl);
                    pnl.Controls.Add(txtDate2);
                }

                else if (con_id == 6)
                {
                    ds = new DataSet();
                    DropDownList rbl = new DropDownList();
                    rbl.ID = "ddlsingle" + con_id;
                    rbl.CssClass ="custom-select2 nice-select";
                    if (para == "Mas_Product_Brand")
                    {
                        cmd = new SqlCommand("select top(20) Product_Brd_Code,Product_Brd_Name from Mas_Product_Brand where Division_code='" + div_code + "'  ", con);
                    }
                    else if (para == "Mas_Gift")
                    {
                        cmd = new SqlCommand("select top(20) Gift_Code,Gift_Name from Mas_Gift where Division_code='" + div_code + "' and Gift_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Product_Detail")
                    {
                        cmd = new SqlCommand("select top(20) Product_Detail_Code,Product_Detail_Name from Mas_Product_Detail where Division_code='" + div_code + "' and Product_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_ListedDr")
                    {
                        cmd = new SqlCommand("select top(10) ListedDrCode,ListedDr_Name from Mas_ListedDr where Division_code='" + div_code + "' and ListedDr_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Chemists")
                    {
                        cmd = new SqlCommand("select top(20) Chemists_Code,Chemists_Name from Mas_Chemists where Division_code='" + div_code + "' and Chemists_Active_Flag=0  ", con);
                    }
                    else if (para == "mas_subdivision")
                    {
                        cmd = new SqlCommand("select subdivision_code,subdivision_name from mas_subdivision where Div_Code='" + div_code + "' and SubDivision_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Doc_SubCategory")
                    {
                        cmd = new SqlCommand("select top(20) Doc_SubCatCode,Doc_SubCatName from Mas_Doc_SubCategory where Division_code='" + div_code + "' and Doc_SubCat_ActiveFlag=0  ", con);
                    }
                    else if (para == "Mas_Stockist")
                    {
                        cmd = new SqlCommand("select top(20) Stockist_Code,Stockist_Name from Mas_Stockist where Division_code='" + div_code + "' and Stockist_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_salesforce")
                    {

                        cmd = new SqlCommand("EXEC ViewDetails_DrsTmp_Coach '" + div_code + "', '" + Session["Sf_Code"].ToString() + "','" + Act_Id + "'", con);
                    }
                    if (para == "Mas_UnListedDr")
                    {
                        cmd = new SqlCommand("select top(20) UnListedDrCode,UnListedDr_Name from Mas_UnListedDr where Division_code='" + div_code + "'  ", con);
                    }
                    da = new SqlDataAdapter(cmd);

                    da.Fill(ds);
                    rbl.DataSource = ds;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                        rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                        rbl.DataBind();
                    }
                    pnl.Controls.Add(rbl);

                }
                else if (con_id == 7)
                {

                    ListBox listbox_Multiple = new ListBox();
                    listbox_Multiple.ID = "listbox_Multiple";
                    listbox_Multiple.SelectionMode = ListSelectionMode.Multiple;

                    listbox_Multiple.Width = 200;
                    if (para == "Mas_Product_Brand")
                    {
                        cmd = new SqlCommand("select top(20) Product_Brd_Code,Product_Brd_Name from Mas_Product_Brand where Division_code='" + div_code + "'  ", con);
                    }
                    else if (para == "Mas_Gift")
                    {
                        cmd = new SqlCommand("select top(20) Gift_Code,Gift_Name from Mas_Gift where Division_code='" + div_code + "' and Gift_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Product_Detail")
                    {
                        cmd = new SqlCommand("select top(20) Product_Detail_Code,Product_Detail_Name from Mas_Product_Detail where Division_code='" + div_code + "' and Product_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_ListedDr")
                    {
                        cmd = new SqlCommand("select top(10) ListedDrCode,ListedDr_Name from Mas_ListedDr where Division_code='" + div_code + "' and ListedDr_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Chemists")
                    {
                        cmd = new SqlCommand("select top(20) Chemists_Code,Chemists_Name from Mas_Chemists where Division_code='" + div_code + "' and Chemists_Active_Flag=0  ", con);
                    }
                    else if (para == "mas_subdivision")
                    {
                        cmd = new SqlCommand("select subdivision_code,subdivision_name from mas_subdivision where Div_Code='" + div_code + "' and SubDivision_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_Doc_SubCategory")
                    {
                        cmd = new SqlCommand("select top(20) Doc_SubCatCode,Doc_SubCatName from Mas_Doc_SubCategory where Division_code='" + div_code + "' and Doc_SubCat_ActiveFlag=0  ", con);
                    }
                    else if (para == "Mas_Stockist")
                    {
                        cmd = new SqlCommand("select top(20) Stockist_Code,Stockist_Name from Mas_Stockist where Division_code='" + div_code + "' and Stockist_Active_Flag=0  ", con);
                    }
                    else if (para == "Mas_salesforce")
                    {

                        cmd = new SqlCommand("EXEC ViewDetails_DrsTmp_Coach '" + div_code + "', '" + Session["Sf_Code"].ToString() + "','" + Act_Id + "'", con);
                    }
                    if (para == "Mas_UnListedDr")
                    {
                        cmd = new SqlCommand("select top(20) UnListedDrCode,UnListedDr_Name from Mas_UnListedDr where Division_code='" + div_code + "'  ", con);
                    }
                    da = new SqlDataAdapter(cmd);

                    ds = new DataSet();
                    da.Fill(ds);
                    listbox_Multiple.DataSource = ds;
                    listbox_Multiple.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                    listbox_Multiple.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                    listbox_Multiple.DataBind();
                    pnl.Controls.Add(listbox_Multiple);
                }


                else if (con_id == 8)
                {
                    ds = new DataSet();
                    DropDownList ddl = new DropDownList();
                    ddl.ID = "ddlcustomizedtablesingle_" + con_id;

                    cmd = new SqlCommand("select '0' as Mas_Sl_No,'---Select---' as Customized_Name union all select Mas_Sl_No,Customized_Name from Coaching_Mas_Customized_Table_Custom_Screen where Division_code='" + div_code + "' and Name_Tables='" + para.Trim() + "' and Active_Flag=0 ", con);
                    da = new SqlDataAdapter(cmd);

                    da.Fill(ds);
                    ddl.DataSource = ds;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ddl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                        ddl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                        ddl.DataBind();
                    }
                    pnl.Controls.Add(ddl);
                }
                //else if (con_id == 9)
                //{
                //    ds = new DataSet();
                //    ListBox rbl = new ListBox();
                //    rbl.ID = "lst";
                //    rbl.SelectionMode = ListSelectionMode.Multiple;

                //    rbl.Width = 200;

                //    cmd = new SqlCommand("select Mas_Sl_No,Customized_Name from Coaching_Mas_Customized_Table_Custom_Screen where Division_code='" + div_code + "' and Name_Tables='" + para.Trim() + "' and Active_Flag=0 ", con);
                //    da = new SqlDataAdapter(cmd);

                //    da.Fill(ds);
                //    rbl.DataSource = ds;
                //    if (ds.Tables[0].Rows.Count > 0)
                //    {
                //        rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                //        rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                //        rbl.DataBind();
                //    }
                //    pnl.Controls.Add(rbl);
                //}
                else if (con_id ==9)
                {
                    TableCell cell = new TableCell();
                    TableCell cel1 = new TableCell();

                    //Label lbl = new Label();
                    //lbl.Text = lbltext;
                    //lbl.Attributes.Add("class", "label");
                    //cell.Style["padding-bottom"] = "20px";
                    //cell.Style["margin-bottom"] = "20px";
                    //cell.Style["font-size"] = "12px";
                    //cell.Style["width"] = "180px";
                    //cell.Controls.Add(lbl);
                    //cell.Attributes.Add("runat", "server");
                    //pnl.Controls.Add(cell);
                    ds = new DataSet();
                    //   DropDownList rbl = new DropDownList();
                    ListBox ListBox = new ListBox();
                    ListBox.ID = "ddlcustomizedtablemultiple_" + con_id;
                    ListBox.SelectionMode = ListSelectionMode.Multiple;
                    //ListBox.Attributes.Add("data-toggle", "true");
                    //ListBox.Attributes.Add("aria-haspopup", "true");
                    //ListBox.CssClass = "selectpicker";
                    //ListBox.Attributes.Add("data-toggle", "true");
                    //ListBox.Attributes.Add("aria-haspopup", "true");
                    //ListBox.CssClass = "selectpicker";
                    ListBox.Width = 200;
                    //cmd = new SqlCommand(" " +
                    //    "select Mas_Sl_No,Customized_Name from C_Mas_Customized_Table_Custom_Screen where Division_code='" + div_code + "' and Name_Table='" + contrlparameter.Trim() + "' and Active_Flag=0 ", con);
                    cmd = new SqlCommand("select Mas_Sl_No,Customized_Name from Coaching_Mas_Customized_Table_Custom_Screen where Division_code='" + div_code + "' and Name_Tables='" + para.Trim() + "' and Active_Flag=0 ", con);
                    da = new SqlDataAdapter(cmd);

                    da.Fill(ds);
                    //rbl.DataSource = ds;
                    //if (ds.Tables[0].Rows.Count > 0)
                    //{
                    //    rbl.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                    //    rbl.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                    //    rbl.DataBind();
                    //}
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            ListItem list = new ListItem();
                            list.Text = row.ItemArray.GetValue(1).ToString();
                            list.Value = row.ItemArray.GetValue(0).ToString();
                            ListBox.Items.Add(list);

                        }
                        //rbl.DataBind();

                    }
                    //cel1.Controls.Add(rbl);
                    //cel1.Style["padding-bottom"] = "20px";
                    //cel1.Style["margin-bottom"] = "20px";
                    //cel1.ColumnSpan = 2;
                    //if (dsListed.Tables[0].Rows.Count > 0 && request_doctor != "0" && request_doctor != "" && request_doctor != null)
                    //{
                    //    var dname = dsListed.Tables[0].Rows[0].ItemArray.GetValue(19).ToString();
                    //    if (dname != "" && dname != null)
                    //    {
                    //        var arr = dname.Split('~');
                    //        foreach (string chkst in arr)
                    //        {
                    //            for (int iIndex = 0; iIndex < rbl.Items.Count; iIndex++)
                    //            {
                    //                if (chkst.Trim() == rbl.Items[iIndex].Text.Trim())
                    //                {
                    //                    rbl.Items[iIndex].Selected = true;

                    //                }
                    //            }
                    //        }
                    //        //  rbl.Items.FindByText(dname.ToString()).Selected = true;
                    //    }
                    //}
                    //cel1.Controls.Add(rbl);
                    //cel1.Style["padding-bottom"] = "20px";
                    //cel1.Style["margin-bottom"] = "20px";
                    //cel1.ColumnSpan = 2;
                    ListBox.Attributes.Add("runat", "server");
                    pnl.Controls.Add(ListBox);
                }

            }
        }
    }
    //[ScriptMethod]
    //public string SaveCoaching(string control_Id,string Creation_Id,string value)
    //{

    //    return null;
    //}
    protected void btnsumbit_Click(object sender, EventArgs e)
    {
        HiddenField alldatas = (HiddenField)FindControl("hiddenvalue");
        HiddenField codes = (HiddenField)FindControl("Hiddenfield1");
        string codes_va = codes.Value.TrimEnd('$');

        string[] row_Code = codes_va.Split('$');

        string all = alldatas.Value.TrimEnd('$');
        string[] rowVal = all.Split('$');
        string Value = string.Empty;
        int i = 0;
        string sl_No = "SELECT ISNULL(MAX(CAST(Trans_SlNo AS int )),0)+1 FROM DCR_Detail_Coaching";
        DB_EReporting db_ER = new DB_EReporting();

        int Trans_Sl_No = db_ER.Exec_Scalar(sl_No);
        int iReturn = -1;

        string sqry = string.Empty;  
        foreach (GridViewRow gridrow in grdActivity.Rows)
        {

            Label lblCreate = (Label)gridrow.Cells[2].FindControl("lblCreate");
            Label lblcont_id = (Label)gridrow.Cells[3].FindControl("lblcont_id");
            Label lblMode= (Label)gridrow.Cells[3].FindControl("lblMode");
            Value = rowVal[i];
         
            sqry = "insert into DCR_Detail_Coaching (Trans_SlNo,SF_Code,Activity_Date,Division_Code,Activity_SlNo,Control_Id,Creation_Id,Creation_Code,Creation_Name,Updated_Time) values('" + Trans_Sl_No + "','" + Session["Sf_Code"].ToString() + "',getdate(),'" + div_code + "','" + Act_Id + "','" + lblcont_id.Text + "','" + lblCreate.Text + "','"+row_Code[i]+"','" + Value + "',getdate())";
            iReturn = db_ER.Exec_Scalar(sqry);
            i = i + 1;
        }
        //for(int i=0;i< grdActivity.Rows.Count;i++)

        // {
        //   string text=grdActivity.Rows[i].Cells[1].Text;


        // }
        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Saved Successfully');window.location ='" + Request.Url.AbsoluteUri + "';</script>");
        FillActivityScreen();
        //for took each row values we must put all if confitions  or script
    }
}