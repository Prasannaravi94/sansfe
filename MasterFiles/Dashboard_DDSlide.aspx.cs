using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bus_EReport;
using DBase_EReport;
using Newtonsoft.Json;

public partial class MasterFiles_Dashboard_TargetvsSales : System.Web.UI.Page
{
    #region Declaration
    DataTable dtrowClr = new System.Data.DataTable();
    DataSet dsTP = null;
    DataSet dsSalesForce = null;
    DataSet dsListedDR = null;
    string div_code = string.Empty;
    string sf_code = string.Empty;
    string sf_type = string.Empty;
    string cFMnth = string.Empty;
    string cFYear = string.Empty;
    string cTMnth = string.Empty;
    string cTYear = string.Empty;
    string drSpcCode = string.Empty;
    string drCatCode = string.Empty;
    string drQualCode = string.Empty;
    string drClassCode = string.Empty;
    string drTrrCode = string.Empty;
    string filter = string.Empty;
    int cfmonth;
    int cfyear;
    int ctmonth;
    int ctyear;
    int search = 0;
    #endregion

    #region Page_Events
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();

        div_code = Request.QueryString["div_Code"].ToString();
        sf_code = Request.QueryString["sfcode"].ToString();
        sf_type = Request.QueryString["sf_type"].ToString();
        cFMnth = Request.QueryString["cFMnth"].ToString();
        cFYear = Request.QueryString["cFYr"].ToString();
        cTMnth = Request.QueryString["cTMnth"].ToString();
        cTYear = Request.QueryString["cTYr"].ToString();

        drSpcCode = "NULL";
        drCatCode = "NULL";
        drQualCode = "NULL";
        drClassCode = "NULL";
        drTrrCode = "NULL";
        filter = " Filter: ALL";

        if (!Page.IsPostBack)
        {
            if (sf_type == "1")
            {
                FillMasterList();
                ddlFieldForce.SelectedValue = sf_code;
                ddlFieldForce.Enabled = false;
            }
            else if (sf_type == "2")
            {
                FillMasterList();
            }
            else if (sf_type == "" || sf_type == "3")
            {
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
                Fillteam();
            }

            ddlFieldForce.SelectedValue = sf_code;

            TourPlan tp = new TourPlan();
            dsTP = tp.Get_TP_Edit_Year(div_code);
            if (dsTP.Tables[0].Rows.Count > 0)
            {
                for (int k = Convert.ToInt16(dsTP.Tables[0].Rows[0]["Year"]); k <= DateTime.Now.Year + 1; k++)
                {
                    ddlFYear.Items.Add(k.ToString());
                    ddlFYear.SelectedValue = cFYear;

                    ddlTYear.Items.Add(k.ToString());
                    ddlTYear.SelectedValue = cTYear;
                }
            }
            ddlFMonth.SelectedValue = cFMnth;
            ddlTMonth.SelectedValue = cTMnth;

            FillReport();
        }
        else
        {
            if (sf_type == "1")
            {

            }
            else if (sf_type == "2")
            {

            }
            else if (sf_type == "" || sf_type == "3")
            {
                if (div_code.Contains(','))
                {
                    div_code = div_code.Remove(div_code.Length - 1);
                }
            }
        }
    }
    #endregion

    #region Fillteam
    private void Fillteam()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.Hierarchy_Team(div_code, sf_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            //ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }
    #endregion

    #region FillMasterList
    private void FillMasterList()
    {
        SalesForce sf = new SalesForce();

        dsSalesForce = sf.SalesForceListMgrGet(div_code, sf_code);

        if (dsSalesForce.Tables[0].Rows.Count > 0)
        {
            ddlFieldForce.DataTextField = "sf_name";
            ddlFieldForce.DataValueField = "sf_code";
            ddlFieldForce.DataSource = dsSalesForce;
            ddlFieldForce.DataBind();
            ddlFieldForce.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }
    #endregion

    public static Array GetMonths(DateTime date1, DateTime date2)
    {
        //Note - You may change the format of date as required.  
        return GetDates(date1, date2).Select(x => x.ToString("MMMM yyyy")).ToArray();
    }

    public static IEnumerable<DateTime> GetDates(DateTime date1, DateTime date2)
    {
        while (date1 <= date2)
        {
            yield return date1;
            date1 = date1.AddMonths(1);
        }
        if (date1 > date2 && date1.Month == date2.Month)
        {
            // Include the last month  
            yield return date1;
        }
    }

    #region FillReport
    private void FillReport()
    {
        cfmonth = Convert.ToInt32(ddlFMonth.SelectedValue);
        cfyear = Convert.ToInt32(ddlFYear.SelectedValue);
        ctmonth = Convert.ToInt32(ddlTMonth.SelectedValue);
        ctyear = Convert.ToInt32(ddlTYear.SelectedValue);

        int days = DateTime.DaysInMonth(Convert.ToInt32(ctyear), Convert.ToInt32(ctmonth));

        string fDate = cfyear + "-" + cfmonth + "-01";
        string tDate = ctyear + "-" + ctmonth + "-" + days;

        //DateTime fDate = DateTime.ParseExact(cfyear + "-" + cfmonth.ToString("D2") + "-01", "yyyy-MM-dd",
        //                               System.Globalization.CultureInfo.InvariantCulture);
        //DateTime tDate = DateTime.ParseExact(ctyear + "-" + ctmonth.ToString("D2") + "-01", "yyyy-MM-dd",
        //                               System.Globalization.CultureInfo.InvariantCulture);

        //Array dates = GetMonths(fDate, tDate);
        //string[] strDate = dates.OfType<object>().Select(o => o.ToString()).ToArray();
        //string strDates = (new JavaScriptSerializer()).Serialize(strDate);

        string monthName = new DateTime(cfyear, cfmonth, 1).ToString("MMM", CultureInfo.InvariantCulture);

        int months = (Convert.ToInt32(ctyear) - Convert.ToInt32(cFYear)) * 12 + Convert.ToInt32(ctmonth) - Convert.ToInt32(cfmonth); //(Date2.Year - Date1.Year) * 12 + Date2.Month - Date1.Month;
        int cmonth = Convert.ToInt32(cfmonth);
        int cyear = Convert.ToInt32(cFYear);

        int iMn = 0, iYr = 0;
        DataTable dtMnYr = new DataTable();
        dtMnYr.Columns.Add("INX", typeof(int)).AutoIncrement = true;
        dtMnYr.Columns["INX"].AutoIncrementSeed = 1;
        dtMnYr.Columns["INX"].AutoIncrementStep = 1;
        dtMnYr.Columns.Add("MNTH", typeof(int));
        dtMnYr.Columns.Add("YR", typeof(int));
        //
        while (months >= 0)
        {
            if (cmonth == 13)
            {
                cmonth = 01; iMn = cmonth; cyear = cyear + 1; iYr = cyear;
            }
            else
            {
                iMn = cmonth; iYr = cyear;
            }
            dtMnYr.Rows.Add(null, iMn, iYr);
            months--; cmonth++;
        }

        Product sf = new Product();
        DataSet dsSlide = new DataSet();
        DataSet dsSlideListedDr = new DataSet();
        DataSet dsSlideTime = new DataSet();
        DataSet dsSlideusrLike = new DataSet();

        dsSlide = sf.getSlides(ddlFieldForce.SelectedValue, fDate.ToString(), tDate.ToString(), drSpcCode, drCatCode, drQualCode, drClassCode, drTrrCode);

        string strSlide = string.Empty;
        string strListedDr = string.Empty;
        string strSlideTime = string.Empty;
        string strSlideUsrLike = string.Empty;
        string strSlideUsrDisLike = string.Empty;
        string strSlideUsrNil = string.Empty;

        if (dsSlide.Tables[0].Rows.Count > 0)
        {
            string[] arrSlide = new string[dsSlide.Tables[0].Rows.Count];
            string[] arrListedDr = new string[dsSlide.Tables[0].Rows.Count];
            string[] arrSlideTime = new string[dsSlide.Tables[0].Rows.Count];
            string[] arrSlideUsrLike = new string[dsSlide.Tables[0].Rows.Count];
            string[] arrSlideUsrDisLike = new string[dsSlide.Tables[0].Rows.Count];
            string[] arrSlideUsrNil = new string[dsSlide.Tables[0].Rows.Count];

            dsSlideListedDr = sf.getSlideListedDr(ddlFieldForce.SelectedValue, fDate.ToString(), tDate.ToString(), drSpcCode, drCatCode, drQualCode, drClassCode, drTrrCode);
            dsSlideTime = sf.getSlideTime(ddlFieldForce.SelectedValue, fDate.ToString(), tDate.ToString(), drSpcCode, drCatCode, drQualCode, drClassCode, drTrrCode);
            dsSlideusrLike = sf.getSlideUsrLike(ddlFieldForce.SelectedValue, fDate.ToString(), tDate.ToString(), drSpcCode, drCatCode, drQualCode, drClassCode, drTrrCode);

            int i = 0;

            foreach (DataRow slide in dsSlide.Tables[0].Rows)
            {
                var rsMSL_code = from row in dsSlideListedDr.Tables[0].AsEnumerable()
                                 where row.Field<string>("SlideName") == slide["SlideName"].ToString()
                                 select new
                                 {
                                     MSL_code = row.Field<string>("MSL_code")
                                 };

                if (rsMSL_code.Any())
                {
                    if (i < dsSlide.Tables[0].Rows.Count)
                    {
                        arrListedDr[i] = rsMSL_code.Count().ToString();
                    }
                }
                else
                {
                    arrListedDr[i] = "0";
                }

                var rsSlideTime = from row in dsSlideTime.Tables[0].AsEnumerable()
                                  where row.Field<string>("SlideName") == slide["SlideName"].ToString()
                                  select new
                                  {
                                      SlideTime = row.Field<int>("Time")
                                  };

                if (rsSlideTime.Any())
                {
                    if (i < dsSlide.Tables[0].Rows.Count)
                    {
                        TimeSpan t = TimeSpan.FromSeconds(rsSlideTime.Sum(item => item.SlideTime));
                        //if (t.Minutes <= 0)
                        //{
                        //    arrSlideTime[i] = t.Seconds.ToString() + "s";
                        //}
                        //else
                        //{
                        arrSlideTime[i] = t.Minutes.ToString();
                        //}
                    }
                }
                else
                {
                    arrSlideTime[i] = "0";
                }

                var rsSlideUsrLike = from row in dsSlideusrLike.Tables[0].AsEnumerable()
                                     where row.Field<string>("SlideName") == slide["SlideName"].ToString()
                                     && row.Field<byte>("usrLike") == 1
                                     select new
                                     {
                                         SlideUsrLike = row.Field<byte>("usrLike")
                                     };

                var rsSlideUsrDisLike = from row in dsSlideusrLike.Tables[0].AsEnumerable()
                                        where row.Field<string>("SlideName") == slide["SlideName"].ToString()
                                        && row.Field<byte>("usrLike") == 0
                                        select new
                                        {
                                            SlideUsrLike = row.Field<byte>("usrLike")
                                        };

                var rsSlideUsrNil = from row in dsSlideusrLike.Tables[0].AsEnumerable()
                                    where row.Field<string>("SlideName") == slide["SlideName"].ToString()
                                    && row.Field<byte>("usrLike") == 2
                                    select new
                                    {
                                        SlideUsrLike = row.Field<byte>("usrLike")
                                    };

                if (rsSlideUsrLike.Any())
                {
                    if (i < dsSlide.Tables[0].Rows.Count)
                    {
                        arrSlideUsrLike[i] = rsSlideUsrLike.Count().ToString();
                    }
                }
                else
                {
                    arrSlideUsrLike[i] = "0";
                }

                if (rsSlideUsrDisLike.Any())
                {
                    if (i < dsSlide.Tables[0].Rows.Count)
                    {
                        arrSlideUsrDisLike[i] = rsSlideUsrDisLike.Count().ToString();
                    }
                }
                else
                {
                    arrSlideUsrDisLike[i] = "0";
                }

                if (rsSlideUsrNil.Any())
                {
                    if (i < dsSlide.Tables[0].Rows.Count)
                    {
                        arrSlideUsrNil[i] = rsSlideUsrNil.Count().ToString();
                    }
                }
                else
                {
                    arrSlideUsrNil[i] = "0";
                }

                i++;
            }

            for (int j = 0; j < dsSlide.Tables[0].Rows.Count; j++)
            {
                arrSlide[j] = dsSlide.Tables[0].Rows[j]["SlideName"].ToString();
            }

            strSlide = (new JavaScriptSerializer()).Serialize(arrSlide);
            strListedDr = (new JavaScriptSerializer()).Serialize(arrListedDr);
            strListedDr = strListedDr.Replace("null", "0");
            strSlideTime = (new JavaScriptSerializer()).Serialize(arrSlideTime);
            strSlideTime = strSlideTime.Replace("null", "0");
            strSlideUsrLike = (new JavaScriptSerializer()).Serialize(arrSlideUsrLike);
            strSlideUsrDisLike = (new JavaScriptSerializer()).Serialize(arrSlideUsrDisLike);
            strSlideUsrNil = (new JavaScriptSerializer()).Serialize(arrSlideUsrNil);
        }
        else
        {

        }

        #region HighChart_Multi
        string script = "<script type=text/javascript src=http://code.highcharts.com/stock/highstock.js></script><script src=https://code.highcharts.com/modules/series-label.js></script><script src=https://code.highcharts.com/modules/exporting.js></script><script src=https://code.highcharts.com/modules/export-data.js></script><script type=text/javascript> Highcharts.chart('highcontainer', { " +
        "	chart: {	" +
        "     zoomType: 'xy'	" +
        " },	" +
        " title: {	" +
        "     text: 'Digital Detailing - Product Slide Analysis'	" +
        " },	" +
        " subtitle: {	" +
        "     text: 'FieldForce: " + ddlFieldForce.SelectedItem.Text + "<br />   From: " + ddlFMonth.SelectedItem.Text + " " + ddlFYear.SelectedValue + "\u00a0 \u00a0 To: " + ddlTMonth.SelectedItem.Text + " " + ddlFYear.SelectedValue + "\u00a0 \u00a0 \u00a0" + filter + "' " +
        " },	" +
        " xAxis: [{	" +
        "     categories:" + strSlide + ",	" +
        "     min: 0,	" +
        "     max: 15,	" +
        "     crosshair: true	" +
        " }], " +
        " scrollbar: {" +
        "     enabled: true, barBackgroundColor: 'gray'," +
        "     barBorderRadius: 7," +
        "     barBorderWidth: 0," +
        "     buttonBackgroundColor: 'gray'," +
        "     buttonBorderWidth: 0," +
        "     buttonBorderRadius: 7," +
        "     trackBackgroundColor: 'none'," +
        "     trackBorderWidth: 1," +
        "     trackBorderRadius: 8," +
        "     trackBorderColor: '#CCC'" +
        " },	" +
        " yAxis: [{	" +
        "     title: {	" +
        "         text: 'Slide Time Duration (min)',	" +
        "         style: {	" +
        "             color: '#333333'	" +
        "         }	" +
        "     },	" +
        "     labels: {	" +
        "         format: '{value} min',	" +
        "         style: {	" +
        "             color: '#333333'	" +
        "         }	" +
        "     },	" +
        "     opposite: true	" +
        " }, {	" +
        "     gridLineWidth: 0,	" +
        "     title: {	" +
        "         text: 'Total Listed Doctors',	" +
        "         style: {	" +
        "             color: Highcharts.getOptions().colors[1]	" +
        "         }	" +
        "     },	" +
        "     labels: {	" +
        "         format: '{value}',	" +
        "         style: {	" +
        "             color: Highcharts.getOptions().colors[1]	" +
        "         }	" +
        "     }	" +
        " }], " +
        " tooltip: {	" +
        "     enabled: false	" +
        " },	" +
        " credits:	" +
        " {	" +
        "     enabled: false	" +
        " },	" +
        " plotOptions: {	" +
        "     column: {	" +
        "         dataLabels: {	" +
        "             enabled: true,	" +
        "             crop: false,	" +
        "             overflow: 'none'	" +
        "         }	" +
        "     }	" +
        " },	" +
        " legend: {	" +
        "    align: 'center'," +
        "    verticalAlign: 'bottom'," +
        "    x: 0," +
        "    y: 0" +
        " },	" +
        " series: [{	" +
        "     name: 'Slides',	" +
        "     type: 'column',	" +
        "     yAxis: 1,	" +
        "     data: " + strListedDr.Replace('"', ' ').Trim() + " " +
        " }, {	" +
        "     name: 'Time',	" +
        "     type: 'column',	" +
        "     data: " + strSlideTime.Replace('"', ' ').Trim() + " " +
        " }]	" +
        " });</script>	";
        Page.ClientScript.RegisterStartupScript(Page.GetType(), "chart", script, false);
        #endregion

        #region HighChart_Stack_Bar
        string script1 = "<script type=text/javascript src=http://code.highcharts.com/stock/highstock.js></script><script src=https://code.highcharts.com/modules/series-label.js></script><script src=https://code.highcharts.com/modules/exporting.js></script><script src=https://code.highcharts.com/modules/export-data.js></script><script type=text/javascript>	Highcharts.chart('highcontainer1', {	" +
        "	    chart: {	" +
        "	        type: 'bar', zoomType: 'xy'	" +
        "	    },	" +
        " title: {	" +
        "     text: 'Digital Detailing - Product Slide Analysis'	" +
        " },	" +
        " subtitle: {	" +
        "     text: 'FieldForce: " + ddlFieldForce.SelectedItem.Text + "<br />   From: " + ddlFMonth.SelectedItem.Text + " " + ddlFYear.SelectedValue + "\u00a0 \u00a0 To: " + ddlTMonth.SelectedItem.Text + " " + ddlFYear.SelectedValue + "\u00a0 \u00a0 \u00a0" + filter + "' " +
        " },	" +
        " tooltip: {	" +
        "     enabled: false	" +
        " },	" +
        " credits:	" +
        " {	" +
        "     enabled: false	" +
        " },	" +
        "	    xAxis: {	" +
        "	        categories: " + strSlide + ", min: 0, max:10	" +
        "	    },	" +
        "	    yAxis: {	" +
        "	        min: 0, max:10, minTickInterval: 1, stackLabels: {            enabled: true,style: {fontWeight: 'bold',color: (Highcharts.theme && Highcharts.theme.textColor) || 'gray'}},	" +
        "	        title: {	" +
        "	            text: 'Total'	" +
        "	        }	" +
        "	    },	" +
        "	    legend: {	" +
        "	        reversed: true	" +
        "	    },	" +
        "	    plotOptions: {	" +
        "	        series: {	" +
        "	            stacking: 'normal', dataLabels: { enabled: true, color: (Highcharts.theme && Highcharts.theme.dataLabelsColor) || 'black'}	" +
        "	        }	" +
        "	    },	" +
        " scrollbar:	" +
        " {	" +
        "     enabled: true	" +
        " },	" +
        "	    series: [{	" +
        "	        name: 'Likes',	" +
        "	        data: " + strSlideUsrLike.Replace('"', ' ').Trim() + "	" +
        "	    }, {	" +
        "	        name: 'Dislikes', legendColor: Highcharts.getOptions().colors[3], color: Highcharts.getOptions().colors[3],	" +
        "	        data: " + strSlideUsrDisLike.Replace('"', ' ').Trim() + "	" +
        "	    }, {	" +
        "	        name: 'NIL', legendColor: Highcharts.getOptions().colors[2], color: Highcharts.getOptions().colors[2],	" +
        "	        data: " + strSlideUsrNil.Replace('"', ' ').Trim() + "	" +
        "	    }]	" +
        "	});	</script>	";
        Page.ClientScript.RegisterStartupScript(Page.GetType(), "chart1", script1, false);
        #endregion
    }
    #endregion

    #region rowRepeaterP_ItemBound
    protected void rowRepeaterP_ItemBound(object sender, RepeaterItemEventArgs e)
    {

    }
    #endregion

    #region ddlSrch_SelectedIndexChanged
    protected void ddlSrch_SelectedIndexChanged(object sender, EventArgs e)
    {
        search = Convert.ToInt32(ddlSrch.SelectedValue);

        if (search == 7)
        {
            Btnsrc.Visible = true;
            ddlSrc2.Visible = false;
        }
        else
        {
            ddlSrc2.Visible = true;
            Btnsrc.Visible = true;
        }
        if (search == 1)
        {
            ddlSrc2.Visible = false;
            Btnsrc.Visible = false;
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
            FillQualification();
        }
        if (search == 5)
        {
            FillClass();
        }
        if (search == 6)
        {
            FillTerritory();
        }
    }
    #endregion

    #region Fill_ddlSrch
    private void FillCat()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchCategory(ddlFieldForce.SelectedValue);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Cat_SName";
            ddlSrc2.DataValueField = "Doc_Cat_Code";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
        }
    }
    private void FillSpl()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchSpeciality(ddlFieldForce.SelectedValue);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_Special_SName";
            ddlSrc2.DataValueField = "Doc_Special_Code";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
        }
    }
    private void FillQualification()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchQualification(ddlFieldForce.SelectedValue);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_QuaName";
            ddlSrc2.DataValueField = "Doc_QuaCode";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
        }
    }
    private void FillClass()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchClass(ddlFieldForce.SelectedValue);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Doc_ClsSName";
            ddlSrc2.DataValueField = "Doc_ClsCode";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
        }
    }
    private void FillTerritory()
    {
        ListedDR lstDR = new ListedDR();
        dsListedDR = lstDR.FetchTerritory(ddlFieldForce.SelectedValue);
        if (dsListedDR.Tables[0].Rows.Count > 0)
        {
            ddlSrc2.DataTextField = "Territory_Name";
            ddlSrc2.DataValueField = "Territory_Code";
            ddlSrc2.DataSource = dsListedDR;
            ddlSrc2.DataBind();
        }
    } 
    #endregion

    #region lblbtnback_Click
    protected void lblbtnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/MasterFiles/Dashboard_Menu.aspx?sfcode=" + sf_code + "&cMnth=" + DateTime.Now.Month.ToString().Trim() + "&cYr=" + DateTime.Now.Year.ToString().Trim() + "&div_code=" + div_code + "&sf_type=" + sf_type + "");
    }
    #endregion

    #region Click_Events
    protected void btnGo_Click(object sender, EventArgs e)
    {
        if (ddlFieldForce.SelectedValue != "0"
            && ddlFieldForce.SelectedValue != ""
            && ddlFMonth.SelectedValue != "0"
            && ddlTMonth.SelectedValue != "0")
        {
            cfmonth = Convert.ToInt32(ddlFMonth.SelectedValue);
            cfyear = Convert.ToInt32(ddlFYear.SelectedValue);
            ctmonth = Convert.ToInt32(ddlTMonth.SelectedValue);
            ctyear = Convert.ToInt32(ddlTYear.SelectedValue);
        }

        var nameValues = HttpUtility.ParseQueryString(Request.QueryString.ToString());
        nameValues.Set("div_Code", div_code);
        nameValues.Set("sfcode", sf_code);
        nameValues.Set("sf_type", sf_type);
        nameValues.Set("cFMnth", cfmonth.ToString());
        nameValues.Set("cFYear", cfyear.ToString());
        nameValues.Set("cTMnth", ctmonth.ToString());
        nameValues.Set("cTYr", ctyear.ToString());
        string url = Request.Url.AbsolutePath;
        Response.Redirect(url + "?" + nameValues);
    }

    protected void Btnsrc_Click(object sender, EventArgs e)
    {
        search = Convert.ToInt32(ddlSrch.SelectedValue);

        if (search == 1)
        {
            drSpcCode = "NULL";
            drCatCode = "NULL";
            drQualCode = "NULL";
            drClassCode = "NULL";
            drTrrCode = "NULL";

            filter = " Filter: ALL";
        }
        if (search == 2)
        {
            drSpcCode = ddlSrc2.SelectedValue;
            drCatCode = "NULL";
            drQualCode = "NULL";
            drClassCode = "NULL";
            drTrrCode = "NULL";

            filter = " Filter: Speciality: " + ddlSrc2.SelectedItem.Text;
        }
        if (search == 3)
        {
            drSpcCode = "NULL";
            drCatCode = ddlSrc2.SelectedValue;
            drQualCode = "NULL";
            drClassCode = "NULL";
            drTrrCode = "NULL";

            filter = " Filter: Category: " + ddlSrc2.SelectedItem.Text;
        }
        if (search == 4)
        {
            drSpcCode = "NULL";
            drCatCode = "NULL";
            drQualCode = ddlSrc2.SelectedValue;
            drClassCode = "NULL";
            drTrrCode = "NULL";

            filter = " Filter: Qualification: " + ddlSrc2.SelectedItem.Text;
        }
        if (search == 5)
        {
            drSpcCode = "NULL";
            drCatCode = "NULL";
            drQualCode = "NULL";
            drClassCode = ddlSrc2.SelectedValue;
            drTrrCode = "NULL";

            filter = " Filter: Class: " + ddlSrc2.SelectedItem.Text;
        }
        if (search == 6)
        {
            drSpcCode = "NULL";
            drCatCode = "NULL";
            drQualCode = "NULL";
            drClassCode = "NULL";
            drTrrCode = ddlSrc2.SelectedValue;

            filter = " Filter: Territory: " + ddlSrc2.SelectedItem.Text;
        }

        FillReport();
    }
    #endregion    
}
