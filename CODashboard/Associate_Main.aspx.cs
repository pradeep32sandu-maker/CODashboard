using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.Configuration;

namespace CODashboard
{
    public partial class Associate_Main : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 23 &&
                        Session["PermissionString"].ToString().Substring(23 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            rdbtnDeliveryDate.Checked = true;
                            BindFutureOrders();
                            lblFutureOrders.Visible = false;
                        }
                        btnForward.Visible = false;
                        btnYellowPagePrint.Visible = false;
                        btnGreetings.Visible = false;
                        btndeliveredstatus.Visible = false;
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



        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblFutureOrders.Visible = false;
                lblCount.Visible = true;
                //lblStartDate.Visible = true;
                //lblEndDate.Visible = true;
                BindOrdersView();
                lblFutureOrders.Visible = true;
                gvNewOrders.Visible = true;
                btnYellowPagePrint.Visible = true;
                btnGreetings.Visible = true;
                light.Visible = false;
                btndeliveredstatus.Visible = true;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        /// <summary>
        /// Binds all the future orders to be delivered.
        /// </summary>
        private void BindFutureOrders()
        {
            try
            {
                var dsFutured = OrderDL.Ins.getFutureordersforAssociate(Session["Associate"].ToString());
                // lblCount.Text = dsFutured.Tables[0].Rows.Count + " Futureorders Found";
                if (dsFutured.Tables[0].Rows.Count > 0)
                {
                    gvNewOrders.DataSource = dsFutured;
                    gvNewOrders.DataBind();
                    foreach (GridViewRow row in gvNewOrders.Rows)
                    {
                        var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField2"));
                        var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                        var lblshippingcost = (Label)(row.Cells[4].FindControl("lblshippingcost"));
                        var shippingcost = Convert.ToDecimal(lblshippingcost.Text);
                        var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                        var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 10)
                            {
                                lblStar.Visible = true;
                            }
                        }
                        var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkorderId.Text);
                        decimal total = 0;
                        foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                        {
                            var lblprodid = new Label();
                            var subtotal = Convert.ToDecimal(ordproduct["Price"].ToString()) *
                                               Convert.ToDecimal(ordproduct["Quantity"].ToString());
                            total += subtotal;

                            lblprodid.ForeColor = Color.Black;
                            lblprodid.Text = ordproduct["ProductId"] + "-" + ordproduct["Price"] + "(" +
                                             ordproduct["Quantity"] + ")" + " = " + subtotal.ToString(CultureInfo.InvariantCulture);


                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblprodid);
                        }
                        var lbltotal = new Label { ForeColor = Color.Black, Text = "Total =" + total.ToString(CultureInfo.InvariantCulture) };

                        var lblGarndTotal = new Label
                        {
                            Text = "Grand Total =" + decimal.Round(total + shippingcost, 2).ToString(CultureInfo.InvariantCulture)
                        };

                        placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                        placeholdgiftitems.Controls.Add(lbltotal);
                        placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                        placeholdgiftitems.Controls.Add(lblGarndTotal);
                    }
                    ViewState["Futureorders"] = "futureorder";
                }
                else
                {
                    dsFutured.Tables[0].Rows.Add(dsFutured.Tables[0].NewRow());
                    gvNewOrders.DataSource = dsFutured.Tables[0];
                    gvNewOrders.DataBind();
                    var colCount = gvNewOrders.Rows[0].Cells.Count;
                    gvNewOrders.Rows[0].Cells.Clear();
                    gvNewOrders.Rows[0].Cells.Add(new TableCell());
                    gvNewOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvNewOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSearchOrderNo_Click(object sender, EventArgs e)
        {
            if (txtOrderNo.Text == "")
            {
                lblMsg.Visible = true;
            }
            else
            {
                Session["ordNo"] = txtOrderNo.Text.Trim();
                if (Session["Associate"].ToString() == "Hyderabad")
                {
                    btnForward.Visible = true;
                }
                BindSearchOrder();
                lblFutureOrders.Visible = false;
                lblCount.Visible = false;
                //lblStartDate.Visible = false;
                //lblEndDate.Visible = false;
                lblFutureOrders.Visible = true;
                btnUpdate.Visible = true;
                gvNewOrders.Visible = true;
                btnYellowPagePrint.Visible = true;
                btnGreetings.Visible = true;
                btndeliveredstatus.Visible = true;
            }
        }

        /// <summary>
        /// Binds all the Customer order history by the order id
        /// </summary>
        private void BindSearchOrder()
        {
            try
            {
                lblMsg.Visible = false;
                if (txtOrderNo.Text != string.Empty)
                {
                    var dsSearch = OrderDL.Ins.GetCustomerOrderHistorybyOrderid(txtOrderNo.Text);
                    if (dsSearch.Tables[0].Rows.Count > 0)
                    {
                        gvNewOrders.DataSource = dsSearch;
                        gvNewOrders.DataBind();
                        foreach (GridViewRow row in gvNewOrders.Rows)
                        {
                            var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                            var lblshippingcost = (Label)(row.Cells[4].FindControl("lblshippingcost"));
                            var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField2"));
                            var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                            var shippingcost = Convert.ToDecimal(lblshippingcost.Text);
                            var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                            var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                            if (dsCustCount.Tables[0].Rows.Count > 0)
                            {
                                if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 10)
                                {
                                    lblStar.Visible = true;
                                }
                            }
                            var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkorderId.Text);
                            decimal total = 0;
                            foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                            {
                                var lblprodid = new Label();
                                var subtotal = Convert.ToDecimal(ordproduct["Price"].ToString()) *
                                                   Convert.ToDecimal(ordproduct["Quantity"].ToString());
                                total += subtotal;

                                lblprodid.ForeColor = Color.Black;
                                lblprodid.Text = ordproduct["ProductId"] + "-" + ordproduct["Price"] + "(" +
                                                 ordproduct["Quantity"] + ")" + " = " + subtotal.ToString(CultureInfo.InvariantCulture);


                                placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                                placeholdgiftitems.Controls.Add(lblprodid);
                            }
                            var lbltotal = new Label { ForeColor = Color.Black, Text = "Total =" + total.ToString(CultureInfo.InvariantCulture) };

                            var lblGarndTotal = new Label
                            {
                                Text = "Grand Total =" + decimal.Round(total + shippingcost, 2).ToString(CultureInfo.InvariantCulture)
                            };

                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lbltotal);
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblGarndTotal);
                        }
                    }
                    else
                    {
                        dsSearch.Tables[0].Rows.Add(dsSearch.Tables[0].NewRow());
                        gvNewOrders.DataSource = dsSearch.Tables[0];
                        gvNewOrders.DataBind();
                        gvNewOrders.Visible = true;
                        var colCount = gvNewOrders.Rows[0].Cells.Count;
                        gvNewOrders.Rows[0].Cells.Clear();
                        gvNewOrders.Rows[0].Cells.Add(new TableCell());
                        gvNewOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvNewOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        private void BindOrdersView()
        {
            try
            {
                btnUpdate.Visible = true;
                lblMsg.Text = "";
                if (rdbtnRecivedDate.Checked)
                {
                    if (Session["Associate"].ToString() == "Hyderabad")
                    {
                        btnForward.Visible = true;
                    }
                    var dsrecived = OrderDL.Ins.GetOrdersbyDates((txtStartDate.Text), (txtEndDate.Text), Session["Associate"].ToString());
                    lblCount.Text = "No of Orders : " + dsrecived.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                    //lblStartDate.Text = txtStartDate.Text.ToString() + " to ";
                    //lblEndDate.Text = txtEndDate.Text.ToString();
                    if (dsrecived.Tables[0].Rows.Count > 0)
                    {
                        gvNewOrders.DataSource = dsrecived;
                        gvNewOrders.DataBind();
                        gvNewOrders.Visible = true;


                        var m = dsrecived.Tables[0].Select("OrderStatus='Order Received'").Length;
                        if (m > 0)
                        {
                            recievedcount.Visible = true;
                            lblrecievedcount.Text = m.ToString();
                        }

                        foreach (GridViewRow row in gvNewOrders.Rows)
                        {
                            var lnkorderstatus = (LinkButton)(row.Cells[7].FindControl("lnkOrderStatus"));
                            LinkButton lbtn = (LinkButton)(row.Cells[7].FindControl("lnkOrderStatus"));

                            if (lnkorderstatus.Text == "Order Received")
                            {

                                lbtn.ForeColor = System.Drawing.Color.Red;
                            }
                            else if (lnkorderstatus.Text == "Ready For Delivery")
                            {
                                lbtn.ForeColor = System.Drawing.Color.Blue;
                            }
                            else if (lnkorderstatus.Text == "Dispatched")
                            {
                                lbtn.ForeColor = System.Drawing.Color.Magenta;
                            }
                            else
                            {
                                lbtn.ForeColor = System.Drawing.Color.Green;
                            }

                            var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                            var lblshippingcost = (Label)(row.Cells[4].FindControl("lblshippingcost"));
                            var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField2"));
                            var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                            var shippingcost = Convert.ToDecimal(lblshippingcost.Text);
                            var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                            var dsCustCount =
                                OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                            if (dsCustCount.Tables[0].Rows.Count > 0)
                            {
                                if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 10)
                                {
                                    lblStar.Visible = true;
                                }
                            }
                            var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkorderId.Text);
                            decimal total = 0;
                            foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                            {
                                var lblprodid = new Label();
                                var subtotal = Convert.ToDecimal(ordproduct["Price"].ToString()) *
                                                   Convert.ToDecimal(ordproduct["Quantity"].ToString());
                                total += subtotal;
                                lblprodid.ForeColor = Color.Black;
                                lblprodid.Text = ordproduct["ProductId"] + "-" + ordproduct["Price"] + "(" +
                                                 ordproduct["Quantity"] + ")" + " = " + subtotal.ToString(CultureInfo.InvariantCulture);


                                placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                                placeholdgiftitems.Controls.Add(lblprodid);
                            }
                            var lbltotal = new Label { ForeColor = Color.Black, Text = "Total =" + total.ToString(CultureInfo.InvariantCulture) };
                            var lblGarndTotal = new Label
                            {
                                Text = "Grand Total =" + decimal.Round(total + shippingcost, 2).ToString(CultureInfo.InvariantCulture)
                            };
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lbltotal);
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblGarndTotal);
                        }
                    }
                    else
                    {
                        dsrecived.Tables[0].Rows.Add(dsrecived.Tables[0].NewRow());
                        gvNewOrders.DataSource = dsrecived.Tables[0];
                        gvNewOrders.DataBind();
                        gvNewOrders.Visible = true;
                        var colCount = gvNewOrders.Rows[0].Cells.Count;
                        gvNewOrders.Rows[0].Cells.Clear();
                        gvNewOrders.Rows[0].Cells.Add(new TableCell());
                        gvNewOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvNewOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }

                }
                else
                {
                    var dsDelivery = OrderDL.Ins.GetOrdersbyDeliveryDate(txtStartDate.Text, txtEndDate.Text,
                                                                             Session["Associate"].ToString());
                    lblCount.Text = "No of Orders : " + dsDelivery.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                    //lblStartDate.Text = txtStartDate.Text.ToString() + " to ";
                    //lblEndDate.Text = (txtEndDate.Text).ToString();
                    if (dsDelivery.Tables[0].Rows.Count > 0)
                    {
                        gvNewOrders.DataSource = dsDelivery;
                        gvNewOrders.DataBind();
                        gvNewOrders.Visible = true;

                        var m = dsDelivery.Tables[0].Select("OrderStatus='Order Received'").Length;
                        if (m > 0)
                        {
                            recievedcount.Visible = true;
                            lblrecievedcount.Text = m.ToString();
                        }


                        foreach (GridViewRow row in gvNewOrders.Rows)
                        {
                            var lnkorderstatus = (LinkButton)(row.Cells[7].FindControl("lnkOrderStatus"));
                            LinkButton lbtn = (LinkButton)(row.Cells[7].FindControl("lnkOrderStatus"));

                            if (lnkorderstatus.Text == "Order Received")
                            {

                                lbtn.ForeColor = System.Drawing.Color.Red;
                            }
                            else if (lnkorderstatus.Text == "Ready For Delivery")
                            {
                                lbtn.ForeColor = System.Drawing.Color.Blue;
                            }
                            else if (lnkorderstatus.Text == "Dispatched")
                            {
                                lbtn.ForeColor = System.Drawing.Color.Magenta;
                            }
                            else
                            {
                                lbtn.ForeColor = System.Drawing.Color.Green;
                            }
                            var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                            var lblshippingcost = (Label)(row.Cells[4].FindControl("lblshippingcost"));
                            var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField2"));
                            var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                            var shippingcost = Convert.ToDecimal(lblshippingcost.Text);
                            var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                            var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                            if (dsCustCount.Tables[0].Rows.Count > 0)
                            {
                                if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 10)
                                {
                                    lblStar.Visible = true;
                                }
                            }
                            var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkorderId.Text);
                            decimal total = 0;
                            foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                            {
                                var lblprodid = new Label();
                                var subtotal = Convert.ToDecimal(ordproduct["Price"].ToString()) *
                                                   Convert.ToDecimal(ordproduct["Quantity"].ToString());
                                total += subtotal;

                                lblprodid.ForeColor = Color.Black;
                                lblprodid.Text = ordproduct["ProductId"] + "-" + ordproduct["Price"] + "(" +
                                                 ordproduct["Quantity"] + ")" + " = " + subtotal.ToString(CultureInfo.InvariantCulture);


                                placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                                placeholdgiftitems.Controls.Add(lblprodid);
                            }
                            var lbltotal = new Label
                            {
                                ForeColor = Color.Black,
                                Text = "Total =" + total.ToString(CultureInfo.InvariantCulture)
                            };
                            var lblGarndTotal = new Label
                            {
                                Text = "Grand Total =" + decimal.Round(total + shippingcost, 2).ToString(CultureInfo.InvariantCulture)
                            };
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lbltotal);
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblGarndTotal);
                        }
                    }
                    else
                    {
                        dsDelivery.Tables[0].Rows.Add(dsDelivery.Tables[0].NewRow());
                        gvNewOrders.DataSource = dsDelivery.Tables[0];
                        gvNewOrders.DataBind();
                        gvNewOrders.Visible = true;
                        var colCount = gvNewOrders.Rows[0].Cells.Count;
                        gvNewOrders.Rows[0].Cells.Clear();
                        gvNewOrders.Rows[0].Cells.Add(new TableCell());
                        gvNewOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvNewOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
                ViewState["Futureorders"] = "Ordersview";
            }
            catch (Exception ex)
            {
                Response.Redirect("/Signin.aspx");
            }
        }


        protected void parent(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var orderid = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "orderid"));
                var ds2 = OrderDL.Ins.getproductsbyprderid(orderid);
                var dl2 = (DataList)e.Row.FindControl("dl1");
                dl2.DataSource = ds2;
                dl2.DataBind();
            }
        }


        protected void gvNewOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvNewOrders.PageIndex = e.NewPageIndex;
                if (ViewState["Futureorders"].ToString() == "futureorder")
                {
                    BindFutureOrders();
                    gvNewOrders.Visible = true;
                }
                else if (ViewState["Futureorders"].ToString() == "Ordersview")
                {
                    BindOrdersView();
                    gvNewOrders.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvNewOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewOrder")
                {
                    BindOrdersView();
                    light.Visible = false;
                    btnYellowPagePrint.Visible = true;
                    btnGreetings.Visible = true;
                    btndeliveredstatus.Visible = true;
                    Page.RegisterStartupScript("Openform", "<script>window.open('../OrdersView.aspx?ord=" + e.CommandArgument + "')</script>");
                }
                if (e.CommandName == "OrderStatus")
                {
                    BindOrdersView();
                    btnYellowPagePrint.Visible = true;
                    btnGreetings.Visible = true;
                    btndeliveredstatus.Visible = true;
                    light.Visible = false;
                    Page.RegisterStartupScript("Updateorder",
     "<script>window.open('../Associate_UpdateOrderStatus.aspx?oi=" + e.CommandArgument + "')</script>");
                    //Response.Redirect("../Associate_UpdateOrderStatus.aspx?oi=" + e.CommandArgument + "", false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in gvNewOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        var hdf = (HiddenField)(row.Cells[0].FindControl("HiddenField1"));
                        var lnkOrderstatus = (LinkButton)(row.Cells[8].FindControl("lnkOrderStatus"));
                        if (lnkOrderstatus.Text == "Order Received")
                        {
                            const string str = "Ready For Delivery";
                            OrderDL.Ins.UpdateOrderStatusbyOid(hdf.Value, str);
                            if (ViewState["Futureorders"].ToString() == "futureorder")
                            {
                                BindFutureOrders();
                                gvNewOrders.Visible = true;
                            }
                            else if (ViewState["Futureorders"].ToString() == "Ordersview")
                            {
                                BindOrdersView();
                                gvNewOrders.Visible = true;
                            }
                            Page.RegisterStartupScript("updatestatus", "<script>visbleity();</script>");
                        }
                        else
                        {
                            if (ViewState["Futureorders"].ToString() == "futureorder")
                            {
                                BindFutureOrders();
                                gvNewOrders.Visible = true;
                            }
                            else if (ViewState["Futureorders"].ToString() == "Ordersview")
                            {
                                BindOrdersView();
                                gvNewOrders.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnForward_Click(object sender, EventArgs e)
        {
            try
            {
                var strorderids = string.Empty;
                foreach (GridViewRow row in gvNewOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[1].FindControl("CheckBox1"))).Checked)
                    {
                        var lnkorid = (LinkButton)(row.Cells[2].FindControl("lnkOrderId"));

                        strorderids += lnkorid.Text + ",";
                        //GvOrders.Rows[2].Visible = true;
                    }

                }
                Page.RegisterStartupScript("Openfarmess",
     "<script>window.open('../Cust_ForwardMessage.aspx?om=" + strorderids +
                                           "')</script>");

                BindOrdersView();
                gvNewOrders.Visible = true;

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnYellowPagePrint_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in gvNewOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        var hdf = (HiddenField)(row.Cells[0].FindControl("HiddenField1"));
                        var OrderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        Page.RegisterStartupScript("Openform",
     "<script>window.open('../YellowPage.aspx?orderid=" + OrderId.CommandArgument +
                                                   "')</script>");
                    }

                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                    //                                                  "<script language='javascript' type='text/javascript' >alert('Please Select the Checkbox');</script>",
                    //                                                  false);
                    //}

                }
                BindOrdersView();
                gvNewOrders.Visible = true;
                btnYellowPagePrint.Visible = true;
                btnGreetings.Visible = true;
                btndeliveredstatus.Visible = true;
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnGreetings_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in gvNewOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        var hdf = (HiddenField)(row.Cells[0].FindControl("HiddenField1"));
                        var OrderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        Page.RegisterStartupScript("Openform",
     "<script>window.open('../GreetingMessage.aspx?orderid=" + OrderId.CommandArgument +
                                                   "')</script>");

                    }

                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                    //                                                  "<script language='javascript' type='text/javascript' >alert('Please Select the Checkbox');</script>",
                    //                                                  false);
                    //}
                }
                BindOrdersView();
                gvNewOrders.Visible = true;
                btnYellowPagePrint.Visible = true;
                btnGreetings.Visible = true;
                btndeliveredstatus.Visible = true;
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        //-------------------for multiple status changing

        protected void btndeliveredstatus_Click(object sender, EventArgs e)
        {
            try
            {
                var totalorderids = string.Empty;

                foreach (GridViewRow row in gvNewOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        var hdf = (HiddenField)(row.Cells[0].FindControl("HiddenField3"));
                        var CheckboxOrderid = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        totalorderids += hdf.Value + ",";
                        //totalorderids += CheckboxOrderid.CommandArgument + ",";
                        light.Visible = true;
                        txtorderid.Text = totalorderids;

                    }


                }
                Binddlordstatus();
                light.Visible = true;
                BindOrdersView();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }
        private void Binddlordstatus()
        {
            try
            {
                var llist1 = new ListItem("Select DeliveryStatus", "0");
                var list2 = new ListItem("Ready For Delivery", "1");
                var list3 = new ListItem("Delivered", "2");
                var list4 = new ListItem("__________________", "3");
                var list5 = new ListItem("Partial Delivery", "4");
                var list6 = new ListItem("Refused by Recipient", "5");
                ddlOrderStatus.Items.Add(llist1);
                ddlOrderStatus.Items.Add(list2);
                ddlOrderStatus.Items.Add(list3);
                ddlOrderStatus.Items.Add(list4);
                ddlOrderStatus.Items.Add(list5);
                ddlOrderStatus.Items.Add(list6);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnsendmail_Click(object sender, EventArgs e)
        {

            if (ddlOrderStatus.SelectedIndex != 0)
            {
                string orderidlist = txtorderid.Text.TrimEnd(',');
                var emaillist = OrderDL.Ins.GetEmailList(orderidlist);

                if (emaillist.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow ordemails in emaillist.Tables[0].Rows)
                    {

                        //order delivery mail for customer
                        string FirstName = ordemails["Customerfirstname"].ToString();
                        String OrderId = ordemails["orderid"].ToString();
                        string emailid = ordemails["customeremail"].ToString();

                        if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered")
                        {
                            int Tempid = 7;
                            string body = "";
                            string smsbody = "";




                            OrderDL.Ins.UpdateOrderStatusbyOid(OrderId,
                                                                       ddlOrderStatus.SelectedItem.Text);


                            DataSet dsEmailTemplate = new DataSet();
                            dsEmailTemplate = CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);

                            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
                            {
                                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                                body = body.Replace("CUSTOMERNAME", "" + FirstName + "");
                                body = body.Replace("ORDERNUMBER", "" + OrderId + "");
                            }
                            MailMessage mailMsg = new MailMessage();
                            mailMsg.To.Add(new MailAddress(emailid));
                            mailMsg.From = new MailAddress("noreply@countryoven.com");
                            mailMsg.Subject = dsEmailTemplate.Tables[0].Rows[0]["Subject"].ToString(); ;

                            mailMsg.Body = body;
                            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                            //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");

                            smtpClient.Credentials = credentials;
                            smtpClient.Send(mailMsg);


                            //order delivered sms for customers
                            if (ordemails["customerphone"].ToString() != "" && ordemails["customercountry"].ToString() != "")
                            {
                                if (ordemails["customercountry"].ToString() == "India")
                                {

                                    string phonenumber = ordemails["customerphone"].ToString();       //customer phone number
                                    string Invoicenumber = ordemails["sno"].ToString();              //customer order number  


                                    DataSet dscontent = new DataSet();
                                    dscontent = ProjectDL.OrderDL.Ins.Getsmscontent(3, emaillist.Tables[0].Rows[0]["SNo"].ToString());

                                    smsbody = dscontent.Tables[0].Rows[0]["Smsbody"].ToString();

                                    smsbody = smsbody.Replace("INVOICENO", "" + Invoicenumber + "");

                                    SMSCAPI obj = new SMSCAPI();
                                    string strPostResponse;
                                    string username = ConfigurationManager.AppSettings["Username"].ToString();
                                    string password = ConfigurationManager.AppSettings["Password"].ToString();

                                    strPostResponse = obj.SendSMS(username, password, phonenumber, smsbody);
                                    Response.Write("Server Response " + strPostResponse);


                                }
                            }
                        }

                        else
                        {
                            ProjectDL.OrderDL.Ins.UpdateOrderStatusbyOid(OrderId, ddlOrderStatus.SelectedItem.Text);
                        }


                    }
                }
                else
                {

                    Page.RegisterStartupScript("asdssads", "<script>alert('NO orders found');</script>");

                }
                lblmailsent.Text = emaillist.Tables[0].Rows.Count.ToString() + "  orders updated successfully";
                BindOrdersView();
            }

            else
            {

                Page.RegisterStartupScript("asdssads", "<script>alert('Select DeliveryStatus');</script>");

            }


        }

        #region route orders to madhapur and kukatpally

        protected void btnrouteorders_Click(object sender, EventArgs e)
        {
            try
            {
                txtrouteorders.Text = "";
                lblordersrouted.Text = "";
                var totalorderids = string.Empty;

                foreach (GridViewRow row in gvNewOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        var hdf = (HiddenField)(row.Cells[0].FindControl("HiddenField3"));
                        var CheckboxOrderid = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        totalorderids += hdf.Value + ",";
                        //totalorderids += CheckboxOrderid.CommandArgument + ",";
                        // light.Visible = true;
                        txtrouteorders.Text = totalorderids;

                    }


                }
                routeorders.Visible = true;
                //BindOrdersView();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnroutesubmit_Click(object sender, EventArgs e)
        {
            if (ddlbakeryassociates.SelectedIndex != 0 && txtrouteorders.Text != "")
            {
                try
                {
                    string orderidlist = txtrouteorders.Text.TrimEnd(',');
                    var emaillist = OrderDL.Ins.GetEmailList(orderidlist);

                    if (emaillist.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow ordemails in emaillist.Tables[0].Rows)
                        {

                            //order delivery mail for customer
                            string FirstName = ordemails["Customerfirstname"].ToString();
                            String OrderId = ordemails["orderid"].ToString();
                            string emailid = ordemails["customeremail"].ToString();
                            string InvoiceNo = ordemails["sno"].ToString();

                            if (ddlbakeryassociates.SelectedItem.Text.ToUpper() == "MADHAPUR BAKERY")
                            {
                                OrderDL.Ins.RouteOrderstoBakery(OrderId, "Madhapur-Hyderabad");
                                lblordersrouted.Text = emaillist.Tables[0].Rows.Count.ToString() + "  orders routed successfully to MADHAPUR Bakery";
                                sendemailtobakeryassociates(OrderId, "madhapur@countryoven.com", InvoiceNo);
                            }
                            else if (ddlbakeryassociates.SelectedItem.Text.ToUpper() == "KUKATPALLY BAKERY")
                            {
                                OrderDL.Ins.RouteOrderstoBakery(OrderId, "Kukatpally-Hyderabad");
                                lblordersrouted.Text = emaillist.Tables[0].Rows.Count.ToString() + "  orders routed successfully to Kukatpally Bakery";
                                sendemailtobakeryassociates(OrderId, "kukatpally@countryoven.com", InvoiceNo);
                            }
                            //else if (ddlbakeryassociates.SelectedItem.Text.ToUpper() == "MADHAPUR MOTHERS DAY")
                            //{
                            //    OrderDL.Ins.RouteOrderstoBakery(OrderId, "Madhapur-MothersDay");
                            //    lblordersrouted.Text = emaillist.Tables[0].Rows.Count.ToString() + "  orders routed successfully to Madhapur Mother's Day Panel";
                            //    sendemailtobakeryassociates(OrderId, "santhan@countryoven.com", InvoiceNo);
                            //}
                            else
                            {
                                OrderDL.Ins.RouteOrderstoBakery(OrderId, "Hyderabad");
                                lblordersrouted.Text = emaillist.Tables[0].Rows.Count.ToString() + "  orders routed successfully to Ameerpet Bakery";
                                sendemailtobakeryassociates(OrderId, "hyd@countryoven.com", InvoiceNo);
                            }


                        }
                    }
                    else
                    {

                        Page.RegisterStartupScript("asdssads", "<script>alert('Please select the order');</script>");

                    }

                    BindOrdersView();
                    light.Visible = false;
                    txtrouteorders.Text = "";
                    ddlbakeryassociates.SelectedIndex = 0;


                }
                catch (Exception ex)
                {

                    Page.RegisterStartupScript("asdds", "<script>alert('Invoice should be integer');</script>");

                }

            }

            else
            {

                Page.RegisterStartupScript("asdssads", "<script>alert('Select below fields');</script>");

            }
        }

        private void sendemailtobakeryassociates(string OrderId, string BakeryEmail, string InvoiceNo)
        {


            string body = string.Empty;
            string smsbody = string.Empty;

            body = "Order " + OrderId + ", has been forwarded. Please check in your interface with the Invoice " + InvoiceNo;

            MailMessage mailMsg = new MailMessage();
            mailMsg.To.Add(new MailAddress(BakeryEmail));
            if (BakeryEmail == "kukatpally@countryoven.com")
            {
                mailMsg.CC.Add(new MailAddress("dinakar@countryoven.com"));
            }
            //else if (BakeryEmail == "madhapur@countryoven.com")
            //{
            //    mailMsg.CC.Add(new MailAddress("rajesh.chopra@countryoven.com"));
            //}

            mailMsg.From = new MailAddress("contact@countryoven.com");
            mailMsg.Subject = "Order Forwarded";
            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);
        }

        #endregion
    }
}