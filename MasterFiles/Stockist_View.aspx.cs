using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Web.Script.Services;
using Bus_EReport;

public partial class MasterFiles_Stockist_View : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsStockist = null;
    DataSet dsDivision = null;
    DataSet dsReport = null;
    string divcode = string.Empty;
    string stockist_code = string.Empty;
    string sf_code = string.Empty;

    string[] statecd;
    string state_cd = string.Empty;
    string sState = string.Empty;
    string state_code = string.Empty;

    int time;

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        //  Session["backurl"] = "StockistList.aspx";
        divcode = Session["div_code"].ToString();
        if (!Page.IsPostBack)
        {

            //FillStockist();
            //FillSF_Alpha();
            menu1.Title = this.Page.Title;
            menu1.FindControl("btnBack").Visible = false;
            txtsearch.Style.Add("display", "none");
        }
    }

    private void FillStockist()
    {
        Stockist sk = new Stockist();
         dsStockist = sk.getStockist_View(divcode);

       // dsStockist = sk.Bind_Stockist_View(divcode);


        if (dsStockist.Tables[0].Rows.Count > 0)
        {
            grdStockist.Visible = true;
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }
        else
        {
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }

    }

    protected void grdStockist_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdStockist.PageIndex = e.NewPageIndex;
        // FillStockist();

        FindStockist(ddlFields.SelectedValue, txtsearch.Text, Session["div_code"].ToString());
    }
    private void FillSF_Alpha()
    {
        Stockist sk = new Stockist();
        dsStockist = sk.Sort_Stockist_view_Alphabet(divcode);
        if (dsStockist.Tables[0].Rows.Count > 0)
        {
            dlAlpha.DataSource = dsStockist;
            dlAlpha.DataBind();
        }
    }

    //sorting

    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }

    private DataTable BindGridView()
    {
        DataTable dtGrid = new DataTable();
        Stockist sk = new Stockist();

        string sFind = string.Empty;

        if (ddlFields.SelectedValue != "Stockist_Name")
        {
            txtsearch.Text = hdnProduct.Value;
        }
        sFind = " AND " + ddlFields.SelectedValue + " like '" + txtsearch.Text + "%'";

        dsStockist = sk.Sort_Stockist_View(sFind, divcode);
        dtGrid = dsStockist.Tables[0];
        return dtGrid;
    }

    protected void grdStockist_Sorting(object sender, GridViewSortEventArgs e)
    {
        string sortingDirection = string.Empty;

        if (dir == SortDirection.Ascending)
        {
            dir = SortDirection.Descending;
            sortingDirection = "Desc";
        }
        else
        {
            dir = SortDirection.Ascending;
            sortingDirection = "Asc";
        }
        DataView sortedView = new DataView(BindGridView());
        sortedView.Sort = e.SortExpression + " " + sortingDirection;
        DataTable dtGrid = new DataTable();
        dtGrid = sortedView.ToTable();
        grdStockist.DataSource = dtGrid;
        grdStockist.DataBind();

    }

    private void FillStockist(string sAlpha)
    {
        Stockist sk = new Stockist();
        dsStockist = sk.getStockistview_Alphabat(divcode, sAlpha);
        if (dsStockist.Tables[0].Rows.Count > 0)
        {
            grdStockist.Visible = true;
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }
    }
    protected void dlAlpha_ItemCommand(object source, DataListCommandEventArgs e)
    {
        LinkButton lnk = (LinkButton)e.CommandSource;
        string sCmd = e.CommandArgument.ToString();
        if (sCmd == "All")
        {
            // FillStockist();

            FindStockist_Alphabet(ddlFields.SelectedValue, txtsearch.Text, Session["div_code"].ToString(), sCmd);
        }
        else
        {
            // FillStockist(sCmd);
            FindStockist_Alphabet(ddlFields.SelectedValue, txtsearch.Text, Session["div_code"].ToString(), sCmd);
        }

        //grdSalesForce.EditIndex = -1;
        //Fill the SalesForce Grid
        //FillSalesForce();
    }

    private void FindStockist_Alphabet(string sSearchBy, string sSearchText, string div_code, string sCmd)
    {
        string sFind = string.Empty;

        if (sSearchBy != "Stockist_Name")
        {
            sSearchText = hdnProduct.Value;
        }
        if (sSearchText != "--All--")
        {
            if (sCmd == "All")
            {
                sFind = " AND " + sSearchBy + " like '" + sSearchText + "%' ";
            }
            else
            {
                sFind = " AND " + sSearchBy + " like '" + sSearchText + "%'  AND LEFT(S.Stockist_name,1) like '" + sCmd + "%' ";
            }
        }
        if (sSearchText == "--All States--")
        {
            if (sCmd == "All")
            {
                sFind = " ";
            }
            else
            {
                sFind = " AND LEFT(S.Stockist_name,1) like '" + sCmd + "%' ";
            }
        }
        else
        {
            if (sCmd == "All")
            {
                sFind = " ";
            }
            else
            {
                sFind = " AND LEFT(S.stockist_name,1) like '" + sCmd + "' ";
            }
        }
        Stockist sk = new Stockist();
        dsStockist = sk.Sort_Alphabet_StockistView(sFind, divcode);
        if (dsStockist.Tables[0].Rows.Count > 0)
        {
            grdStockist.Visible = true;
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }
        else
        {
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }

    }



    // Search By Text
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(time);
        Session["GetcmdArgChar"] = string.Empty;
        if (ddlFields.SelectedValue != "")
        {
            FindStockist(ddlFields.SelectedValue, txtsearch.Text, Session["div_code"].ToString());
        }
    }

    private void FindStockist(string sSearchBy, string sSearchText, string div_code)
    {
        string sFind = string.Empty;

        if (sSearchBy != "Stockist_Name")
        {
            sSearchText = hdnProduct.Value;
            sFind = " AND " + sSearchBy + " like '" + sSearchText + "%' ";
        }
        if (sSearchText == "--All--")
        {
            sFind = " ";
        }
        if (sSearchText == "--All States--")
        {
            sFind = " ";
        }
        if (sSearchBy == "Stockist_Name")
        {
            sSearchBy = "a.Stockist_Name";
            sFind = " AND " + sSearchBy + " like '" + sSearchText + "%' ";
        }
        //else
        //{
        //    sFind = " AND " + sSearchBy + " like '" + sSearchText + "%' ";
        //}


        Stockist sk = new Stockist();
        // dsStockist = sk.Sort_Stockist_View(sFind, div_code);
        dsStockist = sk.Search_Stock_Name(sFind, div_code);
        if (dsStockist.Tables[0].Rows.Count > 0)
        {
            grdStockist.Visible = true;
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }
        else
        {
            grdStockist.DataSource = dsStockist;
            grdStockist.DataBind();
        }
        //dsStockist = sk.Sort_StockistView_Name_Alpha(sFind, div_code);
        dsStockist = sk.Search_Stock_Name_Alpha(sFind, div_code);
        if (dsStockist.Tables[0].Rows.Count > 0)
        {
            dlAlpha.Visible = true;

            dlAlpha.DataSource = dsStockist;
            dlAlpha.DataBind();
        }
        else
        {
            dlAlpha.DataSource = dsStockist;
            dlAlpha.DataBind();
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtsearch.Text = "";
        ddlFields.SelectedValue = "";
        //  FillStockist();
        //grdStockist.Visible = true;
        //grdStockist.DataSource = dsStockist;
        //grdStockist.DataBind();
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public static List<StateDetail_1> GetDropDown(StateDetail_1 objDDL)
    {
        string div_code = HttpContext.Current.Session["div_code"].ToString();
        List<StateDetail_1> objDel = new List<StateDetail_1>();

        if (objDDL.Type == "State")
        {
            Division dv = new Division();
            DataSet dsDivision = dv.getStatePerDivision(div_code);
            if (dsDivision.Tables[0].Rows.Count > 0)
            {
                int i = 0;
                string[] statecd;
                string state_cd = string.Empty;
                string sState = dsDivision.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                statecd = sState.Split(',');
                foreach (string st_cd in statecd)
                {
                    if (i == 0)
                    {
                        state_cd = state_cd + st_cd;
                    }
                    else
                    {
                        if (st_cd.Trim().Length > 0)
                        {
                            state_cd = state_cd + "," + st_cd;
                        }
                    }
                    i++;
                }


                State st = new State();
                DataSet dsState = st.getStateChkBox(state_cd);

                foreach (DataRow dr in dsState.Tables[0].Rows)
                {
                    StateDetail_1 objStateDet = new StateDetail_1();
                    objStateDet.StateName = dr["statename"].ToString();
                    objStateDet.State_Code = dr["state_code"].ToString();
                    objDel.Add(objStateDet);
                }


            }
        }
        if (objDDL.Type == "Territory")
        {
            Stockist sk = new Stockist();
            string Sf_code = "admin";
            //   DataSet dsStockist = sk.getPool_Name(div_code, Sf_code);
            DataSet dsStockist = sk.getPool_Name(div_code, Sf_code);
            if (dsStockist.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsStockist.Tables[0].Rows)
                {
                    StateDetail_1 objStateDet = new StateDetail_1();
                    objStateDet.HQ_Name = dr["Pool_Name"].ToString();
                    objStateDet.Hq_ID = dr["Pool_Id"].ToString();
                    objDel.Add(objStateDet);
                }
            }
        }

        return objDel;
    }
}

public class StateDetail_1
{
    public string StateName { get; set; }
    public string State_Code { get; set; }
    public string HQ_Name { get; set; }
    public string Hq_ID { get; set; }
    public string Type { get; set; }

}