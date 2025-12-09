using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Bus_EReport;
using System.Drawing;

public partial class MasterFiles_MR_Add_aginst_Approval_Pending_list : System.Web.UI.Page
{
    #region "Declaration"
    DataSet dsDoc = null;
    string div_code = string.Empty;
    string sfCode = string.Empty;
    DataSet dsListedDR = null;
    string sQryStr = string.Empty;
    int search = 0;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        div_code = Session["div_code"].ToString();
        sfCode = Session["sf_code"].ToString();

        if (!Page.IsPostBack)
        {

            menu1.Title = this.Page.Title;
            menu1.FindControl("btnBack").Visible = false;

            FillDoc();
        }
    }
    private void FillDoc()
    {
        ListedDR LstDoc = new ListedDR();
        dsDoc = LstDoc.getListedDr_addAgainst(sfCode);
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
        foreach (GridViewRow gridRow in grdDoctor.Rows)
        {
          

            foreach (DataRow drDoc in dsDoc.Tables[0].Rows)
            {

                if (dsDoc.Tables[0].Rows[gridRow.RowIndex][8].ToString() == "3")
                {
                   
                    gridRow.Style.Add("background-color", "LightBlue");

                }
            }
        }

    }
    protected void grdDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        foreach (GridViewRow gridRow in grdDoctor.Rows)
        {
            DataTable dtdoc = new DataTable();
            CheckBox checklist = (CheckBox)gridRow.FindControl("chkListedDR");
            Label SLVNo = (Label)gridRow.FindControl("SLVNo");

            dtdoc = dsDoc.Tables[0];
            dtdoc.DefaultView.ToTable(true, "SLVNo");
            //foreach (DataRow drDoc in dsDoc.Tables[0].Rows)
            //{

            //    if (dsDoc.Tables[0].Rows[gridRow.RowIndex][2].ToString() == SLVNo.Text)
            //    {
            //        e.Row.Cells[0].RowSpan = 2;

            //    }

            //}

        }
    }


}