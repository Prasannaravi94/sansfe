using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Data.SqlClient;

public partial class MasterFiles_MR_ListedDoctor_ListedDr_Top_Product_Edit : System.Web.UI.Page
{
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
    string sCmd = string.Empty;
    string Catg_Code = string.Empty;
    string Spec_Code = string.Empty;
    string Doc_ClsCode = string.Empty;
    string Qual_Code = string.Empty;
    string Terr_Code = string.Empty;
    string sf_code = string.Empty;
    int i;
    int iCnt;
    int iReturn = -1;
    int drcode;
    int Common_code;
    int iReturn2 = -1;
    DataSet dsDR = null;
    int search = 0;
    DataSet dsDoc = null;
    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;

    DataSet dsSalesForce = null;
    string strName = string.Empty;
    string doctorCode = string.Empty;
    string CommomCode = string.Empty;
    DataSet dsSpec = new DataSet();
    string spec_short_name = string.Empty;
    DataSet dsProd = new DataSet();
    DataSet dsPro1 = new DataSet();
    DataSet dsPro2 = new DataSet();
    DataSet dsPro3 = new DataSet();
    DataSet dsPro4 = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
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
            //Divid.FindControl("btnBack").Visible = false;
            Admin.Title = this.Page.Title;
            //Session["backurl"] = "LstDoctorList.aspx"; 
            Admin.FindControl("btnBack").Visible = false;

            lblTerrritory.Text = "( " + "<span style='font-weight: bold;color:Maroon;'>For " + Session["sfName"] + " </span>" + " - " +
                                  "<span style='font-weight: bold;color:Maroon;'> " + Session["sf_Designation_Short_Name"] + " </span>" + " - " +
                                   "<span style='font-weight: bold;color:Maroon;'>  " + Session["sf_HQ"] + "</span>" + " )";
        }
        if (!Page.IsPostBack)
        {
            //Session["backurl"] = "LstDoctorList.aspx";
            //menu1.Title = this.Page.Title;
            ServerStartTime = DateTime.Now;
            base.OnPreInit(e);
            FillDoctor();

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

    private void FillDoctor()
    {
        ListedDR LstDoc = new ListedDR();
        dsListedDR = LstDoc.getListedDoctor_Edit(sf_code, div_code);

        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsListedDR;
            grdDoctor.DataBind();
        }
    }

    protected void grdDoctor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditDoctor")
        {
            Product objProduct = new Product();
            DataSet dsProducts = null;
            tblDoctor.Visible = false;
            tblfilter.Visible = false;
            tblPrdGrid.Visible = true;
            btnUpdate.Visible = true;
            btnCancel.Visible = true;
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = grdDoctor.Rows[rowIndex];


            GridView gvProductList1 = (GridView)row.FindControl("gvProductList");


            doctorCode = ((Label)row.FindControl("lblDocCode")).Text;
            CommomCode = ((Label)row.FindControl("lblcommoncode")).Text;
            string doctorname = ((Label)row.FindControl("lblDocName")).Text;
            lbldrname.Text = doctorname;
            hdnDrcode.Value = doctorCode.ToString();
            hdnCommonCode.Value = CommomCode.ToString();
            dsProducts = objProduct.getDoctorProductEntry_Edit(sf_code, div_code, doctorCode);

            if (dsProducts.Tables[0].Rows.Count > 0)
            {
                gvProductList.EnableViewState = true;
                gvProductList.DataSource = dsProducts;
                gvProductList.DataBind();

                #region Variable
                DropDownList Product;
                TextBox CPRate;
                TextBox CPQty;
                TextBox CPValue;
                #endregion

                int count = dsProducts.Tables[0].Rows.Count;

                foreach (GridViewRow gridrow in gvProductList.Rows)
                {
                    #region Variables
                    Product = (DropDownList)gridrow.FindControl("ddlProductList");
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

                }

            }
            else
            {
                dsProducts = objProduct.getEmptyProduct();
                gvProductList.DataSource = dsProducts;
                gvProductList.DataBind();


            }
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
        GridView gvProductList2 = (GridView)gvRow.FindControl("gvProductList");
        int rowID = gvRow.RowIndex;
        DropDownList ddlProduct = (DropDownList)gvProductList.Rows[rowID].Cells[1].FindControl("ddlProductlist");
        TextBox txtRate = (TextBox)gvProductList.Rows[rowID].Cells[2].FindControl("txtPrdRate");

        dsCom = dp.getStateProductRate("P_" + ddlPrd.SelectedValue, div_code, sf_code);

        if (dsCom.Tables[0].Rows.Count > 0)
        {
            txtRate.Text = dsCom.Tables[0].Rows[0]["Distributor_Price"].ToString();
        }
        else
        {
            txtRate.Text = "0";
        }

    }

    private void FillDoctor(string sAlpha)
    {
        ListedDR Lstdr = new ListedDR();
        dsListedDR = Lstdr.getListedDoctor_Edit(sf_code, sAlpha);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            grdDoctor.Visible = true;
            grdDoctor.DataSource = dsListedDR;
            grdDoctor.DataBind();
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


        tblDoctor.Visible = true;

        search = Convert.ToInt32(ddlSrch.SelectedValue);
        ListedDR LstDoc = new ListedDR();

        if (search == 1)
        {
            dsDoc = LstDoc.getListedDoctor_Edit(sf_code, div_code);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {

                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }

        }
        else if (search == 2)
        {
            dsDoc = LstDoc.GetSpl_DocPrdEdit(sf_code, div_code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {


                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }

        }
        else if (search == 3)
        {
            dsDoc = LstDoc.GetCat_DocPrdEdit(sf_code, div_code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {

                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        else if (search == 4)
        {
            dsDoc = LstDoc.GetQua_DocPrdEdit(sf_code, div_code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {

                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        else if (search == 5)
        {
            dsDoc = LstDoc.GetClass_DocPrdEdit(sf_code, div_code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {

                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        else if (search == 6)
        {
            dsDoc = LstDoc.GetTerritory_DocPrdEdit(sf_code, div_code, ddlSrc2.SelectedValue);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {

                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }
        else if (search == 7)
        {
            dsDoc = LstDoc.GetDocName_DocPrdEdit(sf_code, div_code, txtsearch.Text);
            if (dsDoc.Tables[0].Rows.Count > 0)
            {
                grdDoctor.Visible = true;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
            else
            {

                btnUpdate.Visible = false;
                grdDoctor.DataSource = dsDoc;
                grdDoctor.DataBind();
            }
        }


    }
    protected void btnClr_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Server.Transfer("ListedDr_Top_Product_Edit.aspx");
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {

        SqlConnection conn = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);
        conn.Open();
        DataSet dslstQua = new DataSet();
        ListedDR lstDR = new ListedDR();

        drcode = Convert.ToInt32(hdnDrcode.Value);
        Common_code = Convert.ToInt32(hdnCommonCode.Value);
        SqlConnection con = new SqlConnection(System.Web.Configuration.WebConfigurationManager.ConnectionStrings["Ereportcon"].ConnectionString);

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

                ListedDR Prd = new ListedDR();
                DataSet DsPrd = new DataSet();


                DsPrd = Prd.getListedDrTopProduct(sf_code, div_code, drcode, Common_code);

                if (DsPrd.Tables[0].Rows.Count > 0)
                {
                    command.CommandText = " Delete From DoctorAdd_ProductEntry where Sf_Code =  '" + sf_code + "' and ListedDrCode = '" + drcode + "' and Division_Code = '" + div_code + "' and C_Doctor_Code ='" + Common_code + "' ";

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
                        " VALUES( '" + sf_code + "','" + drcode + "','" + div_code + "', '" + Common_code + "',getdate(),'" + productCode + "','" + productName + "','" + quantity + "','" + rate + "', '" + totalValue + "','Bulk-Edit')";

                        command.ExecuteNonQuery();
                    }
                }


                transaction.Commit();
                connection.Close();
                //  ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>alert('Created Successfully'); { self.close() };</script>");
                ClientScript.RegisterStartupScript(GetType(), "Message", "<script>alert('Updated Successfully');window.close();window.opener.location.reload();</script>");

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
    protected void btnClear_Click(object sender, EventArgs e)
    {
        //GridViewCommandEventArgs args = new GridViewCommandEventArgs(null, new CommandEventArgs("EditDoctor", null));
        //grdDoctor_RowCommand(grdDoctor, args);
        Product objProduct = new Product();
        DataSet dsProducts1 = null;
        dsProducts1 = objProduct.getEmptyProduct();
        gvProductList.DataSource = dsProducts1;
        gvProductList.DataBind();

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

    protected void btnBack_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        try
        {
            Server.Transfer("ListedDr_Top_Product_Edit.aspx");
        }
        catch (Exception ex)
        {

        }
    }

}