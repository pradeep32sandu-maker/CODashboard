using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class FinanceMain : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 6 &&
                        Session["PermissionString"].ToString().Substring(6 - 1, 1) == "1")
                    {
                        if (!Page.IsPostBack)
                        {
                            lblmsg.Visible = false;
                            FillAssociates();
                            hidSortKey.Value = "OrderId";
                            hidOrderKey.Value = "Asc";
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            rdbtnRecivedOrders.Checked = true;
                            Fillsearched1();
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

        protected void btnsubmit_click(object sender, EventArgs e)
        {
            Fillsearched1();
        }

        /// <summary>
        /// Method for binding Data of Specific Associate To Get Specific Orders and Summary of Associates into Gridview
        /// </summary>
        private void Fillsearched1()
        {
            try
            {
                totals.Visible = true;
                associateorders.Visible = true;
                orders.Visible = false;
                Label2.Visible = true;
                Label3.Visible = true;
                Label4.Visible = true;
                if (rdbtnRecivedOrders.Checked)
                {
                    srch.Text = "Recieved date";
                    var dsrecived = AdminDL.Ins.getrecOrdersbyassociate(txtStartDate.Text, txtEndDate.Text,
                                                                            ddlassociates.SelectedItem.Text);
                    if (dsrecived.Tables[0].Rows.Count > 0)
                    {
                        double sum = 0;
                        double amount = 0;
                        double shpngamnt = 0;
                        double deltimingrate = 0;
                        for (int i = 0; i < dsrecived.Tables[0].Rows.Count; i++)
                        {
                            lbltotal.Visible = true;
                            sum = sum + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[0].ToString());
                            lblorders.Text = sum.ToString(CultureInfo.InvariantCulture);
                            nooford.Text = sum.ToString(CultureInfo.InvariantCulture);
                            amount = amount + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[1].ToString());
                            ttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                            shpngamnt = shpngamnt +
                                        Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[2].ToString());
                            ttlshpngamnt.Text = shpngamnt.ToString(CultureInfo.InvariantCulture);
                            deltimingrate = deltimingrate +
                                            Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[3].ToString());
                            lbldeltimingrate.Text = deltimingrate.ToString(CultureInfo.InvariantCulture);
                        }
                        lblttlamnt.Text =
                            Convert.ToString(Convert.ToDouble(lbldeltimingrate.Text) +
                                             Convert.ToDouble(ttlshpngamnt.Text) + Convert.ToDouble(ttlamnt.Text));
                        GVOrders.Visible = true;
                        //GVAssociate.Visible = true;
                        lblmsg.Visible = false;
                        divtoplbls.Visible = true;
                        totals.Visible = true;
                        GVOrders.DataSource = dsrecived.Tables[0];
                        GVOrders.DataBind();
                        //GVAssociate.DataSource = dsrecived.Tables[1];
                        //GVAssociate.DataBind();
                    }
                    else
                    {
                        GVOrders.Visible = false;
                        srch.Visible = false;
                        lblmsg.Visible = true;
                        divtoplbls.Visible = false;
                        totals.Visible = false;
                    }
                }
                else if (rdbtnDeliverdOrders.Checked)
                {
                    srch.Text = "Delivery date";

                    var dsrecived = AdminDL.Ins.getdelOrdersbyassociate(txtStartDate.Text, txtEndDate.Text, ddlassociates.SelectedItem.Text);
                    if (dsrecived.Tables[0].Rows.Count > 0)
                    {
                        double sum = 0;
                        double amount = 0;
                        double shpngamnt = 0;
                        double deltimingrate = 0;
                        for (var i = 0; i < dsrecived.Tables[0].Rows.Count; i++)
                        {
                            lbltotal.Visible = true;
                            sum = sum + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[0].ToString());
                            lblorders.Text = sum.ToString(CultureInfo.InvariantCulture);
                            nooford.Text = sum.ToString(CultureInfo.InvariantCulture);
                            amount = amount + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[1].ToString());
                            ttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                            shpngamnt = shpngamnt +
                                        Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[2].ToString());
                            ttlshpngamnt.Text = shpngamnt.ToString(CultureInfo.InvariantCulture);
                            deltimingrate = deltimingrate +
                                            Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[3].ToString());
                            lbldeltimingrate.Text = deltimingrate.ToString(CultureInfo.InvariantCulture);
                        }
                        lblttlamnt.Text =
                            Convert.ToString(Convert.ToDouble(lbldeltimingrate.Text) +
                                             Convert.ToDouble(ttlshpngamnt.Text) + Convert.ToDouble(ttlamnt.Text));

                        GVOrders.Visible = true;
                        //GVAssociate.Visible = true;
                        lblmsg.Visible = false;
                        divtoplbls.Visible = true;
                        totals.Visible = true;
                        GVOrders.DataSource = dsrecived.Tables[0];
                        GVOrders.DataBind();
                        //GVAssociate.DataSource = dsrecived.Tables[1];
                        //GVAssociate.DataBind();
                    }


                    else
                    {
                        lblttlamnt.Text = "0";
                        GVOrders.Visible = false;
                        srch.Visible = false;
                        lblmsg.Visible = true;
                        divtoplbls.Visible = false;
                        totals.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void Fillsearched()
        {
            if (rdbtnRecivedOrders.Checked)
            {
                lbldte.Text = "Order Recieved date";
                var dsrecived = AdminDL.Ins.getOrdersbyassociate(txtStartDate.Text, txtEndDate.Text,
                                                                     ddlassociates.SelectedItem.Text, 0);
                if (dsrecived.Tables[0].Rows.Count > 0)
                {
                    lblserch1.Visible = true;
                    GVOrderDetails.Visible = true;
                    GVOrderDetails.DataSource = dsrecived;
                    GVOrderDetails.DataBind();

                    foreach (GridViewRow row in GVOrderDetails.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblOrderHistory = (Label)(row.Cells[6].FindControl("lblOrderHistory"));
                        DataSet dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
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
                    }

                    lblmsg1.Visible = true;
                    Label5.Visible = true;
                    lblmsg1.Text = dsrecived.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    lbldte.Visible = false;
                    GVOrderDetails.Visible = false;
                    lblmsg1.Visible = true;
                    lblmsg1.Text = "No Orders Related To Your Search";
                }
            }
            else if (rdbtnDeliverdOrders.Checked)
            {
                lblmsg1.Visible = false;
                Label5.Visible = false;
                lbldte.Text = "Delivery date";
                var dsrecived = AdminDL.Ins.getOrdersbyassociate(txtStartDate.Text, txtEndDate.Text,
                                                                     ddlassociates.SelectedItem.Text, 1);
                if (dsrecived.Tables[0].Rows.Count > 0)
                {
                    lblserch1.Visible = true;
                    GVOrderDetails.DataSource = dsrecived;
                    GVOrderDetails.DataBind();

                    foreach (GridViewRow row in GVOrderDetails.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblOrderHistory = (Label)(row.Cells[6].FindControl("lblOrderHistory"));
                        DataSet dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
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
                    }
                }
                else
                {
                    lbldte.Visible = false;
                    GVOrderDetails.Visible = false;
                    lblmsg1.Visible = true;
                    lblmsg1.Text = "No Orders Related To Your Search";

                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            totals.Visible = false;
            associateorders.Visible = false;
            orders.Visible = true;
            Fillsearched();
        }

        protected void GridView3_Sorting(object sender, GridViewSortEventArgs e)
        {
            var strSortKey = e.SortExpression;

            if (hidSortKey.Value == strSortKey)
            {
                hidOrderKey.Value = hidOrderKey.Value == "Asc" ? "Desc" : "Asc";
            }
            else
            {
                hidSortKey.Value = strSortKey;
                hidOrderKey.Value = "Asc";
            }

            Fillsearched();
        }
        protected void parent(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string abc;
                double sum; string orderid = "";
                //var dsrecived = new DataSet();
                var ds2 = OrderDL.Ins.getproductsbyprderid(orderid.ToString());

                orderid = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "orderid"));

                DataList dl2 = (DataList)e.Row.FindControl("dl1");
                dl2.DataSource = ds2;
                dl2.DataBind();
            }
        }


        public void FillAssociates()
        {
            ddlassociates.Items.Clear();
            ddlassociates.Items.Add("All");
            var dsrecived = AdminDL.Ins.GetAssociates();
            ddlassociates.DataSource = dsrecived;
            ddlassociates.Items.Add("Outside Associates");
            ddlassociates.DataValueField = "AssociateID";
            ddlassociates.DataTextField = "AssociateName";
            ddlassociates.DataBind();
        }

        protected void GVOrderDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GVOrderDetails.PageIndex = e.NewPageIndex;
            Fillsearched();
        }
    }
}