using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.IO;
using System.Data.SqlClient;
using DBase_EReport;
public partial class MasterFiles_Common_Doctors_Unique_Dr_View_admin : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    DataSet dsListedDR = null;
    DataSet dsSalesForce = null;
    DataSet dsadm = null;
    DataSet dsPro1 = new DataSet();
    DataSet dsPro2 = new DataSet();
    DataSet dsPro3 = new DataSet();
    DataSet dsPro4 = new DataSet();
    DataSet dsPro5 = new DataSet();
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
    string MrCode = string.Empty;
    int request_doctor;
    string Listeddrcode = string.Empty;
    string Common_DR_Code = string.Empty;
    string typedr = string.Empty;
    string Product_Map = string.Empty;
    DataSet dsProd = new DataSet();
    DataSet dsSpec = new DataSet();
    string sf_name = string.Empty;
    string Spec_SName = string.Empty;
    string mode = string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        sf_type = Session["sf_type"].ToString();
        sf_code = Session["sf_code"].ToString();
        sf_name = Session["sf_name"].ToString();
        MrCode = Request.QueryString["mrcode"].ToString();
        MrCode = Request.QueryString["mrcode"].ToString();
        request_doctor = Convert.ToInt32(Request.QueryString["C_Doctor_Code"]);
        Listeddrcode = Request.QueryString["ListedDrCode"];
        typedr = Request.QueryString["type"].ToString();
        mode = Request.QueryString["mode"].ToString();
        if (sf_type == "3")
        {
            div_code = Session["div_code"].ToString();
        }
        else
        {
            div_code = Session["div_code"].ToString();
        }

        if (div_code.Contains(','))
        {
            div_code = div_code.Remove(div_code.Length - 1);
        }

        if (!Page.IsPostBack)
        {
            FillQualification();
            //FillState();
            FillSpeciality();
            FillTerritory();
            FillCategory();
            FillArea();
            Call_Date();

            FillDoc();
            if(div_code == "3" || div_code == "4")
            {
                gridvalue();
            }
            FindSalesForce(txtName.Text, ddlarea.SelectedItem.Text.Trim(), txtMobile.Text, ddlGen.SelectedItem.Text.Trim(), ddlSpec.SelectedItem.Text.Trim(), ddlQual.SelectedItem.Text.Trim());
            
        }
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

        dsCom = dp.getStateProductRate(ddlPrd.SelectedValue, div_code, sf_code);

        if (dsCom.Tables[0].Rows.Count > 0)
        {
            txtRate.Text = dsCom.Tables[0].Rows[0]["Distributor_Price"].ToString();
        }
        else
        {
            txtRate.Text = "0";
        }

    }
    protected void gridvalue()
    {
        //dvProduct.Visible = true;

        Product objProduct = new Product();
        DataSet dsProducts = null;
        if (sf_code.Contains("MGR") || sf_code.Contains("admin"))
        {
            sf_code = MrCode;
        }
        dsProducts = objProduct.getDoctorProductEntry(sf_code, div_code, Request.QueryString["C_Doctor_Code"].ToString());

        if (dsProducts.Tables[0].Rows.Count > 0)
        {
            gvProductList.EnableViewState = true;
            gvProductList.DataSource = dsProducts;
            gvProductList.DataBind();

            #region Variable
            DropDownList Product;
            //HiddenField hdnCompName;
            //DropDownList CompPName;
            TextBox CPRate;
            TextBox CPQty;
            TextBox CPValue;
            #endregion

            int count = dsProducts.Tables[0].Rows.Count;

            foreach (GridViewRow gridrow in gvProductList.Rows)
            {
                #region Variables
                Product = (DropDownList)gridrow.FindControl("ddlProductList");
                //  hdnCompName = (HiddenField)gridrow.FindControl("hdnCompName");
                //CompPName = (DropDownList)gridrow.FindControl("ddlCompPName");
                CPRate = (TextBox)gridrow.FindControl("txtPrdRate");
                CPQty = (TextBox)gridrow.FindControl("txtQty");
                CPValue = (TextBox)gridrow.FindControl("txtValue");
                #endregion

                if (gridrow.RowIndex < count)
                {


                    Product.SelectedValue = dsProducts.Tables[0].Rows[gridrow.RowIndex]["Product_Code"].ToString();
                    CPQty.Text = dsProducts.Tables[0].Rows[gridrow.RowIndex]["Product_Qty"].ToString();
                    CPRate.Text = dsProducts.Tables[0].Rows[gridrow.RowIndex]["Product_Rate"].ToString();
                    CPValue.Text = dsProducts.Tables[0].Rows[gridrow.RowIndex]["Total_Value"].ToString();
                }
                if (mode == "Existing" || mode == "Existing (Add/Deactivate)" || mode == "New")
                {

                    Product.Enabled = false;
                    CPQty.Enabled = false;
                    CPRate.Enabled = false;
                    CPValue.Enabled = false;

                }
            }

        }
        else
        {
            dsProducts = objProduct.getEmptyProduct();
            gvProductList.DataSource = dsProducts;
            gvProductList.DataBind();


            if (mode == "Existing" || mode == "Existing (Add/Deactivate)" || mode == "New")
            {
                foreach (GridViewRow gridrow in gvProductList.Rows)
                {
                    DropDownList Product;
                    //HiddenField hdnCompName;
                    //DropDownList CompPName;
                    TextBox CPRate;
                    TextBox CPQty;
                    TextBox CPValue;
                    Product = (DropDownList)gridrow.FindControl("ddlProductList");
                    //  hdnCompName = (HiddenField)gridrow.FindControl("hdnCompName");
                    //CompPName = (DropDownList)gridrow.FindControl("ddlCompPName");
                    CPRate = (TextBox)gridrow.FindControl("txtPrdRate");
                    CPQty = (TextBox)gridrow.FindControl("txtQty");
                    CPValue = (TextBox)gridrow.FindControl("txtValue");

                    Product.Enabled = false;
                    CPQty.Enabled = false;
                    CPRate.Enabled = false;
                    CPValue.Enabled = false;

                }
            }
        }

    }
    private void FindSalesForce(string Doc_Name, string areaName, string mob, string gender, string Spec, string Qua)
    {


        string sFind = string.Empty;
        string sFind1 = string.Empty;

        //  sFind = "  (C_Doctor_Name like '%" + Doc_Name + "%' and C_Doctor_Cat_Name like '% " + Cat + "%' and C_Doctor_HQ like '% " + Hq + "%' and C_Doctor_Qual_Name like '% " + Qual + "%' ) AND Division_Code in ('" + div_code + "') ";


        if (!string.IsNullOrWhiteSpace(Doc_Name))
        {
            sFind += " and ([C_Doctor_Name] like '%" + Doc_Name.Trim() + "%')";
        }


        //if (!string.IsNullOrWhiteSpace(Qual))
        //{
        //    sFind += " and ([C_Doctor_Qual_Name] like '%" + Qual.Trim() + "%')";
        //}
        //if (!string.IsNullOrWhiteSpace(Spec))
        //{
        //    sFind += " and ([C_Doctor_Spl_Name] like '%" + Spec.Trim() + "%')";
        //}
        //if (!string.IsNullOrWhiteSpace(gender))
        //{
        //    sFind += " and ([State] like '%" + gender.Trim() + "%')";
        //}

        //if (!string.IsNullOrWhiteSpace(areaName))
        //{
        //    sFind += " and ([Drs_City] like '%" + areaName.Trim() + "%')";
        //}
        if (!string.IsNullOrWhiteSpace(mob))
        {
            sFind += " and ([C_Doctor_Mobile] like '%" + mob.Trim() + "%')";
        }


        if (sFind != "")
        {

            ListedDR sf = new ListedDR();
            dsSalesForce = sf.FindCommonDr_ALL_new(sFind, sf_code);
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
        dsTerritory = terr.getTerritory_Transfer(MrCode);
        if (dsTerritory.Tables[0].Rows.Count > 0)
        {
            ddlterr.DataTextField = "Territory_Name";
            ddlterr.DataValueField = "Territory_Code";
            ddlterr.DataSource = dsTerritory;
            ddlterr.DataBind();
        }
    }
    //private void FillState()
    //{
    //    ListedDR lst = new ListedDR();
    //    string divcode = Convert.ToString(lst.Div_Code(MrCode));
    //    Division dv = new Division();
    //    dsDivision = dv.getStatePerDivision(divcode);
    //    if (dsDivision.Tables[0].Rows.Count > 0)
    //    {
    //        int i = 0;
    //        state_cd = string.Empty;
    //        sState = dsDivision.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
    //        statecd = sState.Split(',');
    //        foreach (string st_cd in statecd)
    //        {
    //            if (i == 0)
    //            {
    //                state_cd = state_cd + st_cd;
    //            }
    //            else
    //            {
    //                if (st_cd.Trim().Length > 0)
    //                {
    //                    state_cd = state_cd + "," + st_cd;
    //                }
    //            }
    //            i++;
    //        }

    //        State st = new State();
    //        dsListedDR = st.getState(state_cd);
    //        ddlState.DataTextField = "statename";
    //        ddlState.DataValueField = "state_code";
    //        ddlState.DataSource = dsListedDR;
    //        ddlState.DataBind();
    //    }
    //}
    private void FillSpeciality()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(MrCode);
        ddlSpec.DataTextField = "Doc_Special_SName";
        ddlSpec.DataValueField = "Doc_Special_Code";
        ddlSpec.DataSource = dsListedDR;
        ddlSpec.DataBind();
    }

    private void FillQualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification(MrCode);
        ddlQual.DataTextField = "Doc_QuaName";
        ddlQual.DataValueField = "Doc_QuaCode";
        ddlQual.DataSource = dsListedDR;
        ddlQual.DataBind();
    }
    private void FillDoc()
    {

        ListedDR lst2 = new ListedDR();
        if (sf_code.Contains("MGR"))
        {
            dsListedDR = lst2.getNew_dr_mgr_View(MrCode, div_code, Listeddrcode);
        }
        else if (sf_code.Contains("admin"))
        {
            dsListedDR = lst2.getNew_dr_admin_View(MrCode, div_code, Listeddrcode);
        }
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            //  Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
            txtName.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Name"].ToString();
            txtAddress1.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address1"].ToString();
            txtHosAddress.Text = dsListedDR.Tables[0].Rows[0]["Hospital_Address"].ToString();
            txtHospital.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Hospital"].ToString();
            txtMobile.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Mobile"].ToString();
            ddlQual.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_QuaCode"].ToString();
            ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_QuaName"].ToString();


            ddlGen.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Sex"].ToString();
            ddlCatg.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
           // ddlCatg.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Name"].ToString();
            ddlvisit.SelectedValue = dsListedDR.Tables[0].Rows[0]["No_of_Visit"].ToString();
            ddlDay1.SelectedValue = dsListedDR.Tables[0].Rows[0]["Day_1"].ToString();
            ddlDay2.SelectedValue = dsListedDR.Tables[0].Rows[0]["Day_2"].ToString();
            ddlDay3.SelectedValue = dsListedDR.Tables[0].Rows[0]["Day_3"].ToString();
            ddlterr.SelectedValue = dsListedDR.Tables[0].Rows[0]["territory_code"].ToString();
            ddlterr.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["territory_Name"].ToString();

            //   ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();

            ddlSpec.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Special_Code"].ToString();
           ddlSpec.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Special_Name"].ToString();

            ddlspeciality.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["C_Spec_Name"].ToString();

            ddlQua.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["C_Qua_Name"].ToString();
            //Doctor dc = new Doctor();
            //dsSpec = dc.getDocSpe(div_code, ddlSpec.SelectedValue);
            //if (dsSpec.Tables[0].Rows.Count > 0)
            //{
            //    Spec_SName = dsSpec.Tables[0].Rows[0]["Doc_Special_Name"].ToString();
            //}
            //ddlSpec.SelectedItem.Text = Spec_SName.Trim();

            ddlarea.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
            ddlst.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["State_Code"].ToString();
            //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
            //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
            //  lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
            txtMail.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Email"].ToString();
            txtstreet.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address2"].ToString();
            txtcity.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address3"].ToString();
            txtPin.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_PinCode"].ToString();
            txtRegNo.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_RegNo"].ToString();
            GetDOB();
            GetDOW();
            BindVisiting();
            //if (typedr == "1")
            //{
            //    txtName.Enabled = false;
            //    txtpin.Enabled = false;
            //    txtRegNo.Enabled = false;
            //    txtAddress1.Enabled = false;
            //    txtHosAddress.Enabled = false;
            //    txtHospital.Enabled = false;
            //    txtland.Enabled = false;
            //    txtMobile.Enabled = false;
            //    txtMail.Enabled = false;
            //    lblState.Enabled = false;
            //    lblCity.Enabled = false;
            //    ddlDobMonth.Enabled = false;
            //    ddlDobYear.Enabled = false;
            //    ddlDobDate.Enabled = false;
            //    ddlDowDate.Enabled = false;
            //    ddlDowMonth.Enabled = false;
            //    ddlDowYear.Enabled = false;


            //    FilUpImage.Enabled = false;
            //    ddlterr.Enabled = false;
            //    ddlQual.Enabled = false;
            //    ddlSpec.Enabled = false;
            //    ddlCatg.Enabled = false;
            //    ddlCls.Enabled = false;
            //    ddlProd1.Enabled = false;
            //    ddlProd2.Enabled = false;
            //    ddlProd3.Enabled = false;
            //    ddlProd4.Enabled = false;
            //    ddlProd5.Enabled = false;
            //}
        }
    }

    private void GetDOB()
    {
        ListedDR lst = new ListedDR();
        if (sf_code.Contains("MGR"))
        {
            dsListedDR = lst.ViewListedDr_New_Mgr(Listeddrcode, div_code);
        }
        else
        {
            dsListedDR = lst.ViewListedDr_New(Listeddrcode, div_code);
        }
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            string strDate = dsListedDR.Tables[0].Rows[0]["ListedDr_DOB"].ToString();
            if (strDate != "")
            {
                for (int i = 0; i < ddlDobDate.Items.Count; i++)
                {
                    if (ddlDobDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                    {
                        ddlDobDate.SelectedValue = i.ToString();
                    }
                }


                for (int i = 0; i < ddlDobMonth.Items.Count; i++)
                {
                    if (ddlDobMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                    {
                        ddlDobMonth.SelectedValue = i.ToString();
                    }
                }


                for (int i = 0; i < ddlDobYear.Items.Count; i++)
                {
                    if (ddlDobYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                    {
                        ddlDobYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                    }
                }
            }
            if (strDate == "01 Jan 1900")
            {
                ddlDobDate.SelectedValue = "01";
                ddlDobMonth.SelectedValue = "01";
            }
        }

    }
    private void BindVisiting()
    {

        request_doctor = Convert.ToInt32(Request.QueryString["C_Doctor_Code"]);
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("select  '~/Visiting_Card/'+Visiting_Card as Visiting_Card from mas_listeddr_One where Division_Code = '" + div_code + "' and C_Doctor_Code='" + request_doctor + "'", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);


        con.Close();
        if (ds.Tables[0].Rows[0][0].ToString() != "" || ds.Tables[0].Rows[0][0].ToString() != "NULL")
        {

            string vis = ds.Tables[0].Rows[0][0].ToString();
            if (vis != "~/Visiting_Card/")
            {
                //this.imgVisFile.ImageUrl = "~/Visiting_Card/" + ds.Tables[0].Rows[0][0].ToString();
                dtvis.DataSource = ds;
                dtvis.DataBind();
            }
            else
            {

            }
        }
        else
        {

            dtvis.Visible = false;
            dtvis.DataSource = null;
            dtvis.DataBind();

        }

    }

    private void GetDOW()
    {
        ListedDR lst = new ListedDR();

        if (sf_code.Contains("MGR"))
        {
            dsListedDR = lst.ViewListedDr_New_Mgr(Listeddrcode, div_code);
        }
        else
        {
            dsListedDR = lst.ViewListedDr_New(Listeddrcode, div_code);
        }

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            string strDate = dsListedDR.Tables[0].Rows[0]["ListedDr_DOW"].ToString();
            if (strDate != "")
            {
                for (int i = 0; i < ddlDowDate.Items.Count; i++)
                {
                    if (ddlDowDate.Items[i].Text == strDate.ToString().Substring(0, 2))
                    {
                        ddlDowDate.SelectedValue = i.ToString(); ;
                    }

                }

                for (int i = 0; i < ddlDowMonth.Items.Count; i++)
                {
                    if (ddlDowMonth.Items[i].Text == strDate.ToString().Substring(3, 3))
                    {
                        ddlDowMonth.SelectedValue = i.ToString();
                    }
                }

                for (int i = 0; i < ddlDowYear.Items.Count; i++)
                {
                    if (ddlDowYear.Items[i].Value == strDate.ToString().Substring(6, 5).Trim())
                    {
                        ddlDowYear.SelectedValue = strDate.ToString().Substring(6, 5).Trim();
                    }
                }
            }

            if (strDate == "01 Jan 1900")
            {
                ddlDowDate.SelectedValue = "01";
                ddlDowMonth.SelectedValue = "01";
            }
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
    protected void btnApprove_Click(object sender, EventArgs e)
    {


        string DR_Mobile = txtMobile.Text.Trim();
        if (DR_Mobile.Trim() == "")
        {
            DR_Mobile = "0";
        }
        string DR_Addr = txtAddress1.Text.Replace("'", "");
        string DR_Hospital = txtHospital.Text.Replace("'", "");
        string DR_Hos_Addr = txtHosAddress.Text.Replace("'", "");
        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;
        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT No_Of_Drs FROM Mas_Doc_Category_Allocation_Restrict where Division_code='" + div_code + "' and Cat_Code='" + ddlCatg.SelectedValue + "' and Active_flag=0", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        con.Close();
        ListedDR lst2 = new ListedDR();
        DataSet dsListDr_Count = new DataSet();
        dsListDr_Count = lst2.getListedDrforCat(sf_code, ddlCatg.SelectedValue);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows.Count) >= Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()))
            {
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('NOT POSSIBLE TO ADD MORE THAN " + ds.Tables[0].Rows[0][0].ToString() + " Listed Doctors in " + ddlCatg.SelectedItem.Text.Trim() + " Category');", true);

                }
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
                        int iReturn = -1;
                        int ListerDrCodeNew;
                        ListedDR LstDoc = new ListedDR();
                        Product pro = new Product();
                        //  int iRet = LstDoc.Final_App_FDC_New(MrCode, Listeddrcode, 0, 5, "", "", Request.QueryString["C_Doctor_Code"]);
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
                        if (sf_code.Contains("MGR"))
                        {



                            //command.CommandText = " update Mas_ListedDr_One " +
                            //                   " set ListedDr_Name='" + txtName.Text + "',Territory_Code='" + ddlterr.SelectedValue + "'," +
                            //                   " Doc_Cat_Code='" + ddlCatg.SelectedValue + "', Doc_Special_Code='" + ddlSpec.SelectedValue + "', Doc_QuaCode='" + ddlQual.SelectedValue + "', " +
                            //                   " Doc_Cat_ShortName = '" + ddlCatg.SelectedItem.Text.Trim() + "', Doc_Spec_ShortName = '" + ddlSpec.SelectedItem.Text.Trim() + "',  Doc_Qua_Name = '" + ddlQual.SelectedItem.Text.Trim() + "', " +
                            //                   " ListedDr_PinCode='" + txtPin.Text.Trim() + "',ListedDr_RegNo='',ListedDr_DOB='" + DR_DOB + "',ListedDr_DOW='" + DR_DOW + "', " +
                            //                   " City='" + ddlarea.SelectedItem.Text.Trim() + "',ListedDr_Phone='',ListedDr_Mobile='" + txtMobile.Text + "'," +
                            //                   " ListedDr_Address1='" + DR_Addr + "',ListedDr_Hospital='" + DR_Hospital + "',Hospital_Address='" + DR_Hos_Addr + "', " +
                            //                   " ListedDr_Email ='" + txtMail.Text.Trim() + "',Visiting_Card='" + Visiting_card + "',ListedDr_Active_Flag=5,ListedDr_Address2='" + txtstreet.Text.Trim() + "',ListedDr_Address3='" + txtcity.Text.Trim() + "',State_code='" + ddlst.SelectedItem.Text.Trim() + "',No_of_visit='" + ddlvisit.SelectedValue + "',Day_1='" + day1 + "',Day_2='" + day2 + "',Day_3='" + day3 + "' " +
                            //                   " where ListedDrCode='" + Listeddrcode + "' and sf_code='" + MrCode + "' ";

                            //Removed Visiting Card Updation
                            command.CommandText = " update Mas_ListedDr_One " +
                   " set ListedDr_Name='" + txtName.Text + "',Territory_Code='" + ddlterr.SelectedValue + "'," +
                   " Doc_Cat_Code='" + ddlCatg.SelectedValue + "', Doc_Special_Code='" + ddlSpec.SelectedValue + "', Doc_QuaCode='" + ddlQual.SelectedValue + "', " +
                   " Doc_Cat_ShortName = '" + ddlCatg.SelectedItem.Text.Trim() + "', Doc_Spec_ShortName = '" + ddlSpec.SelectedItem.Text.Trim() + "',  Doc_Qua_Name = '" + ddlQual.SelectedItem.Text.Trim() + "', " +
                   " ListedDr_PinCode='" + txtPin.Text.Trim() + "',ListedDr_RegNo='" + txtRegNo.Text.Trim() + "',ListedDr_DOB='" + DR_DOB + "',ListedDr_DOW='" + DR_DOW + "', " +
                   " City='" + ddlarea.SelectedItem.Text.Trim() + "',ListedDr_Phone='',ListedDr_Mobile='" + txtMobile.Text + "'," +
                   " ListedDr_Address1='" + DR_Addr + "',ListedDr_Hospital='" + DR_Hospital + "',Hospital_Address='" + DR_Hos_Addr + "', " +
                   " ListedDr_Email ='" + txtMail.Text.Trim() + "',ListedDr_Active_Flag=5,ListedDr_Address2='" + txtstreet.Text.Trim() + "',ListedDr_Address3='" + txtcity.Text.Trim() + "',State_code='" + ddlst.SelectedItem.Text.Trim() + "',No_of_visit='" + ddlvisit.SelectedValue + "',Day_1='" + day1 + "',Day_2='" + day2 + "',Day_3='" + day3 + "' " +
                   " where ListedDrCode='" + Listeddrcode + "' and sf_code='" + MrCode + "' ";

                            command.ExecuteNonQuery();



                            //Removed Visiting Card Updation
                            //command.CommandText = "update Mas_Common_Drs set C_Doctor_Name='" + txtName.Text.Trim() + "', C_Doctor_Address='" + DR_Addr + "', " +
                            //                      " C_Doctor_Cat_Code='" + ddlCatg.SelectedValue + "',C_Doctor_Cat_Name = '" + ddlCatg.SelectedItem.Text.Trim() + "', " +
                            //                      " C_Doctor_Qual_Name='" + ddlQua.SelectedItem.Text.Trim() + "',C_Doctor_Spl_Name='" + ddlspeciality.SelectedItem.Text.Trim() + "', " +

                            //                      " C_Doctor_Hos_Addr='" + DR_Hos_Addr + "',C_Doctor_Mobile='" + DR_Mobile + "', " +
                            //                      " Drs_Landline_No='',Drs_Registration_No='',C_Territory_Name='" + ddlarea.SelectedItem.Text.Trim() + "',Drs_City='" + ddlarea.SelectedItem.Text.Trim() + "',Pincode='" + txtPin.Text.Trim() + "', " +
                            //                      " DOB ='" + DR_DOB + "', DOW='" + DR_DOW + "',C_Doc_Hospital='" + DR_Hospital + "',C_Visiting_Card='" + Visiting_card + "',Street_Name='" + txtstreet.Text.Trim() + "',City='" + txtcity.Text.Trim() + "',State='" + ddlst.SelectedItem.Text.Trim() + "',MGR_Approved_Date=getdate(),MGR_Approved_Name='" + sf_name + "' " +
                            //                      " where c_doctor_code='" + Request.QueryString["C_Doctor_Code"] + "' ";
                            //command.ExecuteNonQuery();


                            command.CommandText = "update Mas_Common_Drs set C_Doctor_Name='" + txtName.Text.Trim() + "', C_Doctor_Address='" + DR_Addr + "', " +
                                                  " C_Doctor_Cat_Code='" + ddlCatg.SelectedValue + "',C_Doctor_Cat_Name = '" + ddlCatg.SelectedItem.Text.Trim() + "', " +
                                                  " C_Doctor_Qual_Name='" + ddlQua.SelectedItem.Text.Trim() + "',C_Doctor_Spl_Name='" + ddlspeciality.SelectedItem.Text.Trim() + "', " +

                                                  " C_Doctor_Hos_Addr='" + DR_Hos_Addr + "',C_Doctor_Mobile='" + DR_Mobile + "', " +
                                                  " Drs_Landline_No='',Drs_Registration_No='" + txtRegNo.Text.Trim() + "',C_Territory_Name='" + ddlarea.SelectedItem.Text.Trim() + "',Drs_City='" + ddlarea.SelectedItem.Text.Trim() + "',Pincode='" + txtPin.Text.Trim() + "', " +
                                                  " DOB ='" + DR_DOB + "', DOW='" + DR_DOW + "',C_Doc_Hospital='" + DR_Hospital + "',Street_Name='" + txtstreet.Text.Trim() + "',City='" + txtcity.Text.Trim() + "',State='" + ddlst.SelectedItem.Text.Trim() + "',MGR_Approved_Date=getdate(),MGR_Approved_Name='" + sf_name + "' " +
                                                  " where c_doctor_code='" + Request.QueryString["C_Doctor_Code"] + "' ";
                            command.ExecuteNonQuery();



                        }
                        else if (sf_code.Contains("admin"))
                        {
                            ListedDR lst = new ListedDR();
                            int slvno = lst.AddVsDeActivate_one(Listeddrcode);



                            string strQry = " Exec Unique_No_Common '" + Request.QueryString["C_Doctor_Code"] + "'";

                            DataSet dsUni = db_ER.Exec_DataSet(strQry);
                            string Unique = string.Empty;
                            if (dsUni.Tables[0].Rows.Count > 0)
                            {
                                Unique = dsUni.Tables[0].Rows[0]["Slno"].ToString();
                            }
                            string strQry2 = "  SELECT Unique_No from Mas_Common_Drs where C_Active_Flag=0 and Unique_No='" + Unique + "' ";

                            DataSet dsUnique = db_ER.Exec_DataSet(strQry2);
                            if (dsUnique.Tables[0].Rows.Count > 0)
                            {
                                // ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Err!!!');</script>");
                            }
                            else
                            {

                                if (mode == "New (Add/Deactivate)")
                                {
                                    command.CommandText = "UPDATE Mas_ListedDr " +
                                  " SET listeddr_active_flag = 1,ListedDr_Deactivate_Date=getdate()  " +

                                  " WHERE SLVNo = '" + slvno + "' and listeddr_active_flag=3 and  Sf_Code = '" + MrCode + "' ";
                                    command.ExecuteNonQuery();
                                }

                                //Removed Visiting Card Updation
                                //command.CommandText = " update Mas_ListedDr_One " +
                                //                " set ListedDr_Name='" + txtName.Text + "',Territory_Code='" + ddlterr.SelectedValue + "'," +
                                //                " Doc_Cat_Code='" + ddlCatg.SelectedValue + "', Doc_Special_Code='" + ddlSpec.SelectedValue + "', Doc_QuaCode='" + ddlQual.SelectedValue + "', " +
                                //                " Doc_Cat_ShortName = '" + ddlCatg.SelectedItem.Text.Trim() + "', Doc_Spec_ShortName = '" + ddlSpec.SelectedItem.Text.Trim() + "',  Doc_Qua_Name = '" + ddlQual.SelectedItem.Text.Trim() + "', " +
                                //                " ListedDr_PinCode='',ListedDr_RegNo='',ListedDr_DOB='" + DR_DOB + "',ListedDr_DOW='" + DR_DOW + "', " +
                                //                " City='" + ddlarea.SelectedItem.Text.Trim() + "',ListedDr_Phone='',ListedDr_Mobile='" + txtMobile.Text + "'," +
                                //                " ListedDr_Address1='" + DR_Addr + "',ListedDr_Hospital='" + DR_Hospital + "',Hospital_Address='" + DR_Hos_Addr + "', " +
                                //                " ListedDr_Email ='" + txtMail.Text.Trim() + "',Visiting_Card='" + Visiting_card + "',ListedDr_Address2='" + txtstreet.Text.Trim() + "',ListedDr_Address3='" + txtcity.Text.Trim() + "',State_code='" + ddlst.SelectedItem.Text.Trim() + "',No_of_visit='" + ddlvisit.SelectedValue + "',Day_1='" + day1 + "',Day_2='" + day2 + "',Day_3='" + day3 + "',Uni_Number='" + Unique + "' " +
                                //                " where ListedDrCode='" + Listeddrcode + "' and sf_code='" + MrCode + "' ";

                                //command.ExecuteNonQuery();


                                command.CommandText = " update Mas_ListedDr_One " +
                " set ListedDr_Name='" + txtName.Text + "',Territory_Code='" + ddlterr.SelectedValue + "'," +
                " Doc_Cat_Code='" + ddlCatg.SelectedValue + "', Doc_Special_Code='" + ddlSpec.SelectedValue + "', Doc_QuaCode='" + ddlQual.SelectedValue + "', " +
                " Doc_Cat_ShortName = '" + ddlCatg.SelectedItem.Text.Trim() + "', Doc_Spec_ShortName = '" + ddlSpec.SelectedItem.Text.Trim() + "',  Doc_Qua_Name = '" + ddlQual.SelectedItem.Text.Trim() + "', " +
                " ListedDr_PinCode='',ListedDr_RegNo='" + txtRegNo.Text.Trim() + "',ListedDr_DOB='" + DR_DOB + "',ListedDr_DOW='" + DR_DOW + "', " +
                " City='" + ddlarea.SelectedItem.Text.Trim() + "',ListedDr_Phone='',ListedDr_Mobile='" + txtMobile.Text + "'," +
                " ListedDr_Address1='" + DR_Addr + "',ListedDr_Hospital='" + DR_Hospital + "',Hospital_Address='" + DR_Hos_Addr + "', " +
                " ListedDr_Email ='" + txtMail.Text.Trim() + "',ListedDr_Address2='" + txtstreet.Text.Trim() + "',ListedDr_Address3='" + txtcity.Text.Trim() + "',State_code='" + ddlst.SelectedItem.Text.Trim() + "',No_of_visit='" + ddlvisit.SelectedValue + "',Day_1='" + day1 + "',Day_2='" + day2 + "',Day_3='" + day3 + "',Uni_Number='" + Unique + "' " +
                " where ListedDrCode='" + Listeddrcode + "' and sf_code='" + MrCode + "' ";

                                command.ExecuteNonQuery();

                                ListerDrCodeNew = LstDoc.GetListedDrCode();

                                command.CommandText = " Insert into Mas_ListedDr(ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                                      " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,Territory_Code, " +
                                                      " Doc_QuaCode,ListedDr_Active_Flag,ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                                      " ListedDr_Sl_No,ListedDr_Special_No,Division_Code,SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name,Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode,ListedDr_Address2,ListedDr_Address3,State_code,No_of_visit,Day_1,Day_2,Day_3,Uni_Number) " +
                                                      " Select '" + ListerDrCodeNew + "' as ListedDrCode,  '" + MrCode + "' as sf_code,ListedDr_Name,ListedDr_Address1,ListedDr_Phone, " +
                                                      " ListedDr_Mobile,ListedDr_Email,ListedDr_DOB,ListedDr_DOW,Doc_Special_Code,Doc_Cat_Code,  " +
                                                      " Territory_Code,  Doc_QuaCode,'0' as ListedDr_Active_Flag, ListedDr_Created_Date,ListedDr_Deactivate_Date,  " +
                                                      " '" + ListerDrCodeNew + "'  as ListedDr_Sl_No,ListedDr_Special_No,Division_Code,'" + ListerDrCodeNew + "'  as SLVNo,Doc_ClsCode,LastUpdt_Date,visit_days,Visit_Hours,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Class_ShortName,Doc_Qua_Name, '' as Listeddr_App_Mgr,ListedDr_RegNo,City,Visiting_Card,ListedDr_Hospital,Hospital_Address,C_Doctor_Code,ListedDr_PinCode,ListedDr_Address2,ListedDr_Address3,State_code,No_of_visit,Day_1,Day_2,Day_3,Uni_Number " +
                                                      " from Mas_ListedDr_One a where  Sf_Code=  '" + MrCode + "' and  ListedDr_Active_Flag=5 and ListedDrCode='" + Listeddrcode + "' ";

                                command.ExecuteNonQuery();

                                command.CommandText = "DELETE from Mas_ListedDr_One where Sf_Code = '" + MrCode + "'  and ListedDrCode = '" + Listeddrcode + "' and  ListedDr_Active_Flag=5 ";
                                command.ExecuteNonQuery();

                                //Removed Visiting Card Updation
                                //command.CommandText = "update Mas_Common_Drs set C_Active_Flag=0,Unique_No='" + Unique + "',C_Doctor_Name='" + txtName.Text.Trim() + "', C_Doctor_Address='" + DR_Addr + "', " +
                                //                      " C_Doctor_Cat_Code='" + ddlCatg.SelectedValue + "',C_Doctor_Cat_Name = '" + ddlCatg.SelectedItem.Text.Trim() + "', " +
                                //                      " C_Doctor_Qual_Name='" + ddlQua.SelectedItem.Text.Trim() + "',C_Doctor_Spl_Name='" + ddlspeciality.SelectedItem.Text.Trim() + "', " +

                                //                      " C_Doctor_Hos_Addr='" + DR_Hos_Addr + "',C_Doctor_Mobile='" + DR_Mobile + "', " +
                                //                      " Drs_Landline_No='',Drs_Registration_No='',C_Territory_Name='" + ddlarea.SelectedItem.Text.Trim() + "',Drs_City='" + ddlarea.SelectedItem.Text.Trim() + "',Pincode='" + txtPin.Text.Trim() + "', " +
                                //                      " DOB ='" + DR_DOB + "', DOW='" + DR_DOW + "',C_Doc_Hospital='" + DR_Hospital + "',C_Visiting_Card='" + Visiting_card + "',Street_Name='" + txtstreet.Text.Trim() + "',City='" + txtcity.Text.Trim() + "',State='" + ddlst.SelectedItem.Text.Trim() + "',AdminHO_Approved_Date=getdate(),Admin_HO_Approved_Name='admin' " +
                                //                      " where c_doctor_code='" + Request.QueryString["C_Doctor_Code"] + "' ";
                                //command.ExecuteNonQuery();

                                command.CommandText = "update Mas_Common_Drs set C_Active_Flag=0,Unique_No='" + Unique + "',C_Doctor_Name='" + txtName.Text.Trim() + "', C_Doctor_Address='" + DR_Addr + "', " +
                      " C_Doctor_Cat_Code='" + ddlCatg.SelectedValue + "',C_Doctor_Cat_Name = '" + ddlCatg.SelectedItem.Text.Trim() + "', " +
                      " C_Doctor_Qual_Name='" + ddlQua.SelectedItem.Text.Trim() + "',C_Doctor_Spl_Name='" + ddlspeciality.SelectedItem.Text.Trim() + "', " +

                      " C_Doctor_Hos_Addr='" + DR_Hos_Addr + "',C_Doctor_Mobile='" + DR_Mobile + "', " +
                      " Drs_Landline_No='',Drs_Registration_No='" + txtRegNo.Text.Trim() + "',C_Territory_Name='" + ddlarea.SelectedItem.Text.Trim() + "',Drs_City='" + ddlarea.SelectedItem.Text.Trim() + "',Pincode='" + txtPin.Text.Trim() + "', " +
                      " DOB ='" + DR_DOB + "', DOW='" + DR_DOW + "',C_Doc_Hospital='" + DR_Hospital + "',Street_Name='" + txtstreet.Text.Trim() + "',City='" + txtcity.Text.Trim() + "',State='" + ddlst.SelectedItem.Text.Trim() + "',AdminHO_Approved_Date=getdate(),Admin_HO_Approved_Name='admin' " +
                      " where c_doctor_code='" + Request.QueryString["C_Doctor_Code"] + "' ";
                                command.ExecuteNonQuery();

                            }

                        }

                        transaction.Commit();
                        connection.Close();

                        ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Unique Doctor has been Approved Successfully');window.close();window.opener.location.reload();</script>");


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
    protected void btnReject_Click(object sender, EventArgs e)
    {
        try
        {
            btnApprove.Visible = false;
            txtreject.Visible = true;
            btnSubmit.Visible = true;
            btnReject.Visible = false;
            lblRejectReason.Visible = true;
            txtreject.Focus();
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        //System.Threading.Thread.Sleep(time);
        //Response.Redirect("../MGR/MGR_Index.aspx");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int iReturn = -1;

 
        if (mode == "New")
        {
            ListedDR lstDR = new ListedDR();
            int slvno = lstDR.AddVsDeActivate_one(Request.QueryString["ListedDrCode"]);
            if (sf_code.Contains("MGR"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Temp_New(MrCode, Request.QueryString["ListedDrCode"], 4, 2, sf_name, txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
            }
            else if (sf_code.Contains("admin"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Temp_New(MrCode, Request.QueryString["ListedDrCode"], 4, 5, "admin", txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
            }
        }
        else if (mode == "New (Add/Deactivate)")
        {
            ListedDR lstDR = new ListedDR();
            int slvno = lstDR.AddVsDeActivate_one(Request.QueryString["ListedDrCode"]);
            if (sf_code.Contains("MGR"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Addagainst_New2(MrCode, Request.QueryString["ListedDrCode"], 4, 2, sf_name, txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
            }
            else if (sf_code.Contains("admin"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Addagainst_New2(MrCode, Request.QueryString["ListedDrCode"], 4, 5, "admin", txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
            }
        }
        if (iReturn > 0)
        {
            // menu1.Status = "Listed Doctor has been Approved Successfully";
            //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Rejected Successfully');</script>");
            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Rejected Successfully');window.close();window.opener.location.reload();</script>");
        }
        if (iReturn != -1)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Rejected Successfully');window.close();window.opener.location.reload();</script>");
            FillDoc();
            txtreject.Visible = false;
            lblRejectReason.Visible = false;
            btnSubmit.Visible = false;
            btnApprove.Visible = true;
        }
    }

}