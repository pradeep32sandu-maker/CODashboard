using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class Procurement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 8 &&
                        Session["PermissionString"].ToString().Substring(8 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            GetallAssociate();
                            BindgvFinanceOrders();
                            Getdetailsonpageload();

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
        private void BindgvFinanceOrders()
        {
            try
            {

                var dsfinanceorders = AdminDL.Ins.GetOrdersbydateonpageload(txtStartDate.Text, txtEndDate.Text);
                if (dsfinanceorders.Tables[0].Rows.Count > 0)
                {
                    gvFinanceOrders.DataSource = dsfinanceorders.Tables[0];
                    gvFinanceOrders.DataBind();

                }

                else if (dsfinanceorders.Tables[0].Rows.Count == 0)
                {
                    dsfinanceorders.Tables[0].Rows.Add(dsfinanceorders.Tables[0].NewRow());
                    gvFinanceOrders.DataSource = dsfinanceorders;
                    gvFinanceOrders.DataBind();
                    int totalcolums = gvFinanceOrders.Rows[0].Cells.Count;
                    gvFinanceOrders.Rows[0].Cells.Clear();
                    gvFinanceOrders.Rows[0].Cells.Add(new TableCell());
                    gvFinanceOrders.Rows[0].Cells[0].ColumnSpan = totalcolums;
                    gvFinanceOrders.Rows[0].Cells[0].Text = "No Orders Found in this date";
                }
                lblmessage.Visible = true;
                lblmessage.Text = "No. of Product Found : " + dsfinanceorders.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        /// <summary>
        /// Method for Getting details of Orders by date on Pageload
        /// </summary>
        private void Getdetailsonpageload()
        {
            var dsrecived = AdminDL.Ins.GetOrdersByDateForProcurement(txtStartDate.Text, txtEndDate.Text);
            lblsdate.Text = txtStartDate.Text;
            lbledate.Text = txtEndDate.Text;
            if (dsrecived.Tables[0].Rows[0].ItemArray[0].ToString() != "")
            {
                lblcakes.Text = dsrecived.Tables[0].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblcakes.Text = "0.00";
            }
            if (dsrecived.Tables[1].Rows[0].ItemArray[0].ToString() != "")
            {
                lblFlowers.Text = dsrecived.Tables[1].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblFlowers.Text = "0.00";
            }
            if (dsrecived.Tables[2].Rows[0].ItemArray[0].ToString() != "")
            {
                lblCombos.Text = dsrecived.Tables[2].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblCombos.Text = "0.00";
            }
            if (dsrecived.Tables[3].Rows[0].ItemArray[0].ToString() != "")
            {
                lblConfectionary.Text = dsrecived.Tables[3].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblConfectionary.Text = "0.00";
            }
            if (dsrecived.Tables[4].Rows[0].ItemArray[0].ToString() != "")
            {
                lblGifts.Text = dsrecived.Tables[4].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblGifts.Text = "0.00";
            }
            if (dsrecived.Tables[5].Rows[0].ItemArray[0].ToString() != "")
            {
                lblOthers.Text = dsrecived.Tables[5].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblOthers.Text = "0.00";
            }
            if (dsrecived.Tables[6].Rows[0].ItemArray[0].ToString() != "")
            {
                lblAddon.Text = dsrecived.Tables[6].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblAddon.Text = "0.00";
            }
            if (dsrecived.Tables[7].Rows[0].ItemArray[0].ToString() != "")
            {
                lblcustomprod.Text = dsrecived.Tables[7].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblcustomprod.Text = "0.00";
            }

            if (dsrecived.Tables[8].Rows[0].ItemArray[0].ToString() != "")
            {
                lbltotal.Text = dsrecived.Tables[8].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lbltotal.Text = "0.00";
            }

        }

        /// <summary>
        /// Method for Binding Data of Associates into Drop Down List
        /// </summary>
        private void GetallAssociate()
        {
            try
            {
                var dsAssociate = AdminDL.Ins.selectAllAssociates();
                if (dsAssociate.Tables[0].Rows.Count > 0)
                {
                    ddlassociates.DataSource = dsAssociate;
                    ddlassociates.DataTextField = "AssociateName";
                    ddlassociates.DataValueField = "Username";
                    ddlassociates.DataBind();
                    ddlassociates.Items.Add("Outside Associate");
                    ddlassociates.Items.Insert(0, "Select Associate");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method for getting Order History by Date
        /// </summary>
        private void Getdetails()
        {

            var dsrecived1 = AdminDL.Ins.getOrdersbydate(txtStartDate.Text, txtEndDate.Text,
                                                            ddlassociates.SelectedItem.Text);
            if (dsrecived1.Tables.Count > 0)
            {
                if (dsrecived1.Tables[0].Rows.Count > 0)
                {
                    gvFinanceOrders.Visible = true;
                    gvFinanceOrders.DataSource = dsrecived1.Tables[0];
                    gvFinanceOrders.DataBind();
                    LinkButton1.Visible = true;
                    LinkButton2.Visible = true;
                    btntotal.Visible = true;
                    lblmessage.Visible = true;
                    lblmessage.Text = "No. of Product Found : " + dsrecived1.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    gvFinanceOrders.Visible = false;
                    LinkButton1.Visible = false;
                    LinkButton2.Visible = false;
                    btntotal.Visible = false;
                    lblmessage.Visible = true;
                    lblmessage.Text = "Sorry, No Orders Found";
                }
            }


            var dsrecived = AdminDL.Ins.getOrdersbydateProcurement(txtStartDate.Text, txtEndDate.Text, ddlassociates.SelectedItem.Text);
            lblsdate.Text = txtStartDate.Text;
            lbledate.Text = txtEndDate.Text;
            if (dsrecived.Tables[0].Rows[0].ItemArray[0].ToString() != "")
            {
                lblcakes.Text = dsrecived.Tables[0].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblcakes.Text = "0.00";
            }
            if (dsrecived.Tables[1].Rows[0].ItemArray[0].ToString() != "")
            {
                lblFlowers.Text = dsrecived.Tables[1].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblFlowers.Text = "0.00";
            }
            if (dsrecived.Tables[2].Rows[0].ItemArray[0].ToString() != "")
            {
                lblCombos.Text = dsrecived.Tables[2].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblCombos.Text = "0.00";
            }
            if (dsrecived.Tables[3].Rows[0].ItemArray[0].ToString() != "")
            {
                lblConfectionary.Text = dsrecived.Tables[3].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblConfectionary.Text = "0.00";
            }
            if (dsrecived.Tables[4].Rows[0].ItemArray[0].ToString() != "")
            {
                lblGifts.Text = dsrecived.Tables[4].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblGifts.Text = "0.00";
            }
            if (dsrecived.Tables[5].Rows[0].ItemArray[0].ToString() != "")
            {
                lblOthers.Text = dsrecived.Tables[5].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblOthers.Text = "0.00";
            }
            if (dsrecived.Tables[6].Rows[0].ItemArray[0].ToString() != "")
            {
                lblAddon.Text = dsrecived.Tables[6].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblAddon.Text = "0.00";
            }
            if (dsrecived.Tables[7].Rows[0].ItemArray[0].ToString() != "")
            {
                lblcustomprod.Text = dsrecived.Tables[7].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lblcustomprod.Text = "0.00";
            }

            if (dsrecived.Tables[8].Rows[0].ItemArray[0].ToString() != "")
            {
                lbltotal.Text = dsrecived.Tables[8].Rows[0].ItemArray[0].ToString();
            }
            else
            {
                lbltotal.Text = "0.00";
            }


            
        }
        protected void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvFinanceOrders.Rows)
            {
                var chkSelectCtrl = (CheckBox)row.FindControl("check1");
                if (chkSelectCtrl.Checked == false)
                {
                    chkSelectCtrl.Checked = true;


                }
            }
            btntotal.Focus();
        }
        protected void btndeselectall_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvFinanceOrders.Rows)
            {
                var chkSelectCtrl = (CheckBox)row.FindControl("check1");
                if (chkSelectCtrl.Checked)
                {
                    chkSelectCtrl.Checked = false;
                    ltotl.Visible = false;
                }
            }
        }
        protected void btntotal_Click(object sender, EventArgs e)
        {
            decimal total = 0;
            int count;
            for (count = 0; count <= gvFinanceOrders.Rows.Count - 1; count++)
            {
                var chk = (CheckBox)gvFinanceOrders.Rows[count].FindControl("check1");
                if (chk.Checked)
                {
                    //var subtotal = (Convert.ToDecimal(gvFinanceOrders.Rows[count].Cells[5].Text) *
                    //                    Convert.ToDecimal(gvFinanceOrders.Rows[count].Cells[6].Text));
                    var subtotal = (Convert.ToDecimal(gvFinanceOrders.Rows[count].Cells[5].Text));
                    total = total + subtotal;
                }
            }
            //ScriptManager.RegisterStartupScript(this, GetType(), "as",
            //                                    "<script language='javascript' type='text/javascript' >alert('Total Net Price'" +
            //                                    total.ToString(CultureInfo.InvariantCulture) + ");</script>", false);
            ltotl.Visible = true;
            ltotl.Text = total.ToString();
            lblcakes.Focus();
        }

        public string Getfoldername(string str)
        {
            return "https://www.countryoven.com/ProductImages/small/" + str;
        }

        protected void gvFinanceOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvFinanceOrders.PageIndex = e.NewPageIndex;
                BindgvFinanceOrders();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                ltotl.Visible = false;
                Getdetails();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}