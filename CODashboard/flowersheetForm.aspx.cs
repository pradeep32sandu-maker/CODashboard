using System;
using System.Globalization;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Web.Configuration;

namespace CODashboard
{
    public partial class flowersheetForm : System.Web.UI.Page
    {
        private int _i = 1;

        /// <summary>
        /// Binds Order Details of Flower on selected date from cakesheet.aspx on PageLoad
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            lblSelectedDate.Text = "Flower Sheet on  " + Session["flowersheet"] + "  for " + Session["UserName"].ToString() + " ";
            DataSet dsFlowersheet = AdminDL.Ins.BindFlowerDataSheet(Session["flowersheet"].ToString(), Convert.ToInt32(Session["AssociateId"].ToString()));


            if (dsFlowersheet.Tables[0].Rows.Count > 0 || dsFlowersheet.Tables[1].Rows.Count > 0)
            {
                if (dsFlowersheet.Tables[0].Rows.Count > 0)
                {
                    gvFlowerSheet.DataSource = dsFlowersheet.Tables[0];
                    gvFlowerSheet.DataBind();
                }
                if (dsFlowersheet.Tables[1].Rows.Count > 0)
                {
                    lblAddonFlower.Text = "AddOn Flower Sheet on " + Session["flowersheet"] + " for " + Session["UserName"].ToString() + " ";
                    gvAddonFlowerSheet.DataSource = dsFlowersheet.Tables[1];
                    gvAddonFlowerSheet.DataBind();
                }
            }
            else
            {
                gvFlowerSheet.Visible = true;
                dsFlowersheet.Tables[0].Rows.Add(dsFlowersheet.Tables[0].NewRow());
                gvFlowerSheet.DataSource = dsFlowersheet;
                gvFlowerSheet.DataBind();
                int ColCount = gvFlowerSheet.Rows[0].Cells.Count;
                gvFlowerSheet.Rows[0].Cells.Clear();
                gvFlowerSheet.Rows[0].Cells.Add(new TableCell());
                gvFlowerSheet.Rows[0].Cells[0].ColumnSpan = ColCount;
                gvFlowerSheet.Rows[0].Cells[0].Text = "<b>No Orders Found</b>.";
            }

        }

        /// <summary>
        /// Gridview which binds the details of the Flower orders by search criteria.
        /// </summary>
        protected void gvFlowerSheet_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lblSerial = (Label)e.Row.FindControl("lblSerial");
                lblSerial.Text = _i.ToString(CultureInfo.InvariantCulture);
                _i++;
            }
        }

        protected void gvAddonFlowerSheet_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lblSerial = (Label)e.Row.FindControl("lblSerial");
                lblSerial.Text = _i.ToString(CultureInfo.InvariantCulture);
                _i++;
            }
        }
    }
}