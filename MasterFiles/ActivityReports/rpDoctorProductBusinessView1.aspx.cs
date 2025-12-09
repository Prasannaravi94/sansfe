using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Text;
using Bus_EReport;
using System.Net;
public partial class MIS_Reports_rpDoctorProductBusinessView1 : System.Web.UI.Page
{
    #region Declaration
    DataSet dsDr = null;
    DataSet dsChemists = null;
    DataSet dsSalesForce = new DataSet();
    DataSet dsmgrsf = new DataSet();
    DataSet dsDoc = null;
    DataSet st = null;
    DataTable dtPrd = new DataTable();
    DateTime dtCurrent;
    SalesForce sf = new SalesForce();
    decimal iTotLstCount1 = 0;
    decimal iTotLstCount2 = 0;
    string FMonth = string.Empty;
    string FYear = string.Empty;
    string TMonth = string.Empty;
    string TYear = string.Empty;
    string Year = string.Empty;
    string Month = string.Empty;
    string MR = string.Empty;
    string strFMonthName = string.Empty;
    string strTMonthName = string.Empty;
    string strMonthName1 = string.Empty;
    string strMonthName2 = string.Empty;
    string sCmd = string.Empty;
    string tot_QtyVal = string.Empty;
    string tot_Month = string.Empty;
    string div_code = string.Empty;
    string divcode = string.Empty;
    string ProdBrdCode = string.Empty;
    string ProdCode = string.Empty;
    string ProdSaleUnit = string.Empty;
    string ProdName = string.Empty;
    string val = string.Empty;
    string search = string.Empty;
    string sf_code = string.Empty;
    string state_code = string.Empty;
    string sfCode = string.Empty;
    string Prod_Name = string.Empty;
    string sf_name = string.Empty;
    string Prod = string.Empty;
    string sCurrentDate = string.Empty;
    string Sf_Code_multiple = string.Empty;
    string Monthsub = string.Empty;
    string MultiProd_Code = string.Empty;
    string tot_dr = string.Empty;
    string basedOn = string.Empty;

    int iCount = -1;
    int doctor_total = 0;
    #endregion

    #region Page_Life_Cycle
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        divcode = Session["div_code"].ToString();
        sf_code = Request.QueryString["sf_code"];
        sfCode = Request.QueryString["sf_code"];
        FMonth = Request.QueryString["FMonth"].ToString();
        FYear = Request.QueryString["FYear"].ToString();
        TMonth = Request.QueryString["TMonth"].ToString();
        TYear = Request.QueryString["TYear"].ToString();
        Year = Request.QueryString["Year"];
        Month = Request.QueryString["Month"];
        MR = Request.QueryString["MR"].ToString();
        Prod_Name = Request.QueryString["Prod_Name"];
        Prod = Request.QueryString["Product_Code_SlNo"];
        sf_name = Request.QueryString["sf_name"];
        sCurrentDate = Request.QueryString["sCurrentDate"];
        basedOn = Request.QueryString["basedOn"].ToString();

        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
        strMonthName1 = mfi.GetMonthName(Convert.ToInt16(FMonth)).ToString().Substring(0, 3);
        strMonthName2 = mfi.GetMonthName(Convert.ToInt16(TMonth)).ToString().Substring(0, 3);

        sf_name = sf_name.TrimStart(',');

        if (rbtnBased.SelectedValue == "1")
        {
            gvLstDrTotBus.Visible = true;
            rowRepeaterDr.Visible = false;
            rowRepeaterP.Visible = false;
            LstdDrTotBusValue();
        }
        else if (rbtnBased.SelectedValue == "2")
        {
            gvLstDrTotBus.Visible = false;
            rowRepeaterP.Visible = true;
            rowRepeaterDr.Visible = false;
            FillPrdwiseLstDr();
        }
        else if (rbtnBased.SelectedValue == "3")
        {
            gvLstDrTotBus.Visible = false;
            rowRepeaterDr.Visible = true;
            rowRepeaterP.Visible = false;
            FillLstDrwisePrd();
        }

        if (!Page.IsPostBack)
        {
            lblProd.Text = "Listed_Doctor_Brandwise_Business_Entry_View_from_" + strMonthName1 + "_" + FYear + "_to_" + strMonthName2 + "_" + TYear +"";
            lblProd.Font.Bold = true;
            lblname.Text = sf_name;

            st = sf.CheckStatecode(sfCode);
            if (st.Tables[0].Rows.Count > 0)
            {
                state_code = st.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
            }
        }
    }
    #endregion

    #region btnPrint
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnlContents;
        Control ctrl = (Control)Session["ctrl"];
        PrintWebControl(ctrl);
    }

    public static void PrintWebControl(Control ControlToPrint)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ControlToPrint is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage);
            ((WebControl)ControlToPrint).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ControlToPrint);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();
    }
    #endregion

    #region Click_Events
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string strFileName = Page.Title;
        string attachment = "attachment; filename=" + lblProd.Text + ".xls";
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
    protected void btnClose_Click(object sender, EventArgs e)
    {

    }
    #endregion

    #region LstdDrTotBusValue
    private void LstdDrTotBusValue()
    {
        SalesForce sf = new SalesForce();
        ListedDR dr = new ListedDR();
        Product objProduct = new Product();
        DataSet drDetails = new DataSet();

        string FDate = FMonth + "/01/" + FYear;
        string TDate = TMonth + "/01/" + TYear;

        dsSalesForce = dr.Trans_ListedDr_Tot_Bus_Val_View(sfCode, divcode, FDate, TDate, basedOn);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            DataColumn dtColtotal = new DataColumn();
            dtColtotal.ColumnName = "Total";
            dtColtotal.DataType = typeof(double);
            dsSalesForce.Tables[0].Columns.Add(dtColtotal);

            int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            int cmonth1 = Convert.ToInt32(FMonth);
            int cyear1 = Convert.ToInt32(FYear);
            int col = 4;
            foreach (DataRow drLstDr in dsSalesForce.Tables[0].Rows)
            {
                decimal count = 0;
                months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
                cmonth1 = Convert.ToInt32(FMonth);
                cyear1 = Convert.ToInt32(FYear);

                col = 8;
                for (int j = 1; j <= months1 + 1; j++)
                {
                    if (drLstDr.ItemArray.GetValue(col + cmonth1) == DBNull.Value)
                    {
                        drLstDr[col + cmonth1] = "0.00";
                    }
                    else
                    {
                        count += Convert.ToDecimal(drLstDr.ItemArray.GetValue(col + cmonth1));
                    }
                    drLstDr["Total"] = count;
                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }
            dsSalesForce.AcceptChanges();

            gvLstDrTotBus.DataSource = dsSalesForce;
            gvLstDrTotBus.DataBind();
            gvLstDrTotBus.FooterRow.Cells[8].Text = "<b> Grand Total: </b>";
            gvLstDrTotBus.FooterRow.Cells[8].HorizontalAlign = HorizontalAlign.Center;


            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            for (int j = 1; j <= months1 + 1; j++)
            {
                col = 8;
                double? totalVal = dsSalesForce.Tables[0].AsEnumerable().Sum(row => row.Field<double?>(col + cmonth1));

                string strMonthName = string.Empty;

                System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
                strMonthName = mfi.GetMonthName(Convert.ToInt16(cmonth1)).ToString().Substring(0, 3);

                gvLstDrTotBus.HeaderRow.Cells[col + cmonth1].Text = strMonthName + " - " + cyear1;
                gvLstDrTotBus.HeaderRow.Cells[col + cmonth1].Visible = true;
                gvLstDrTotBus.Columns[col + cmonth1].Visible = true;

                gvLstDrTotBus.FooterRow.Cells[col + cmonth1].Text = totalVal.ToString();
                gvLstDrTotBus.FooterRow.Cells[col + cmonth1].HorizontalAlign = HorizontalAlign.Center;

                cmonth1 = cmonth1 + 1;
                if (cmonth1 == 13)
                {
                    cmonth1 = 1;
                    cyear1 = cyear1 + 1;
                }
            }
            double? totalValFoo = dsSalesForce.Tables[0].AsEnumerable().Sum(row => row.Field<double?>("Total"));
            gvLstDrTotBus.FooterRow.Cells[gvLstDrTotBus.FooterRow.Cells.Count - 1].Text = totalValFoo.ToString();
        }
        else
        {
            gvLstDrTotBus.DataSource = dsSalesForce;
            gvLstDrTotBus.DataBind();
        }
    }
    #endregion



    #region FillLstDrwisePrd
    private void FillLstDrwisePrd()
    {
        SalesForce sf = new SalesForce();
        ListedDR dr = new ListedDR();
        Product objProduct = new Product();
        DataSet drDetails = new DataSet();

        dtPrd = null;
        dtPrd = new DataTable();
        dtPrd.Columns.Add("ListedDrCode", typeof(decimal));
        dtPrd.Columns.Add("ListedDr_Name", typeof(string));
        dtPrd.Columns.Add("Product_Code", typeof(string));
        dtPrd.Columns.Add("Product_Brd_Name", typeof(string));
        dtPrd.Columns.Add("Product_Sale_Unit", typeof(string));
        //dtPrd.Columns.Add("Sale_Erp_Code", typeof(string));

        dsSalesForce = dr.rpPrdwiseDrBusView(sfCode, divcode, FMonth, FYear, TMonth, TYear, basedOn);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            var rsMSL_code = dsSalesForce.Tables[0].AsEnumerable()
                            .Select(row => new
                            {
                                Product_Code = row.Field<string>("Product_Code"),
                                Product_Brd_Name = row.Field<string>("Product_Brd_Name"),
                                Product_Sale_Unit = row.Field<string>("Product_Sale_Unit"),
                                //Sale_Erp_Code = row.Field<string>("Sale_Erp_Code"),
                                ListedDrCode = row.Field<decimal>("ListedDrCode"),
                                ListedDr_Name = row.Field<string>("ListedDr_Name")
                            }).Distinct();

            if (rsMSL_code.Any())
            {
                foreach (var item in rsMSL_code)
                {
                    DataRow drV = dtPrd.NewRow();
                    drV["Product_Code"] = item.Product_Code;
                    drV["Product_Brd_Name"] = item.Product_Brd_Name;
                    drV["Product_Sale_Unit"] = item.Product_Sale_Unit;
                    //drV["Sale_Erp_Code"] = item.Sale_Erp_Code;
                    drV["ListedDrCode"] = item.ListedDrCode;
                    drV["ListedDr_Name"] = item.ListedDr_Name;
                    dtPrd.Rows.Add(drV);
                }

                rowRepeaterDr.DataSource = dtPrd;
                rowRepeaterDr.DataBind();

                int slno = 1;
                foreach (RepeaterItem item in rowRepeaterDr.Items)
                {
                    int index = item.ItemIndex;
                    Label lblSl_No = item.FindControl("lblSl_No") as Label;

                    if (index == 0)
                    {
                        lblSl_No.Text = slno.ToString();
                        slno++;
                    }
                    else if (index > 0)
                    {
                        if (((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblDrCode")).Text != ((Label)rowRepeaterDr.Items[item.ItemIndex - 1].FindControl("lblDrCode")).Text)
                        {
                            ((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblSl_No")).Text = slno.ToString();
                            slno++;
                        }
                        else
                        {
                            ((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblSl_No")).Text = "";
                        }
                    }

                    if (index > 0)
                    {
                        if (((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblDrCode")).Text == ((Label)rowRepeaterDr.Items[item.ItemIndex - 1].FindControl("lblDrCode")).Text)
                        {
                            ((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblDrName")).Text = "";
                        }
                        else
                        {
                            ((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblDrName")).Text = ((Label)rowRepeaterDr.Items[item.ItemIndex].FindControl("lblDrName")).Text;
                        }
                    }
                }
            }
        }
        else
        {
            rowRepeaterDr.DataSource = dsSalesForce;
            rowRepeaterDr.DataBind();
        }
    }
    #endregion

    #region FillPrdwiseLstDr
    private void FillPrdwiseLstDr()
    {
        SalesForce sf = new SalesForce();
        ListedDR dr = new ListedDR();
        Product objProduct = new Product();
        DataSet drDetails = new DataSet();

        dtPrd = null;
        dtPrd = new DataTable();
        dtPrd.Columns.Add("Product_Brd_Code", typeof(string));
        dtPrd.Columns.Add("Product_Brd_Name", typeof(string));
        dtPrd.Columns.Add("Product_Sale_Unit", typeof(string));
        //dtPrd.Columns.Add("Sale_Erp_Code", typeof(string));
        dtPrd.Columns.Add("ListedDrCode", typeof(decimal));
        dtPrd.Columns.Add("ListedDr_Name", typeof(string));

        dsSalesForce = dr.rpDrwisePrdBusView(sfCode, divcode, FMonth, FYear, TMonth, TYear, state_code, basedOn);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            var rsMSL_code = dsSalesForce.Tables[0].AsEnumerable()
                            .Select(row => new
                            {
                                Product_Brd_Code = row.Field<string>("Product_Brd_Code"),
                                Product_Brd_Name = row.Field<string>("Product_Brd_Name"),
                                Product_Sale_Unit = row.Field<string>("Product_Sale_Unit"),
                                //Sale_Erp_Code = row.Field<string>("Sale_Erp_Code"),
                                ListedDrCode = row.Field<decimal>("ListedDrCode"),
                                ListedDr_Name = row.Field<string>("ListedDr_Name")
                            }).Distinct();

            if (rsMSL_code.Any())
            {
                foreach (var item in rsMSL_code)
                {
                    DataRow drV = dtPrd.NewRow();
                    drV["Product_Brd_Code"] = item.Product_Brd_Code;
                    drV["Product_Brd_Name"] = item.Product_Brd_Name;
                    drV["Product_Sale_Unit"] = item.Product_Sale_Unit;
                    //drV["Sale_Erp_Code"] = item.Sale_Erp_Code;
                    drV["ListedDrCode"] = item.ListedDrCode;
                    drV["ListedDr_Name"] = item.ListedDr_Name;
                    dtPrd.Rows.Add(drV);
                }

                rowRepeaterP.DataSource = dtPrd;
                rowRepeaterP.DataBind();

                int slno = 1;
                foreach (RepeaterItem item in rowRepeaterP.Items)
                {
                    int index = item.ItemIndex;
                    Label lblSl_No = item.FindControl("lblSl_No") as Label;

                    if (index == 0)
                    {
                        lblSl_No.Text = slno.ToString();
                        slno++;
                    }
                    else if (index > 0)
                    {
                        if (((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("Product_Brd_Code")).Text != ((Label)rowRepeaterP.Items[item.ItemIndex - 1].FindControl("Product_Brd_Code")).Text)
                        {
                            ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblSl_No")).Text = slno.ToString();
                            slno++;
                        }
                        else
                        {
                            ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblSl_No")).Text = "";
                        }
                    }

                    if (index > 0)
                    {
                        if (((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("Product_Brd_Code")).Text == ((Label)rowRepeaterP.Items[item.ItemIndex - 1].FindControl("Product_Brd_Code")).Text)
                        {
                            ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("Product_Brd_Name")).Text = "";
                            ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblProduct_Sale_Unit")).Text = "";
                            //((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text = "";
                        }
                        else
                        {
                            ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("Product_Brd_Name")).Text = ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("Product_Brd_Name")).Text;
                            ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblProduct_Sale_Unit")).Text = ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblProduct_Sale_Unit")).Text;
                            //((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text = ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text;

                            //if (((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text == "")
                            //{
                            //    ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text = "";
                            //}
                            //else
                            //{
                            //    ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text = ((Label)rowRepeaterP.Items[item.ItemIndex].FindControl("lblErp_Code")).Text;
                            //}
                        }
                    }
                }
            }
        }
        else
        {
            rowRepeaterP.DataSource = dsSalesForce;
            rowRepeaterP.DataBind();
        }
    }
    #endregion

    #region rowRepeaterP_ItemBound
    int slno = 1;
    protected void rowRepeaterP_ItemBound(object sender, RepeaterItemEventArgs e)
    {
        int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth1 = Convert.ToInt32(FMonth);
        int cyear1 = Convert.ToInt32(FYear);

        SalesForce sf = new SalesForce();
        DataSet dsMonth = new DataSet();
        dsMonth.Tables.Add(new DataTable());
        dsMonth.Tables[0].Columns.Add("Period", typeof(System.String));

        ListedDR dr = new ListedDR();
        DataSet dsQty = new DataSet();

        dsQty = dr.rpDrwisePrdBusView(sfCode, divcode, FMonth, FYear, TMonth, TYear, state_code, basedOn);

        DataSet dsMonthVal = new DataSet();
        dsMonthVal.Tables.Add(new DataTable());
        dsMonthVal.Tables[0].Columns.Add("Qty", typeof(System.Double));
        dsMonthVal.Tables[0].Columns.Add("Val", typeof(System.Double));

        DataSet dsMonthValFoo = new DataSet();
        dsMonthValFoo.Tables.Add(new DataTable());
        dsMonthValFoo.Tables[0].Columns.Add("Qty", typeof(System.Double));
        dsMonthValFoo.Tables[0].Columns.Add("Val", typeof(System.Double));

        if (e.Item.ItemType == ListItemType.Header)
        {
            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    string s = sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1;
                    DataRow row = dsMonth.Tables[0].NewRow();
                    dsMonth.Tables[0].Rows.Add(row);
                    dsMonth.Tables[0].Rows[j - 1][0] = s;

                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }

            Repeater headerRepeater1 = e.Item.FindControl("headerRepeater1") as Repeater;
            headerRepeater1.DataSource = dsMonth;
            headerRepeater1.DataBind();

            Repeater headerRepeater3 = e.Item.FindControl("headerRepeater3") as Repeater;
            headerRepeater3.DataSource = dsMonth;
            headerRepeater3.DataBind();
        }
        else if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            int index = e.Item.ItemIndex;
            Label lblProduct_Detail_Code = e.Item.FindControl("lblProduct_Detail_Code") as Label;
            Label lblDrCode = e.Item.FindControl("lblDrCode") as Label;
            Label lblTot_Value_Qty = e.Item.FindControl("lblTot_Value_Qty") as Label;
            Label lblTot_Value_Val = e.Item.FindControl("lblTot_Value_Val") as Label;
            string prd_Code = lblProduct_Detail_Code.Text;

            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            for (int j = 1; j <= months1 + 1; j++)
            {
                var rsTr_Name = from rowVal in dsQty.Tables[0].AsEnumerable()
                                where rowVal.Field<string>("Product_Brd_Code") == prd_Code
                                && rowVal.Field<decimal>("ListedDrCode") == Convert.ToDecimal(lblDrCode.Text)
                                && rowVal.Field<string>("Trans_Month") == cmonth1.ToString()
                                && rowVal.Field<int>("Trans_Year") == cyear1
                                select new
                                {
                                    Product_Quantity = rowVal.Field<int>("Product_Quantity"),
                                    Value = rowVal.Field<double>("Value"),
                                };
                if (rsTr_Name.Any())
                {
                    DataRow row = dsMonthVal.Tables[0].NewRow();
                    dsMonthVal.Tables[0].Rows.Add(row);

                    foreach (var element in rsTr_Name)
                    {
                        row["Qty"] = rsTr_Name.FirstOrDefault().Product_Quantity.ToString();
                        row["Val"] = rsTr_Name.FirstOrDefault().Value.ToString();
                    }
                }
                else
                {
                    DataRow row = dsMonthVal.Tables[0].NewRow();
                    dsMonthVal.Tables[0].Rows.Add(row);

                    row["Qty"] = "0";
                    row["Val"] = "0";
                }

                cmonth1 = cmonth1 + 1;
                if (cmonth1 == 13)
                {
                    cmonth1 = 1;
                    cyear1 = cyear1 + 1;
                }
            }

            Repeater columnRepeater = e.Item.FindControl("columnRepeater") as Repeater;
            columnRepeater.DataSource = dsMonthVal;
            columnRepeater.DataBind();

            foreach (RepeaterItem item in columnRepeater.Items)
            {
                double tTot_Value_Qty1 = 0;
                double tTot_Value_Val1 = 0;
                int counter = 0;
                counter = columnRepeater.Items.Count;

                for (int i = 0; i <= counter - 1; i++)
                {
                    double Qty = 0;
                    Qty = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblQty")).Text);
                    tTot_Value_Qty1 += Qty;

                    double Sec_Sale_Val = 0;
                    Sec_Sale_Val = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblVal")).Text);
                    tTot_Value_Val1 += Sec_Sale_Val;
                }

                lblTot_Value_Qty.Text = tTot_Value_Qty1.ToString();
                lblTot_Value_Val.Text = tTot_Value_Val1.ToString();
            }
        }
        else if (e.Item.ItemType == ListItemType.Footer)
        {
            Label lblTot_Value_Qty = e.Item.FindControl("lbltTot_Value_Qty") as Label;
            Label lblTot_Value_Val = e.Item.FindControl("lbltTot_Value_Val") as Label;

            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            for (int j = 1; j <= months1 + 1; j++)
            {
                var rsTr_Name = from rowVal in dsQty.Tables[0].AsEnumerable()
                                where rowVal.Field<string>("Trans_Month") == cmonth1.ToString()
                                && rowVal.Field<int>("Trans_Year") == cyear1
                                group rowVal by rowVal.Field<string>("Trans_Month") into g
                                select new
                                {
                                    Qty = g.Sum(x => x.Field<int>("Product_Quantity")),
                                    Val = g.Sum(x => x.Field<double>("Value"))
                                };

                if (rsTr_Name.Any())
                {
                    DataRow row = dsMonthValFoo.Tables[0].NewRow();
                    dsMonthValFoo.Tables[0].Rows.Add(row);

                    foreach (var element in rsTr_Name)
                    {
                        row["Qty"] = rsTr_Name.FirstOrDefault().Qty.ToString();
                        row["Val"] = rsTr_Name.FirstOrDefault().Val.ToString();
                    }
                }
                else
                {
                    DataRow row = dsMonthValFoo.Tables[0].NewRow();
                    dsMonthValFoo.Tables[0].Rows.Add(row);

                    row["Qty"] = "0";
                    row["Val"] = "0";
                }

                cmonth1 = cmonth1 + 1;
                if (cmonth1 == 13)
                {
                    cmonth1 = 1;
                    cyear1 = cyear1 + 1;
                }
            }

            Repeater columnRepeater = e.Item.FindControl("columnRepeater1") as Repeater;
            columnRepeater.DataSource = dsMonthValFoo;
            columnRepeater.DataBind();

            foreach (RepeaterItem item in columnRepeater.Items)
            {
                double tTot_Value_Qty1 = 0;
                double tTot_Value_Val1 = 0;
                int counter = 0;
                counter = columnRepeater.Items.Count;

                for (int i = 0; i <= counter - 1; i++)
                {
                    double Qty = 0;
                    Qty = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblQty")).Text);
                    tTot_Value_Qty1 += Qty;

                    double Sec_Sale_Val = 0;
                    Sec_Sale_Val = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblVal")).Text);
                    tTot_Value_Val1 += Sec_Sale_Val;
                }
                lblTot_Value_Qty.Text = tTot_Value_Qty1.ToString();
                lblTot_Value_Val.Text = tTot_Value_Val1.ToString();
            }
        }
    }
    #endregion

    #region rowRepeaterDr_ItemDataBound
    protected void rowRepeaterDr_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth1 = Convert.ToInt32(FMonth);
        int cyear1 = Convert.ToInt32(FYear);

        SalesForce sf = new SalesForce();
        DataSet dsMonth = new DataSet();
        dsMonth.Tables.Add(new DataTable());
        dsMonth.Tables[0].Columns.Add("Period", typeof(System.String));

        ListedDR dr = new ListedDR();
        DataSet dsQty = new DataSet();

        dsQty = dr.rpPrdwiseDrBusView(sfCode, divcode, FMonth, FYear, TMonth, TYear, basedOn);

        DataSet dsMonthVal = new DataSet();
        dsMonthVal.Tables.Add(new DataTable());
        dsMonthVal.Tables[0].Columns.Add("Qty", typeof(System.Double));
        dsMonthVal.Tables[0].Columns.Add("Val", typeof(System.Double));

        DataSet dsMonthValFoo = new DataSet();
        dsMonthValFoo.Tables.Add(new DataTable());
        dsMonthValFoo.Tables[0].Columns.Add("Qty", typeof(System.Double));
        dsMonthValFoo.Tables[0].Columns.Add("Val", typeof(System.Double));

        if (e.Item.ItemType == ListItemType.Header)
        {
            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            if (months1 >= 0)
            {
                for (int j = 1; j <= months1 + 1; j++)
                {
                    string s = sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1;
                    DataRow row = dsMonth.Tables[0].NewRow();
                    dsMonth.Tables[0].Rows.Add(row);
                    dsMonth.Tables[0].Rows[j - 1][0] = s;

                    cmonth1 = cmonth1 + 1;
                    if (cmonth1 == 13)
                    {
                        cmonth1 = 1;
                        cyear1 = cyear1 + 1;
                    }
                }
            }

            Repeater headerRepeater1 = e.Item.FindControl("headerRepeater1") as Repeater;
            headerRepeater1.DataSource = dsMonth;
            headerRepeater1.DataBind();

            Repeater headerRepeater3 = e.Item.FindControl("headerRepeater3") as Repeater;
            headerRepeater3.DataSource = dsMonth;
            headerRepeater3.DataBind();
        }
        else if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Label lblDrCode = e.Item.FindControl("lblDrCode") as Label;
            Label lblProduct_Detail_Code = e.Item.FindControl("lblProduct_Detail_Code") as Label;
            Label lblTot_Value_Qty = e.Item.FindControl("lblTot_Value_Qty") as Label;
            Label lblTot_Value_Val = e.Item.FindControl("lblTot_Value_Val") as Label;
            string prd_Code = lblProduct_Detail_Code.Text;

            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            for (int j = 1; j <= months1 + 1; j++)
            {
                var rsTr_Name = from rowVal in dsQty.Tables[0].AsEnumerable()
                                where rowVal.Field<string>("Product_Code") == prd_Code
                                && rowVal.Field<decimal>("ListedDrCode") == Convert.ToDecimal(lblDrCode.Text)
                                && rowVal.Field<string>("Trans_Month") == cmonth1.ToString()
                                && rowVal.Field<int>("Trans_Year") == cyear1
                                select new
                                {
                                    Product_Quantity = rowVal.Field<int>("Product_Quantity"),
                                    Value = rowVal.Field<double>("Value")
                                };

                if (rsTr_Name.Any())
                {
                    DataRow row = dsMonthVal.Tables[0].NewRow();
                    dsMonthVal.Tables[0].Rows.Add(row);

                    foreach (var element in rsTr_Name)
                    {
                        row["Qty"] = rsTr_Name.FirstOrDefault().Product_Quantity.ToString();
                        row["Val"] = rsTr_Name.FirstOrDefault().Value.ToString();
                    }
                }
                else
                {
                    DataRow row = dsMonthVal.Tables[0].NewRow();
                    dsMonthVal.Tables[0].Rows.Add(row);

                    row["Qty"] = "0";
                    row["Val"] = "0";
                }

                cmonth1 = cmonth1 + 1;
                if (cmonth1 == 13)
                {
                    cmonth1 = 1;
                    cyear1 = cyear1 + 1;
                }
            }

            Repeater columnRepeater = e.Item.FindControl("columnRepeater") as Repeater;
            columnRepeater.DataSource = dsMonthVal;
            columnRepeater.DataBind();

            foreach (RepeaterItem item in columnRepeater.Items)
            {
                double tTot_Value_Qty1 = 0;
                double tTot_Value_Val1 = 0;
                int counter = 0;
                counter = columnRepeater.Items.Count;

                for (int i = 0; i <= counter - 1; i++)
                {
                    double Qty = 0;
                    Qty = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblQty")).Text);
                    tTot_Value_Qty1 += Qty;

                    double Sec_Sale_Val = 0;
                    Sec_Sale_Val = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblVal")).Text);
                    tTot_Value_Val1 += Sec_Sale_Val;
                }

                lblTot_Value_Qty.Text = tTot_Value_Qty1.ToString();
                lblTot_Value_Val.Text = tTot_Value_Val1.ToString();
            }
        }
        else if (e.Item.ItemType == ListItemType.Footer)
        {
            Label lblTot_Value_Qty = e.Item.FindControl("lbltTot_Value_Qty") as Label;
            Label lblTot_Value_Val = e.Item.FindControl("lbltTot_Value_Val") as Label;

            months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
            cmonth1 = Convert.ToInt32(FMonth);
            cyear1 = Convert.ToInt32(FYear);

            for (int j = 1; j <= months1 + 1; j++)
            {
                var rsTr_Name = from rowVal in dsQty.Tables[0].AsEnumerable()
                                where rowVal.Field<string>("Trans_Month") == cmonth1.ToString()
                                && rowVal.Field<int>("Trans_Year") == cyear1
                                group rowVal by rowVal.Field<string>("Trans_Month") into g
                                select new
                                {
                                    Qty = g.Sum(x => x.Field<int>("Product_Quantity")),
                                    Val = g.Sum(x => x.Field<double>("Value"))
                                };

                if (rsTr_Name.Any())
                {
                    DataRow row = dsMonthValFoo.Tables[0].NewRow();
                    dsMonthValFoo.Tables[0].Rows.Add(row);

                    foreach (var element in rsTr_Name)
                    {
                        row["Qty"] = rsTr_Name.FirstOrDefault().Qty.ToString();
                        row["Val"] = rsTr_Name.FirstOrDefault().Val.ToString();
                    }
                }
                else
                {
                    DataRow row = dsMonthValFoo.Tables[0].NewRow();
                    dsMonthValFoo.Tables[0].Rows.Add(row);

                    row["Qty"] = "0";
                    row["Val"] = "0";
                }

                cmonth1 = cmonth1 + 1;
                if (cmonth1 == 13)
                {
                    cmonth1 = 1;
                    cyear1 = cyear1 + 1;
                }
            }

            Repeater columnRepeater = e.Item.FindControl("columnRepeater1") as Repeater;
            columnRepeater.DataSource = dsMonthValFoo;
            columnRepeater.DataBind();

            foreach (RepeaterItem item in columnRepeater.Items)
            {
                double tTot_Value_Qty1 = 0;
                double tTot_Value_Val1 = 0;
                int counter = 0;
                counter = columnRepeater.Items.Count;

                for (int i = 0; i <= counter - 1; i++)
                {
                    double Qty = 0;
                    Qty = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblQty")).Text);
                    tTot_Value_Qty1 += Qty;

                    double Sec_Sale_Val = 0;
                    Sec_Sale_Val = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblVal")).Text);
                    tTot_Value_Val1 += Sec_Sale_Val;
                }
                lblTot_Value_Qty.Text = tTot_Value_Qty1.ToString();
                lblTot_Value_Val.Text = tTot_Value_Val1.ToString();
            }
        }
    }
    #endregion

    //#region rowRepeaterLstDrTotBus_ItemDataBound
    //protected void rowRepeaterLstDrTotBus_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //    int months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
    //    int cmonth1 = Convert.ToInt32(FMonth);
    //    int cyear1 = Convert.ToInt32(FYear);

    //    SalesForce sf = new SalesForce();
    //    DataSet dsMonth = new DataSet();
    //    dsMonth.Tables.Add(new DataTable());
    //    dsMonth.Tables[0].Columns.Add("Period", typeof(System.String));

    //    ListedDR dr = new ListedDR();
    //    DataSet dsQty = new DataSet();

    //    dsQty = dr.Trans_ListedDr_Tot_Bus_Val_View(sfCode, divcode, FMonth, FYear, TMonth, TYear, basedOn);

    //    DataSet dsMonthVal = new DataSet();
    //    dsMonthVal.Tables.Add(new DataTable());
    //    dsMonthVal.Tables[0].Columns.Add("Val", typeof(System.Double));

    //    DataSet dsMonthValFoo = new DataSet();
    //    dsMonthValFoo.Tables.Add(new DataTable());
    //    dsMonthValFoo.Tables[0].Columns.Add("Val", typeof(System.Double));

    //    if (e.Item.ItemType == ListItemType.Header)
    //    {
    //        months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
    //        cmonth1 = Convert.ToInt32(FMonth);
    //        cyear1 = Convert.ToInt32(FYear);

    //        if (months1 >= 0)
    //        {
    //            for (int j = 1; j <= months1 + 1; j++)
    //            {
    //                string s = sf.getMonthName(cmonth1.ToString()).Substring(0, 3) + " - " + cyear1;
    //                DataRow row = dsMonth.Tables[0].NewRow();
    //                dsMonth.Tables[0].Rows.Add(row);
    //                dsMonth.Tables[0].Rows[j - 1][0] = s;

    //                cmonth1 = cmonth1 + 1;
    //                if (cmonth1 == 13)
    //                {
    //                    cmonth1 = 1;
    //                    cyear1 = cyear1 + 1;
    //                }
    //            }
    //        }

    //        Repeater headerRepeater1 = e.Item.FindControl("headerRepeater1") as Repeater;
    //        headerRepeater1.DataSource = dsMonth;
    //        headerRepeater1.DataBind();

    //        Repeater headerRepeater3 = e.Item.FindControl("headerRepeater3") as Repeater;
    //        headerRepeater3.DataSource = dsMonth;
    //        headerRepeater3.DataBind();
    //    }
    //    else if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    //    {
    //        Label lblListedDrCode = e.Item.FindControl("lblListedDrCode") as Label;
    //        Label lblTot_Value_Val = e.Item.FindControl("lblTot_Value_Val") as Label;
    //        string LstdDrCode = lblListedDrCode.Text;

    //        months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
    //        cmonth1 = Convert.ToInt32(FMonth);
    //        cyear1 = Convert.ToInt32(FYear);

    //        for (int j = 1; j <= months1 + 1; j++)
    //        {
    //            var rsTr_Name = dsQty.Tables[0].AsEnumerable()
    //                            .Where(r => r.Field<decimal>("ListedDrCode") == Convert.ToDecimal(lblListedDrCode.Text)
    //                            && r.Field<string>("Trans_Month") == cmonth1.ToString()
    //                            && r.Field<int>("Trans_Year") == cyear1)
    //                            .Sum(r => r.Field<double>("Value"));

    //            if (rsTr_Name != null)
    //            {
    //                DataRow row = dsMonthVal.Tables[0].NewRow();
    //                dsMonthVal.Tables[0].Rows.Add(row);

    //                row["Val"] = rsTr_Name.ToString();
    //            }
    //            else
    //            {
    //                DataRow row = dsMonthVal.Tables[0].NewRow();
    //                dsMonthVal.Tables[0].Rows.Add(row);

    //                row["Val"] = "0";
    //            }

    //            cmonth1 = cmonth1 + 1;
    //            if (cmonth1 == 13)
    //            {
    //                cmonth1 = 1;
    //                cyear1 = cyear1 + 1;
    //            }
    //        }

    //        Repeater columnRepeater = e.Item.FindControl("columnRepeater") as Repeater;
    //        columnRepeater.DataSource = dsMonthVal;
    //        columnRepeater.DataBind();

    //        foreach (RepeaterItem item in columnRepeater.Items)
    //        {
    //            double tTot_Value_Val1 = 0;
    //            int counter = 0;
    //            counter = columnRepeater.Items.Count;

    //            for (int i = 0; i <= counter - 1; i++)
    //            {
    //                double Sec_Sale_Val = 0;
    //                Sec_Sale_Val = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblVal")).Text);
    //                tTot_Value_Val1 += Sec_Sale_Val;
    //            }
    //            lblTot_Value_Val.Text = tTot_Value_Val1.ToString();
    //        }
    //    }
    //    else if (e.Item.ItemType == ListItemType.Footer)
    //    {
    //        Label lblTot_Value_Val = e.Item.FindControl("lbltTot_Value_Val") as Label;

    //        months1 = (Convert.ToInt32(TYear) - Convert.ToInt32(FYear)) * 12 + Convert.ToInt32(TMonth) - Convert.ToInt32(FMonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
    //        cmonth1 = Convert.ToInt32(FMonth);
    //        cyear1 = Convert.ToInt32(FYear);

    //        for (int j = 1; j <= months1 + 1; j++)
    //        {
    //            var rsTr_Name = from rowVal in dsQty.Tables[0].AsEnumerable()
    //                            where rowVal.Field<string>("Trans_Month") == cmonth1.ToString()
    //                            && rowVal.Field<int>("Trans_Year") == cyear1
    //                            group rowVal by rowVal.Field<string>("Trans_Month") into g
    //                            select new
    //                            {
    //                                Val = g.Sum(x => x.Field<double>("Value"))
    //                            };

    //            if (rsTr_Name.Any())
    //            {
    //                DataRow row = dsMonthValFoo.Tables[0].NewRow();
    //                dsMonthValFoo.Tables[0].Rows.Add(row);

    //                foreach (var element in rsTr_Name)
    //                {
    //                    row["Val"] = rsTr_Name.FirstOrDefault().Val.ToString();
    //                }
    //            }
    //            else
    //            {
    //                DataRow row = dsMonthValFoo.Tables[0].NewRow();
    //                dsMonthValFoo.Tables[0].Rows.Add(row);
                    
    //                row["Val"] = "0";
    //            }

    //            cmonth1 = cmonth1 + 1;
    //            if (cmonth1 == 13)
    //            {
    //                cmonth1 = 1;
    //                cyear1 = cyear1 + 1;
    //            }
    //        }

    //        Repeater columnRepeater = e.Item.FindControl("columnRepeater1") as Repeater;
    //        columnRepeater.DataSource = dsMonthValFoo;
    //        columnRepeater.DataBind();

    //        foreach (RepeaterItem item in columnRepeater.Items)
    //        {
    //            double tTot_Value_Val1 = 0;
    //            int counter = 0;
    //            counter = columnRepeater.Items.Count;

    //            for (int i = 0; i <= counter - 1; i++)
    //            {
    //                double Sec_Sale_Val = 0;
    //                Sec_Sale_Val = Convert.ToDouble(((Label)columnRepeater.Items[i].FindControl("lblVal")).Text);
    //                tTot_Value_Val1 += Sec_Sale_Val;
    //            }
    //            lblTot_Value_Val.Text = tTot_Value_Val1.ToString();
    //        }
    //    }
    //}
    //#endregion

    #region rbtnBased_SelectedIndexChanged
    protected void rbtnBased_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnBased.SelectedValue == "1")
        {
            gvLstDrTotBus.Visible = true;
            rowRepeaterDr.Visible = false;
            rowRepeaterP.Visible = false;
            LstdDrTotBusValue();
        }
        else if (rbtnBased.SelectedValue == "2")
        {
            gvLstDrTotBus.Visible = false;
            rowRepeaterP.Visible = true;
            rowRepeaterDr.Visible = false;
            FillPrdwiseLstDr();
        }
        else if (rbtnBased.SelectedValue == "3")
        {
            gvLstDrTotBus.Visible = false;
            rowRepeaterDr.Visible = true;
            rowRepeaterP.Visible = false;
            FillLstDrwisePrd();
        }
    }
    #endregion
}
