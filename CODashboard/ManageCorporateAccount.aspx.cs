using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace CODashboard
{
    public partial class ManageCorporateAccount : System.Web.UI.Page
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

                        if (!IsPostBack)
                        {
                            manageCorporate.Visible = false;
                            BindGvCorporateAccount();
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


        /// <summary>
        /// Binds all the Corporate to the GridView.
        /// </summary>
        private void BindGvCorporateAccount()
        {
            try
            {
                string customerId = "1";
                DataSet dscorporater = CustomerDL.Ins.GetCorporateCustomer(Convert.ToDecimal(customerId));
                if (dscorporater.Tables[1].Rows.Count > 0)
                {
                    gvCorporateAccount.DataSource = dscorporater.Tables[1];
                    gvCorporateAccount.DataBind();
                }
                else
                {
                    dscorporater.Tables[0].Rows.Add(dscorporater.Tables[0].NewRow());
                    gvCorporateAccount.Rows[0].Cells[0].Text = "No Corporate Account Details Found";
                    gvCorporateAccount.DataBind();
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

                if (txtCustomerId.Text != string.Empty)
                {
                    CustomerDL.Ins.UpdateCorporateAccount(Convert.ToDecimal(txtCustomerId.Text), Convert.ToDecimal(txtDepositedAmount.Text), Session["UserName"].ToString());
                    lblMsg.Text = txtCompanyName.Text + "'s  Account  Rs.  " + txtDepositedAmount.Text + ".00" + " Credited Successfully";
                    lblMsg.Visible = true;
                    txtCustomerId.Text = string.Empty;
                    txtCompanyName.Text = string.Empty;
                    txtEmailID.Text = string.Empty;
                    txtMobileNo.Text = string.Empty;
                    txtBalance.Text = string.Empty;
                    btnUpdate.Visible = false;
                    txtDepositedAmount.Text = string.Empty;
                    txtDepositedAmount.Visible = false;
                    manageCorporate.Visible = false;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Something wrong, Contact IT Team ');</script>",
                                                        false);
                }

                BindGvCorporateAccount();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageCorporateAccount.aspx");
            try
            {
                txtCustomerId.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCorporateAccount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {

                    var CustomerID = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["customerid"] = CustomerID.ToString(CultureInfo.InvariantCulture);
                    DataSet dscorporater = CustomerDL.Ins.GetCorporateCustomer(Convert.ToDecimal(CustomerID));
                    txtCustomerId.Text = dscorporater.Tables[2].Rows[0]["customerid"].ToString();
                    txtCompanyName.Text = dscorporater.Tables[2].Rows[0]["CompanyName"].ToString();
                    txtEmailID.Text = dscorporater.Tables[2].Rows[0]["customeremail"].ToString();
                    txtMobileNo.Text = dscorporater.Tables[2].Rows[0]["CustomerMobile"].ToString();
                    txtBalance.Text = dscorporater.Tables[2].Rows[0]["Balance"].ToString();
                    btnUpdate.Visible = true;
                    manageCorporate.Visible = true;
                    txtDepositedAmount.Text = string.Empty;
                    txtDepositedAmount.Visible = true;
                    lblMsg.Visible = false;
                }

                if (e.CommandName == "ViewStatus")
                {
                    var Customerid = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = CustomerDL.Ins.GetCorporateCustomer(Convert.ToDecimal(Customerid));
                    var dr = ds.Tables[1].Select("Customerid='" + Customerid + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            CustomerDL.Ins.UpdateCorporateAccountStatus(Customerid, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            CustomerDL.Ins.UpdateCorporateAccountStatus(Customerid, status);
                        }
                    }
                }
                BindGvCorporateAccount();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCorporateAccount_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvCorporateAccount.PageIndex = e.NewPageIndex;
                BindGvCorporateAccount();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCorporateAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}