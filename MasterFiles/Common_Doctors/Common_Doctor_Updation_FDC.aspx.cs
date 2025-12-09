using Bus_EReport;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using DBase_EReport;
public partial class MasterFiles_Common_Doctor_Updation_FDC : System.Web.UI.Page
{
    DataSet dsListedDR = null;
    DataSet dsDoctor = new DataSet();
    DataSet dsdiv = null;
    string sf_code = string.Empty;
    string div_code = string.Empty;
    string strdiv_code = string.Empty;
    string sf_type = string.Empty;
    string Common_DR_Code = string.Empty;
    string strsf_code = string.Empty;
    string strFieledForceName = string.Empty;
    string str_terrcode = string.Empty;
    string AllocateIds = string.Empty;
    string Allocate = string.Empty;
    DataSet dsSpec = new DataSet();
    string Spec_SName = string.Empty;
    ListItem liTerr = new ListItem();
    DataTable dtDoctor;
    DataTable dtCatg = new DataTable();
    DataTable dtDoctor1;
    DataTable dtDoctor2;
    DataTable dtDoctor3;
    DataTable dtDoctor4;
    DataTable dtDoctor5;
    DataTable dtDoctor6;
    DataSet dsTP = null;
    string[] sfCode;
    string[] terrCode;
    int maxrows = 0;
    int currow = 0;
    int i = 0;
    int request_type = -1;
    int iIndex;
    int iIndexterr;
    int request_doctor = -1;
    DataSet dsTerr = new DataSet();
    DataSet dsTerritory = new DataSet();
    DataSet dslstSpec = new DataSet();
    DataSet dslstCat = new DataSet();
    DataSet dslstCls = new DataSet();
    DataSet dsProd = new DataSet();
    string MrCode = string.Empty;
    string mode = string.Empty;
    string sf_name=string.Empty;
    DB_EReporting db_ER = new DB_EReporting();
    protected void Page_Load(object sender, EventArgs e)
    {
        sf_type = Session["sf_type"].ToString();
        sf_code = Session["sf_code"].ToString();
        sf_name = Session["sf_name"].ToString();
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
        hdndivCode.Value = div_code;
        MrCode = Request.QueryString["mrcode"].ToString();
        mode = Request.QueryString["mode"].ToString();

        //    div_code = Session["div_code"].ToString();
        Division dv = new Division();
        // menu1.FindControl("btnBack").Visible = false;
        // menu1.Title = Page.Title;
        Session["backurl"] = "Common_Doctor_List_FDC.aspx";
        if (IsPostBack)
        {
            if (hfConfirmation.Value == "true")
            {
                using (SqlConnection connection = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString))
                {

                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandText = "update mas_listeddr set ListedDr_Active_Flag=0,ListedDr_Deactivate_Date=NULL  where C_Doctor_Code= '" + Request.QueryString["C_Doctor_Code"] + "' and  sf_code='" + sf_code + "' and ListedDr_Active_Flag=1 ";

                    command.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Reactivated Successfully');window.close();window.opener.location.reload();</script>");
                    connection.Close();
                }
            }
            else
            {
                // No condition is met, handle accordingly or do nothing
            }
        }

        if (!Page.IsPostBack)
        {
            SalesForce sf = new SalesForce();
            dsdiv = sf.getSfName_Mr(MrCode);
            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                strFieledForceName = dsdiv.Tables[0].Rows[0]["Sf_Name"].ToString();
                LblForceName.Text = "Field Force Name : " + strFieledForceName;
            }
            //if (Request.QueryString["type"] != null)
            //{
            //    if ((Request.QueryString["type"].ToString() == "1"))
            //    {
            FillCategory();

            FillTerritory();
            FillSpec();
            FillQua();
            Call_Date();

            if (div_code == "3" || div_code == "4")
            {
                gvProductList.Visible = true;
                gridvalue();
            }

            

            request_doctor = Convert.ToInt32(Request.QueryString["C_Doctor_Code"]);
            request_type = Convert.ToInt16(Request.QueryString["type"]);


           
            ListedDR LstDoc = new ListedDR();
            DataSet dsDoc = LstDoc.GetHideButton(div_code, sf_code);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                int Ex = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());
                int addagain = Convert.ToInt16(dsDoc.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                if (Ex == 0)
                {
                    btnsubmit.Visible = true;
                }
                else
                {
                    btnsubmit.Visible = false;
                }
                if (addagain == 0)
                {
                    btnadddeact.Visible = true;
                }
                else
                {
                    btnadddeact.Visible = false;
                }

                //if (Ex == 0 && addagain == 0)
                //{
                //    btnsubmit.Visible = true;
                //    btnadddeact.Visible = true;
                //}
            }
            else
            {
                btnsubmit.Visible = false;
                btnadddeact.Visible = false;
            }
            //}

            //}
         //   btnsubmit.Visible = false;
            LoadDoctor(request_type, request_doctor);

        }
        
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
                    if (Session["sf_code"].ToString().Contains("MGR"))
                    {
                        Product.Enabled = false;
                        CPQty.Enabled = false;
                        CPRate.Enabled = false;
                        CPValue.Enabled = false;
                    }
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

                    if (Session["sf_code"].ToString().Contains("MGR"))
                    {
                        Product.Enabled = false;
                        CPQty.Enabled = false;
                        CPRate.Enabled = false;
                        CPValue.Enabled = false;
                    }

                }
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

    private void FillCategory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Category(div_code);
        ddlCatg.DataTextField = "Doc_Cat_SName";
        ddlCatg.DataValueField = "Doc_Cat_Code";
        ddlCatg.DataSource = dsListedDR;
        ddlCatg.DataBind();
    }
    private void FillSpec()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Speciality(div_code);
        ddlspec.DataTextField = "Doc_Special_SName";
        ddlspec.DataValueField = "Doc_Special_Code";
        ddlspec.DataSource = dsListedDR;
        ddlspec.DataBind();
    }
    private void FillQua()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.Common_Qualification(div_code);
        ddlQual.DataTextField = "Doc_QuaName";
        ddlQual.DataValueField = "Doc_QuaCode";
        ddlQual.DataSource = dsListedDR;
        ddlQual.DataBind();
    }

    private void LoadDoctor(int request_type, int request_doctor)
    {
        if (request_type == 1)
        {
         //  btnsubmit.Visible = true;

            btnApprove.Visible = false;
            btnReject.Visible = false;
            ListedDR lst = new ListedDR();
            dsListedDR = lst.getCommonDr_List_Edit_Fdc(request_doctor);
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
                lbldr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Name"].ToString();
                lblRAddr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Address"].ToString();
                // lblCliAddr.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Hos_Addr"].ToString();
                lblMob.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Mobile"].ToString();
                lblHosp.Text = dsListedDR.Tables[0].Rows[0]["C_Doc_Hospital"].ToString();
                //    ddlQual.SelectedValue = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
                lblQua.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Qual_Name"].ToString();

                // lblst.Text = dsListedDR.Tables[0].Rows[0]["state"].ToString();

                lblSpe.Text = dsListedDR.Tables[0].Rows[0]["C_Doctor_Spl_Name"].ToString();

                //  lblareaName.Text = dsListedDR.Tables[0].Rows[0]["Drs_City"].ToString();
                txtstreet.Text = dsListedDR.Tables[0].Rows[0]["Street_Name"].ToString();
                txtcity.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
                txtPin.Text = dsListedDR.Tables[0].Rows[0]["Pincode"].ToString();
                //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
                //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
                //lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
                lblMail.Text = dsListedDR.Tables[0].Rows[0]["Email_ID"].ToString();
                LblRegNo.Text = dsListedDR.Tables[0].Rows[0]["Drs_Registration_No"].ToString();
                GetDOB();

                GetDOW();

            }
        }
        else if (mode == "Existing" || mode == "Existing (Add/Deactivate)")
        {
            btnsubmit.Visible = false;
            btnadddeact.Visible = false;
            ListedDR lst = new ListedDR();
            if (Session["sf_code"].ToString().Contains("MGR"))
            {
                dsListedDR = lst.getExisting_dr_Ex_mgr(MrCode, Convert.ToString(request_doctor), Request.QueryString["ListedDrCode"]);
            }
            else if (Session["sf_code"].ToString().Contains("admin"))
            {
                dsListedDR = lst.getExisting_dr_Ex(MrCode, Convert.ToString(request_doctor), Request.QueryString["ListedDrCode"]);
            }
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
                lbldr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Name"].ToString();
                lblRAddr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address1"].ToString();
                // lblCliAddr.Text = dsListedDR.Tables[0].Rows[0]["Hospital_Address"].ToString();
                lblHosp.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Hospital"].ToString();
                lblMob.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Mobile"].ToString();

                //  lblst.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Sex"].ToString();
                // lblareaName.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
                ddlspec.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Special_Code"].ToString();
                ddlQual.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_QuaCode"].ToString();
                // txtstreet.Text = dsListedDR.Tables[0].Rows[0]["Street_Name"].ToString();
                txtcity.Text = dsListedDR.Tables[0].Rows[0]["City"].ToString();
                txtPin.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_PinCode"].ToString();
                DataSet Dsdr = new DataSet();
                Dsdr = lst.getCommonDr_List_Edit_Fdc(Convert.ToInt32(Common_DR_Code));
                if (Dsdr.Tables[0].Rows.Count > 0)
                {
                    lblQua.Text = Dsdr.Tables[0].Rows[0]["C_Doctor_Qual_Name"].ToString();
                    lblSpe.Text = Dsdr.Tables[0].Rows[0]["C_Doctor_Spl_Name"].ToString();
                }
                //    lblQua.Visible = false;
                //  lblSpe.Visible = false;
                //   lblqum.Visible = false;
                //  lblS.Visible = false;
                //  lblcol.Visible = false;
                //  lblcolQ.Visible = false;

                ddlCatg.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
                ddlvisit.SelectedValue = dsListedDR.Tables[0].Rows[0]["No_of_Visit"].ToString();
                ddlDay1.SelectedValue = dsListedDR.Tables[0].Rows[0]["Day_1"].ToString();
                ddlDay2.SelectedValue = dsListedDR.Tables[0].Rows[0]["Day_2"].ToString();
                ddlDay3.SelectedValue = dsListedDR.Tables[0].Rows[0]["Day_3"].ToString();
                // ddlCatg.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Name"].ToString();

                ddlterr.SelectedValue = dsListedDR.Tables[0].Rows[0]["territory_code"].ToString();
                ddlterr.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["territory_Name"].ToString();

                //   ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();

                // lblReg.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_RegNo"].ToString();

                //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
                //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
                //  lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
                lblMail.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Email"].ToString();
                LblRegNo.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_RegNo"].ToString();
                ddlterr.Enabled = false;


                ddlCatg.Enabled = false;

                GetDOB();

                GetDOW();
                gridvalue();
               

            }


        }
        else if (mode == "New")
        {
            btnsubmit.Visible = false;
            ListedDR lst2 = new ListedDR();
            dsListedDR = lst2.getNew_dr(MrCode, Convert.ToString(request_doctor));
            if (dsListedDR.Tables[0].Rows.Count > 0)
            {
                Common_DR_Code = dsListedDR.Tables[0].Rows[0]["C_Doctor_Code"].ToString();
                lbldr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Name"].ToString();
                lblRAddr.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Address1"].ToString();
                // lblCliAddr.Text = dsListedDR.Tables[0].Rows[0]["Hospital_Address"].ToString();
                lblMob.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Mobile"].ToString();


                ddlCatg.SelectedValue = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Code"].ToString();
                ddlCatg.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Doc_Cat_Name"].ToString();

                ddlterr.SelectedValue = dsListedDR.Tables[0].Rows[0]["territory_code"].ToString();
                ddlterr.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["territory_Name"].ToString();

                //   ddlQual.SelectedItem.Text = dsListedDR.Tables[0].Rows[0]["Qual_Short_Name"].ToString();


                //  strsf_code = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();
                //  str_terrcode = dsListedDR.Tables[0].Rows[0].ItemArray.GetValue(17).ToString();
                //  lblHQ.Text = dsListedDR.Tables[0].Rows[0]["MR_HQ_Name"].ToString();
                lblMail.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_Email"].ToString();
                LblRegNo.Text = dsListedDR.Tables[0].Rows[0]["ListedDr_RegNo"].ToString();
                ddlterr.Enabled = false;


                ddlCatg.Enabled = false;


            }
        }
    }
    private void GetDOB()
    {
        ListedDR lst = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lst.getCommonDr_List_Edit_Fdc(Convert.ToInt32(request_doctor));
        string strDate = dsListedDR.Tables[0].Rows[0]["DOB"].ToString();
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

    private void GetDOW()
    {
        ListedDR lst = new ListedDR();
        DataSet dsListedDR = new DataSet();
        dsListedDR = lst.getCommonDr_List_Edit_Fdc(Convert.ToInt32(request_doctor));
        string strDate = dsListedDR.Tables[0].Rows[0]["DOW"].ToString();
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

    private void FillDiv()
    {

        for (int j = 0; j < dsdiv.Tables[0].Rows.Count; j++)
        {
            GridView gv = new GridView();
            gv.CssClass = "aclass";
            gv.Attributes.Add("class", "aclass");

            Label lbl = new Label();
            lbl.CssClass = "lbl";
            lbl.Attributes.Add("class", "lbl");

            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                lbl.Text = dsdiv.Tables[0].Rows[j]["Division_Name"].ToString();
                // state_code = dsdiv.Tables[0].Rows[j]["State_Code"].ToString();
            }

            gv.DataSource = dsdiv;
            gv.DataBind();
            if (dsdiv.Tables[0].Rows.Count > 0)
            {
                lbl.Attributes.Add("align", "center");
                pnl.Controls.Add(lbl);
                pnl.Controls.Add(gv);

            }
        }
    }




    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        string Spec_Short_Name = string.Empty;
        string StrSpec_Code = string.Empty;
        string StrTerritory_Code = string.Empty;
        string StrCat_Code = string.Empty;
        string StrCls_Code = string.Empty;
        string strUsername = string.Empty;
        string Doc_Type = string.Empty;
        string StrQua_Code = string.Empty;
        string StrSpec_SName = string.Empty;
        string StrCat_SName = string.Empty;
        string StrCls_SName = string.Empty;
        string StrQua_SName = string.Empty;
        int ListerDrCode;

        string DR_Name = lbldr.Text.Trim();


        string DR_Mobile = lblMob.Text.ToString();
        string DR_Address = lblRAddr.Text.ToString();
        string DR_Clinic = lblHosp.Text.Trim();
        //  string Hosp_Address = lblCliAddr.Text.Trim();
        // string DR_Hq = lblHQ.Text.Trim();



        string DR_Email = lblMail.Text.Trim();
        string DR_Reg = LblRegNo.Text.Trim();
        //  string DR_Area = lblArea.Text.Trim();
        SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        conn.Open();
        DataSet dslstQua = new DataSet();
        ListedDR lstDR = new ListedDR();

        dslstQua = lstDR.GetQua_Upload(ddlQual.SelectedItem.Text, div_code);
        if (dslstQua.Tables[0].Rows.Count > 0)
        {
            StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
            StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
        }
        Doctor dcc = new Doctor();
        dslstSpec = dcc.getDocspec_Div(div_code, ddlspec.SelectedItem.Text.Trim());
        if (dslstSpec.Tables[0].Rows.Count > 0)
        {
            StrSpec_Code = dslstSpec.Tables[0].Rows[0][0].ToString();
            StrSpec_SName = dslstSpec.Tables[0].Rows[0][1].ToString();

        }

        //dslstCat = lstDR.GetDoc_Cat_Code(ddlCatg.SelectedItem.Text.Trim(),div_code);
        //if (dslstCat.Tables[0].Rows.Count > 0)
        //{
        //    StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
        //    StrCat_SName = dslstCat.Tables[0].Rows[0][1].ToString();
        //}
        Doctor dc = new Doctor();
        ListedDR ls = new ListedDR();
        dslstCls = ls.GetClass_Code("NIL", div_code);
        if (dslstCls.Tables[0].Rows.Count > 0)
        {
            StrCls_Code = dslstCls.Tables[0].Rows[0]["Doc_ClsCode"].ToString();
            StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();
        }

        //Territory terr = new Territory();
        //int terrcode = terr.GetterrCode();
        //dsTerr = lstDR.GetTerritory_Upload(ddlterr.SelectedItem.Text.Trim(), sf_code, div_code);
        //if (dsTerr.Tables[0].Rows.Count > 0)
        //{
        //    StrTerritory_Code = dsTerr.Tables[0].Rows[0][0].ToString();
        //}
        //if (dsTerr.Tables[0].Rows.Count == 0)
        //{
        //    string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
        //        " SF_Code,Territory_Active_Flag,Created_date,Alias_Name) " +
        //        " VALUES('" + terrcode + "', '" + DR_Hq + "' , 1 , null, " +
        //        " '" + div_code + "', '" + sf_code + "', 0, getdate(),'"+lblCity.Text.Trim()+"')";
        //    SqlCommand cmd1 = new SqlCommand(strQry, conn);
        //    cmd1.ExecuteNonQuery();
        //}
        //dsTerr = lstDR.GetTerritory_Upload(DR_Hq, sf_code, div_code);
        //if (dsTerr.Tables[0].Rows.Count > 0)
        //{
        //    StrTerritory_Code = dsTerr.Tables[0].Rows[0][0].ToString();
        //}
        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;
        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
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
            else if (dsDr_Count.Tables[0].Rows.Count >= 200)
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

                        SqlConnection con1 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

                        string ChkHead = "select C_Doctor_Code from mas_common_drs where C_Doctor_Code ='" + Request.QueryString["C_Doctor_Code"] + "' and  Allocated_IDs like '%" + sf_code + "%' ";
                        SqlCommand cmd1;
                        cmd1 = new SqlCommand(ChkHead, con1);
                        con1.Open();
                        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);

                        da1.Fill(dsDoctor);
                        con1.Close();
                        //    dsSecHead = ss.Get_Head_Slno_Tran(ddlDivision.SelectedValue, strSf_Code);
                        if (dsDoctor.Tables[0].Rows.Count > 0)
                        {
                            //  command.CommandText = "select count(C_Doctor_Code) from Mas_ListedDr where C_Doctor_Code =" + Request.QueryString["C_Doctor_Code"] + " and sf_code = '" + sf_code + "' and ListedDr_Active_Flag=0 ";
                            //     ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Already Exist');window.close();window.opener.location.reload();</script>");
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Doctor Already Exists in Active/Deactivate Mode ');</script>");

                            string confirmScript = "if(confirm('Do you want to Reactivate?')) { " +
                                                     "   document.getElementById('" + hfConfirmation.ClientID + "').value = 'true'; " +
                                                     "   document.getElementById('" + btnsubmit.ClientID + "').click(); " +
                                                     "} else { " +
                                                     "   document.getElementById('" + hfConfirmation.ClientID + "').value = 'false'; " +
                                                     "}";
                            ClientScript.RegisterStartupScript(this.GetType(), "confirm", confirmScript, true);

                        }                    
                        else
                        {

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
                            string unique = string.Empty;
                            string strQry2 = "  SELECT Unique_No from Mas_Common_Drs where C_Active_Flag=0 and C_Doctor_Code='" + Request.QueryString["C_Doctor_Code"].Trim() + "' ";

                            DataSet dsUnique = db_ER.Exec_DataSet(strQry2);
                            if (dsUnique.Tables[0].Rows.Count > 0)
                            {
                                unique = dsUnique.Tables[0].Rows[0]["Unique_No"].ToString();
                            }
                            ListedDR objListedDR = new ListedDR();
                            ListerDrCode = objListedDR.GetListedDrCode();
                            command.CommandText = "insert into Mas_ListedDr (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,C_Doctor_Code,ListedDr_DOB,ListedDr_DOW,ListedDr_Address2,ListedDr_PinCode,ListedDr_Address3,No_of_Visit,Day_1,Day_2,Day_3,Uni_Number,ListedDr_RegNo) " +
                             " VALUES('" + ListerDrCode + "', '" + sf_code + "', '" + DR_Name + "', '" + DR_Address + "','" + DR_Clinic + "','" + DR_Email + "','" + StrQua_Code + "','','" + DR_Mobile + "', '" + ddlterr.SelectedValue + "', '" + StrSpec_Code + "','" + ddlCatg.SelectedValue + "', '" + StrCls_Code.Trim() + "', 2, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + ListerDrCode + "',getdate(), '','" + ddlCatg.SelectedItem.Text.Trim() + "','" + StrSpec_SName.Trim() + "','" + StrQua_SName.Trim() + "','" + StrCls_SName.Trim() + "','" + Request.QueryString["C_Doctor_Code"] + "','" + DR_DOB + "','" + DR_DOW + "','" + txtstreet.Text.Trim() + "','" + txtPin.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlvisit.SelectedValue + "','" + day1 + "','" + day2 + "','" + day3 + "','" + unique + "','" + DR_Reg + "')";


                            command.ExecuteNonQuery();

                            command.CommandText = "update mas_common_drs set Allocated_IDs =isnull(Allocated_IDs,'')+'" + sf_code + "'+','  where C_Doctor_Code= '" + Request.QueryString["C_Doctor_Code"] + "' ";

                            command.ExecuteNonQuery();


                            if(div_code == "3" || div_code == "4")
                            {
                                ListedDR Prd = new ListedDR();
                                DataSet DsPrd = new DataSet();
                                int Common_code = Convert.ToInt32(Request.QueryString["C_Doctor_Code"].ToString());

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
                                        " VALUES( '" + sf_code + "','" + ListerDrCode + "','" + div_code + "', '" + Common_code + "',getdate(),'" + productCode + "','" + productName + "','" + quantity + "','" + rate + "', '" + totalValue + "','Existing')";

                                        command.ExecuteNonQuery();
                                    }
                                }
                            }
                            

                            transaction.Commit();
                            connection.Close();
                            //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully'); { self.close() };</script>");
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Submitted Successfully');window.close();window.opener.location.reload();</script>");
                        }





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
    protected void ddlCatg_SelectedIndexChanged(object sender, EventArgs e)
    {
        //filter();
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
        int iReturn = -1;
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT No_Of_Drs FROM Mas_Doc_Category_Allocation_Restrict where Division_code='" + div_code + "' and Cat_Code='" + ddlCatg.SelectedValue + "' and Active_flag=0", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        con.Close();
        ListedDR lst2 = new ListedDR();
        DataSet dsListDr_Count = new DataSet();
        dsListDr_Count = lst2.getListedDrforCat(MrCode, ddlCatg.SelectedValue);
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
                if (mode == "Existing")
                {
                    if (sf_code.Contains("MGR"))
                    {
                        ListedDR LstDoc = new ListedDR();
                        //  iReturn = LstDoc.Approve(sQryStr, ListedDR, 1, 3);
                        iReturn = LstDoc.ApproveAdd_FDC_mgr(MrCode, Request.QueryString["ListedDrCode"], 0, 2, Session["sf_name"].ToString(), Request.QueryString["C_Doctor_Code"].ToString());
                        if (iReturn > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');window.close();window.opener.location.reload();</script>");


                        }
                    }
                    else if (sf_code.Contains("admin"))
                    {
                        ListedDR LstDoc = new ListedDR();
                        //  iReturn = LstDoc.Approve(sQryStr, ListedDR, 1, 3);
                        iReturn = LstDoc.ApproveAdd_FDC_admin(MrCode, Request.QueryString["ListedDrCode"], 0, 5, "admin", Request.QueryString["C_Doctor_Code"].ToString());
                        if (iReturn > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');window.close();window.opener.location.reload();</script>");
                        }

                    }

                }
                else if (mode == "Existing (Add/Deactivate)")
                {
                    ListedDR lst = new ListedDR();
                    int slvno;
                    slvno = lst.AddVsDeActivate(Request.QueryString["ListedDrCode"]);
                    if (sf_code.Contains("MGR"))
                    {
                        ListedDR LstDoc = new ListedDR();
                        //  iReturn = LstDoc.Approve(sQryStr, ListedDR, 1, 3);
                        iReturn = LstDoc.Approve_Addaginst_Mgr_admin(MrCode, Request.QueryString["ListedDrCode"], 0, 2, Session["sf_name"].ToString(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
                        if (iReturn > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');window.close();window.opener.location.reload();</script>");


                        }
                    }
                    else if (sf_code.Contains("admin"))
                    {
                        ListedDR LstDoc = new ListedDR();
                        //  iReturn = LstDoc.Approve(sQryStr, ListedDR, 1, 3);
                        iReturn = LstDoc.Approve_Addaginst_Mgr_admin(MrCode, Request.QueryString["ListedDrCode"], 0, 5, "admin", Request.QueryString["C_Doctor_Code"].ToString(), slvno);
                        if (iReturn > 0)
                        {
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Approved Successfully');window.close();window.opener.location.reload();</script>");
                        }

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
            btnConfirmRej.Visible = true;
            btnReject.Visible = false;
            lblRejectReason.Visible = true;
            txtreject.Focus();
        }
        catch (Exception ex)
        {

        }
    }
    private void filter()
    {
        btnadddeact.Visible = false;
        btnsubmit.Visible = false;
        pnldoc.Visible = true;
        ListedDR lst = new ListedDR();
        DataSet dsLst = new DataSet();

        //  ddlCatg.Enabled = false;
        //dsLst = lst.getListedDr_Spec_Area(MrCode);
        dsLst = lst.getListedDr_Spec_Area_Cat(MrCode, ddlCatg.SelectedValue);
        if (dsLst.Tables[0].Rows.Count > 0)
        {
            ddldoctor.DataTextField = "ListedDr_Name";
            ddldoctor.DataValueField = "ListedDrCode";
            ddldoctor.DataSource = dsLst;
            ddldoctor.DataBind();
        }
    }
    protected void btnadddeact_Click(object sender, EventArgs e)
    {
        filter();
    }
    protected void btnaddDeactSubmit_Click(object sender, EventArgs e)
    {
        string Spec_Short_Name = string.Empty;
        string StrSpec_Code = string.Empty;
        string StrTerritory_Code = string.Empty;
        string StrCat_Code = string.Empty;
        string StrCls_Code = string.Empty;
        string strUsername = string.Empty;
        string Doc_Type = string.Empty;
        string StrQua_Code = string.Empty;
        string StrSpec_SName = string.Empty;
        string StrCat_SName = string.Empty;
        string StrCls_SName = string.Empty;
        string StrQua_SName = string.Empty;
        int ListerDrCode;

        string DR_Name = lbldr.Text.Trim();


        string DR_Mobile = lblMob.Text.ToString();
        string DR_Address = lblRAddr.Text.ToString();
        string DR_Clinic = lblHosp.Text.Trim();
        //  string Hosp_Address = lblCliAddr.Text.Trim();
        // string DR_Hq = lblHQ.Text.Trim();



        string DR_Email = lblMail.Text.Trim();
        string DR_Reg = LblRegNo.Text.Trim();
        //  string DR_Area = lblArea.Text.Trim();
        int slvno;
        SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        conn.Open();
        DataSet dslstQua = new DataSet();
        ListedDR lstDR = new ListedDR();

        dslstQua = lstDR.GetQua_Upload(ddlQual.SelectedItem.Text, div_code);
        if (dslstQua.Tables[0].Rows.Count > 0)
        {
            StrQua_Code = dslstQua.Tables[0].Rows[0][0].ToString();
            StrQua_SName = dslstQua.Tables[0].Rows[0][1].ToString();
        }
        Doctor dcc = new Doctor();
        dslstSpec = dcc.getDocspec_Div(div_code, ddlspec.SelectedItem.Text.Trim());
        if (dslstSpec.Tables[0].Rows.Count > 0)
        {
            StrSpec_Code = dslstSpec.Tables[0].Rows[0][0].ToString();
            StrSpec_SName = dslstSpec.Tables[0].Rows[0][1].ToString();

        }

        //dslstCat = lstDR.GetDoc_Cat_Code(ddlCatg.SelectedItem.Text.Trim(),div_code);
        //if (dslstCat.Tables[0].Rows.Count > 0)
        //{
        //    StrCat_Code = dslstCat.Tables[0].Rows[0][0].ToString();
        //    StrCat_SName = dslstCat.Tables[0].Rows[0][1].ToString();
        //}
        Doctor dc = new Doctor();
        ListedDR ls = new ListedDR();
        dslstCls = ls.GetClass_Code("NIL", div_code);
        if (dslstCls.Tables[0].Rows.Count > 0)
        {
            StrCls_Code = dslstCls.Tables[0].Rows[0]["Doc_ClsCode"].ToString();
            StrCls_SName = dslstCls.Tables[0].Rows[0]["Doc_ClsSName"].ToString();
        }

        //Territory terr = new Territory();
        //int terrcode = terr.GetterrCode();
        //dsTerr = lstDR.GetTerritory_Upload(ddlterr.SelectedItem.Text.Trim(), sf_code, div_code);
        //if (dsTerr.Tables[0].Rows.Count > 0)
        //{
        //    StrTerritory_Code = dsTerr.Tables[0].Rows[0][0].ToString();
        //}
        //if (dsTerr.Tables[0].Rows.Count == 0)
        //{
        //    string strQry = "insert into Mas_Territory_Creation (Territory_Code,Territory_Name,Territory_Cat,Territory_Sname,division_code, " +
        //        " SF_Code,Territory_Active_Flag,Created_date,Alias_Name) " +
        //        " VALUES('" + terrcode + "', '" + DR_Hq + "' , 1 , null, " +
        //        " '" + div_code + "', '" + sf_code + "', 0, getdate(),'"+lblCity.Text.Trim()+"')";
        //    SqlCommand cmd1 = new SqlCommand(strQry, conn);
        //    cmd1.ExecuteNonQuery();
        //}
        //dsTerr = lstDR.GetTerritory_Upload(DR_Hq, sf_code, div_code);
        //if (dsTerr.Tables[0].Rows.Count > 0)
        //{
        //    StrTerritory_Code = dsTerr.Tables[0].Rows[0][0].ToString();
        //}
        string DR_DOB = ddlDobMonth.SelectedValue + "-" + ddlDobDate.SelectedValue + "-" + ddlDobYear.SelectedValue;
        string DR_DOW = ddlDowMonth.SelectedValue + "-" + ddlDowDate.SelectedValue + "-" + ddlDowYear.SelectedValue;
        //SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        //con.Open();
        //SqlCommand cmd = new SqlCommand("SELECT No_Of_Drs FROM Mas_Doc_Category_Allocation_Restrict where Division_code='" + div_code + "' and Cat_Code='" + ddlCatg.SelectedValue + "' and Active_flag=0", con);
        //SqlDataAdapter da = new SqlDataAdapter(cmd);
        //DataSet ds = new DataSet();
        //da.Fill(ds);
        //con.Close();
        //ListedDR lst = new ListedDR();
        //DataSet dsListDr_Count = new DataSet();
        //dsListDr_Count = lst.getListedDrforCat(sf_code, ddlCatg.SelectedValue);
        //if (ds.Tables[0].Rows.Count > 0)
        //{
        //    if (Convert.ToInt32(dsListDr_Count.Tables[0].Rows.Count) >= Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()))
        //    {
        //        {

        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", " alert('NOT POSSIBLE TO ADD MORE THAN " + ds.Tables[0].Rows[0][0].ToString() + " Listed Doctors in " + ddlCatg.SelectedItem.Text.Trim() + " Category');", true);

        //        }
        //    }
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

                        SqlConnection con1 = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

                        string ChkHead = "select Uni_Number from Mas_ListedDr where ListedDr_Active_Flag=0 and C_Doctor_Code ='" + Request.QueryString["C_Doctor_Code"] + "' and  sf_Code='" + sf_code + "'";
                        SqlCommand cmd1;
                        cmd1 = new SqlCommand(ChkHead, con1);
                        con1.Open();
                        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);

                        da1.Fill(dsDoctor);
                        con1.Close();
                        //    dsSecHead = ss.Get_Head_Slno_Tran(ddlDivision.SelectedValue, strSf_Code);
                        if (dsDoctor.Tables[0].Rows.Count > 0)
                        {
                            //  command.CommandText = "select count(C_Doctor_Code) from Mas_ListedDr where C_Doctor_Code =" + Request.QueryString["C_Doctor_Code"] + " and sf_code = '" + sf_code + "' and ListedDr_Active_Flag=0 ";
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Already Exist');window.close();window.opener.location.reload();</script>");
                        }
                        else
                        {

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
                            slvno = lstDR.AddVsDeActivate(ddldoctor.SelectedValue);
                            string unique = string.Empty;
                            string strQry2 = "  SELECT Unique_No from Mas_Common_Drs where C_Active_Flag=0 and C_Doctor_Code='" + Request.QueryString["C_Doctor_Code"].Trim() + "' ";

                            DataSet dsUnique = db_ER.Exec_DataSet(strQry2);
                            if (dsUnique.Tables[0].Rows.Count > 0)
                            {
                                unique = dsUnique.Tables[0].Rows[0]["Unique_No"].ToString();
                            }
                            ListedDR objListedDR = new ListedDR(); 
                             ListerDrCode = objListedDR.GetListedDrCode();
                            command.CommandText = "insert into Mas_ListedDr (ListedDrCode,SF_Code,ListedDr_Name,ListedDr_Address1,ListedDr_Hospital,ListedDr_Email,Doc_QuaCode,ListedDr_Phone,ListedDr_Mobile,Territory_Code,Doc_Special_Code,Doc_Cat_Code,Doc_ClsCode, ListedDr_Active_Flag, ListedDr_Created_Date, division_code,Visit_Hours,visit_days,ListedDr_Sl_No,SLVNo,LastUpdt_Date, Doc_Type,Doc_Cat_ShortName,Doc_Spec_ShortName,Doc_Qua_Name,Doc_Class_ShortName,C_Doctor_Code,ListedDr_DOB,ListedDr_DOW,ListedDr_Address2,ListedDr_PinCode,ListedDr_Address3,No_of_Visit,Day_1,Day_2,Day_3,Uni_Number,ListedDr_RegNo) " +
                             " VALUES('" + ListerDrCode + "', '" + sf_code + "', '" + DR_Name + "', '" + DR_Address + "','" + DR_Clinic + "','" + DR_Email + "','" + StrQua_Code + "','','" + DR_Mobile + "', '" + ddlterr.SelectedValue + "', '" + StrSpec_Code + "','" + ddlCatg.SelectedValue + "', '" + StrCls_Code.Trim() + "', 2, getdate(),'" + div_code + "', '','','" + ListerDrCode + "' ,'" + slvno + "',getdate(), '','" + ddlCatg.SelectedItem.Text.Trim() + "','" + StrSpec_SName.Trim() + "','" + StrQua_SName.Trim() + "','" + StrCls_SName.Trim() + "','" + Request.QueryString["C_Doctor_Code"] + "','" + DR_DOB + "','" + DR_DOW + "','" + txtstreet.Text.Trim() + "','" + txtPin.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlvisit.SelectedValue + "','" + day1 + "','" + day2 + "','" + day3 + "','" + unique + "','" + DR_Reg + "')";


                            command.ExecuteNonQuery();

                            command.CommandText = "UPDATE Mas_ListedDr " +
                                      " SET listeddr_active_flag = 3  " +

                                      " WHERE listeddrcode = '" + ddldoctor.SelectedValue + "' ";
                            command.ExecuteNonQuery();

                            command.CommandText = "update mas_common_drs set Allocated_IDs =isnull(Allocated_IDs,'')+'" + sf_code + "'+','  where C_Doctor_Code= '" + Request.QueryString["C_Doctor_Code"] + "' ";

                            command.ExecuteNonQuery();

                            if(div_code == "" || div_code == "" )
                            {
                                ListedDR Prd = new ListedDR();
                                DataSet DsPrd = new DataSet();
                                int Common_code = Convert.ToInt32(Request.QueryString["C_Doctor_Code"].ToString());
                           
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
                                        " VALUES( '" + sf_code + "','" + ListerDrCode + "','" + div_code + "', '" + Common_code + "',getdate(),'" + productCode + "','" + productName + "','" + quantity + "','" + rate + "', '" + totalValue + "','Existing')";
                           
                                        command.ExecuteNonQuery();
                                    }
                                }
                            }
                                    

                            transaction.Commit();
                            connection.Close();
                            //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully'); { self.close() };</script>");
                            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Submitted Successfully');window.close();window.opener.location.reload();</script>");
                        }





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
    protected void btnGo_Click(object sender, EventArgs e)
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.getListedDr(MrCode, ddldoctor.SelectedValue.Trim());
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            btnaddDeactSubmit.Visible = true;
            grdOrgDR.Visible = true;
            grdOrgDR.DataSource = dsListedDR;
            grdOrgDR.DataBind();

        }
    }
    protected void btnConfirmRej_Click(object sender, EventArgs e)
    {
        int iReturn = -1;

        // De-Activate Listed Doctor
        if (mode == "Existing")
        {
            if (sf_code.Contains("MGR"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Temp_FDC(MrCode, Request.QueryString["ListedDrCode"], 4, 2, sf_name, txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString());
            }
            else if (sf_code.Contains("admin"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Temp_FDC(MrCode, Request.QueryString["ListedDrCode"], 4, 5, "admin", txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString());
            }
        }
        else if (mode == "Existing (Add/Deactivate)")
        {
            ListedDR lstDR = new ListedDR();
           int slvno = lstDR.AddVsDeActivate(Request.QueryString["ListedDrCode"]);
            if (sf_code.Contains("MGR"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Addagainst(MrCode, Request.QueryString["ListedDrCode"], 4, 2, sf_name, txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
            }
            else if (sf_code.Contains("admin"))
            {
                ListedDR LstDoc = new ListedDR();
                iReturn = LstDoc.Reject_Approve_Addagainst(MrCode, Request.QueryString["ListedDrCode"], 4, 5, "admin", txtreject.Text.Trim(), Request.QueryString["C_Doctor_Code"].ToString(), slvno);
            }
        }

        if (iReturn != -1)
        {
            ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Rejected Successfully');window.close();window.opener.location.reload();</script>");

        }
    }
}
