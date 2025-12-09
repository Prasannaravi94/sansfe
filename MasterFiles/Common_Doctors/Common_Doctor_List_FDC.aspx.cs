using Bus_EReport;
using DBase_EReport;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class MasterFiles_Common_Doctor_List_FDC : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    DataSet dsListedDR = null;
    DataSet dsSalesForce = null;
    DataSet dsadm = null;
    DataSet dsProd = new DataSet();
    string div_code = string.Empty;
    string sfCode = string.Empty;
    int search = 0;
    string Listed_DR_Code = string.Empty;
    string Listed_DR_Name = string.Empty;
    string Listed_DR_Address = string.Empty;
    string Listed_DR_Catg = string.Empty;
    string Listed_DR_Spec = string.Empty;
    string Listed_DR_Class = string.Empty;
    string Listed_DR_Qual = string.Empty;
    string Listed_DR_Terr = string.Empty;
    string Territory = string.Empty;
    string Activity_Date = string.Empty;
    string Category = string.Empty;
    string Spec = string.Empty;
    string Qual = string.Empty;
    string Class = string.Empty;
    string sf_type = string.Empty;
    int iCnt = -1;
    string sf_code = string.Empty;
    string Find = string.Empty;
    DataSet dsTerritory = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;
    int i = 0;
    string state_cd = string.Empty;
    string sState = string.Empty;
    string[] statecd;
    DataSet dsDivision = new DataSet();
    DataSet dslstCls = new DataSet();
    string Visiting_card = string.Empty;
    string sf_name = string.Empty;
    string div_name = string.Empty;
    string mblrno = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    string strQry = string.Empty;
    DataSet dtffstate = null;
    SalesForce sf = new SalesForce();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        sf_type = Session["sf_type"].ToString();
        sf_code = Session["sf_code"].ToString();
        sf_name = Session["sf_name"].ToString();
        if (sf_type == "3")
        {
            div_code = Session["division_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
            div_name = Session["div_name"].ToString();
        }

        if (div_code.Contains(','))
        {
            div_code = div_code.Remove(div_code.Length - 1);
        }
        hdndivCode.Value = div_code;
        Menu1.FindControl("btnBack").Visible = false;
        Menu1.Title = Page.Title;
        if (!Page.IsPostBack)
        {
            if (div_code != "11")
            {
                rdoNew.Enabled = true;
            }

            pnlNew.Visible = false;



            //if (div_code == "8" || div_code == "9" || div_code == "10" || div_code == "2")
            //{
            //    rdoNew.Enabled = false;
            //}
            pnlNew.Visible = false;

            Call_Date();
            FillState_Doc();
            if(div_code == "3" || div_code == "4")
            {
                lblSelect.Visible = true;
                gvProductList.Visible = true;

                BindComp();
            }
            

            dtffstate = sf.GetMr_Det(div_code, sf_code);
            //ddlstate.SelectedValue = dtffstate.Tables[0].Rows[0]["statename"].ToString();
            ddlstate.SelectedValue = dtffstate.Tables[0].Rows[0]["Original_StateName"].ToString();
            ddlstate.Enabled = false;
            FillCity();
            //   Fillspec();
            Filldiv();
            DRHQ();
            FillState_Unisplit();
            if (rdoEx.Checked)
            {
                hdnMode.Value = "Existing";
            }
            else if (rdoNew.Checked)
            {
                hdnMode.Value = "New";
            }
            hdnSfCode.Value = sf_code;


            //ListedDR LisDr = new ListedDR();
            //DataSet dsListedDr_Admin = LisDr.getListDr_Allow_Admin(div_code);
            //DataSet dsListDr_Count = LisDr.getListDr_Valid(sf_code, div_code);
            //if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows[0][0].ToString()) >= Convert.ToInt32(dsListedDr_Admin.Tables[0].Rows[0][0].ToString()))
            //{

            //    pnl.Visible = false;
            //    pnlexist.Visible = false;
            //    //  ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('Not Possible to Add More than  " + dsListedDr_Admin.Tables[0].Rows[0][0].ToString() + " Doctors');", true);
            //    lblcnt0.Text = dsListedDr_Admin.Tables[0].Rows[0][0].ToString();
            //    lblcount.Visible = true;
            //    lblcnt0.Visible = true;
            //    lblcnt1.Visible = true;
            //}

            //else
            //{
            //    pnl.Visible = true;
            //    pnlexist.Visible = true;
            //    lblcount.Visible = false;
            //    lblcnt0.Visible = false;
            //    lblcnt1.Visible = false;


            if (div_code != "11")
            {
                //ListedDR LstDoc = new ListedDR();
                //dsDoc = LstDoc.GetHideButton(div_code, sf_code);
                //if (dsDoc.Tables[0].Rows.Count > 0)
                //{
                //    int New = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                //    int addagain = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                //    if (New == 0 || addagain == 0)
                //    {
                //        rdoNew.Enabled = true;
                //        lblimg.Visible = false;
                //    }
                //    else if (New == 1 && addagain == 1)
                //    {
                //        rdoNew.Enabled = false;
                //        rdoNew.Visible = false;
                //        lblimg.Visible = true;
                //    }
                //    if (New == 0)
                //    {
                //        btnAdd.Visible = true;
                //    }
                //    else
                //    {
                //        btnAdd.Visible = false;
                //    }
                //    if (addagain == 0)
                //    {
                //        btnadddeact.Visible = true;
                //    }
                //    else
                //    {
                //        btnadddeact.Visible = false;
                //    }
                //    if (New == 0 && addagain == 0)
                //    {
                //        btnAdd.Visible = true;
                //        btnadddeact.Visible = true;
                //    }
                //}
                //else
                //{
                //    rdoNew.Enabled = false;
                //    rdoNew.Visible = false;
                //    lblimg.Visible = true;
                //}
                //if (dsDoc.Tables[0].Rows.Count > 0)
                //{

                //    int Ex = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());
                //    int addagain = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                //    if (Ex == 0 || addagain == 0)
                //    {
                //        rdoEx.Enabled = true;
                //        lblEximg.Visible = false;
                //        btnSearch.Enabled = true;
                //        // btnRef.Enabled = true;


                //    }
                //    else if (Ex == 1 && addagain == 1)
                //    {
                //        rdoEx.Enabled = false;
                //        rdoEx.Visible = false;
                //        lblEximg.Visible = true;
                //        btnSearch.Enabled = false;
                //        // btnRef.Enabled = false;

                //    }
                //}
                //else
                //{
                //    rdoEx.Enabled = false;
                //    rdoEx.Visible = false;
                //    lblEximg.Visible = true;
                //    btnSearch.Enabled = false;
                //    // btnRef.Enabled = false;
                //}
                //Existing based setup end here


                //New setup added here
                ListedDR LstDoc = new ListedDR();
                strQry= "select NewLock,ExistingLock,DeactLock,AddDeactLock,AddDeactNewLock from Options_DrsExeNew_Lock where " +
                     "div_code='" + div_code + "'  and  sf_code='" + sf_code + "' ";
                dsDoc = db_ER.Exec_DataSet(strQry);
                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    int New = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                    int addagain = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                    int addagainNew = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(4).ToString());

                    if (New == 0)
                    {
                        rdoNew.Enabled = true;
                        lblimg.Visible = false;

                    }
                    //else if(addagain==0)
                    //{

                    //}
                    if (addagainNew == 0)
                    {
                        rdoEx.Enabled = false;
                        lblEximg.Visible = true;
                        rdoEx.Visible = false;

                        rdoNew.Enabled = true;
                        rdoNew.Visible = true;
                        lblimg.Visible = false;
                        btnSearch.Enabled = false;


                        //rdoEx.Enabled = true;

                    }

                    else if (New == 1 && addagain == 1 && addagainNew == 1)
                    {
                        rdoNew.Enabled = false;
                        rdoNew.Visible = false;
                        lblimg.Visible = true;
                    }
                    if (New == 0)
                    {
                        btnAdd.Visible = true;
                    }
                    else
                    {
                        btnAdd.Visible = false;
                    }
                    if (addagain == 0 || addagainNew == 0)
                    {
                        btnadddeact.Visible = true;
                    }
                    else
                    {
                        btnadddeact.Visible = false;
                    }
                    if (New == 0 && addagainNew == 0)
                    {
                        btnAdd.Visible = true;
                        btnadddeact.Visible = true;
                    }
                }
                else
                {
                    rdoNew.Enabled = false;
                    rdoNew.Visible = false;
                    lblimg.Visible = true;
                }
                if (dsDoc.Tables[0].Rows.Count > 0)
                {
                    int New = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                    int Ex = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());
                    int addagain = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                    int addagainNew = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(4).ToString());
                    if (Ex == 0)
                    {

                        rdoEx.Enabled = true;
                        lblEximg.Visible = false;
                        btnSearch.Enabled = true;
                        // btnRef.Enabled = true;


                    }
                    if (Ex == 0 && addagain == 0)
                    {
                        rdoEx.Enabled = true;
                        lblEximg.Visible = false;
                        btnSearch.Enabled = true;
                        rdoEx.Visible = true;
                        rdoNew.Enabled = false;
                        rdoNew.Visible = false;
                        lblimg.Visible = true;


                    }

                    if (New == 0 && addagainNew == 0)
                    {
                        rdoEx.Enabled = false;
                        lblEximg.Visible = true;
                        btnSearch.Enabled = false;
                        rdoEx.Visible = false;
                        rdoNew.Enabled = true;
                        rdoNew.Visible = true;
                        lblimg.Visible = false;


                    }
                    else if (addagain == 0 && addagainNew == 0)
                    {
                        rdoEx.Enabled = true;
                        rdoEx.Visible = true;
                        lblEximg.Visible = false;
                        btnSearch.Enabled = true;
                        rdoNew.Enabled = true;
                        rdoNew.Visible = true;
                        lblimg.Visible = false;

                    }
                    else if (addagain == 0)
                    {
                        rdoEx.Enabled = true;
                        lblEximg.Visible = false;

                        rdoNew.Enabled = false;
                        rdoNew.Visible = false;
                        lblimg.Visible = true;
                        btnSearch.Enabled = true;


                    }

                    else if (Ex == 1 && addagain == 1 && addagainNew == 1)
                    {
                        rdoEx.Enabled = false;
                        rdoEx.Visible = false;
                        lblEximg.Visible = true;
                        btnSearch.Enabled = false;
                        //rdoNew.Enabled = false;
                        //rdoNew.Visible = false;
                        //lblimg.Visible = true;

                    }



                }
                else
                {
                    rdoEx.Enabled = false;
                    rdoEx.Visible = false;
                    lblEximg.Visible = true;
                    btnSearch.Enabled = false;
                    // btnRef.Enabled = false;
                }

            }






        }
        // FindSalesForce(txtDoctor.Text, cboCountry.SelectedItem.Text.Trim(), txtMob.Text,  ddlSpe.SelectedItem.Text.Trim(), ddlQua.SelectedItem.Text.Trim(), txtHsptl.Text);
       // FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlSpe.Text, ddldiv.Text, ddlHQ.Text.Trim());

    }
    private void BindComp()
    {
        Product objProduct = new Product();
        DataSet dsProducts = null;
        dsProducts = objProduct.getEmptyProduct();
        gvProductList.DataSource = dsProducts;
        gvProductList.DataBind();
    }
    protected void gvProductList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        Doctor dv = new Doctor();
        DataSet dsCom = null;
        DropDownList ddlProductList;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            dsCom = dv.getProduct(div_code);
            if (dsCom.Tables[0].Rows.Count > 0)
            {
                ddlProductList = (DropDownList)e.Row.Cells[0].FindControl("ddlProductList");
                ddlProductList.DataSource = dsCom;
                ddlProductList.DataTextField = "Product_Detail_Name";
                ddlProductList.DataValueField = "Product_Code_SlNo";
                ddlProductList.DataBind();
                ddlProductList.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlProductList = (DropDownList)e.Row.Cells[0].FindControl("ddlProductList");
                ddlProductList.DataSource = dsCom;
                ddlProductList.DataTextField = "Product_Detail_Name";
                ddlProductList.DataValueField = "Product_Code_SlNo";
                ddlProductList.DataBind();
                ddlProductList.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
    }
    protected void ddlProductlist_SelectedIndexChanged(object sender, EventArgs e)
    {
        //lblSelect.Visible = false;

        Product dp = new Product();
        DataSet dsCom = null;

        DropDownList ddlPrd = (DropDownList)sender;
        GridViewRow gvRow = (GridViewRow)ddlPrd.NamingContainer;
        int rowID = gvRow.RowIndex;
        DropDownList ddlProduct = (DropDownList)gvProductList.Rows[rowID].Cells[1].FindControl("ddlProductlist");
        TextBox txtRate = (TextBox)gvProductList.Rows[rowID].Cells[2].FindControl("txtPrdRate");

        dsCom = dp.getStateProductRate("P_"+ ddlPrd.SelectedValue, div_code, sf_code);

        if (dsCom.Tables[0].Rows.Count > 0)
        {
            txtRate.Text = dsCom.Tables[0].Rows[0]["Distributor_Price"].ToString();
        }
        else
        {
            txtRate.Text = "0";
        }

    }
    private void FillCity()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetCity();
        cboCountry.DataTextField = "Drs_City";
        cboCountry.DataValueField = "Drs_City";
        cboCountry.DataSource = dsListedDR;
        cboCountry.DataBind();
        cboCountry.Items.Insert(0, "Patch");

    }
    private void DRHQ()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetDRHQ();
        ddlHQ.DataTextField = "C_Doctor_HQ";
        ddlHQ.DataValueField = "C_Doctor_HQ";
        ddlHQ.DataSource = dsListedDR;
        ddlHQ.DataBind();
        ddlHQ.Items.Insert(0, "HQ");

    }
    //private void Fillspec()
    //{
    //    ListedDR lstDR = new ListedDR();
    //    DataSet dsListedDR = new DataSet();
    //    dsListedDR = lstDR.GetSpec();
    //    ddlSpec.DataTextField = "C_Doctor_Spl_Name";
    //    ddlSpec.DataValueField = "C_Doctor_Spl_Name";
    //    ddlSpec.DataSource = dsListedDR;
    //    ddlSpec.DataBind();
    //    ddlSpec.Items.Insert(0, "Speciality");

    //}
    private void Filldiv()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetDiv();
        ddldiv.DataTextField = "MR_HQ_Name";
        ddldiv.DataValueField = "MR_HQ_Name";
        ddldiv.DataSource = dsListedDR;
        ddldiv.DataBind();
        ddldiv.Items.Insert(0, "Division");

    }
    private void FillState_Unisplit()
    {
        //SalesForce dsas = new SalesForce();
        //DataSet DsAuditt = dsas.uninum_state_000();
        //if (DsAuditt.Tables[0].Rows.Count > 0)
        //{
        //    ddlst.DataTextField = "state";
        //    //ddlst.DataValueField = "Doc_Cat_Code";
        //    ddlst.DataSource = DsAuditt;
        //    ddlst.DataBind();
        //    ddlst.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
        //    //uni_numsplit(sf_code)
        //}
        SalesForce dsa = new SalesForce();
        DataSet DsAudit = dsa.uninum_state(sf_code);
        if (DsAudit.Tables[0].Rows.Count > 0)
        {
            ddlst.DataTextField = "state";
            //ddlst.DataValueField = "Doc_Cat_Code";
            ddlst.DataSource = DsAudit;
            ddlst.DataBind();
            ddlst.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            //uni_numsplit(sf_code)
        }
        else
        {
            SalesForce dsas = new SalesForce();
            DataSet DsAuditt = dsas.uninum_state_000();
            if (DsAuditt.Tables[0].Rows.Count > 0)
            {
                ddlst.DataTextField = "state";
                //ddlst.DataValueField = "Doc_Cat_Code";
                ddlst.DataSource = DsAuditt;
                ddlst.DataBind();
                ddlst.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
                //uni_numsplit(sf_code)
            }


        }

    }
    private void FillState_Doc()
    {
        ListedDR lstDR = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lstDR.GetState_Doc();
        ddlstate.DataTextField = "State";
        ddlstate.DataValueField = "State";
        ddlstate.DataSource = dsListedDR;
        ddlstate.DataBind();
        ddlstate.Items.Insert(0, "State");
    }

    private void FillDoc()
    {
        ListedDR LstDoc = new ListedDR();
        dsDoc = LstDoc.getCommonDr_List(div_code);
        if (dsDoc.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsDoc;
            grdDoctor.DataBind();
        }
        else
        {
            grdDoctor.DataSource = dsDoc;
            grdDoctor.DataBind();
        }
    }
    protected void ddlCatg_SelectedIndexChanged(object sender, EventArgs e)
    {
        Doctor dc = new Doctor();
        DataSet dsCat = dc.getDoctorCat(ddlCatg.SelectedValue, div_code);
        if (dsCat.Tables[0].Rows.Count > 0)
        {
            ddlvisit.SelectedValue = dsCat.Tables[0].Rows[0]["No_of_visit"].ToString();
            ddlvisit.Enabled = false;
            if (ddlvisit.SelectedValue.Trim() == "1")
            {
                ddlDay1.Enabled = true;
                ddlDay2.Enabled = false;
                ddlDay3.Enabled = false;
                ddlDay2.SelectedItem.Text = "---Select---";
                ddlDay3.SelectedItem.Text = "---Select---";
            }
            else if (ddlvisit.SelectedValue.Trim() == "2")
            {
                ddlDay1.Enabled = true;
                ddlDay2.Enabled = true;
                ddlDay3.Enabled = false;
                ddlDay3.SelectedItem.Text = "---Select---";
            }
            if (ddlvisit.SelectedValue.Trim() == "3")
            {
                ddlDay1.Enabled = true;
                ddlDay2.Enabled = true;
                ddlDay3.Enabled = true;
            }

        }
    }
    protected void Call_Date()
    {
        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDobDate.Items.Add(i.ToString());
        //}

        //for (int i = 1; i <= 31; i++)
        //{
        //    ddlDowDate.Items.Add(i.ToString());
        //}

        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDobYear.Items.Add(k.ToString());
        }
        for (int k = DateTime.Now.Year - 90; k <= DateTime.Now.Year; k++)
        {
            ddlDowYear.Items.Add(k.ToString());
        }
    }
    //protected void btnAdd_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect("Common_Doctor_Updation.aspx");
    //}
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //Find = ddlFields.SelectedValue.ToString();
        // if (Find == "C_Doctor_Name" || Find == "C_Doctor_HQ")
        // {
        // txtRef.Text = "";
        FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlSpe.Text, ddldiv.Text, ddlHQ.Text);
        //SalesForce sf = new SalesForce();
        //dtffstate = sf.GetMr_Det(div_code, sf_code);

        //FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, dtffstate.Tables[0].Rows[0]["statename"].ToString(), txtunique.Text, ddlSpe.Text, ddldiv.Text, ddlHQ.Text);
        // }
        // else
        // {
        //     FillDoc();
        // }
    }

    protected void grdDoctor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDoctor.PageIndex = e.NewPageIndex;
        //SalesForce sf = new SalesForce();
        //dtffstate = sf.GetMr_Det(div_code, sf_code);
        FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, ddlstate.Text, txtunique.Text, ddlSpe.Text, ddldiv.Text, ddlHQ.Text);
        //FindSalesForce(txtDoctor.Text, cboCountry.Text.Trim(), txtMob.Text, dtffstate.Tables[0].Rows[0]["statename"].ToString(), txtunique.Text, ddlSpe.Text, ddldiv.Text, ddlHQ.Text);

    }
    private void FindSalesForce(string Doc_Name, string city, string mob, string st, string unino, string spec, string div, string HQ)
    {
        if (Doc_Name == "Doctor Name")
        {
            Doc_Name = "";
            txtDoctor.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            txtDoctor.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            txtDoctor.Font.Bold = false;
        }
        else
        {
            txtDoctor.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            txtDoctor.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            txtDoctor.Font.Bold = true;
        }


        if (city == "Patch")
        {
            city = "";
            cboCountry.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            cboCountry.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            cboCountry.Font.Bold = false;
        }
        else
        {
            cboCountry.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            cboCountry.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            cboCountry.Font.Bold = true;
        }
        if (mob == "Mobile")
        {
            mob = "";
            txtMob.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            txtMob.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            txtMob.Font.Bold = false;
        }
        else
        {
            txtMob.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            txtMob.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            txtMob.Font.Bold = true;
        }
        if (unino == "Unique No")
        {
            unino = "";
            txtunique.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            txtunique.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            txtunique.Font.Bold = false;
        }
        else
        {
            txtunique.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            txtunique.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            txtunique.Font.Bold = true;
        }
        if (spec == "Speciality")
        {
            spec = "";
            ddlSpe.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddlSpe.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddlSpe.Font.Bold = false;
        }
        else
        {
            ddlSpe.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddlSpe.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddlSpe.Font.Bold = true;
        }
        if (st == "State")
        {
            st = "";
            ddlstate.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddlstate.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddlstate.Font.Bold = false;
        }
        else
        {
            ddlstate.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddlstate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddlstate.Font.Bold = true;
        }
        if (div == "Division")
        {
            div = "";
            ddldiv.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddldiv.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddldiv.Font.Bold = false;
        }
        else
        {
            ddldiv.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddldiv.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddldiv.Font.Bold = true;
        }
        if (HQ == "HQ")
        {
            HQ = "";
            ddlHQ.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F8FF");
            ddlHQ.ForeColor = System.Drawing.ColorTranslator.FromHtml("gray");
            ddlHQ.Font.Bold = false;
        }
        else
        {
            ddlHQ.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F0E1");
            ddlHQ.ForeColor = System.Drawing.ColorTranslator.FromHtml("#8B0000");
            ddlHQ.Font.Bold = true;
        }
        string sFind = string.Empty;
        string sFind1 = string.Empty;

        //  sFind = "  (C_Doctor_Name like '%" + Doc_Name + "%' and C_Doctor_Cat_Name like '% " + Cat + "%' and C_Doctor_HQ like '% " + Hq + "%' and C_Doctor_Qual_Name like '% " + Qual + "%' ) AND Division_Code in ('" + div_code + "') ";


        if (!string.IsNullOrWhiteSpace(Doc_Name))
        {
            sFind += " and ([C_Doctor_Name] like '%" + Doc_Name.Trim() + "%')";
        }



        if (!string.IsNullOrWhiteSpace(city))
        {
            sFind += "  and ([Drs_City] like '%" + city.Trim() + "%')";
        }
        if (!string.IsNullOrWhiteSpace(mob))
        {
            sFind += " and (([C_Doctor_Mobile] like '%" + mob.Trim() + "%') or ([C_Doctor_Mobile_2] like '%" + mob.Trim() + "%') or ([C_Doctor_Mobile_3] like '%" + mob.Trim() + "%'))";
        }
        if (!string.IsNullOrWhiteSpace(spec))
        {
            sFind += " and ([C_Doctor_Spl_Name] = '" + spec.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(unino.Trim()))
        {
            sFind += " and ([Unique_No] like '%" + unino.Trim() + "%')";
        }
        if (!string.IsNullOrWhiteSpace(st))
        {
            sFind += " and ([State] = '" + st.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(div))
        {
            sFind += " and ([MR_HQ_Name] = '" + div.Trim() + "')";
        }
        if (!string.IsNullOrWhiteSpace(HQ))
        {
            sFind += " and ([C_Doctor_HQ] = '" + HQ.Trim() + "')";
        }
        if (sFind != "")
        {

            ListedDR sf = new ListedDR();
            DataSet dsSalesForce = new DataSet();
            dsSalesForce = sf.FindCommonDr_ALL_Med(sFind);
            if (dsSalesForce.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsSalesForce;
                grdDoctor.DataBind();
            }
            else
            {
                grdDoctor.DataSource = dsSalesForce;
                grdDoctor.DataBind();
            }
        }



    }
    protected void rdoEx_CheckedChanged(object sender, EventArgs e)
    {
        pnlexist.Visible = true;
        pnlNew.Visible = false;
        hdnMode.Value = "Existing";
    }
    protected void rdoNew_CheckedChanged(object sender, EventArgs e)
    {
        pnlNew.Visible = true;
        pnlexist.Visible = false;
        FillQualification();
        // FillState();
        FillSpeciality();
        FillTerritory();
        FillCategory();
        FillArea();
        hdnMode.Value = "New";



    }
    private void FillArea()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.GetCity(div_code);
        ddlarea.DataTextField = "Drs_City";
        ddlarea.DataValueField = "Drs_City";
        ddlarea.DataSource = dsListedDR;
        ddlarea.DataBind();
        ddlarea.Items.Insert(0, "---Select---");

    }

    private void FillCategory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Category(div_code);
        ddlCatg.DataTextField = "Doc_Cat_SName";
        ddlCatg.DataValueField = "Doc_Cat_Code";
        ddlCatg.DataSource = dsListedDR;
        ddlCatg.DataBind();
    }


    private void FillTerritory()
    {
        Territory terr = new Territory();
        dsTerritory = terr.getTerritory_Transfer(sf_code);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlterr.DataTextField = "Territory_Name";
            ddlterr.DataValueField = "Territory_Code";
            ddlterr.DataSource = dsTerritory;
            ddlterr.DataBind();
        }
    }

    private void FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(sf_code);
        ddlSpec.DataTextField = "Doc_Special_SName";
        ddlSpec.DataValueField = "Doc_Special_Code";
        ddlSpec.DataSource = dsListedDR;
        ddlSpec.DataBind();
    }

    private void FillQualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification(sf_code);
        ddlQual.DataTextField = "Doc_QuaName";
        ddlQual.DataValueField = "Doc_QuaCode";
        ddlQual.DataSource = dsListedDR;
        ddlQual.DataBind();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtDoctor.Text = "Doctor Name";
        txtMob.Text = "Mobile";
        txtunique.Text = "Unique No";
        grdDoctor.Visible = false;
        ddlSpe.SelectedIndex = 0;
        //ddlstate.SelectedIndex = 0;
        dtffstate = sf.GetMr_Det(div_code, sf_code);
        ddlstate.SelectedValue = dtffstate.Tables[0].Rows[0]["statename"].ToString();
        ddlstate.Enabled = false;
        cboCountry.SelectedIndex = 0;
        ddlHQ.SelectedIndex = 0;


    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT No_Of_Drs FROM Mas_Doc_Category_Allocation_Restrict where Division_code='" + div_code + "' and Cat_Code='" + ddlCatg.SelectedValue + "' and Active_flag=0", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        con.Close();

        ListedDR lstDr = new ListedDR();
        DataSet dsDr_Count = new DataSet();
        dsDr_Count = lstDr.getTotalListedDrCount(sf_code, div_code);

        ListedDR lst1 = new ListedDR();
        DataSet dsdays = new DataSet();
        dsdays = lst1.CCp_dayfill_CreateDrs(sf_code, div_code, ddlDay1.SelectedValue, ddlDay2.SelectedValue, ddlDay3.SelectedValue);

        ListedDR lst = new ListedDR();
        DataSet dsListDr_Count = new DataSet();
        dsListDr_Count = lst.getListedDrforCat(sf_code, ddlCatg.SelectedValue);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows.Count) >= Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()))
            {
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('NOT POSSIBLE TO ADD MORE THAN " + ds.Tables[0].Rows[0][0].ToString() + " Listed Doctors in " + ddlCatg.SelectedItem.Text.Trim() + " Category');", true);

                }
            }
            else if (dsdays.Tables[0].Rows.Count > 0)
            {
                string value = dsdays.Tables[0].Rows[0]["day"].ToString();
                if (dsdays.Tables[0].Rows[0]["Valid"].ToString() == "17")
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('Day " + value + " Should be a minimum of 17 (Drs calls) in a day');", true);

                }
            }
            else if (dsDr_Count.Tables[0].Rows.Count >= 200)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('NOT POSSIBLE TO ADD MORE THAN 200 Doctors');", true);
            }
            else
            {
                DataSet dsSpec = new DataSet();
                string spec_short_name = string.Empty;
                string DR_Name = txtName.Text.Trim();

                string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;

                string DR_Qual = ddlQual.SelectedValue;
                string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
                string DR_Spec = ddlSpec.SelectedValue;
                string DR_Cat = ddlCatg.SelectedValue;
                //string DR_RegNo = txtRegNo.Text.Trim();
                string DR_Address1 = txtAddress1.Text.Replace("'", "");
                string DR_Address3 = string.Empty;

                string DR_Mobile = txtMobile.Text.Trim();
                string Cat_SName = ddlCatg.SelectedItem.Text;
                string Spec_SName = ddlSpec.SelectedItem.Text;
                string Qua_SName = ddlQual.SelectedItem.Text;
                string DR_Hospital = txtHospital.Text.Replace("'", "");
                string DR_Hos_Addr = txtHosAddress.Text.Replace("'", "");
                string DR_MR_Terr = ddlterr.SelectedValue;
                if (ddlarea.SelectedItem.Text.Trim() == "---Select---")
                {
                    DR_Address3 = ddlterr.SelectedItem.Text.Trim();
                }
                else
                {
                    DR_Address3 = ddlarea.SelectedItem.Text.Trim();
                }
                string DR_EMail = txtMail.Text.Trim();
                string DR_RegNo = txtRegNo.Text.Trim();

                int iReturn = -1;

                int Common_code;
                int ListerDrCode;
                int unique;
                string StrCls_Code = string.Empty;
                string StrCls_SName = string.Empty;
                Doctor dc = new Doctor();
                dsSpec = dc.getDocSpe(div_code, ddlSpec.SelectedValue);
                if (dsSpec.Tables[0].Rows.Count > 0)
                {
                    spec_short_name = dsSpec.Tables[0].Rows[0]["Doc_Special_SName"].ToString();
                }

                ListedDR ls = new ListedDR();
                dslstCls = ls.GetClass_Code("Nil", div_code);
                if (dslstCls.Tables[0].Rows.Count > 0)
                {
                    StrCls_Code = dslstCls.Tables[0].Rows[0]["Doc_ClsCode"].ToString();
                    StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();
                }
                //ListedDR lstDR = new ListedDR();
                //dslstCls = lstDR.GetClass_Unique(div_code);
                //if (dslstCls.Tables[0].Rows.Count > 0)
                //{
                //  StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
                //  StrCls_SName = dslstCls.Tables[0].Rows[0][1].ToString();
                //}

                string Prod_Map = string.Empty;
                //ListedDR lstDR = new ListedDR();
                //iReturn = lstDR.Uni_Doc_ADD(DR_Name, DR_Address1, "", "", DR_Qual, Qua_SName, DR_Spec, Spec_SName, "", "", DR_Hos_Addr, DR_Mobile, "", "", "", "", "", div_code, DR_EMail, Qua_SName, Spec_SName, DR_Lane, DR_RegNo, DR_Address3, DR_Pin, ddlterr.SelectedItem.Text.Trim(), DR_DOB, DR_DOW, ddlState.SelectedItem.Text.Trim());
                //if (iReturn > 0)
                //{

                //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');</script>");

                //}
                //DB_EReporting db_ER = new DB_EReporting();
                strQry = "select C_Doctor_Mobile from mas_common_Drs where C_Doctor_Mobile='" + DR_Mobile + "'";
                //dslstCls = ls.GetMobileno(DR_Mobile, div_code);
                dslstCls = db_ER.Exec_DataSet(strQry);
                if (dslstCls.Tables[0].Rows.Count > 0)
                {
                    mblrno = dslstCls.Tables[0].Rows[0]["C_Doctor_Mobile"].ToString();
                    // StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();

                    if (mblrno == DR_Mobile)
                    {
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Already Entered Mobile No Exists');window.location='Common_Doctor_List_FDC.aspx';</script>");
                        return;

                    }
                }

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

                        ListedDR objListedDR = new ListedDR();
                        Common_code = objListedDR.GetCommonDrCode();

                        // unique = objListedDR.GetCommonDrCode_Unique(div_code);
                        if (DR_Mobile.Trim() == "")
                        {
                            DR_Mobile = "0";
                        }
                        if (FilUpImage.HasFile)
                        {
                            //Visiting_card = FilUpImage.FileName.ToString();
                            //Visiting_card = Request.QueryString["ListedDrCode"] + Visiting_card;
                            //FilUpImage.PostedFile.SaveAs(Server.MapPath("~/Visiting_Card/") + Visiting_card);
                            DateTime dt = DateTime.Today;
                            string At = dt.ToString("yyyy-dd-MM");
                            Visiting_card = Common_code + "_" + sf_code + "_" + At + "_" + FilUpImage.FileName;

                            string path = Common_code + "_" + sf_code + "_" + DateTime.Now.ToString("yyyy-dd-MM") + "_" + FilUpImage.FileName;
                            string file = System.IO.Path.Combine(Server.MapPath("~/Visiting_Card/"), path);
                            FilUpImage.PostedFile.SaveAs(file);
                        }
                        else
                        {
                            Visiting_card = lblVis.Text;
                        }


                        command.CommandText = "insert into Mas_Common_Drs (C_Doctor_Code, C_Doctor_Name, C_Doctor_Address,C_Doctor_Cat_Code,C_Doctor_Cat_Name, " +
                              " C_Doctor_Qual_Name,C_Doctor_Spl_Name,C_Doctor_Cls_Code,C_Doctor_Cls_Name,   " +
                              " C_Doctor_Hos_Addr,C_Doctor_Mobile,C_Doctor_HQ,C_Territory_Code,C_Territory_Name,Allocated_IDs,Allocated_Id_Name,C_Created_Date,C_Active_Flag,Division_Code,Deactivate_Flag, " +
                              " Email_ID,Qual_Short_Name,Speciality_Short_Name,Drs_Landline_No,Drs_Registration_No,Drs_City,Pincode ,Ref_No,MR_HQ_Name,DOB,DOW,State,C_Visiting_Card,New_Unique,C_div_code,C_Doc_Hospital,MR_Raised_Date,MR_Raised_Name,Street_Name,City,Gender) " +
                            " VALUES('" + Common_code + "','" + DR_Name + "', " +
                            " '" + DR_Address1 + "', '" + ddlCatg.SelectedValue + "', '" + Cat_SName + "', '" + ddlQua.SelectedItem.Text.Trim() + "', " +
                            " '" + ddlspeciality.SelectedItem.Text.Trim() + "', '" + StrCls_Code.Trim() + "', '" + StrCls_SName.Trim() + "', '" + DR_Hos_Addr + "', '" + DR_Mobile + "', '" + ddlterr.SelectedItem.Text + "', " +
                            " '', '" + DR_Address3 + "', '" + sf_code + ',' + "', ''  , " +
                            "  getdate(), 2, '',0,'" + DR_EMail + "','" + Qua_SName + "','" + spec_short_name + "','','" + DR_RegNo + "', " +
                            " '" + DR_Address3 + "','" + txtPin.Text.Trim() + "','" + Common_code + "','" + div_name + "','" + DR_DOB + "','" + DR_DOW + "','" + ddlst.SelectedItem.Text + "','"+ Visiting_card + "','N','" + div_code + "','" + DR_Hospital + "',getdate(),'" + sf_name + "','" + txtstreet.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlGen.SelectedItem.Text.Trim() + "')";
                        command.ExecuteNonQuery();
                        int day1;
                        int day2;
                        int day3;
                        if (ddlDay1.SelectedItem.Text.ToString() == "---Select---")
                        {
                            day1 = 0;
                        }
                        else
                        {
                            day1 = Convert.ToInt32(ddlDay1.SelectedValue.ToString());
                        }
                        if (ddlDay2.SelectedItem.Text.ToString() == "---Select---")
                        {
                            day2 = 0;
                        }
                        else
                        {
                            day2 = Convert.ToInt32(ddlDay2.SelectedValue.ToString());
                        }
                        if (ddlDay3.SelectedItem.Text.ToString() == "---Select---")
                        {
                            day3 = 0;
                        }
                        else
                        {
                            day3 = Convert.ToInt32(ddlDay3.SelectedValue.ToString());
                        }

                        ListedDR ListedDR = new ListedDR();
                        ListerDrCode = objListedDR.GetListedDrCode_One();
                        command.CommandText = "insert into Mas_ListedDr_One (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,Hospital_Address,ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,C_Doctor_Code,Visiting_Card,ListedDr_PinCode,ListedDr_Sex,ListedDr_RegNo,ListedDr_DOB,ListedDr_DOW,City,ListedDr_Address2,ListedDr_Address3,State_Code,C_Spec_Name,C_Qua_Name,No_of_Visit,Day_1,Day_2,Day_3) " +
                         " VALUES('" + ListerDrCode + "', '" + sf_code + "', '" + DR_Name + "', '" + DR_Address1 + "','" + DR_Hospital + "','" + DR_Hos_Addr + "','" + DR_EMail + "','" + ddlQual.SelectedValue + "','','" + DR_Mobile + "', '" + ddlterr.SelectedValue + "', '" + ddlSpec.SelectedValue + "','" + ddlCatg.SelectedValue + "', '" + StrCls_Code + "',2, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + ListerDrCode + "',getdate(), '','" + ddlCatg.SelectedItem.Text.Trim() + "','" + spec_short_name.Trim() + "','" + ddlQual.SelectedItem.Text.Trim() + "','" + StrCls_SName.Trim() + "','" + Common_code + "','"+Visiting_card+"','" + txtPin.Text.Trim() + "','" + ddlGen.SelectedItem.Text + "','" + DR_RegNo + "','" + DR_DOB + "','" + DR_DOW + "','" + DR_Address3 + "','" + txtstreet.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlst.SelectedItem.Text + "','" + ddlspeciality.SelectedItem.Text.Trim() + "','" + ddlQua.SelectedItem.Text.Trim() + "','" + ddlvisit.SelectedValue + "','" + day1 + "','" + day2 + "','" + day3 + "')";

                        command.ExecuteNonQuery();

                        if(div_code == "3" || div_code == "4")
                        {
                            ListedDR Prd = new ListedDR();
                            DataSet DsPrd = new DataSet();
                            DsPrd = Prd.getListedDrTopProduct(sf_code, div_code, ListerDrCode, Common_code);

                            if (DsPrd.Tables[0].Rows.Count > 0)
                            {
                                command.CommandText = " Delete From DoctorAdd_ProductEntry where Sf_Code =  '" + sf_code + "' and ListedDrCode = '" + ListerDrCode + "' and Division_Code = '" + div_code + "' and C_Doctor_Code ='" + Common_code + "' ";

                                command.ExecuteNonQuery();
                            }

                            foreach (GridViewRow row in gvProductList.Rows)
                            {
                                // Find controls inside GridView
                                DropDownList ddlProduct = (DropDownList)row.FindControl("ddlProductList");
                                TextBox txtQty = (TextBox)row.FindControl("txtQty");
                                TextBox txtPrdRate = (TextBox)row.FindControl("txtPrdRate");
                                TextBox txtValue = (TextBox)row.FindControl("txtValue");
                                HiddenField hdnPrdCode = (HiddenField)row.FindControl("hdnPrdCode");

                                if (ddlProduct != null && txtQty != null && txtPrdRate != null && txtValue != null)
                                {
                                    string productCode = ddlProduct.SelectedValue;
                                    string productName = ddlProduct.SelectedItem.Text;
                                    string quantity = txtQty.Text;
                                    string rate = txtPrdRate.Text;
                                    string totalValue = txtValue.Text;


                                    command.CommandText = "insert into DoctorAdd_ProductEntry (Sf_Code,ListeddrCode,Division_Code,C_Doctor_Code,Created_Date,Product_Code,Product_Name,Product_Qty,Product_Rate,Total_Value,Mode) " +
                                    " VALUES( '" + sf_code + "','" + ListerDrCode + "','" + div_code + "', '" + Common_code + "',getdate(),'" + productCode + "','" + productName + "','" + quantity + "','" + rate + "', '" + totalValue + "','Add')";

                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        

                        transaction.Commit();
                        connection.Close();
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Submitted Successfully');window.location='Common_Doctor_List_FDC.aspx';</script>");


                    }

                    catch (Exception ex)
                    {

                        Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                        Console.WriteLine("Message: {0}", ex.Message);


                        // Attempt to roll back the transaction.
                        try
                        {

                            transaction.Rollback();

                        }

                        catch (Exception ex2)
                        {

                            // This catch block will handle any errors that may have occurred
                            // on the server that would cause the rollback to fail, such as
                            // a closed connection.
                            Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                            Console.WriteLine("  Message: {0}", ex2.Message);

                        }
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');</script>");

                    }
                }
            }
        }
    }

    protected void btnadddeact_Click(object sender, EventArgs e)
    {
        btnadddeact.Visible = false;
        btnAdd.Visible = false;
        pnldoc.Visible = true;
        ListedDR lst = new ListedDR();
        DataSet dsLst = new DataSet();
       // dsLst = lst.getListedDr_Spec_Area(sf_code);
        dsLst = lst.getListedDr_Spec_Area_Cat(sf_code, ddlCatg.SelectedValue);
        if (dsLst.Tables[0].Rows.Count > 0)
        {
            ddldoctor.DataTextField = "ListedDr_Name";
            ddldoctor.DataValueField = "ListedDrCode";
            ddldoctor.DataSource = dsLst;
            ddldoctor.DataBind();
        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.getListedDr(sf_code, ddldoctor.SelectedValue.Trim());
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            btnaddDeactSubmit.Visible = true;
            grdOrgDR.Visible = true;
            grdOrgDR.DataSource = dsListedDR;
            grdOrgDR.DataBind();

        }
    }
    protected void btnaddDeactSubmit_Click(object sender, EventArgs e)
    {
        DataSet dsSpec = new DataSet();
        string spec_short_name = string.Empty;
        string DR_Name = txtName.Text.Trim();

        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;

        string DR_Qual = ddlQual.SelectedValue;
        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
        string DR_Spec = ddlSpec.SelectedValue;
        string DR_Cat = ddlCatg.SelectedValue;
        //string DR_RegNo = txtRegNo.Text.Trim();
        string DR_Address1 = txtAddress1.Text.Replace("'", "");
        string DR_Address3 = string.Empty;

        string DR_Mobile = txtMobile.Text.Trim();
        string Cat_SName = ddlCatg.SelectedItem.Text;
        string Spec_SName = ddlSpec.SelectedItem.Text;
        string Qua_SName = ddlQual.SelectedItem.Text;
        string DR_Hospital = txtHospital.Text.Replace("'", "");
        string DR_Hos_Addr = txtHosAddress.Text.Replace("'", "");
        string DR_MR_Terr = ddlterr.SelectedValue;
        if (ddlarea.SelectedItem.Text.Trim() == "---Select---")
        {
            DR_Address3 = ddlterr.SelectedItem.Text.Trim();
        }
        else
        {
            DR_Address3 = ddlarea.SelectedItem.Text.Trim();
        }
        string DR_EMail = txtMail.Text.Trim();
        string DR_RegNo = txtRegNo.Text.Trim();

        int iReturn = -1;

        int Common_code;
        int ListerDrCode;
        int unique;
        string StrCls_Code = string.Empty;
        string StrCls_SName = string.Empty;
        Doctor dc = new Doctor();
        dsSpec = dc.getDocSpe(div_code, ddlSpec.SelectedValue);
        if (dsSpec.Tables[0].Rows.Count > 0)
        {
            spec_short_name = dsSpec.Tables[0].Rows[0]["Doc_Special_SName"].ToString();
        }

        ListedDR ls = new ListedDR();
        dslstCls = ls.GetClass_Code("Nil", div_code);
        if (dslstCls.Tables[0].Rows.Count > 0)
        {
            StrCls_Code = dslstCls.Tables[0].Rows[0]["Doc_ClsCode"].ToString();
            StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();
        }
        //ListedDR lstDR = new ListedDR();
        //dslstCls = lstDR.GetClass_Unique(div_code);
        //if (dslstCls.Tables[0].Rows.Count > 0)
        //{
        //  StrCls_Code = dslstCls.Tables[0].Rows[0][0].ToString();
        //  StrCls_SName = dslstCls.Tables[0].Rows[0][1].ToString();
        //}

        string Prod_Map = string.Empty;
        //ListedDR lstDR = new ListedDR();
        //iReturn = lstDR.Uni_Doc_ADD(DR_Name, DR_Address1, "", "", DR_Qual, Qua_SName, DR_Spec, Spec_SName, "", "", DR_Hos_Addr, DR_Mobile, "", "", "", "", "", div_code, DR_EMail, Qua_SName, Spec_SName, DR_Lane, DR_RegNo, DR_Address3, DR_Pin, ddlterr.SelectedItem.Text.Trim(), DR_DOB, DR_DOW, ddlState.SelectedItem.Text.Trim());
        //if (iReturn > 0)
        //{

        //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully');</script>");

        //}
        //dslstCls = ls.GetMobileno(DR_Mobile, div_code);

        
        strQry = "select C_Doctor_Mobile from mas_common_Drs where C_Doctor_Mobile='" + DR_Mobile + "'";
        //dslstCls = ls.GetMobileno(DR_Mobile, div_code);
        dslstCls = db_ER.Exec_DataSet(strQry);
        if (dslstCls.Tables[0].Rows.Count > 0)
        {
            mblrno = dslstCls.Tables[0].Rows[0]["C_Doctor_Mobile"].ToString();
            // StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();

            if (mblrno == DR_Mobile)
            {
                ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Already Entered Mobile No Exists');window.location='Common_Doctor_List_FDC.aspx';</script>");
                return;

            }
        }


        //SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        //con.Open();
        //SqlCommand cmd = new SqlCommand("SELECT No_Of_Drs FROM Mas_Doc_Category_Allocation_Restrict where Division_code='" + div_code+ "' and Cat_Code='"+ddlCatg.SelectedValue+"' and Active_flag=0", con);
        //SqlDataAdapter da = new SqlDataAdapter(cmd);
        //DataSet ds = new DataSet();
        //da.Fill(ds);
        //con.Close();
        //ListedDR lst = new ListedDR();
        //DataSet dsListDr_Count = new DataSet();
        //dsListDr_Count = lst.getListedDrforCat(sf_code,ddlCatg.SelectedValue);
        //if (ds.Tables[0].Rows.Count > 0)
        //{
        ListedDR lstDr = new ListedDR();
        DataSet dsDr_Count = new DataSet();
        //dsDr_Count = lstDr.getTotalListedDrCount(sf_code, div_code);
        dsDr_Count = lstDr.getTotalListedDrCount_AddDeact(sf_code, div_code, ddldoctor.SelectedValue.Trim());

        if (dsDr_Count.Tables[0].Rows.Count >= 200)
        {
            

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('NOT POSSIBLE TO ADD MORE THAN 200 Doctors');", true);

             
        }
        else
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

                        ListedDR objListedDR = new ListedDR();
                        Common_code = objListedDR.GetCommonDrCode();

                        // unique = objListedDR.GetCommonDrCode_Unique(div_code);
                        if (DR_Mobile.Trim() == "")
                        {
                            DR_Mobile = "0";
                        }
                if (FilUpImage.HasFile)
                {
                    //Visiting_card = FilUpImage.FileName.ToString();
                    //Visiting_card = Request.QueryString["ListedDrCode"] + Visiting_card;
                    //FilUpImage.PostedFile.SaveAs(Server.MapPath("~/Visiting_Card/") + Visiting_card);
                    DateTime dt = DateTime.Today;
                    string At = dt.ToString("yyyy-dd-MM");
                    Visiting_card = Common_code + "_" + sf_code + "_" + At + "_" + FilUpImage.FileName;

                    string path = Common_code + "_" + sf_code + "_" + DateTime.Now.ToString("yyyy-dd-MM") + "_" + FilUpImage.FileName;
                    string file = System.IO.Path.Combine(Server.MapPath("~/Visiting_Card/"), path);
                    FilUpImage.PostedFile.SaveAs(file);
                }
                else
                {
                    Visiting_card = lblVis.Text;
                }
                command.CommandText = "insert into Mas_Common_Drs (C_Doctor_Code, C_Doctor_Name, C_Doctor_Address,C_Doctor_Cat_Code,C_Doctor_Cat_Name, " +
                              " C_Doctor_Qual_Name,C_Doctor_Spl_Name,C_Doctor_Cls_Code,C_Doctor_Cls_Name,   " +
                              " C_Doctor_Hos_Addr,C_Doctor_Mobile,C_Doctor_HQ,C_Territory_Code,C_Territory_Name,Allocated_IDs,Allocated_Id_Name,C_Created_Date,C_Active_Flag,Division_Code,Deactivate_Flag, " +
                              " Email_ID,Qual_Short_Name,Speciality_Short_Name,Drs_Landline_No,Drs_Registration_No,Drs_City,Pincode ,Ref_No,MR_HQ_Name,DOB,DOW,State,C_Visiting_Card,New_Unique,C_div_code,C_Doc_Hospital,MR_Raised_Date,MR_Raised_Name,Street_Name,City,Gender) " +
                            " VALUES('" + Common_code + "','" + DR_Name + "', " +
                            " '" + DR_Address1 + "', '" + ddlCatg.SelectedValue + "', '" + Cat_SName + "', '" + ddlQua.SelectedItem.Text.Trim() + "', " +
                            " '" + ddlspeciality.SelectedItem.Text.Trim() + "', '" + StrCls_Code.Trim() + "', '" + StrCls_SName.Trim() + "', '" + DR_Hos_Addr + "', '" + DR_Mobile + "', '" + ddlterr.SelectedItem.Text + "', " +
                            " '', '" + DR_Address3 + "', '" + sf_code + ',' + "', ''  , " +
                            "  getdate(), 2, '',0,'" + DR_EMail + "','" + Qua_SName + "','" + spec_short_name + "','','" + DR_RegNo + "', " +
                            " '" + DR_Address3 + "','" + txtPin.Text.Trim() + "','" + Common_code + "','" + div_name + "','" + DR_DOB + "','" + DR_DOW + "','" + ddlst.SelectedItem.Text + "','"+Visiting_card+"','N','" + div_code + "','" + DR_Hospital + "',getdate(),'" + sf_name + "','" + txtstreet.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlGen.SelectedItem.Text.Trim() + "')";
                        command.ExecuteNonQuery();
                        int day1;
                        int day2;
                        int day3;
                        if (ddlDay1.SelectedItem.Text.ToString() == "---Select---")
                        {
                            day1 = 0;
                        }
                        else
                        {
                            day1 = Convert.ToInt32(ddlDay1.SelectedValue.ToString());
                        }
                        if (ddlDay2.SelectedItem.Text.ToString() == "---Select---")
                        {
                            day2 = 0;
                        }
                        else
                        {
                            day2 = Convert.ToInt32(ddlDay2.SelectedValue.ToString());
                        }
                        if (ddlDay3.SelectedItem.Text.ToString() == "---Select---")
                        {
                            day3 = 0;
                        }
                        else
                        {
                            day3 = Convert.ToInt32(ddlDay3.SelectedValue.ToString());
                        }
                        ListedDR lstDR = new ListedDR();
                        int slvno = lstDR.AddVsDeActivate(ddldoctor.SelectedValue);
                        ListedDR ListedDR = new ListedDR();
                        ListerDrCode = objListedDR.GetListedDrCode_One();
                        command.CommandText = "insert into Mas_ListedDr_One (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,Hospital_Address,ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,C_Doctor_Code,Visiting_Card,ListedDr_PinCode,ListedDr_Sex,ListedDr_RegNo,ListedDr_DOB,ListedDr_DOW,City,ListedDr_Address2,ListedDr_Address3,State_Code,C_Spec_Name,C_Qua_Name,No_of_Visit,Day_1,Day_2,Day_3) " +
                         " VALUES('" + ListerDrCode + "', '" + sf_code + "', '" + DR_Name + "', '" + DR_Address1 + "','" + DR_Hospital + "','" + DR_Hos_Addr + "','" + DR_EMail + "','" + ddlQual.SelectedValue + "','','" + DR_Mobile + "', '" + ddlterr.SelectedValue + "', '" + ddlSpec.SelectedValue + "','" + ddlCatg.SelectedValue + "', '" + StrCls_Code + "',2, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + slvno + "',getdate(), '','" + ddlCatg.SelectedItem.Text.Trim() + "','" + spec_short_name.Trim() + "','" + ddlQual.SelectedItem.Text.Trim() + "','" + StrCls_SName.Trim() + "','" + Common_code + "','"+Visiting_card+"','" + txtPin.Text.Trim() + "','" + ddlGen.SelectedItem.Text + "','" + DR_RegNo + "','" + DR_DOB + "','" + DR_DOW + "','" + DR_Address3 + "','" + txtstreet.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlst.SelectedItem.Text + "','" + ddlspeciality.SelectedItem.Text.Trim() + "','" + ddlQua.SelectedItem.Text.Trim() + "','" + ddlvisit.SelectedValue + "','" + day1 + "','" + day2 + "','" + day3 + "')";


                        command.ExecuteNonQuery();

                        command.CommandText = "UPDATE Mas_ListedDr " +
                                     " SET listeddr_active_flag = 3  " +

                                     " WHERE listeddrcode = '" + ddldoctor.SelectedValue + "' ";
                        command.ExecuteNonQuery();

                         if(div_code == "3" || div_code == "4")
                         {
                             ListedDR Prd = new ListedDR();
                             DataSet DsPrd = new DataSet();
                             DsPrd = Prd.getListedDrTopProduct(sf_code, div_code, ListerDrCode, Common_code);
                        
                             if (DsPrd.Tables[0].Rows.Count > 0)
                             {
                                 command.CommandText = " Delete From DoctorAdd_ProductEntry where Sf_Code =  '" + sf_code + "' and ListedDrCode = '" + ListerDrCode + "' and Division_Code = '" + div_code + "' and C_Doctor_Code ='" + Common_code + "' ";
                        
                                 command.ExecuteNonQuery();
                             }
                        
                             foreach (GridViewRow row in gvProductList.Rows)
                             {
                                 // Find controls inside GridView
                                 DropDownList ddlProduct = (DropDownList)row.FindControl("ddlProductList");
                                 TextBox txtQty = (TextBox)row.FindControl("txtQty");
                                 TextBox txtPrdRate = (TextBox)row.FindControl("txtPrdRate");
                                 TextBox txtValue = (TextBox)row.FindControl("txtValue");
                                 HiddenField hdnPrdCode = (HiddenField)row.FindControl("hdnPrdCode");
                        
                                 if (ddlProduct != null && txtQty != null && txtPrdRate != null && txtValue != null)
                                 {
                                     string productCode = ddlProduct.SelectedValue;
                                     string productName = ddlProduct.SelectedItem.Text;
                                     string quantity = txtQty.Text;
                                     string rate = txtPrdRate.Text;
                                     string totalValue = txtValue.Text;
                        
                        
                                     command.CommandText = "insert into DoctorAdd_ProductEntry (Sf_Code,ListeddrCode,Division_Code,C_Doctor_Code,Created_Date,Product_Code,Product_Name,Product_Qty,Product_Rate,Total_Value,Mode) " +
                                     " VALUES( '" + sf_code + "','" + ListerDrCode + "','" + div_code + "', '" + Common_code + "',getdate(),'" + productCode + "','" + productName + "','" + quantity + "','" + rate + "', '" + totalValue + "','Add')";
                        
                                     command.ExecuteNonQuery();
                                 }
                             }
                         }
                                
                        transaction.Commit();
                        connection.Close();
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Submitted Successfully');window.location='Common_Doctor_List_FDC.aspx';</script>");


                    }

                    catch (Exception ex)
                    {

                        Console.WriteLine("Commit Exception Type: {0}", ex.GetType());

                        Console.WriteLine("Message: {0}", ex.Message);


                        // Attempt to roll back the transaction.
                        try
                        {

                            transaction.Rollback();

                        }

                        catch (Exception ex2)
                        {

                            // This catch block will handle any errors that may have occurred
                            // on the server that would cause the rollback to fail, such as
                            // a closed connection.
                            Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());

                            Console.WriteLine("  Message: {0}", ex2.Message);

                        }
                        ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Error Exists!');</script>");

                    }
                }
        }
        //}

    }
    //protected void btnRef_Click(object sender, EventArgs e)
    //{
    //    Ref_No();
    //else
    //{
    //    ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Enter Ref No.');</script>");
    //}

    // }

    //private void Ref_No()
    //{

    //    if (txtRef.Text.Trim() != "")
    //    {
    //        txtDoctor.Text = "DoctorName";
    //        txtHsptl.Text = "HospitalName";
    //        cboCountry.Text = "AreaName";
    //        txtMob.Text = "Mobile";
    //        grdDoctor.Visible = false;
    //        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
    //        con.Open();
    //        SqlCommand cmd = new SqlCommand(" SELECT C_Doctor_Code,C_Doctor_Name,C_Doctor_Address,C_Doctor_Hos_Addr,C_Doctor_Mobile,C_Doctor_Qual_Code, " +
    //                     " C_Doctor_Qual_Name,C_Doctor_Cls_Code,C_Doctor_Cls_Name,C_Doctor_Spl_Code,C_Doctor_Spl_Name, " +
    //                     " C_Doctor_Cat_Code,C_Doctor_Cat_Name,C_Created_Date,C_Approved_Date,Allocated_IDs,Allocated_Id_Name, " +
    //                     " C_Territory_Code,C_Territory_Name,C_Active_Flag,Division_Code,C_Doctor_HQ,Drs_City,Drs_Registration_No,Pincode,MR_HQ_Name,Unique_No,Qual_Short_Name,Speciality_Short_Name,C_Doc_Hospital " +

    //                     " from Mas_Common_Drs where C_Doctor_Name !='' and  Allocated_IDs Not like '%" + sf_code + "%' and Unique_No='" + txtRef.Text.Trim() + "' and C_div_code='"+div_code+"'", con);
    //        SqlDataAdapter da = new SqlDataAdapter(cmd);
    //        DataSet ds = new DataSet();
    //        da.Fill(ds);
    //        con.Close();
    //        if (ds.Tables[0].Rows.Count > 0)
    //        {
    //            grdDoctor.Visible = true;
    //            grdDoctor.DataSource = ds;
    //            grdDoctor.DataBind();
    //        }
    //        else
    //        {
    //            grdDoctor.Visible = true;
    //            grdDoctor.DataSource = ds;
    //            grdDoctor.DataBind();
    //        }
    //    }
    //}
}
