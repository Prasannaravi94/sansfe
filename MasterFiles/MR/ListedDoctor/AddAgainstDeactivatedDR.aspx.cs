
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;

public partial class MasterFiles_MR_ListedDoctor_AddAgainstDeactivatedDR : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsListedDR = null;
    string Listed_DR_Code = string.Empty;
    string Listed_DR_Name = string.Empty;
    string Listed_DR_Address = string.Empty;
    string Listed_DR_Catg = string.Empty;
    string Listed_DR_Spec = string.Empty;
    string Listed_DR_Class = string.Empty;
    string Listed_DR_Qual = string.Empty;
    string Listed_DR_Terr = string.Empty;
    string Catg_Code = string.Empty;
    string Spec_Code = string.Empty;
    string Doc_ClsCode = string.Empty;
    string Qual_Code = string.Empty;
    string Terr_Code = string.Empty;
    string sf_code = string.Empty;
    string dr_code = string.Empty;
    string div_code = string.Empty;
    int i;
    int iReturn = -1;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    int iCnt = -1;
    int no_of_visit;
    int day1;
    int day2;
    int day3;
    DataSet dsadm = new DataSet();
    int iflag;
    int iflag2;
    DataSet dsCat = new DataSet();
    DataSet dsProd = new DataSet();
    string Mobile = string.Empty;
    string Email = string.Empty;
    string TownName = string.Empty;
    string Dr_session = string.Empty;
    string Product_Map = string.Empty;
    DataSet dsPro1 = new DataSet();
    DataSet dsPro2 = new DataSet();
    DataSet dsPro3 = new DataSet();
    DataSet dsPro4 = new DataSet();
    string StrCat_Code = string.Empty;
    string StrCls_Code = string.Empty;
    string cls_name = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sf_code = Session["sf_code"].ToString();


        if (Session["sf_type"].ToString() == "1")
        {
            sf_code = Session["sf_code"].ToString();
            if (Request.QueryString["dr_code"] != null)
            {
                dr_code = Request.QueryString["dr_code"].ToString();
            }
            //menu1.Visible = true;
            //menu1.FindControl("btnBack").Visible = true;
            UserControl_MR_TP_Menu Usc_MR =
         (UserControl_MR_TP_Menu)LoadControl("~/UserControl/MR_TP_Menu.ascx");
            Divid.Controls.Add(Usc_MR);
            Usc_MR.Title = this.Page.Title;
            Usc_MR.FindControl("btnBack").Visible = false;
            btnBack.Visible = true;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                                   "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                                    "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";


        }
        else
        {
            sf_code = Session["sf_code"].ToString();
            if (Session["sf_code_Temp"].ToString() != "")
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            //   menu1.Visible = false;
            UserControl_MenuUserControl_TP Usc_Menu =
          (UserControl_MenuUserControl_TP)LoadControl("~/UserControl/MenuUserControl_TP.ascx");
            if (Request.QueryString["dr_code"] != null)
            {
                dr_code = Request.QueryString["dr_code"].ToString();
            }
            Divid.Controls.Add(Usc_Menu);
            Usc_Menu.FindControl("btnBack").Visible = false;
            Usc_Menu.Title = this.Page.Title;
            btnBack.Visible = true;
            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                         "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                          "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
        }
        if (!Page.IsPostBack)
        {
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);

            //  menu1.Title = this.Page.Title;
            if (Request.QueryString["dr_code"] != null)
            {
                dr_code = Request.QueryString["dr_code"].ToString();
            }
            FillListedDR();
            FillOrgDR();
            FillProd();
            if (div_code == "2" || div_code == "8")
            {
                foreach (GridViewRow row in grdListedDR.Rows)
                {
                    DropDownList ddl_Catg = (DropDownList)row.FindControl("ddlCatg");
                    ddl_Catg.Enabled = true;
                    DropDownList ddlFreq = (DropDownList)row.FindControl("ddlFreq");
                    ddlFreq.Enabled = true;
                }
            }

        }
        ShowHideTerritory();
    }

    private void ShowHideTerritory()
    {
        ListedDR lstDR = new ListedDR();
        iCnt = lstDR.Single_Multi_Select_Territory(div_code);
        ViewState["ShowHideTerritory"] = iCnt.ToString();
        if (iCnt == 1)
        {
            grdListedDR.Columns[6].Visible = false;
            grdListedDR.Columns[7].Visible = true;
        }
        else
        {
            grdListedDR.Columns[6].Visible = true;
            grdListedDR.Columns[7].Visible = false;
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

        int countSelected = chkst.Items.Cast<ListItem>().Where(i => i.Selected).Count();
        if (countSelected == chkst.Items.Count - 1)
        {
            for (int i = 0; i < chkst.Items.Count; i++)
            {

                chkst.Items[i].Selected = false;
            }

        }

        for (int i = 0; i < chkst.Items.Count; i++)
        {
            if (chkst.Items[i].Selected)
            {
                if (chkst.Items[i].Text != "ALL")
                {
                    name1 += chkst.Items[i].Text + ",";
                    id1 += chkst.Items[i].Value + ",";
                }
            }
        }

        if (name1 == "")
        {
            name1 = "----Select----";
        }

        txtstate.Text = name1.TrimEnd(',');
        hdnStateId.Value = id1.TrimEnd(',');
        //chkst.Attributes.Add("onclick", "checkAll(this);");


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

    protected void grdListedDR_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
           
            Territory terr = new Territory();
            DataSet dsTerritory = new DataSet();
            dsTerritory = terr.getWorkAreaName(div_code);
            if (dsTerritory.Tables[0].Rows.Count > 0)
            {
                e.Row.Cells[6].Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();
                //LinkButton LnkHeaderText = e.Row.Cells[7].Controls[0] as LinkButton;
                //LnkHeaderText.Text = dsTerritory.Tables[0].Rows[0]["wrk_area_Name"].ToString();             
            }


        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBoxList chkst = (CheckBoxList)e.Row.FindControl("ChkTerritory");
            TextBox txtstate = (TextBox)e.Row.FindControl("txtTerritory");
            HiddenField hdnStateId = (HiddenField)e.Row.FindControl("hdnTerritoryId");

            ListedDR lstDR = new ListedDR();
            dsListedDR = lstDR.FetchTerritory(sf_code);

            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                chkst.DataTextField = "Territory_Name";
                chkst.DataValueField = "Territory_Code";
                chkst.DataSource = dsListedDR;
                chkst.DataBind();
            }
            DropDownList No_of_Visit = (DropDownList)e.Row.FindControl("ddlFreq");

            DropDownList ddlDay1 = (DropDownList)e.Row.FindControl("ddlDay1");
            DropDownList ddlDay2 = (DropDownList)e.Row.FindControl("ddlDay2");
            DropDownList ddlDay3 = (DropDownList)e.Row.FindControl("ddlDay3");
            if (No_of_Visit.SelectedValue.Trim() == "1")
            {

                ddlDay2.Enabled = false;
                ddlDay3.Enabled = false;
                ddlDay2.SelectedItem.Text = "---Select---";
                ddlDay3.SelectedItem.Text = "---Select---";
            }
            else if (No_of_Visit.SelectedValue.Trim() == "2")
            {
                ddlDay2.Enabled = true;
                ddlDay3.Enabled = false;
                ddlDay3.SelectedItem.Text = "---Select---";
            }
            if (No_of_Visit.SelectedValue.Trim() == "3")
            {
                ddlDay2.Enabled = true;
                ddlDay3.Enabled = true;
            }
        }
    }
    private void FillListedDR()
    {
        ListedDR lstDR = new ListedDR();
        //dsListedDR = lstDR.getListedDr(sf_code, dr_code);
        dsListedDR = lstDR.getTopListedDR();
        dsCat = lstDR.getListedDr(sf_code, dr_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdListedDR.Visible = true;
            grdListedDR.DataSource = dsListedDR;
            grdListedDR.DataBind();
            foreach (GridViewRow row in grdListedDR.Rows)
            {
                if (dsCat.Tables.Count > 0)
                {
                    DropDownList ddl_Catg = (DropDownList)row.FindControl("ddlCatg");
                    ddl_Catg.SelectedValue = dsCat.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();

                    Label ddl_Class = (Label)row.FindControl("ddlClass");
                    ddl_Class.Text = dsCat.Tables[0].Rows[0]["Doc_ClsName"].ToString();
                    DropDownList ddlGend = (DropDownList)row.FindControl("ddlGend");

                    DropDownList ddlFreq = (DropDownList)row.FindControl("ddlFreq");
                    DropDownList ddlDay1 = (DropDownList)row.FindControl("ddlDay1");
                    DropDownList ddlDay2 = (DropDownList)row.FindControl("ddlDay2");
                    DropDownList ddlDay3 = (DropDownList)row.FindControl("ddlDay3");
                    ddlFreq.SelectedItem.Text = dsCat.Tables[0].Rows[0]["No_of_Visit"].ToString();
                    if (ddlFreq.SelectedItem.Text == "1")
                    {
                        ddlDay2.Enabled = false;
                        ddlDay3.Enabled = false;
                    }
                    else if (ddlFreq.SelectedItem.Text == "2")
                    {

                        ddlDay3.Enabled = false;
                    }


                }

            }
        }
    }

    private void FillOrgDR()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.getListedDr(sf_code, dr_code);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdOrgDR.Visible = true;
            grdOrgDR.DataSource = dsListedDR;
            grdOrgDR.DataBind();

        }
    }

    protected DataSet FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(sf_code);
        return dsListedDR;
    }
    protected DataSet FillTown()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTown(sf_code);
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

    protected void btnSave_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        int iReturn = -1;
        int iReturn2 = -1;
        int slvno = -1;
        foreach (GridViewRow gridRow in grdListedDR.Rows)
        {
            TextBox txt_ListedDR_Name = (TextBox)gridRow.Cells[0].FindControl("ListedDR_Name");
            Listed_DR_Name = txt_ListedDR_Name.Text.ToString();
            TextBox txt_ListedDR_Address1 = (TextBox)gridRow.Cells[1].FindControl("ListedDR_Address1");
            Listed_DR_Address = txt_ListedDR_Address1.Text.ToString();
            DropDownList ddl_Catg = (DropDownList)gridRow.Cells[2].FindControl("ddlCatg");
            Listed_DR_Catg = ddl_Catg.SelectedValue.ToString();
            string Cat_SName = ddl_Catg.SelectedItem.Text;
            DropDownList ddl_Spec = (DropDownList)gridRow.Cells[3].FindControl("ddlspcl");
            Listed_DR_Spec = ddl_Spec.SelectedValue.ToString();
            string Spec_SName = ddl_Spec.SelectedItem.Text;
            DropDownList ddl_Qual = (DropDownList)gridRow.Cells[4].FindControl("ddlQual");
            Listed_DR_Qual = ddl_Qual.SelectedValue.ToString();
            string Qual_SName = ddl_Qual.SelectedItem.Text;
            Label lblCls = (Label)gridRow.Cells[5].FindControl("ddlClass");
            //Listed_DR_Class = ddl_Class.SelectedValue.ToString();
            //string Cls_SName = ddl_Class.SelectedItem.Text;
            DropDownList ddlGend = (DropDownList)gridRow.Cells[12].FindControl("ddlGend");
            DropDownList ddlFreq = (DropDownList)gridRow.Cells[5].FindControl("ddlFreq");
            no_of_visit = Convert.ToInt32(ddlFreq.SelectedValue.ToString());
            DropDownList ddlDay1 = (DropDownList)gridRow.Cells[5].FindControl("ddlDay1");
            if (ddlDay1.SelectedValue.ToString() == "-1")
            {
                day1 = 0;
            }
            else
            {
                day1 = Convert.ToInt32(ddlDay1.SelectedValue.ToString());
            }
            DropDownList ddlDay2 = (DropDownList)gridRow.Cells[5].FindControl("ddlDay2");
            if (ddlDay2.SelectedValue.ToString() == "-1")
            {
                day2 = 0;
            }
            else
            {
                day2 = Convert.ToInt32(ddlDay2.SelectedValue.ToString());
            }
            DropDownList ddlDay3 = (DropDownList)gridRow.Cells[5].FindControl("ddlDay3");
            if (ddlDay3.SelectedValue.ToString() == "-1")
            {
                day3 = 0;
            }
            else
            {
                day3 = Convert.ToInt32(ddlDay3.SelectedValue.ToString());
            }

            TextBox ListedDR_Mobile = (TextBox)gridRow.Cells[0].FindControl("ListedDR_Mobile");
            Mobile = ListedDR_Mobile.Text.ToString();

            TextBox ListedDR_EMail = (TextBox)gridRow.Cells[0].FindControl("ListedDR_EMail");
            Email = ListedDR_EMail.Text.ToString();

            DropDownList txttown = (DropDownList)gridRow.Cells[0].FindControl("txttown");
            TownName = txttown.SelectedItem.Text.Trim();

            DropDownList ddlSession = (DropDownList)gridRow.Cells[5].FindControl("ddlSession");
            Dr_session = ddlSession.SelectedValue.ToString();

            DropDownList ddlProd1 = (DropDownList)gridRow.Cells[5].FindControl("ddlProd1");
            DropDownList ddlProd2 = (DropDownList)gridRow.Cells[5].FindControl("ddlProd2");
            DropDownList ddlProd3 = (DropDownList)gridRow.Cells[5].FindControl("ddlProd3");
            DropDownList ddlProd4 = (DropDownList)gridRow.Cells[5].FindControl("ddlProd4");

            if (ViewState["ShowHideTerritory"].ToString() == "1")
            {
                HiddenField hdnStateId = (HiddenField)gridRow.Cells[7].FindControl("hdnTerritoryId");
                CheckBoxList chkst = (CheckBoxList)gridRow.Cells[7].FindControl("ChkTerritory");
                for (int i = 0; i < chkst.Items.Count; i++)
                {
                    if (chkst.Items[i].Selected)
                    {
                        if (chkst.Items[i].Text != "ALL")
                        {
                            Listed_DR_Terr += chkst.Items[i].Value + ",";
                        }
                    }
                }

            }
            else
            {
                DropDownList ddl_Terr = (DropDownList)gridRow.Cells[6].FindControl("ddlTerr");
                Listed_DR_Terr = ddl_Terr.SelectedValue.ToString();
            }
            if (Session["sf_code_Temp"] != null)
            {
                sf_code = Session["sf_code_Temp"].ToString();
            }
            else if (Session["sf_code"] != null)
            {
                sf_code = Session["sf_code"].ToString();
            }
            if (Session["sf_type"].ToString() == "1")
            {

                ListedDR lisapp = new ListedDR();
                dsadm = lisapp.getListDr_allow_against(div_code);
                if (dsadm.Tables[0].Rows.Count > 0)
                {
                    if (dsadm.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() == "0")
                    {
                        iflag = 1;
                        iflag2 = 0;
                    }
                    else
                    {
                        iflag = 3;
                        iflag2 = 2;
                    }
                }
            }
            else
            {
                iflag = 1;
                iflag2 = 0;
            }
            Product pro = new Product();
            if ((Listed_DR_Name.Trim().Length > 0) && (Listed_DR_Catg.Trim().Length > 0) && (Listed_DR_Spec.Trim().Length > 0) && (Listed_DR_Qual.Trim().Length > 0) && (Listed_DR_Terr.Trim().Length > 0))
            {
                ListedDR lstDR = new ListedDR();
                //DeActivate Doctor
                //    iReturn = lstDR.DeActivate(dr_code);
                iReturn = lstDR.DeActivate_Against(dr_code, sf_code, iflag);
                if (iReturn != -1)
                {
                    //Get SLVNo for that doctor
                    slvno = lstDR.AddVsDeActivate(dr_code);

                    // Add New Listed Doctor
                    //  iReturn = lstDR.RecordAdd(Listed_DR_Name, Listed_DR_Address, Listed_DR_Catg, Listed_DR_Spec, Listed_DR_Qual, Listed_DR_Class, Listed_DR_Terr, sf_code, slvno, Cat_SName, Spec_SName, Cls_SName, Qual_SName);
                    DataSet dslstCat = new DataSet();
                    DataSet dslstCls = new DataSet();
                    dslstCat = lstDR.GetDoc_Cat_Code(ddl_Catg.SelectedItem.Text.Trim(), div_code);
                    if (dslstCat.Tables[0].Rows.Count > 0)
                    {
                        StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
                    }
                    dslstCls = lstDR.GetClass_Code("NIL", div_code);
                    if (dslstCls.Tables[0].Rows.Count > 0)
                    {
                        StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
                    }
                    iReturn = lstDR.RecordAdd_Against_Latest(Listed_DR_Name, Listed_DR_Address, StrCat_Code, Listed_DR_Spec, Listed_DR_Qual, StrCls_Code, Listed_DR_Terr, sf_code, slvno, Cat_SName, Spec_SName, "NIL", Qual_SName, Convert.ToInt32(ddlFreq.SelectedItem.Text.Trim()), day1, day2, day3, iflag2, Mobile, Email, TownName, Dr_session, ddlGend.SelectedValue.ToString());
                    if (ddlProd1.SelectedItem.Text != "---Select---")
                    {
                        dsPro1 = pro.getProdBrd_Name(div_code, ddlProd1.SelectedItem.Text.Trim());
                        ListedDR lst = new ListedDR();
                        if (dsPro1.Tables[0].Rows.Count > 0)
                        {
                            iReturn2 = lst.RecordAdd_ProductMap_Prior(iReturn.ToString(), dsPro1.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "1", dsPro1.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), Listed_DR_Name, sf_code, div_code);
                        }
                    }
                    if (ddlProd2.SelectedItem.Text != "---Select---")
                    {
                        dsPro2 = pro.getProdBrd_Name(div_code, ddlProd2.SelectedItem.Text.Trim());
                        ListedDR lst = new ListedDR();
                        if (dsPro2.Tables[0].Rows.Count > 0)
                        {
                            iReturn2 = lst.RecordAdd_ProductMap_Prior(iReturn.ToString(), dsPro2.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "2", dsPro2.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), Listed_DR_Name, sf_code, div_code);
                        }
                    }
                    if (ddlProd3.SelectedItem.Text != "---Select---")
                    {
                        dsPro3 = pro.getProdBrd_Name(div_code, ddlProd3.SelectedItem.Text.Trim());
                        ListedDR lst = new ListedDR();
                        if (dsPro3.Tables[0].Rows.Count > 0)
                        {
                            iReturn2 = lst.RecordAdd_ProductMap_Prior(iReturn.ToString(), dsPro3.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "3", dsPro3.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), Listed_DR_Name, sf_code, div_code);
                        }
                    }
                    if (ddlProd4.SelectedItem.Text != "---Select---")
                    {
                        dsPro4 = pro.getProdBrd_Name(div_code, ddlProd4.SelectedItem.Text.Trim());
                        ListedDR lst = new ListedDR();

                        if (dsPro4.Tables[0].Rows.Count > 0)
                        {
                            iReturn2 = lst.RecordAdd_ProductMap_Prior(iReturn.ToString(), dsPro4.Tables[0].Rows[0]["Product_Brd_Code"].ToString(), "4", dsPro4.Tables[0].Rows[0]["Product_Brd_Name"].ToString(), Listed_DR_Name, sf_code, div_code);
                        }
                    }
                }
            }
            else
            {
                //menu1.Status = "Enter all the values!!";
                //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Enter all the values!!');</script>");
            }
        }

        if (iReturn != -1)
        {
            // menu1.Status = "Listed Doctor Created Successfully!!";
            ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');window.location='LstDoctorList.aspx'</script>");
            //  FillListedDR();
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        FillListedDR();
    }
    protected DataSet FillProd()
    {
        Product prod = new Product();
        dsProd = prod.getProductBrand(div_code);
        return dsProd;

    }

    //protected void ddlFreq_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    //DropDownList DropDownList1 = (DropDownList)row.FindControl("DropDownList1");
    //    Doctor dc = new Doctor();
    //    DataSet dsCat = new DataSet();
    //    foreach (GridViewRow row in grdListedDR.Rows)
    //    {

    //     DropDownList  ddlvisit = (DropDownList)row.FindControl("ddlFreq");
    //        DropDownList ddlCatg = (DropDownList)row.FindControl("ddlCatg");
    //        dsCat = dc.getDocCat_Visit_Med(div_code, ddlvisit.SelectedValue);
    //        if (dsCat.Tables[0].Rows.Count > 0)
    //        {
    //            ddlCatg.SelectedValue = dsCat.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
    //        }

    //    }

    //}
    protected void ddlCatg_SelectedIndexChanged(object sender, EventArgs e)
    {

        DropDownList ddl2 = sender as DropDownList;
        Doctor dc = new Doctor();
        DataSet dsCat = new DataSet();
        foreach (GridViewRow row in grdListedDR.Rows)
        {
            //Finding Dropdown control  
            //DropDownList catg = row.FindControl("ddlCatg") as DropDownList;
            // DropDownList freq = row.FindControl("ddlFreq") as DropDownList;
            DropDownList ddlvisit = (DropDownList)row.FindControl("ddlFreq");
            DropDownList ddlCatg = (DropDownList)row.FindControl("ddlCatg");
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

    }
}