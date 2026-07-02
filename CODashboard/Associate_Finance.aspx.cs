using System;
using System.Globalization;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using ProjectDL;
using System.IO;

namespace CODashboard
{
    public partial class Associate_Finance : System.Web.UI.Page
    {
        string Username = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 7 &&
                        Session["PermissionString"].ToString().Substring(7 - 1, 1) == "1")
                    {
                        if (!Page.IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            rdbtnDeliveryDate.Checked = true;
                            associateorders.Visible = false;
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

        protected void btnSummary_Click(object sender, EventArgs e)
        {
            divSearchOrder.Visible = false;
            Fillsearched1();
            divSummary.Visible = true;
            associateorders.Visible = true;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            divSearchOrder.Visible = true;
            divSummary.Visible = false;
            totals.Visible = false;
            associateorders.Visible = false;

            Fillsearched();
        }

        private void Fillsearched1()
        {
            totals.Visible = true;
            associateorders.Visible = true;
            if (rdbtnRecivedDate != null && rdbtnRecivedDate.Checked)
            {
                string usr1 = Session["UserName"].ToString();

                lblSearchBased.Text = "Recieved date";

                string associatename;
                if (usr1 == "admin")
                {
                    associatename = "all";
                }
                else
                {

                    var dsassociatename = OrderDL.Ins.GetAssociateName(usr1);

                    associatename = dsassociatename.Tables[0].Rows[0]["AssociateName"].ToString();
                }

                var dsrecived = OrderDL.Ins.getrecOrdersbyassociate1(txtStartDate.Text, txtEndDate.Text, associatename);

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
                        lblTotalOrders.Text = sum.ToString(CultureInfo.InvariantCulture);
                        amount = amount + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[1].ToString());
                        ttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                        shpngamnt = shpngamnt + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[2].ToString());
                        ttlshpngamnt.Text = shpngamnt.ToString(CultureInfo.InvariantCulture);
                        deltimingrate = deltimingrate +
                                        Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[3].ToString());
                        lbldeltimingrate.Text = deltimingrate.ToString(CultureInfo.InvariantCulture);
                    }
                    lblTotalAmount.Text =
                        Convert.ToString(Convert.ToDouble(lbldeltimingrate.Text) + Convert.ToDouble(ttlshpngamnt.Text) +
                                         Convert.ToDouble(ttlamnt.Text));


                    associateorders.Visible = true;
                    totals.Visible = true;
                    divSummary.Visible = true;
                    grdvSummary.Visible = true;
                    grdvSummary.DataSource = dsrecived;
                    grdvSummary.DataBind();
                }
                else
                {
                    grdvSummary.Visible = false;
                    associateorders.Visible = false;
                    totals.Visible = false;
                    divSummary.Visible = true;
                    lblTotalOrders.Text = "0 Orders Found";
                    lblTotalAmount.Text = "0";
                }
            }
            else if (rdbtnDeliveryDate.Checked)
            {
                lblSearchBased.Text = "Delivery date";
                string usr = Session["UserName"].ToString();
                var dsrecived = OrderDL.Ins.getdelOrdersbyassociate1(txtStartDate.Text, txtEndDate.Text, usr);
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
                        lblTotalOrders.Text = sum.ToString(CultureInfo.InvariantCulture);
                        amount = amount + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[1].ToString());
                        ttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                        shpngamnt = shpngamnt + Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[2].ToString());
                        ttlshpngamnt.Text = shpngamnt.ToString(CultureInfo.InvariantCulture);
                        deltimingrate = deltimingrate +
                                        Convert.ToDouble(dsrecived.Tables[0].Rows[i].ItemArray[3].ToString());
                        lbldeltimingrate.Text = deltimingrate.ToString(CultureInfo.InvariantCulture);
                    }
                    lblTotalAmount.Text =
                        Convert.ToString(Convert.ToDouble(lbldeltimingrate.Text) + Convert.ToDouble(ttlshpngamnt.Text) +
                                         Convert.ToDouble(ttlamnt.Text));

                    grdvSummary.Visible = true;
                    associateorders.Visible = true;
                    totals.Visible = true;
                    grdvSummary.DataSource = dsrecived;
                    grdvSummary.DataBind();
                }
                else
                {
                    lblTotalAmount.Text = "0";
                    grdvSummary.Visible = false;
                    lblTotalOrders.Text = "0";
                    associateorders.Visible = false;
                    totals.Visible = false;
                }
            }
        }


        private void Fillsearched()
        {
            if (rdbtnRecivedDate.Checked)
            {
                lblSearchBased.Text = "Order Recieved Date";
                string username1 = Session["UserName"].ToString();
                var dsrecived = OrderDL.Ins.getOrdersbyassociate(txtStartDate.Text, txtEndDate.Text, username1, 0);
                if (dsrecived.Tables[0].Rows.Count > 0)
                {
                    grdvSearchOrders.Visible = true;
                    grdvSearchOrders.DataSource = dsrecived;
                    grdvSearchOrders.DataBind();
                    lblTotalOrders.Visible = true;
                    lblTotalOrders.Text = dsrecived.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    grdvSearchOrders.Visible = true;
                    dsrecived.Tables[0].Rows.Add(dsrecived.Tables[0].NewRow());
                    grdvSearchOrders.DataSource = dsrecived;
                    grdvSearchOrders.DataBind();
                    int ColCount = grdvSearchOrders.Rows[0].Cells.Count;
                    grdvSearchOrders.Rows[0].Cells.Clear();
                    grdvSearchOrders.Rows[0].Cells.Add(new TableCell());
                    grdvSearchOrders.Rows[0].Cells[0].ColumnSpan = ColCount;
                    grdvSearchOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
            else if (rdbtnDeliveryDate.Checked)
            {
                string username2 = Session["UserName"].ToString();
                lblSearchBased.Text = "Order Delivery Date";
                var dsrecived = OrderDL.Ins.getOrdersbyassociate(txtStartDate.Text, txtEndDate.Text, username2, 1);
                if (dsrecived.Tables[0].Rows.Count > 0)
                {
                    grdvSearchOrders.DataSource = dsrecived;
                    grdvSearchOrders.DataBind();
                }
                else
                {
                    grdvSearchOrders.Visible = true;
                    dsrecived.Tables[0].Rows.Add(dsrecived.Tables[0].NewRow());
                    grdvSearchOrders.DataSource = dsrecived;
                    grdvSearchOrders.DataBind();
                    int ColCount = grdvSearchOrders.Rows[0].Cells.Count;
                    grdvSearchOrders.Rows[0].Cells.Clear();
                    grdvSearchOrders.Rows[0].Cells.Add(new TableCell());
                    grdvSearchOrders.Rows[0].Cells[0].ColumnSpan = ColCount;
                    grdvSearchOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
        }


        protected void grdvSearchOrders_PageIndexChanging1(object sender, GridViewPageEventArgs e)
        {
            grdvSearchOrders.PageIndex = e.NewPageIndex;
            Fillsearched();
        }

        protected void parent(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string abc;
                double sum;
                DataSet dsrecived = new DataSet();
                DataSet ds2 = new DataSet();
                string orderid = "";
                orderid = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "sno"));
                ds2 = ProjectDL.OrderDL.Ins.getproductsbyprderid(orderid.ToString());
                DataList dl2 = (DataList)e.Row.FindControl("dl1");
                dl2.DataSource = ds2;
                dl2.DataBind();
            }
        }
       
    }
}
