using ProjectDL;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{
    public partial class LateMinDeliveryOrders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetallAssociates();

                if (Session["StartDate1"] != null && Session["EndDate1"] != null)
                {
                    txtStartDate.Text = Session["StartDate1"].ToString();
                    txtEndDate.Text = Session["EndDate1"].ToString();
                }
                else
                {
                    txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                    txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                }

                if (Session["DropdownCity"] != null)
                {
                    ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));
                }

                BindLastMinOrders();

            }
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            Session["StartDate1"] = txtStartDate.Text;
            Session["EndDate1"] = txtEndDate.Text;
            if (ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString())) != ddlcities.SelectedIndex)
            {
                if (ddlcities.SelectedIndex == 0)
                {
                    Session["DropdownCity"] = "No Associate";
                    BindLastMinOrders();
                }
                else
                {
                    Session["DropdownCity"] = ddlcities.SelectedItem;
                    BindLastMinOrders();
                }
            }
            else
            {
                BindLastMinOrders();
            }
        }
        private void BindLastMinOrders()
        {
            try
            {
                string associate;

                if (Session["DropdownCity"] != "No Associate")
                {
                    associate = Session["DropdownCity"].ToString();
                }
                else
                {
                    associate = "0";
                }

                var dsLastMinOrders = DashboardDL.Ins.GetLastMinOrdersbyDates(txtStartDate.Text, txtEndDate.Text, associate);

                if (dsLastMinOrders.Tables[4].Rows.Count > 0)
                {



                    GvCurrentOrders.DataSource = dsLastMinOrders.Tables[4];
                    GvCurrentOrders.DataBind();


                    lbltotalorders.Text = dsLastMinOrders.Tables[4].Rows.Count.ToString();

                    foreach (GridViewRow row in GvCurrentOrders.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblOrderHistory = (Label)(row.Cells[6].FindControl("lblOrderHistory"));
                        var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                        var placeholdmessage = (PlaceHolder)(row.Cells[4].FindControl("placeholdmessage"));
                        var lnkOrderNo = (HiddenField)(row.Cells[1].FindControl("HiddenField1"));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
                            {
                                lblOrderHistory.Text = "New";
                            }
                            else
                            {
                                lblOrderHistory.Text = "R-" + (dsCustCount.Tables[0].Rows[0]["custcount"].ToString());
                            }
                        }
                        var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkOrderNo.Value);
                        foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                        {
                            var lblprodid = new Label();
                            var lblpromsg = new Label();
                            lblprodid.Text = ordproduct["ProductId"] + " : " + "(" + ordproduct["Quantity"] + ")";
                            lblpromsg.Text = ordproduct["Message"].ToString();
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblprodid);
                            placeholdmessage.Controls.Add(new LiteralControl("</br>"));
                            placeholdmessage.Controls.Add(lblpromsg);
                        }
                    }
                }
                else
                {
                    lbltotalorders.Text = dsLastMinOrders.Tables[0].Rows.Count.ToString();
                    dsLastMinOrders.Tables[0].Rows.Add(dsLastMinOrders.Tables[0].NewRow());
                    GvCurrentOrders.DataSource = dsLastMinOrders;
                    GvCurrentOrders.DataBind();
                    var colCount = GvCurrentOrders.Rows[0].Cells.Count;
                    GvCurrentOrders.Rows[0].Cells.Clear();
                    GvCurrentOrders.Rows[0].Cells.Add(new TableCell());
                    GvCurrentOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvCurrentOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
                ViewState["CurrentDayOrders"] = "Ordersview";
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
                    ddlcities.DataSource = dsAssociate;
                    ddlcities.DataTextField = "AssociateName";
                    ddlcities.DataValueField = "AssociateName";
                    ddlcities.DataBind();
                    ddlcities.Items.Insert(0, "All Associates");
                    if (Session["UserType"].ToString() == "Associate")
                    {
                        Session["DropdownCity"] = Session["Associate"];
                        ddlcities.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}
