using System;
using System.IO;
using System.Text;
using System.Web.UI;
using ProjectDL;

namespace CODashboard
{
    public partial class OccasionWiseOrdersBreakUp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 24 &&
                        Session["PermissionString"].ToString().Substring(24 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            rdoRecivedDate.Checked = true;
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            txtBStartDate.Text = DateTime.Today.Date.AddDays(-1).ToString("MM/dd/yyy");
                            txtBEndDate.Text = DateTime.Today.Date.AddDays(-1).ToString("MM/dd/yyy");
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


        protected void btnSearchOrders_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlOccasionList.SelectedItem.Text != "Select Occasion" && txtEndDate.Text != string.Empty && txtStartDate.Text != string.Empty)
                {
                    if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
                    {
                        if (rdoDeliveryDate.Checked)
                        {
                            BindOccasionWiseSalesByDeliveryDate();
                        }
                        else if (rdoRecivedDate.Checked)
                        {
                            BindOccasionWiseSalesByReceivedDate();
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Select Date');</script>", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                  "<script language='javascript' type='text/javascript' >alert('Please Select Occasion Name');</script>",
                                                                  false);
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindOccasionWiseSalesByDeliveryDate()
        {
            try
            {
                var dsOrders = OrderDL.Ins.GetOccasionWiseSales(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlOccasionList.SelectedValue);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    lblAtimeSpan.Text = txtStartDate.Text + " to " + txtEndDate.Text;
                    lblBtimeSpan.Text = txtBStartDate.Text + " to " + txtBEndDate.Text;
                    lblAqty.Text = dsOrders.Tables[0].Rows[0]["FirstOrders"].ToString();
                    lblBqty.Text = dsOrders.Tables[1].Rows[0]["SecondOrders"].ToString();
                    lblASales.Text = dsOrders.Tables[0].Rows[0]["Revenue"].ToString();
                    lblBSales.Text = dsOrders.Tables[1].Rows[0]["Revenue"].ToString();
                    lblAAvg.Text = dsOrders.Tables[0].Rows[0]["AvgOrdersize"].ToString();
                    lblBAvg.Text = dsOrders.Tables[1].Rows[0]["AvgOrdersize"].ToString();

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindOccasionWiseSalesByReceivedDate()
        {
            try
            {
                var dsOrders = OrderDL.Ins.GetOccasionWiseSalesByReceivedDate(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlOccasionList.SelectedValue);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    lblAtimeSpan.Text = txtStartDate.Text + " to " + txtEndDate.Text;
                    lblBtimeSpan.Text = txtBStartDate.Text + " to " + txtBEndDate.Text;
                    lblAqty.Text = dsOrders.Tables[0].Rows[0]["FirstOrders"].ToString();
                    lblBqty.Text = dsOrders.Tables[1].Rows[0]["SecondOrders"].ToString();
                    lblASales.Text = dsOrders.Tables[0].Rows[0]["Revenue"].ToString();
                    lblBSales.Text = dsOrders.Tables[1].Rows[0]["Revenue"].ToString();
                    lblAAvg.Text = dsOrders.Tables[0].Rows[0]["AvgOrdersize"].ToString();
                    lblBAvg.Text = dsOrders.Tables[1].Rows[0]["AvgOrdersize"].ToString();

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            Response.ContentType = "application/x-msexcel";
            Response.AddHeader("Content-Disposition", "attachment; filename=OccasionWiseSalesGrowth.xls");
            Response.ContentEncoding = Encoding.UTF8;
            StringWriter tw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(tw);
            tbl.RenderControl(hw);
            Response.Write(tw.ToString());
            Response.End();
        }
    }
}