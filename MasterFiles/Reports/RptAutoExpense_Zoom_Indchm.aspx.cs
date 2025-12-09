using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Collections;
using System.Configuration;
using Bus_EReport;
public partial class MasterFiles_MR_RptAutoExpense : System.Web.UI.Page
{
    bool isSavedPage = false;
    string sfcode = "";
    string monthId = "";
    string yearID = "";
    string divCode = "";
    string dt = "";
    Distance_calculation Exp = new Distance_calculation();
    protected void Page_Load(object sender, EventArgs e)
    {
        
        sfcode = Request.QueryString["sf_code"].ToString();
        divCode = Convert.ToString(Session["div_code"]);
        monthId = Request.QueryString["month"].ToString();
        yearID = Request.QueryString["year"].ToString();
        dt = Request.QueryString["dt"].ToString();
        mnthtxtId.InnerHtml = dt;




        DataTable t1 = Exp.zoomParamAmtdt(sfcode, monthId, yearID, dt);
        
       

        //misExp.Visible = true;
        grdExpMain.Visible = true;
        grdExpMain.DataSource = t1;
        grdExpMain.DataBind();
       
       
       

    }

}