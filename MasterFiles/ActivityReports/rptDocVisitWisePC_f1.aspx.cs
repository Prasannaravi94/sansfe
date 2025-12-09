using System;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Text;
using Bus_EReport;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Web.Script.Services;
using System.Net;

public partial class MasterFiles_ActivityReports_Default_f1 : System.Web.UI.Page
{
    string Doc_Code = string.Empty;
    int IMonth;
    int IYear;
    string Doc_Name = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        Doc_Code = Request.QueryString["Doc_Code"].ToString();
        IMonth = Convert.ToInt16(Request.QueryString["Imonth"].ToString());
        IYear = Convert.ToInt16(Request.QueryString["IYear"].ToString());
        Doc_Name = Request.QueryString["Doc_Name"].ToString();
        lblDoc.Text = "Doctor Name : " + Doc_Name;
        System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
         string strMonthName = mfi.GetMonthName(IMonth).ToString();

        Session["Doc_Code"] = Doc_Code;
        Session["IMonth"] = IMonth;
        Session["IYear"] = IYear;

        lblHead.Text ="RCPA Doctor Wise For " + strMonthName + " - " + IYear;

        FillVisit();
    }

    private void FillVisit()
    {
        int iCount = -1;
        SalesForce sf = new SalesForce();
        DataSet ds = new DataSet();

       

        ds = sf.sp_GetDocVisitWisePC(Doc_Code, IMonth.ToString(), IYear.ToString());
        if (ds.Tables[0].Rows.Count > 0)
        {
           
            iCount = 0;
            foreach (DataRow drdoctor in ds.Tables[0].Rows)
            {

                iCount += 1;
                Table tbldetail_main3 = new Table();
                tbldetail_main3.BorderStyle = BorderStyle.None;
                tbldetail_main3.Width = 500;
                TableRow tr_det_head_main3 = new TableRow();
                TableCell tc_det_head_main3 = new TableCell();
                tc_det_head_main3.Width = 100;
                Literal lit_det_main3 = new Literal();
                lit_det_main3.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                tc_det_head_main3.Controls.Add(lit_det_main3);
                tr_det_head_main3.Cells.Add(tc_det_head_main3);

                TableCell tc_det_head_main4 = new TableCell();
                tc_det_head_main4.Width = 500;


                Table tbl = new Table();
                tbl.Width = 1000;
                tbl.Style.Add("Align", "Center");

                TableRow tr_day = new TableRow();
                tr_day.Style.Add("font-size", "8pt");
                tr_day.Style.Add("font-family", "Verdana");
                TableCell tc_day = new TableCell();
                tc_day.BorderStyle = BorderStyle.None;
               
                tc_day.HorizontalAlign = HorizontalAlign.Center;

                HyperLink lit_day = new HyperLink();
                lit_day.Text = "<u><b>" + "<span style='color:Red'>" + "Visit :" + iCount + "</span>" + "</b></u>";



                tc_day.Controls.Add(lit_day);
                tr_day.Cells.Add(tc_day);
                tbl.Rows.Add(tr_day);

                tc_det_head_main4.Controls.Add(tbl);
                tr_det_head_main3.Cells.Add(tc_det_head_main4);
                tbldetail_main3.Rows.Add(tr_det_head_main3);
                form1.Controls.Add(tbldetail_main3);


                Table tbldetail_main = new Table();
                tbldetail_main.BorderStyle = BorderStyle.None;
                tbldetail_main.Width = 500;
                TableRow tr_det_head_main = new TableRow();
                TableCell tc_det_head_main = new TableCell();
                tc_det_head_main.Width = 100;
                Literal lit_det_main = new Literal();
                lit_det_main.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                tc_det_head_main.Controls.Add(lit_det_main);
                tr_det_head_main.Cells.Add(tc_det_head_main);

                TableCell tc_det_head_main2 = new TableCell();
                tc_det_head_main2.Width = 500;

                Table tbldetail = new Table();
                tbldetail.BorderStyle = BorderStyle.Solid;
                tbldetail.BorderWidth = 1;
                tbldetail.GridLines = GridLines.Both;
                tbldetail.Width = 1000;
                tbldetail.Style.Add("border-collapse", "collapse");
                tbldetail.Style.Add("border", "solid 1px Black");

                DataSet dsPon = new DataSet();
                SalesForce sfPon = new SalesForce();
                dsPon = sfPon.sp_GetDocVisitWisePonten(drdoctor["RCPA_Date"].ToString(), drdoctor["PK_ID"].ToString());

                if (dsPon.Tables[0].Rows.Count > 0)
                {
                    TableRow tr_det_head = new TableRow();

                    TableCell tc_DocName = new TableCell();
                    tc_DocName.BorderStyle = BorderStyle.Solid;
                    tc_DocName.BorderWidth = 0;
                    tc_DocName.HorizontalAlign = HorizontalAlign.Center;
                    Literal lit_DocName = new Literal();
                    lit_DocName.Text = "<b> Name</b>";
                    tc_DocName.Attributes.Add("Class", "tr_det_head");
                    tc_DocName.Controls.Add(lit_DocName);
                    tr_det_head.Cells.Add(tc_DocName);

                    TableCell tc_Qty = new TableCell();
                    tc_Qty.BorderStyle = BorderStyle.Solid;
                    tc_Qty.BorderWidth = 0;
                    tc_Qty.HorizontalAlign = HorizontalAlign.Center;
                    Literal lit_Qty = new Literal();
                    lit_Qty.Text = "<b>Qty</b>";
                    tc_Qty.Attributes.Add("Class", "tr_det_head");
                    tc_Qty.Controls.Add(lit_Qty);
                    tr_det_head.Cells.Add(tc_Qty);

                    TableCell tc_Rate = new TableCell();
                    tc_Rate.BorderStyle = BorderStyle.Solid;
                    tc_Rate.BorderWidth = 0;
                    tc_Rate.HorizontalAlign = HorizontalAlign.Center;
                    Literal lit_Rate = new Literal();
                    lit_Rate.Text = "<b>Rate</b>";
                    tc_Rate.Attributes.Add("Class", "tr_det_head");
                    tc_Rate.Controls.Add(lit_Rate);
                    tr_det_head.Cells.Add(tc_Rate);

                    TableCell tc_Value = new TableCell();
                    tc_Value.BorderStyle = BorderStyle.Solid;
                    tc_Value.BorderWidth = 0;
                    tc_Value.HorizontalAlign = HorizontalAlign.Center;
                    Literal lit_Value = new Literal();
                    lit_Value.Text = "<b>Value</b>";
                    tc_Value.Attributes.Add("Class", "tr_det_head");
                    tc_Value.Controls.Add(lit_Value);
                    tr_det_head.Cells.Add(tc_Value);

                    tbldetail.Rows.Add(tr_det_head);

                    foreach (DataRow drdoctorEach in dsPon.Tables[0].Rows)
                    {
                        TableRow tr_det_sno = new TableRow();
                        tr_det_sno.Style.Add("font-size", "8pt");
                        tr_det_sno.Style.Add("font-family", "Verdana");
                        TableCell tc_OPName = new TableCell();
                        //iCount += 1;
                        Literal lit_OPName = new Literal();
                        lit_OPName.Text = "<center>" + drdoctorEach["OPName"] + "</center>";
                        tc_OPName.Attributes.Add("Class", "tbldetail_Data");
                        tc_OPName.BorderStyle = BorderStyle.Solid;
                        tc_OPName.BorderWidth = 1;
                        tc_OPName.Controls.Add(lit_OPName);
                        tr_det_sno.Cells.Add(tc_OPName);

                        TableCell tc_OPQty = new TableCell();
                        //iCount += 1;
                        Literal lit_OPQty = new Literal();
                        lit_OPQty.Text = "<center>" + drdoctorEach["OPQty"] + "</center>";
                        tc_OPQty.Attributes.Add("Class", "tbldetail_Data");
                        tc_OPQty.BorderStyle = BorderStyle.Solid;
                        tc_OPQty.BorderWidth = 1;
                        tc_OPQty.Controls.Add(lit_OPQty);
                        tr_det_sno.Cells.Add(tc_OPQty);

                        TableCell tc_OPRate = new TableCell();
                        //iCount += 1;
                        Literal lit_OPRate = new Literal();
                        lit_OPRate.Text = "<center>" + drdoctorEach["OPRate"] + "</center>";
                        tc_OPRate.Attributes.Add("Class", "tbldetail_Data");
                        tc_OPRate.BorderStyle = BorderStyle.Solid;
                        tc_OPRate.BorderWidth = 1;
                        tc_OPRate.Controls.Add(lit_OPRate);
                        tr_det_sno.Cells.Add(tc_OPRate);

                        TableCell tc_OPValue = new TableCell();
                        //iCount += 1;
                        Literal lit_OPValue = new Literal();
                        lit_OPValue.Text = "<center>" + drdoctorEach["OPValue"] + "</center>";
                        tc_OPValue.Attributes.Add("Class", "tbldetail_Data");
                        tc_OPValue.BorderStyle = BorderStyle.Solid;
                        tc_OPValue.BorderWidth = 1;
                        tc_OPValue.Controls.Add(lit_OPValue);
                        tr_det_sno.Cells.Add(tc_OPValue);

                        tbldetail.Rows.Add(tr_det_sno);
                    }

                }

                tc_det_head_main2.Controls.Add(tbldetail);
                tr_det_head_main.Cells.Add(tc_det_head_main2);
                tbldetail_main.Rows.Add(tr_det_head_main);
                form1.Controls.Add(tbldetail_main);


                Table tbldetail_main5 = new Table();
                tbldetail_main5.BorderStyle = BorderStyle.None;
                tbldetail_main5.Width = 500;
                TableRow tr_det_head_main5 = new TableRow();
                TableCell tc_det_head_main5 = new TableCell();
                tc_det_head_main5.Width = 100;
                Literal lit_det_main5 = new Literal();
                lit_det_main5.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                tc_det_head_main5.Controls.Add(lit_det_main5);
                tr_det_head_main5.Cells.Add(tc_det_head_main5);

                TableCell tc_det_head_main6 = new TableCell();
                tc_det_head_main6.Width = 500;

                Table tbldetailChe = new Table();
                tbldetailChe.BorderStyle = BorderStyle.Solid;
                tbldetailChe.BorderWidth = 1;
                tbldetailChe.GridLines = GridLines.Both;
                tbldetailChe.Width = 1000;
                tbldetailChe.Style.Add("border-collapse", "collapse");
                tbldetailChe.Style.Add("border", "solid 1px Black");

                DataSet dsCont = new DataSet();  

                foreach (DataRow drdoctor1 in dsPon.Tables[0].Rows)
                {
                    dsCont = sfPon.getDocVisitWiseContri(drdoctor1["PK_ID"].ToString());

                    if (dsCont.Tables[0].Rows.Count > 0)
                    {
                        TableRow tr_det_head = new TableRow();

                        TableCell tc_DocName = new TableCell();
                        tc_DocName.BorderStyle = BorderStyle.Solid;
                        tc_DocName.BorderWidth = 0;
                        tc_DocName.HorizontalAlign = HorizontalAlign.Center;
                        Literal lit_DocName = new Literal();
                        lit_DocName.Text = "<b>Competitor Name</b>";
                        tc_DocName.Attributes.Add("Class", "tr_det_head");
                        tc_DocName.Controls.Add(lit_DocName);
                        tr_det_head.Cells.Add(tc_DocName);

                        TableCell tc_Qty = new TableCell();
                        tc_Qty.BorderStyle = BorderStyle.Solid;
                        tc_Qty.BorderWidth = 0;
                        tc_Qty.HorizontalAlign = HorizontalAlign.Center;
                        Literal lit_Qty = new Literal();
                        lit_Qty.Text = "<b>Qty</b>";
                        tc_Qty.Attributes.Add("Class", "tr_det_head");
                        tc_Qty.Controls.Add(lit_Qty);
                        tr_det_head.Cells.Add(tc_Qty);

                        TableCell tc_Rate = new TableCell();
                        tc_Rate.BorderStyle = BorderStyle.Solid;
                        tc_Rate.BorderWidth = 0;
                        tc_Rate.HorizontalAlign = HorizontalAlign.Center;
                        Literal lit_Rate = new Literal();
                        lit_Rate.Text = "<b>Rate</b>";
                        tc_Rate.Attributes.Add("Class", "tr_det_head");
                        tc_Rate.Controls.Add(lit_Rate);
                        tr_det_head.Cells.Add(tc_Rate);

                        TableCell tc_Value = new TableCell();
                        tc_Value.BorderStyle = BorderStyle.Solid;
                        tc_Value.BorderWidth = 0;
                        tc_Value.HorizontalAlign = HorizontalAlign.Center;
                        Literal lit_Value = new Literal();
                        lit_Value.Text = "<b>Value</b>";
                        tc_Value.Attributes.Add("Class", "tr_det_head");
                        tc_Value.Controls.Add(lit_Value);
                        tr_det_head.Cells.Add(tc_Value);

                        tbldetailChe.Rows.Add(tr_det_head);


                        foreach (DataRow drdoctorEach in dsCont.Tables[0].Rows)
                        {
                            TableRow tr_det_sno = new TableRow();
                            tr_det_sno.Style.Add("font-size", "8pt");
                            tr_det_sno.Style.Add("font-family", "Verdana");
                            tr_det_sno.Style.Add("background-color", "#ffd9b3");
                            TableCell tc_OPName = new TableCell();
                            //iCount += 1;
                            Literal lit_OPName = new Literal();
                            lit_OPName.Text = drdoctorEach["CompName"].ToString();
                            tc_OPName.Attributes.Add("Class", "tbldetail_Data");
                            tc_OPName.BorderStyle = BorderStyle.Solid;
                            tc_OPName.BorderWidth = 1;
                            tc_OPName.Controls.Add(lit_OPName);
                            tr_det_sno.Cells.Add(tc_OPName);

                            TableCell tc_OPQty = new TableCell();
                            //iCount += 1;
                            Literal lit_OPQty = new Literal();
                            lit_OPQty.Text = "<center>" + drdoctorEach["CPQty"] + "</center>";
                            tc_OPQty.Attributes.Add("Class", "tbldetail_Data");
                            tc_OPQty.BorderStyle = BorderStyle.Solid;
                            tc_OPQty.BorderWidth = 1;
                            tc_OPQty.Controls.Add(lit_OPQty);
                            tr_det_sno.Cells.Add(tc_OPQty);

                            TableCell tc_OPRate = new TableCell();
                            //iCount += 1;
                            Literal lit_OPRate = new Literal();
                            lit_OPRate.Text = "<center>" + drdoctorEach["CPRate"] + "</center>";
                            tc_OPRate.Attributes.Add("Class", "tbldetail_Data");
                            tc_OPRate.BorderStyle = BorderStyle.Solid;
                            tc_OPRate.BorderWidth = 1;
                            tc_OPRate.Controls.Add(lit_OPRate);
                            tr_det_sno.Cells.Add(tc_OPRate);

                            TableCell tc_OPValue = new TableCell();
                            //iCount += 1;
                            Literal lit_OPValue = new Literal();
                            lit_OPValue.Text = "<center>" + drdoctorEach["CPValue"] + "</center>";
                            tc_OPValue.Attributes.Add("Class", "tbldetail_Data");
                            tc_OPValue.BorderStyle = BorderStyle.Solid;
                            tc_OPValue.BorderWidth = 1;
                            tc_OPValue.Controls.Add(lit_OPValue);
                            tr_det_sno.Cells.Add(tc_OPValue);

                            tbldetailChe.Rows.Add(tr_det_sno);

                        }
                    }
                }
                tc_det_head_main6.Controls.Add(tbldetailChe);
                tr_det_head_main5.Cells.Add(tc_det_head_main6);
                tbldetail_main5.Rows.Add(tr_det_head_main5);

                form1.Controls.Add(tbldetail_main5);

                if (iCount > 0)
                {
                    Table tbl_doc_empty = new Table();
                    TableRow tr_doc_empty = new TableRow();
                    TableCell tc_doc_empty = new TableCell();
                    Literal lit_doc_empty = new Literal();
                    lit_doc_empty.Text = "<BR>";
                    tc_doc_empty.Controls.Add(lit_doc_empty);
                    tr_doc_empty.Cells.Add(tc_doc_empty);
                    tbl_doc_empty.Rows.Add(tr_doc_empty);
                    form1.Controls.Add(tbl_doc_empty);
                }
            }
        }
    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static List<UserData> GetDocVisit()
    {
        List<UserData> u = new List<UserData>();

        SalesForce sf = new SalesForce();
        DataSet ds = new DataSet();
        string strFilter=string.Empty;
        string Doc_Code = HttpContext.Current.Session["Doc_Code"].ToString();
        string IMonth = HttpContext.Current.Session["IMonth"].ToString();
        string IYear = HttpContext.Current.Session["IYear"].ToString();

        ds = sf.sp_GetDocVisitWisePC(Doc_Code,IMonth, IYear);
        foreach (DataRow column in ds.Tables[0].Rows)
        {
            UserData data = new UserData();
            data.OPName = column["OPName"].ToString();
            data.OPQty = column["OPQty"].ToString();
            data.OPRate = column["OPRate"].ToString();
            data.OPValue = column["OPValue"].ToString();    
            data.PK_ID = column["PK_ID"].ToString();            
            data.visit = column["visit"].ToString();
            data.Rank = column["Rank"].ToString();
            strFilter = strFilter + data.Rank + ",";
            u.Add(data);
            

        }
        UserData data1 = new UserData();
        data1.FilterArray = strFilter;
        u.Add(data1);
        return u;
    }

    public class UserData
    {
        public string OPName;
        public string OPQty;
        public string OPRate;
        public string OPValue;
        public string CompName;
        public string CPQty;
        public string CPRate;
        public string CPValue;
        public string PK_ID;
        public string FK_PK_ID;
        public string visit;
        public string Rank;

        public string FilterArray { get; set; }
    }

   
}