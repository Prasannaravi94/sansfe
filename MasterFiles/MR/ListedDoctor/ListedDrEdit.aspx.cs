using Bus_EReport;
using DBase_EReport;
using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterFiles_MR_ListedDoctor_ListedDrEdit : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsListedDR = null;
    bool bsrch = false;
    DataSet dsCatgType = null;
    DataSet dsTerritory = null;
    string Listed_DR_Code = string.Empty;
    string Listed_DR_Name = string.Empty;
    string Listed_DR_Address = string.Empty;
    string Listed_DR_Catg = string.Empty;
    string Listed_DR_Spec = string.Empty;
    string Listed_DR_Class = string.Empty;
    string Listed_DR_Qual = string.Empty;
    string div_code = string.Empty;

    string Catg_Code = string.Empty;
    string Spec_Code = string.Empty;
    string Doc_ClsCode = string.Empty;
    string Qual_Code = string.Empty;
    string Terr_Code = string.Empty;
    string sf_code = string.Empty;
    int i;
    int iCnt;
    int iReturn = -1;
    int iReturn2 = -1;
    DataSet dsDR = null;
    int search = 0;
    DataSet dsDoc = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;

    DataSet dsSalesForce = null;
    string strName = string.Empty;
    DataSet dsSpec = new DataSet();
    string spec_short_name = string.Empty;
    DataSet dsProd = new DataSet();
    DataSet dsPro1 = new DataSet();
    DataSet dsPro2 = new DataSet();
    DataSet dsPro3 = new DataSet();
    DataSet dsPro4 = new DataSet();
    DB_EReporting db_ER = new DB_EReporting();

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        // sf_code = Session["sf_code"].ToString();
        div_code = Session["div_code"].ToString();

        if (Session["sf_type"].ToString() == "1")
        {
            sf_code = Session["sf_code"].ToString();
            UserControl_MR_TP_Menu Usc_MR =
          (UserControl_MR_TP_Menu)LoadControl("~/UserControl/MR_TP_Menu.ascx");
            Divid.Controls.Add(Usc_MR);
            Usc_MR.Title = this.Page.Title;
            //menu1.Visible = true;
            Usc_MR.FindControl("btnBack").Visible = false;

            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                                 "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                                  "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            btnBack.Visible = false;
            linkDetail.Attributes.Add("href", "javascript:showModalPopUp('" + sf_code + "','" + Session["sfName"] + "','" + div_code + "')");
            //if (div_code != "6" && div_code != "7")
            //{
            //    foreach (ListItem item in CblDoctorCode.Items)
            //    {

            //        if ((item.Value) == "Doc_Cat_Code" || (item.Value) == "Doc_ClsCode" || (item.Value) == "No_of_Visit" || (item.Value) == "ListedDR_Phone" || (item.Value) == "ListedDr_Name" || (item.Value) == "Doctor_Type")
            //        {
            //            item.Attributes.Add("style", "display:none;");

            //        }
            //    }

            //}
            //else
            //{
            //    foreach (ListItem item in CblDoctorCode.Items)
            //    {

            //        if ((item.Value) == "Doc_ClsCode" || (item.Value) == "ListedDR_Phone" || (item.Value) == "ListedDr_Name" || (item.Value) == "Doctor_Type")
            //        {
            //            item.Attributes.Add("style", "display:none;");

            //        }
            //    }

            //}
            ListedDR LstDoc = new ListedDR();
            string strQry = "select NewLock,ExistingLock,DeactLock,AddDeactLock,AddDeactNewLock,isnull(EditCatvisitLock,1) as  EditCatvisitLock from Options_DrsExeNew_Lock where " +
                 "div_code='" + div_code + "'  and  sf_code='" + sf_code + "' ";
            dsDoc = db_ER.Exec_DataSet(strQry);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                int edit = Convert.ToInt16(dsDoc.Tables[0].Rows[0]["EditCatvisitLock"].ToString());
                if(edit == 0)
                {
                    foreach (ListItem item in CblDoctorCode.Items)
                    {

                        if ((item.Value) == "Doc_Cat_Code" || (item.Value) == "Doc_ClsCode" || (item.Value) == "No_of_Visit" || (item.Value) == "ListedDR_Phone" || (item.Value) == "ListedDr_Name" || (item.Value) == "Doctor_Type" || (item.Value) == "Day_1")
                        {
                            item.Attributes.Add("style", "display:block;");

                        }
                    }
                }
                else
                {
                    foreach (ListItem item in CblDoctorCode.Items)
                    {

                        if ((item.Value) == "Doc_Cat_Code" || (item.Value) == "Doc_ClsCode" || (item.Value) == "No_of_Visit" || (item.Value) == "ListedDR_Phone" || (item.Value) == "ListedDr_Name" || (item.Value) == "Doctor_Type" || (item.Value) == "Day_1")
                        {
                            item.Attributes.Add("style", "display:none;");

                        }
                    }
                }

            }
            else
            {
                foreach (ListItem item in CblDoctorCode.Items)
                {

                    if ((item.Value) == "Doc_Cat_Code" || (item.Value) == "Doc_ClsCode" || (item.Value) == "No_of_Visit" || (item.Value) == "ListedDR_Phone" || (item.Value) == "ListedDr_Name" || (item.Value) == "Doctor_Type" || (item.Value) == "Day_1")
                    {
                        item.Attributes.Add("style", "display:none;");

                    }
                }
            }
            foreach (ListItem item in ddlSrch.Items)
            {
                if ((item.Text) != "ALL")
                {
                    item.Attributes.Add("style", "display:none;");

                }

            }

        }
        else
        {
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"].ToString() != "")
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            UserControl_MenuUserControl_TP Admin =
            (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
            Divid.Controls.Add(Admin);
            Divid.FindControl("btnBack").Visible = false;
            Admin.Title = this.Page.Title;
            Session["backurl"] = "LstDoctorList.aspx";
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                                  "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                                   "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
            linkDetail.Attributes.Add("href", "javascript:showModalPopUp('" + sf_code + "','" + Session["sfName"] + "','" + div_code + "')");
        }
        if (!Page.IsPostBack)
        {
            Session["backurl"] = "LstDoctorList.aspx";
            //menu1.Title = this.Page.Title;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            getWorkName();
            AdminSetup adm = new AdminSetup();

            dsSalesForce = adm.Get_Admin_FieldForce_Setup(sf_code, div_code);
            if (Session["sf_type"].ToString() == "1")
            {
                if (dsSalesForce.Tables[0].Rows.Count > 0)
                {
                    strName = dsSalesForce.Tables[0].Rows[0]["Doc_Name_Chg"].ToString();

                    if (strName == "1")
                    {
                        ListItem approveItem = CblDoctorCode.Items.FindByValue("ListedDr_Name");
                        approveItem.Enabled = false;

                        approveItem.Attributes.Add("class", "border");


                    }
                }

            }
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
    private void getWorkName()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getWorkAreaName(div_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            string str = "Doctor " + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"];
            grdDoctor.Columns[3].HeaderText = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            // ddlSrch.Items.Add(new ListItem(str, "6", true));
            //    CblDoctorCode.Items.Add(new ListItem(" " +dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString(), "Territory_Code", true));
            CblDoctorCode.Items[0].Text = " " + dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

        }
    }
    protected void grdListedDR_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.className='highlight_clr'");
            e.Row.Attributes.Add("onmouseout", "this.className='normal'");
        }
    }
    private void ShowHideTerritory()
    {
        ListedDR lstDR = new ListedDR();
        iCnt = lstDR.Single_Multi_Select_Territory(div_code);
        ViewState["ShowHideTerritory"] = iCnt.ToString();
        if (iCnt == 1)
        {
            grdDoctor.Columns[3].Visible = false;
            grdDoctor.Columns[15].Visible = true;
        }
        else
        {
            grdDoctor.Columns[3].Visible = true;
            grdDoctor.Columns[15].Visible = false;
        }
    }

    private void FillDoctor()
    {
        ListedDR LstDoc = new ListedDR();
        dsListedDR = LstDoc.getListedDoctor(sf_code, div_code);

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            btnUpdate.Visible = true;
            grdDoctor.DataSource = dsListedDR;
            grdDoctor.DataBind();
            foreach (GridViewRow gridRow in grdDoctor.Rows)
            {
                DropDownList ddlTerr = (DropDownList)gridRow.Cells[3].FindControl("Territory_Code");
                DropDownList ddlCatg = (DropDownList)gridRow.Cells[4].FindControl("Doc_Cat_Code");
                DropDownList ddlSpec = (DropDownList)gridRow.Cells[5].FindControl("Doc_Special_Code");
                DropDownList ddlQual = (DropDownList)gridRow.Cells[6].FindControl("Doc_QuaCode");
                DropDownList ddlClass = (DropDownList)gridRow.Cells[7].FindControl("Doc_ClsCode");


                Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                Listed_DR_Code = lblDoctorCode.Text.ToString();

                TextBox txtTerritory = (TextBox)gridRow.Cells[1].FindControl("txtTerritory");
                CheckBoxList ChkTerritory = (CheckBoxList)gridRow.FindControl("ChkTerritory");

                DataSet dsCatgType = LstDoc.getDoctor_Terr_Catg_Spec_Class_Qual(Listed_DR_Code, sf_code, div_code);
                if (dsCatgType.Tables[0].Rows.Count > 0)
                {
                    //ddlTerr.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    ddlCatg.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                    ddlSpec.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
                    ddlClass.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();
                    ddlQual.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(4).ToString();

                    string value = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    string[] strStateSplit = value.Split(',');
                    foreach (string strstate in strStateSplit)
                    {
                        if (strstate != "")
                        {
                            dsDoc.Tables[0].DefaultView.RowFilter = "Territory_Code in ('" + strstate + "')";
                            DataTable dt = dsDoc.Tables[0].DefaultView.ToTable();
                            txtTerritory.Text += dt.Rows[0].ItemArray.GetValue(1).ToString() + ", ";
                        }


                        string[] strchkstate;
                        strchkstate = txtTerritory.Text.Split(',');
                        foreach (string chkst in strchkstate)
                        {
                            for (int iIndex = 0; iIndex < ChkTerritory.Items.Count; iIndex++)
                            {
                                if (chkst.Trim() == ChkTerritory.Items[iIndex].Text.Trim())
                                {
                                    ChkTerritory.Items[iIndex].Selected = true;

                                }
                            }
                        }
                    }

                }
            }
        }
    }

    protected DataSet FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(sf_code);
        return dsListedDR;
    }

    protected DataSet FillCategory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchCategory(sf_code);
        return dsListedDR;
    }

    protected DataSet FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(sf_code);
        return dsListedDR;
    }

    protected DataSet FillClass()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchClass(sf_code);
        return dsListedDR;
    }
    protected DataSet FillQualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification(sf_code);
        return dsListedDR;
    }

    protected void btnOk_Click(object sender, EventArgs e)
    {
        int count = 0;
        System.Threading.Thread.Sleep(time);
        btnSave.Visible = true;
        btnUpdate.Visible = true;
        CblDoctorCode.Enabled = false;
        for (i = 0; i < CblDoctorCode.Items.Count; i++)
        {
            if (CblDoctorCode.Items[i].Selected == true)
            {
                count += 1;
                bsrch = true;
            }

        }
        if (count > 5)
        {

            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Cannot enter more than 5 field ');</script>");
            grdDoctor.Visible = false;
            btnUpdate.Visible = false;
            btnSave.Visible = false;
        }
        else
        {

            if (bsrch == true)
            {
                tblDoctor.Visible = true;

                search = Convert.ToInt32(ddlSrch.SelectedValue);
                ListedDR LstDoc = new ListedDR();

                if (search == 1)
                {
                    dsDoc = LstDoc.getListedDoctor(sf_code, div_code);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }

                }
                else if (search == 2)
                {
                    dsDoc = LstDoc.getListedDoctorforSpl(sf_code, ddlSrc2.SelectedValue);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }

                }
                else if (search == 3)
                {
                    dsDoc = LstDoc.getListedDoctorforCat(sf_code, ddlSrc2.SelectedValue);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                }
                else if (search == 4)
                {
                    dsDoc = LstDoc.getListedDoctorforQual(sf_code, ddlSrc2.SelectedValue);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                }
                else if (search == 5)
                {
                    dsDoc = LstDoc.getListedDoctorforClass(sf_code, ddlSrc2.SelectedValue);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                }
                else if (search == 6)
                {
                    dsDoc = LstDoc.getListedDoctorforTerr(sf_code, ddlSrc2.SelectedValue);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                }
                else if (search == 7)
                {
                    dsDoc = LstDoc.getListedDoctorforName(sf_code, txtsearch.Text);
                    if (dsDoc.Tables[0].Rows.Count > 0)
                    {
                        grdDoctor.Visible = true;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                    else
                    {
                        btnSave.Visible = false;
                        btnUpdate.Visible = false;
                        grdDoctor.DataSource = dsDoc;
                        grdDoctor.DataBind();
                    }
                }

                ShowHideTerritory();
                if (CblDoctorCode.Items[0].Selected == true || CblDoctorCode.Items[1].Selected == true || CblDoctorCode.Items[2].Selected == true || CblDoctorCode.Items[3].Selected == true || CblDoctorCode.Items[4].Selected == true || CblDoctorCode.Items[14].Selected == true || CblDoctorCode.Items[8].Selected == true || CblDoctorCode.Items[15].Selected == true || CblDoctorCode.Items[16].Selected == true || CblDoctorCode.Items[17].Selected == true)
                {
                    foreach (GridViewRow gridRow in grdDoctor.Rows)
                    {

                        Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                        Listed_DR_Code = lblDoctorCode.Text.ToString();

                        DropDownList ddlCatg = (DropDownList)gridRow.Cells[4].FindControl("Doc_Cat_Code");
                        DropDownList ddlSpec = (DropDownList)gridRow.Cells[5].FindControl("Doc_Special_Code");
                        DropDownList ddlQual = (DropDownList)gridRow.Cells[6].FindControl("Doc_QuaCode");
                        DropDownList ddlClass = (DropDownList)gridRow.Cells[7].FindControl("Doc_ClsCode");
                        DropDownList Doctor_Type = (DropDownList)gridRow.Cells[17].FindControl("Doctor_Type");
                        DropDownList No_of_Visit = (DropDownList)gridRow.Cells[18].FindControl("No_of_Visit");
                        DropDownList ddlDay1 = (DropDownList)gridRow.Cells[17].FindControl("ddlDay1");
                        DropDownList ddlDay2 = (DropDownList)gridRow.Cells[17].FindControl("ddlDay2");
                        DropDownList ddlDay3 = (DropDownList)gridRow.Cells[17].FindControl("ddlDay3");
                        DropDownList ddlProd1 = (DropDownList)gridRow.Cells[17].FindControl("ddlProd1");
                        DropDownList ddlProd2 = (DropDownList)gridRow.Cells[17].FindControl("ddlProd2");
                        DropDownList ddlProd3 = (DropDownList)gridRow.Cells[17].FindControl("ddlProd3");
                        DropDownList ddlProd4 = (DropDownList)gridRow.Cells[17].FindControl("ddlProd4");
                        if (CblDoctorCode.Items[0].Selected == true || CblDoctorCode.Items[1].Selected == true || CblDoctorCode.Items[2].Selected == true || CblDoctorCode.Items[3].Selected == true || CblDoctorCode.Items[4].Selected == true || CblDoctorCode.Items[14].Selected == true || CblDoctorCode.Items[8].Selected == true || CblDoctorCode.Items[15].Selected == true || CblDoctorCode.Items[16].Selected == true || CblDoctorCode.Items[17].Selected == true)
                        {
                            DataSet dsCatgType = LstDoc.getDoctor_Terr_Catg_Spec_Class_Qual(Listed_DR_Code, sf_code, div_code);
                            if (dsCatgType.Tables[0].Rows.Count > 0)
                            {
                                ddlCatg.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
                                ddlSpec.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
                                ddlClass.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();
                                ddlQual.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(4).ToString();
                                Doctor_Type.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(6).ToString();
                                No_of_Visit.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(7).ToString();
                                ddlDay1.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(8).ToString();
                                ddlDay2.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(9).ToString();
                                ddlDay3.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(10).ToString();
                                ddlProd1.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(11).ToString();
                                ddlProd2.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(12).ToString();
                                ddlProd3.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(13).ToString();
                                ddlProd4.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(14).ToString();
                                if (Session["sf_type"].ToString() == "1")
                                {
                                    // if (div_code != "2" && div_code != "8" && div_code != "9")
                                    //if (div_code != "9" && div_code != "6" && div_code != "7")
                                    //{
                                    //    ddlCatg.Enabled = false;
                                    //}
                                    ////if (div_code == "8" || div_code == "3" || div_code == "4" || div_code == "14")
                                    //if (div_code == "2" || div_code == "3" || div_code == "4")
                                    //{
                                    //    ddlCatg.Enabled = false;
                                    //}
                                    //else
                                    //{
                                    //    ddlCatg.Enabled = true;
                                    //}
                                }
                                else
                                {

                                }
                                if (No_of_Visit.SelectedValue.Trim() == "1")
                                {

                                    ddlDay2.Enabled = false;
                                    ddlDay3.Enabled = false;
                                    ddlDay2.SelectedItem.Text = "---Select---";
                                    ddlDay3.SelectedItem.Text = "---Select---";
                                    ddlDay2.SelectedItem.Value = "0";
                                    ddlDay3.SelectedItem.Value = "0";
                                }
                                else if (No_of_Visit.SelectedValue.Trim() == "2")
                                {
                                    ddlDay2.Enabled = true;
                                    ddlDay3.Enabled = false;
                                    ddlDay3.SelectedItem.Text = "---Select---";
                                    ddlDay3.SelectedItem.Value = "0";
                                }
                                if (No_of_Visit.SelectedValue.Trim() == "3")
                                {
                                    ddlDay2.Enabled = true;
                                    ddlDay3.Enabled = true;
                                }
                                //if (ddlCatg.SelectedValue == "24")
                                //{
                                //    No_of_Visit.Enabled = true;
                                //    ddlDay1.Enabled = true;
                                //    ddlDay2.Enabled = true;
                                //    ddlDay3.Enabled = true;
                                //}
                                //else if (ddlCatg.SelectedValue == "23" || ddlCatg.SelectedValue == "8" || ddlCatg.SelectedValue == "9")
                                //{
                                //    No_of_Visit.Enabled = true;
                                //    ddlDay1.Enabled = true;
                                //    ddlDay2.Enabled = true;
                                //}
                                //else if (ddlCatg.SelectedValue == "22" || ddlCatg.SelectedValue == "7")
                                //{
                                //    No_of_Visit.Enabled = true;
                                //    ddlDay1.Enabled = true;
                                //}

                                No_of_Visit.Enabled = false;


                            }
                            if (CblDoctorCode.Items[0].Selected == true)
                            {

                                if (ViewState["ShowHideTerritory"].ToString() != "1")
                                {

                                    DropDownList ddlTerr = (DropDownList)gridRow.Cells[3].FindControl("Territory_Code");

                                    if (dsCatgType.Tables[0].Rows.Count > 0)
                                        ddlTerr.SelectedValue = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                                }
                                else
                                {
                                    TextBox txtTerritory = (TextBox)gridRow.Cells[15].FindControl("txtTerritory");
                                    CheckBoxList ChkTerritory = (CheckBoxList)gridRow.Cells[15].FindControl("ChkTerritory");

                                    if (dsCatgType.Tables[0].Rows.Count > 0)
                                    {
                                        string value = dsCatgType.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                                        string[] strStateSplit = value.Split('~');
                                        foreach (string strstate in strStateSplit)
                                        {
                                            if (strstate != "")
                                            {
                                                dsListedDR.Tables[0].DefaultView.RowFilter = "Territory_Code in ('" + strstate + "')";
                                                DataTable dt = dsListedDR.Tables[0].DefaultView.ToTable();
                                                if (dt.Rows.Count > 0)
                                                {
                                                    txtTerritory.Text += dt.Rows[0].ItemArray.GetValue(1).ToString() + "~ ";
                                                }
                                            }


                                            string[] strchkstate;
                                            strchkstate = txtTerritory.Text.Split('~');
                                            foreach (string chkst in strchkstate)
                                            {
                                                for (int iIndex = 0; iIndex < ChkTerritory.Items.Count; iIndex++)
                                                {
                                                    if (chkst.Trim() == ChkTerritory.Items[iIndex].Text.Trim())
                                                    {
                                                        ChkTerritory.Items[iIndex].Selected = true;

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
                for (i = 3; i < ((grdDoctor.Columns.Count)); i++)
                {
                    grdDoctor.Columns[i].Visible = false;
                }
                Territory terr = new Territory();
                dsTerritory = terr.getWorkAreaName(div_code);
                for (int j = 0; j < CblDoctorCode.Items.Count; j++)
                {
                    for (i = 3; i < grdDoctor.Columns.Count; i++)
                    {
                        if (CblDoctorCode.Items[j].Selected == true)
                        {
                            if (grdDoctor.Columns[i].HeaderText.Trim() == CblDoctorCode.Items[j].Text.Trim())
                            {
                                if (grdDoctor.Columns[i].HeaderText.Trim() == dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString())
                                {
                                    ShowHideTerritory();
                                }
                                else
                                {
                                    grdDoctor.Columns[i].Visible = true;
                                }
                            }
                        }

                    }
                }


            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Please select atleast one field to edit');</script>");
                btnSave.Visible = false;
                btnUpdate.Visible = false;
            }
        }

    }
    protected void btnClr_Click(object sender, EventArgs e)
    {
        for (i = 0; i < CblDoctorCode.Items.Count; i++)
        {
            CblDoctorCode.Items[i].Enabled = true;
            CblDoctorCode.Items[i].Selected = false;
            AdminSetup adm = new AdminSetup();

            dsSalesForce = adm.Get_Admin_FieldForce_Setup(sf_code, div_code);

            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {

                strName = dsSalesForce.Tables[0].Rows[0]["Doc_Name_Chg"].ToString();
                if (strName == "1")
                {
                    ListItem approveItem = CblDoctorCode.Items.FindByValue("ListedDr_Name");
                    approveItem.Enabled = false;

                    approveItem.Attributes.Add("class", "border");


                }
            }

        }

        //foreach (ListItem item in CblDoctorCode.Items)
        //{
        //    if ((item.Value) == "Doc_QuaCode" || (item.Value) == "ListedDR_Address1" || (item.Value) == "No_of_Visit" || (item.Value) == "ListedDR_Mobile" || (item.Value) == "ListedDR_Phone" || (item.Value) == "ListedDR_EMail" || (item.Value) == "ListedDr_PinCode")
        //    {
        //        item.Attributes.Add("style", "display:none;");

        //    }
        //}
        grdDoctor.DataSource = null;
        grdDoctor.DataBind();
        tblDoctor.Visible = false;
        CblDoctorCode.Enabled = true;
        btnSave.Visible = false;
        btnUpdate.Visible = false;
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        string cntrl = string.Empty;
        string prod_code = string.Empty;
        string strTextBox = string.Empty;
        bool bSDP = false;
        string sSDP = string.Empty;

        foreach (GridViewRow gridRow in grdDoctor.Rows)
        {
            string Listed_DR_Terr = string.Empty;
            for (i = 0; i < CblDoctorCode.Items.Count; i++)
            {
                if (CblDoctorCode.Items[i].Selected == true)
                {
                    cntrl = CblDoctorCode.Items[i].Value.ToString();

                    if ((i != 0) && (i != 1) && (i != 2) && (i != 3) && (i != 4) && (i != 14) && (i != 8))
                    {

                        if (i == 15)
                        {
                            TextBox sTextBox = (TextBox)gridRow.Cells[1].FindControl(cntrl);
                            Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                            Listed_DR_Code = lblDoctorCode.Text.ToString();
                            DropDownList txtDay1 = (DropDownList)gridRow.Cells[1].FindControl("ddlDay1");
                            if (txtDay1.SelectedItem.Text == "---Select---")
                            {
                                txtDay1.SelectedValue = "0";
                            }
                            int stxtone = Convert.ToInt32(txtDay1.SelectedValue);

                            DropDownList txtDay2 = (DropDownList)gridRow.Cells[1].FindControl("ddlDay2");
                            if (txtDay2.Text == "---Select---")
                            {
                                txtDay2.SelectedValue = "0";
                            }
                            int stxttwo = Convert.ToInt32(txtDay2.SelectedValue);
                            DropDownList txtDay3 = (DropDownList)gridRow.Cells[1].FindControl("ddlDay3");
                            if (txtDay3.Text == "---Select---")
                            {
                                txtDay3.SelectedValue = "0";
                            }
                            int stxtthree = Convert.ToInt32(txtDay3.SelectedValue);
                            strTextBox = strTextBox + "Day_1" + "= " + stxtone + ",Day_2" + "= " + stxttwo + ",Day_3" + "= " + stxtthree + ",";
                        }
                        else if (i == 16)
                        {
                            Label ListedDR_Name = (Label)gridRow.Cells[1].FindControl("ListedDrName");
                            DropDownList ddlProd1 = (DropDownList)gridRow.Cells[1].FindControl("ddlProd1");
                            DropDownList ddlProd2 = (DropDownList)gridRow.Cells[1].FindControl("ddlProd2");
                            DropDownList ddlProd3 = (DropDownList)gridRow.Cells[1].FindControl("ddlProd3");
                            DropDownList ddlProd4 = (DropDownList)gridRow.Cells[1].FindControl("ddlProd4");
                            Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                            Listed_DR_Code = lblDoctorCode.Text.ToString();
                            Product pro = new Product();
                            if (ddlProd1.SelectedItem.Text != "---Select---")
                            {
                                dsPro1 = pro.getProdBrd_Name(div_code, ddlProd1.SelectedItem.Text.Trim());
                                ListedDR lst = new ListedDR();
                                if (dsPro1.Tables[0].Rows.Count > 0)
                                {
                                    iReturn2 = lst.RecordAdd_ProductMap_Prior(Listed_DR_Code.Trim(), dsPro1.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "1", dsPro1.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), ListedDR_Name.Text.Trim(), sf_code, div_code);
                                }
                            }
                            if (ddlProd2.SelectedItem.Text != "---Select---")
                            {
                                dsPro2 = pro.getProdBrd_Name(div_code, ddlProd2.SelectedItem.Text.Trim());
                                ListedDR lst = new ListedDR();
                                if (dsPro2.Tables[0].Rows.Count > 0)
                                {
                                    iReturn2 = lst.RecordAdd_ProductMap_Prior(Listed_DR_Code.Trim(), dsPro2.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "2", dsPro2.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), ListedDR_Name.Text.Trim(), sf_code, div_code);
                                }
                            }
                            if (ddlProd3.SelectedItem.Text != "---Select---")
                            {
                                dsPro3 = pro.getProdBrd_Name(div_code, ddlProd3.SelectedItem.Text.Trim());
                                ListedDR lst = new ListedDR();
                                if (dsPro3.Tables[0].Rows.Count > 0)
                                {
                                    iReturn2 = lst.RecordAdd_ProductMap_Prior(Listed_DR_Code.Trim(), dsPro3.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "3", dsPro3.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), ListedDR_Name.Text.Trim(), sf_code, div_code);
                                }
                            }
                            if (ddlProd4.SelectedItem.Text != "---Select---")
                            {
                                dsPro4 = pro.getProdBrd_Name(div_code, ddlProd4.SelectedItem.Text.Trim());
                                ListedDR lst = new ListedDR();

                                if (dsPro4.Tables[0].Rows.Count > 0)
                                {
                                    iReturn2 = lst.RecordAdd_ProductMap_Prior(Listed_DR_Code.Trim(), dsPro4.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "4", dsPro4.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), ListedDR_Name.Text.Trim(), sf_code, div_code);
                                }
                            }
                        }
                        else if ((i == 6) || (i == 7))
                        {
                            TextBox sTextBox = (TextBox)gridRow.Cells[1].FindControl(cntrl);
                            if (sTextBox.Text != "")
                            {
                                string Sdate = sTextBox.Text;

                                string[] arrDate = Sdate.Split('/');

                                string day = arrDate[0].ToString();
                                string month = arrDate[1].ToString();
                                string year = arrDate[2].ToString();

                                string Stext = month + "/" + day + "/" + year;

                                Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                                Listed_DR_Code = lblDoctorCode.Text.ToString();

                                strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + Stext + "',";

                                //string stxt = sTextBox.Text.ToString().Substring(3, 2) + "/" + sTextBox.Text.ToString().Substring(0, 2) + "/" + sTextBox.Text.ToString().Substring(6, 4);
                                //Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                                //Listed_DR_Code = lblDoctorCode.Text.ToString();
                                //strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + stxt + "',";
                            }
                            else
                            {
                                Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                                Listed_DR_Code = lblDoctorCode.Text.ToString();
                                string Stext = "01" + "/" + "01" + "/" + "1900";
                                strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + Stext + "',";
                            }

                        }
                        else
                        {
                            TextBox sTextBox = (TextBox)gridRow.Cells[1].FindControl(cntrl);
                            Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                            Listed_DR_Code = lblDoctorCode.Text.ToString();
                            strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + sTextBox.Text + "',";
                        }
                    }
                    else
                    {
                        if (i == 0)
                        {


                            if (ViewState["ShowHideTerritory"].ToString() == "1")
                            {
                                bSDP = true;
                                //CblDoctorCode.Items[i].Value = "SDP";
                                HiddenField hdnStateId = (HiddenField)gridRow.Cells[15].FindControl("hdnTerritoryId");
                                CheckBoxList chkst = (CheckBoxList)gridRow.Cells[15].FindControl("ChkTerritory");
                                for (int k = 0; k < chkst.Items.Count; k++)
                                {
                                    if (chkst.Items[k].Selected)
                                    {
                                        if (chkst.Items[k].Text != "ALL")
                                        {
                                            Listed_DR_Terr += chkst.Items[k].Value + "~";
                                        }
                                    }
                                }

                                Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                                Listed_DR_Code = lblDoctorCode.Text.ToString();
                                strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + Listed_DR_Terr + "',";
                                sSDP = Listed_DR_Terr;

                            }
                            else
                            {
                                DropDownList sDDL = (DropDownList)gridRow.Cells[1].FindControl(cntrl);
                                string stxt = sDDL.SelectedValue.ToString();
                                Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                                Listed_DR_Code = lblDoctorCode.Text.ToString();
                                strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + stxt + "',";
                                sSDP = stxt;
                            }
                        }
                        else
                        {
                            DropDownList sDDL = (DropDownList)gridRow.Cells[1].FindControl(cntrl);
                            string stxt = sDDL.SelectedValue.ToString();
                            Label lblDoctorCode = (Label)gridRow.Cells[1].FindControl("lblDoctorCode");
                            Listed_DR_Code = lblDoctorCode.Text.ToString();
                            strTextBox = strTextBox + CblDoctorCode.Items[i].Value + "= '" + stxt + "',";
                            if (CblDoctorCode.Items[i].Value.Trim() == "Doc_Special_Code")
                            {
                                Doctor dc = new Doctor();
                                dsSpec = dc.getDocSpe(div_code, sDDL.SelectedValue.Trim());
                                if (dsSpec.Tables[0].Rows.Count > 0)
                                {
                                    spec_short_name = dsSpec.Tables[0].Rows[0]["Doc_Special_SName"].ToString();
                                }

                                strTextBox = strTextBox + "Doc_Spec_ShortName = '" + spec_short_name + "',";

                            }
                            if (CblDoctorCode.Items[i].Value.Trim() == "Doc_Cat_Code")
                            {

                                strTextBox = strTextBox + "Doc_Cat_ShortName = '" + sDDL.SelectedItem.Text.ToString() + "',";

                            }
                            if (CblDoctorCode.Items[i].Value.Trim() == "Doc_QuaCode")
                            {

                                strTextBox = strTextBox + "Doc_Qua_Name = '" + sDDL.SelectedItem.Text.ToString() + "',";

                            }
                            if (CblDoctorCode.Items[i].Value.Trim() == "Doc_ClsCode")
                            {

                                strTextBox = strTextBox + "Doc_Class_ShortName = '" + sDDL.SelectedItem.Text.ToString() + "',";

                            }


                            sSDP = stxt;


                        }
                    }
                }
            }

            if (strTextBox.Trim().Length > 0)
            {

                strTextBox = strTextBox + " LastUpdt_Date = getdate() ";
                ListedDR lstDR = new ListedDR();
                iReturn = lstDR.BulkEdit_New(strTextBox, Listed_DR_Code, div_code, sf_code);

                strTextBox = "";
            }
        }

        if (iReturn > 0)
        {
            // menu1.Status = "Listed Doctor detail(s) have been updated Successfully";
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Updated Successfully');window.location='ListedDrEdit.aspx'</script>");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.location='ListedDrEdit.aspx'</script>");
        }

        if (iReturn2 > 0)
        {
            // menu1.Status = "Listed Doctor detail(s) have been updated Successfully";
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>createCustomAlert('Updated Successfully');window.location='ListedDrEdit.aspx'</script>");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Updated Successfully');window.location='ListedDrEdit.aspx'</script>");
        }

    }
    protected void ddlSrch_SelectedIndexChanged(object sender, EventArgs e)
    {
        search = Convert.ToInt32(ddlSrch.SelectedValue);
        if (search == 7)
        {
            txtsearch.Visible = true;

            ddlSrc2.Visible = false;
        }
        else
        {
            txtsearch.Visible = false;
            ddlSrc2.Visible = true;

        }

        if (search == 1)
        {
            ddlSrc2.Visible = false;
        }
        if (search == 2)
        {
            FillSpl();
        }
        if (search == 3)
        {
            FillCat();
        }
        if (search == 4)
        {
            FillQual();
        }
        if (search == 5)
        {
            FillCls();
        }
        if (search == 6)
        {
            FillTerr();
        }
    }
    private void FillCat()
    {
        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchCategory(sf_code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Cat_SName";
            ddlSrc2.DataValueField = "Doc_Cat_Code";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillSpl()
    {
        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchSpeciality(sf_code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Special_Name";
            ddlSrc2.DataValueField = "Doc_Special_Code";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillQual()
    {
        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchQualification(sf_code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_QuaName";
            ddlSrc2.DataValueField = "Doc_QuaCode";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillCls()
    {
        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchClass(sf_code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_ClsSName";
            ddlSrc2.DataValueField = "Doc_ClsCode";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    private void FillTerr()
    {
        ListedDR lstDR = new ListedDR();
        dsDR = lstDR.FetchTerritory(sf_code);
        if (dsDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Territory_Name";
            ddlSrc2.DataValueField = "Territory_Code";
            ddlSrc2.DataSource = dsDR;
            ddlSrc2.DataBind();
        }

    }
    protected void ddlSrc2_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        btnUpdate_Click(sender, e);
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Server.Transfer("LstDoctorList.aspx");
        }
        catch (Exception ex)
        {

        }
    }

    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBoxList chkst = (CheckBoxList)e.Row.FindControl("ChkTerritory");
            TextBox txtstate = (TextBox)e.Row.FindControl("txtTerritory");
            HiddenField hdnStateId = (HiddenField)e.Row.FindControl("hdnTerritoryId");
            DropDownList No_of_Visit = (DropDownList)e.Row.FindControl("No_of_Visit");

            DropDownList ddlDay1 = (DropDownList)e.Row.FindControl("ddlDay1");
            DropDownList ddlDay2 = (DropDownList)e.Row.FindControl("ddlDay2");
            DropDownList ddlDay3 = (DropDownList)e.Row.FindControl("ddlDay3");
            if (No_of_Visit.SelectedValue.Trim() == "1")
            {

                ddlDay2.Enabled = false;
                ddlDay3.Enabled = false;
                ddlDay2.SelectedItem.Text = "---Select---";
                ddlDay3.SelectedItem.Text = "---Select---";
                ddlDay2.SelectedItem.Value = "0";
                ddlDay3.SelectedItem.Value = "0";
            }
            else if (No_of_Visit.SelectedValue.Trim() == "2")
            {
                ddlDay2.Enabled = true;
                ddlDay3.Enabled = false;
                ddlDay3.SelectedItem.Text = "---Select---";
                ddlDay3.SelectedItem.Value = "0";
            }
            if (No_of_Visit.SelectedValue.Trim() == "3")
            {
                ddlDay2.Enabled = true;
                ddlDay3.Enabled = true;
            }
            ListedDR lstDR = new ListedDR();
            dsListedDR = lstDR.FetchTerritory(sf_code);

            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                chkst.DataTextField = "Territory_Name";
                chkst.DataValueField = "Territory_Code";
                chkst.DataSource = dsListedDR;
                chkst.DataBind();
            }
        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[3].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();

                e.Row.Cells[15].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
            }
        }
    }


    protected void ChkTerritory_SelectedIndexChanged(object sender, EventArgs e)
    {
        string name1 = "";
        string id1 = "";
        GridViewRow gv1 = (GridViewRow)((Control)sender).NamingContainer;
        CheckBoxList chkst = (CheckBoxList)gv1.FindControl("ChkTerritory");
        TextBox txtstate = (TextBox)gv1.FindControl("txtTerritory");
        HiddenField hdnStateId = (HiddenField)gv1.FindControl("hdnTerritoryId");
        txtstate.Text = "";
        hdnStateId.Value = "";

        if (chkst.Items[0].Text == "ALL" && chkst.Items[0].Selected == true)
        {
            for (int i = 0; i < chkst.Items.Count; i++)
            {
                chkst.Items[i].Selected = true;
            }
        }

        //int countSelected = chkst.Items.Cast<ListItem>().Where(i => i.Selected).Count();
        //if (countSelected == chkst.Items.Count - 1)
        //{
        //    for (int i = 0; i < chkst.Items.Count; i++)
        //    {

        //        chkst.Items[i].Selected = false;
        //    }

        //}

        for (int i = 0; i < chkst.Items.Count; i++)
        {
            if (chkst.Items[i].Selected)
            {
                if (chkst.Items[i].Text != "ALL")
                {
                    name1 += chkst.Items[i].Text + "~";
                    id1 += chkst.Items[i].Value + "~";
                }
            }
        }

        if (name1 == "")
        {
            name1 = "----Select----";
        }

        txtstate.Text = name1.TrimEnd('~');
        hdnStateId.Value = id1.TrimEnd('~');
        //chkst.Attributes.Add("onclick", "checkAll(this);");


    }
    protected void Check()
    {
        CheckBoxList chkst = (CheckBoxList)grdDoctor.Rows[0].FindControl("ChkTerritory");
        if (chkst.Items[0].Text == "ALL" && chkst.Items[0].Selected == true)
        {
            for (int i = 0; i < chkst.Items.Count; i++)
            {

                chkst.Items[i].Selected = true;
                //chkst.Items[i].Selected = true;            

            }
        }
    }

    protected void UnCheck()
    {
        CheckBoxList chkst = (CheckBoxList)grdDoctor.Rows[0].FindControl("ChkTerritory");
        int countSelected = chkst.Items.Cast<ListItem>().Where(i => i.Selected).Count();
        if (countSelected == 13)
        {
            for (int i = 0; i < chkst.Items.Count; i++)
            {

                chkst.Items[i].Selected = false;
                //chkst.Items[i].Selected = true; 
            }

        }

    }
    protected void CblDoctorCode_SelectedIndexChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < CblDoctorCode.Items.Count; i++)
        {

            if (CblDoctorCode.Items[i].Selected)//changed 1 to i  
            {
                if ("Doc_Cat_Code" == CblDoctorCode.Items[i].Value)
                {
                    CblDoctorCode.Items[8].Selected = true;
                    CblDoctorCode.Items[15].Selected = true;
                }
                if ("No_of_Visit" == CblDoctorCode.Items[i].Value)
                {
                    CblDoctorCode.Items[2].Selected = true;
                    CblDoctorCode.Items[15].Selected = true;
                }
                if ("Day_1" == CblDoctorCode.Items[i].Value)
                {
                    CblDoctorCode.Items[2].Selected = true;
                    CblDoctorCode.Items[8].Selected = true;
                }
            }
        }
        CheckBoxList cbl = (CheckBoxList)sender;

        // Check if "Top3prd" is selected
        if (cbl.Items.FindByValue("Top3prd").Selected)
        {
            // Redirect to another page
            Response.Redirect("ListedDr_Top_Product_Edit.aspx");
        }
        //foreach (ListItem item in CblDoctorCode.Items)
        //{
        //    if ((item.Value) == "Top3prd")
        //    {

        //        Response.Redirect("ListedDr_Top_Product_Edit.aspx");
        //    }
        //}
        // CblDoctorCode.Enabled = false;
    }
    protected DataSet FillProd()
    {
        Product prod = new Product();
        dsProd = prod.getProductBrand(div_code);
        return dsProd;
    }

    protected void ddlCatg_SelectedIndexChanged(object sender, EventArgs e)
    {

        // ScriptManager.RegisterStartupScript(this, this.GetType(), "name", "Start();", true);

        DropDownList ddl2 = sender as DropDownList;
        Doctor dc = new Doctor();
        DataSet dsCat = new DataSet();
        foreach (GridViewRow row in grdDoctor.Rows)
        {
            //Finding Dropdown control  
            //DropDownList catg = row.FindControl("ddlCatg") as DropDownList;
            // DropDownList freq = row.FindControl("ddlFreq") as DropDownList;
            DropDownList ddlvisit = (DropDownList)row.FindControl("No_of_Visit");
            DropDownList ddlCatg = (DropDownList)row.FindControl("Doc_Cat_Code");
            DropDownList ddlDay1 = (DropDownList)row.FindControl("ddlDay1");
            DropDownList ddlDay2 = (DropDownList)row.FindControl("ddlDay2");
            DropDownList ddlDay3 = (DropDownList)row.FindControl("ddlDay3");
            dsCat = dc.getDoctorCat(ddlCatg.SelectedValue, div_code);
            if (dsCat.Tables[0].Rows.Count > 0)
            {
                ddlvisit.SelectedValue = dsCat.Tables[0].Rows[0]["No_of_visit"].ToString();

                if (ddlvisit.SelectedValue.Trim() == "1")
                {

                    ddlDay2.Enabled = false;
                    ddlDay3.Enabled = false;
                    ddlDay2.SelectedItem.Text = "---Select---";
                    ddlDay3.SelectedItem.Text = "---Select---";
                }
                else if (ddlvisit.SelectedValue.Trim() == "2")
                {
                    ddlDay2.Enabled = true;
                    ddlDay3.Enabled = false;
                    ddlDay3.SelectedItem.Text = "---Select---";
                }
                if (ddlvisit.SelectedValue.Trim() == "3")
                {
                    ddlDay2.Enabled = true;
                    ddlDay3.Enabled = true;
                }
                ddlvisit.Enabled = false;
            }
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "name", "Stop();", true);

    }
    protected void linkDetail_Click(object sender, EventArgs e)
    {

        //string sURL = string.Empty;
        //sURL = "rptsamplestatus_New2_New.aspx?sfcode=" + SF_code + "&FMonth=" + FMonth + "&FYear=" + FYear + "&TMonth=" + TMonth + "&TYear=" + TYear + "&sf_name=" + sf_name;

        //string newWin = "window.open('" + sURL + "',null,'resizable=yes,toolbar=no,scrollbars=yes,menubar=no,status=no,width=800,height=600,left=0,top=0');";
        //ClientScript.RegisterStartupScript(this.GetType(), "pop", newWin, true);

        linkDetail.Attributes.Add("href", "javascript:showModalPopUp('" + sf_code + "','" + Session["sfName"] + "','" + div_code + "')");

    }


}