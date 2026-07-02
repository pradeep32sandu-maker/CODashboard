using System;
using System.Globalization;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Web.Configuration;
using System.IO;


namespace CODashboard
{
    public partial class CakesheetForm : System.Web.UI.Page
    {
        public int _i = 1;
        private int _j = 1;
        private int _k = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                /// <summary>
                /// Binds Order Details of Cakes on selected date from cakesheet.aspx on PageLoad
                /// </summary>
                BindTotalCakesheet();
            }

        }

        public void BindTotalCakesheet()
        {
            DataSet dsCakesheet = AdminDL.Ins.BindCakeSheet(Session["CakeDate"].ToString(), Convert.ToInt32(Session["AssociateId"].ToString()));


            if (dsCakesheet.Tables[0].Rows.Count > 0 || dsCakesheet.Tables[1].Rows.Count > 0 || dsCakesheet.Tables[2].Rows.Count > 0)
            {
                if (dsCakesheet.Tables[0].Rows.Count > 0)
                {
                    lblSelectedDate.Text = "Cake Sheet on  " + dsCakesheet.Tables[0].Rows[0]["DeliveryDate"] + " for  " + Session["UserName"].ToString() + "  Production";
                    gvCakeSheet.DataSource = dsCakesheet.Tables[0];
                    gvCakeSheet.DataBind();
                }

                if (dsCakesheet.Tables[1].Rows.Count > 0)
                {
                    lblAddonCakeSheet.Text = "Addon Cake Sheet on  " + dsCakesheet.Tables[0].Rows[0]["DeliveryDate"] + "  for " + Session["UserName"].ToString() + " Production";
                    gvAddonCakeSheet.DataSource = dsCakesheet.Tables[1];
                    gvAddonCakeSheet.DataBind();
                    btnAddonCakesheet.Visible = true;
                }
                if (dsCakesheet.Tables[2].Rows.Count > 0)
                {
                    lblHamperCakesheet.Text = "Hamper Cake Sheet on " + dsCakesheet.Tables[0].Rows[0]["DeliveryDate"] + " for Ameerpet Production";
                    gvHamperCakesheet.DataSource = dsCakesheet.Tables[2];
                    gvHamperCakesheet.DataBind();
                    btnHampercakesheet.Visible = true;
                }
            }
            else
            {
                gvCakeSheet.Visible = true;
                dsCakesheet.Tables[0].Rows.Add(dsCakesheet.Tables[0].NewRow());
                gvCakeSheet.DataSource = dsCakesheet;
                gvCakeSheet.DataBind();
                int ColCount = gvCakeSheet.Rows[0].Cells.Count;
                gvCakeSheet.Rows[0].Cells.Clear();
                gvCakeSheet.Rows[0].Cells.Add(new TableCell());
                gvCakeSheet.Rows[0].Cells[0].ColumnSpan = ColCount;
                gvCakeSheet.Rows[0].Cells[0].Text = "<b>No Orders Found</b>.";
            }
        }

        /// <summary>
        /// Gridview which binds the details of the cake orders by search criteria.
        /// </summary>
        protected void gvCakeSheet_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lblSerial = (Label)e.Row.FindControl("lblSerial");
                lblSerial.Text = _i.ToString(CultureInfo.InvariantCulture);
                _i++;
            }
        }

        protected void gvAddonCakeSheet_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lblSerial = (Label)e.Row.FindControl("lblSerial");
                lblSerial.Text = _j.ToString(CultureInfo.InvariantCulture);
                _j++;
            }
        }

        protected void gvHamperCakesheet_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lblSerial = (Label)e.Row.FindControl("lblSerial");
                lblSerial.Text = _k.ToString(CultureInfo.InvariantCulture);
                _k++;
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + Session["CakeDate"] + " Cakesheet.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gvCakeSheet.AllowPaging = false;
            BindTotalCakesheet();
            //Change the Header Row back to white color
            gvCakeSheet.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int l = 0; l < gvCakeSheet.HeaderRow.Cells.Count; l++)
            {
                gvCakeSheet.HeaderRow.Cells[l].Style.Add("background-color", "#df5015");
            }
            gvCakeSheet.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }

        protected void btnAddonCakesheet_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + Session["CakeDate"] + " AddonCakesheet.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gvAddonCakeSheet.AllowPaging = false;
            BindTotalCakesheet();
            //Change the Header Row back to white color
            gvAddonCakeSheet.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < gvAddonCakeSheet.HeaderRow.Cells.Count; i++)
            {
                gvAddonCakeSheet.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            }
            gvAddonCakeSheet.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }

        protected void btnHampercakesheet_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + Session["CakeDate"] + " HamperCakesheet.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gvHamperCakesheet.AllowPaging = false;
            BindTotalCakesheet();
            //Change the Header Row back to white color
            gvHamperCakesheet.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < gvHamperCakesheet.HeaderRow.Cells.Count; i++)
            {
                gvHamperCakesheet.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            }
            gvHamperCakesheet.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}