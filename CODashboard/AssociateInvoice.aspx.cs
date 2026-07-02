using System;
using System.IO;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;


namespace CODashboard
{
    public partial class AssociateInvoice : System.Web.UI.Page
    {
        decimal totalPrice = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 35 &&
                        Session["PermissionString"].ToString().Substring(35 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            GetallAssociates();
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            btnExport.Visible = false;
                        }
                    }
                    else
                    {
                        Response.Redirect("Signin.aspx", false);
                    }
                }
                else
                {
                    Response.Redirect("Signin.aspx", false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void GetallAssociates()
        {
            try
            {
                DataSet dsAssociate = AdminDL.Ins.selectAllAssociates();
                if (dsAssociate.Tables[0].Rows.Count > 0)
                {
                    ddlAssociate.DataSource = dsAssociate;
                    ddlAssociate.DataTextField = "AssociateName";
                    ddlAssociate.DataValueField = "Username";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Insert(0, "Select Associate");


                    //sp_OrdersInvoicebyAssociate
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                int CustomerID = 0;
                string Promocode = string.Empty;

                if (ddlAssociate.SelectedItem.Value != "Select Associate")
                {
                    btnExport.Visible = true;
                    lblassociate.Visible = false;
                    lblCityName.Text = string.Empty;
                    var dsAssociateInvoice = AdminDL.Ins.GetInvoicebyAssociate(txtStartDate.Text, txtEndDate.Text, ddlAssociate.SelectedItem.Text);
                    if (dsAssociateInvoice.Tables[0].Rows.Count > 0)
                    {
                        dsAssociateInvoice.Tables[0].Columns.Add("DiscountPrice", typeof(System.Decimal));
                        DataView view = new DataView(dsAssociateInvoice.Tables[0]);
                        DataTable distinctValues = view.ToTable(true, "OrderId");
                        double amount = 0;
                        for (int i = 0; i < dsAssociateInvoice.Tables[0].Rows.Count; i++)
                        {
                            amount = amount + Convert.ToDouble(dsAssociateInvoice.Tables[0].Rows[i].ItemArray[2].ToString());
                        }
                        foreach (DataRow dtRow in distinctValues.Rows)
                        {
                            
                            var ds = AdminDL.Ins.GetCustomerdetailsbyOrderId(Convert.ToInt32(dtRow["OrderId"].ToString()));
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                CustomerID = Convert.ToInt32(ds.Tables[0].Rows[0]["CustomerId"].ToString());
                                Promocode = ds.Tables[0].Rows[0]["CouponCode"].ToString();
                                DataRow dataRow = dsAssociateInvoice.Tables[0].AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["OrderId"]) == Convert.ToInt32(dtRow["OrderId"]) && r["DiscountPrice"].ToString() == "");
                                DataSet response = AdminDL.Ins.ApplyPromocode(CustomerID, Promocode);
                                if (response.Tables[0].Rows.Count > 0)
                                {
                                    var array = response.Tables[0].Rows[0]["SubCategoryId"].ToString().Split(',');
                                    foreach (DataRow dtProducts in ds.Tables[1].Rows)
                                    {
                                        bool ismatched = false;
                                        dataRow = dsAssociateInvoice.Tables[0].AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["OrderId"]) == Convert.ToInt32(dtRow["OrderId"]) && r["ProductId"].ToString() == dtProducts["ProductId"].ToString());
                                        if (dtProducts["SubCategoryId"] != null && dtProducts["SubCategoryId"].ToString() != "")
                                        {
                                            foreach (var item in array)
                                            {
                                                if (ds.Tables[1].Rows[0]["Discount"].ToString() == "0.0" && dtProducts["SubCategoryId"].ToString() == item && dtProducts.ToString() != "0")
                                                {
                                                    if (dataRow != null)
                                                    {
                                                        dataRow["DiscountPrice"] = Math.Round(Convert.ToDecimal(dataRow["Price"]) - (Convert.ToDecimal(dataRow["Price"]) * Convert.ToDecimal(ds.Tables[0].Rows[0]["Discount"])) / 100, 2);
                                                        ismatched = true;
                                                        break;
                                                    }

                                                }
                                            }
                                        }
                                        if (!ismatched)
                                        {
                                            if (dataRow != null)
                                            {
                                                dataRow["DiscountPrice"] = Convert.ToDecimal(dataRow["Price"]);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (dataRow != null)
                                    {
                                        dataRow["DiscountPrice"] = Convert.ToDecimal(dataRow["Price"]);
                                    }
                                }
                            }
                            else
                            {
                                DataRow[] dataRows = dsAssociateInvoice.Tables[0].AsEnumerable().Where(r => Convert.ToInt32(r["OrderId"]) == Convert.ToInt32(dtRow["OrderId"])).ToArray();
                                foreach (var item in dataRows)
                                {
                                    item["DiscountPrice"] = Convert.ToDecimal(item["Price"]);
                                }
                            }
                        }
                        var dsDeliveryTimingAmount = AdminDL.Ins.GetDlvryTimeInvoicebyAssociate(txtStartDate.Text, txtEndDate.Text, ddlAssociate.SelectedItem.Text);
                        if (dsDeliveryTimingAmount.Tables[0].Rows.Count > 0 && dsDeliveryTimingAmount.Tables[1].Rows.Count > 0)
                        {
                            amount = amount + Convert.ToDouble(dsDeliveryTimingAmount.Tables[0].Rows[0]["DlvryTimeInvoice"]);

                            lblttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                            lblordercount.Text = dsDeliveryTimingAmount.Tables[0].Rows[0]["totalorders"].ToString();
                            lblCityName.Text = "Delivery Cities : " + dsDeliveryTimingAmount.Tables[1].Rows[0]["CityNames"].ToString();
                        }

                        Label4.Visible = true;
                        lblttlamnt.Visible = true;

                        Label1.Visible = true;
                        lblordercount.Visible = true;
                        lblnote.Visible = true;
                        lblAddon.Visible = true;
                        lblAddon.Text = "-1 And -2 are default SubcategoryId's of Delivery Charges and Addons values";
                        DataView dv = dsAssociateInvoice.Tables[0].DefaultView;
                        dv.Sort = "orderid desc";
                        DataTable sortedDT = dv.ToTable();
                        gvOrdersInvoice.Visible = true;
                        gvOrdersInvoice.DataSource = sortedDT;
                        gvOrdersInvoice.DataBind();

                    }
                    else
                    {
                        gvOrdersInvoice.Visible = true;
                        DataTable ds = new DataTable();
                        ds = null;
                        gvOrdersInvoice.DataSource = ds;
                        gvOrdersInvoice.DataBind();
                        Label4.Text = "No Orders Found.";
                        Label4.Visible = true;
                        Label1.Visible = false;
                        lblordercount.Visible = false;
                        gvOrdersInvoice.Visible = true;
                        btnExport.Visible = false;
                        lblttlamnt.Visible = false;
                        lblCityName.Text = string.Empty;
                    }
                }
                else
                {
                    btnExport.Visible = false;
                    lblassociate.Visible = true;
                    lblassociate.Text = "Please select associate";
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx", false);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            string todaydate = DateTime.Today.Date.ToString("dd/MM/yyyy");
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + ddlAssociate.SelectedItem.Text + " Invoice " + (todaydate) + ".xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gvOrdersInvoice.AllowPaging = false;

            //var dsAssociateInvoice = AdminDL.Ins.GetInvoicebyAssociate(txtStartDate.Text, txtEndDate.Text, ddlAssociate.SelectedItem.Text);
            //if (dsAssociateInvoice.Tables[0].Rows.Count > 0)
            //{
            //    gvOrdersInvoice.Visible = true;
            //    gvOrdersInvoice.DataSource = dsAssociateInvoice;
            //    gvOrdersInvoice.DataBind();
            //    gvOrdersInvoice.Columns[4].Visible = false;
            //}

            //Change the Header Row back to white color
            gvOrdersInvoice.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < gvOrdersInvoice.HeaderRow.Cells.Count; i++)
            {
                gvOrdersInvoice.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            }

            for (int j = 0; j < gvOrdersInvoice.Rows.Count; j++)
            {
                gvOrdersInvoice.Rows[j].Style.Add("background-color", "#FFFFFF");
                gvOrdersInvoice.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                gvOrdersInvoice.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }

            gvOrdersInvoice.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }

        protected void gvOrdersInvoice_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblPrice = (Label)e.Row.FindControl("lblPrice");

                if (lblPrice.Text != "")
                {
                    decimal price = Decimal.Parse(lblPrice.Text);
                    totalPrice += price;
                }
                else
                {
                    totalPrice = 0;
                }
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lblTotalPrice = (Label)e.Row.FindControl("lblTotalPrice");

                lblTotalPrice.Text = "Total Amount : " + totalPrice.ToString();

                Label lblDeliveryTimingAmount = (Label)e.Row.FindControl("lblDlvryAmt");

                var dsDeliveryTimingAmount = AdminDL.Ins.GetDlvryTimeInvoicebyAssociate(txtStartDate.Text, txtEndDate.Text, ddlAssociate.SelectedItem.Text);

                lblDeliveryTimingAmount.Text = "Delivery Timing Rate : " + dsDeliveryTimingAmount.Tables[0].Rows[0]["DlvryTimeInvoice"].ToString();

                Label lblTotalPayableAmt = (Label)e.Row.FindControl("lblTotalPayableAmt");

                decimal TotalAmount = Decimal.Parse(totalPrice.ToString()) + Decimal.Parse(dsDeliveryTimingAmount.Tables[0].Rows[0]["DlvryTimeInvoice"].ToString());

                lblTotalPayableAmt.Text = "Total Payable Amount : " + TotalAmount;

                Label lblassociatename = (Label)e.Row.FindControl("lblassociatename");

                lblassociatename.Text = "Associate Name : " + ddlAssociate.SelectedItem.Text;

                Label lblTotalOrderCount = (Label)e.Row.FindControl("lblTotalOrderCount");

                lblTotalOrderCount.Text = "Total Orders : " + dsDeliveryTimingAmount.Tables[0].Rows[0]["totalorders"].ToString();

            }
        }
    }
}