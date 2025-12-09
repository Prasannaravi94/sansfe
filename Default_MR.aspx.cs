using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Web.Services;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Script.Services;

public partial class Default_MR : System.Web.UI.Page
{

    DateTime ServerStartTime;
    DateTime ServerEndTime;
    int time;

    protected void Page_Load(object sender, EventArgs e)
    {
        menu1.FindControl("btnBack").Visible = false;

        if (!Page.IsPostBack)
        {

            ServerStartTime = DateTime.Now;
            base.OnPreRender(e);


        }

    }







    //    

}
