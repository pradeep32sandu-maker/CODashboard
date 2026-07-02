using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class Customerordersearch : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 37 &&
                            Session["PermissionString"].ToString().Substring(37 - 1, 1) == "1")
                    {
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
        /// Method for Binding Customer Details into GridView
        /// </summary>
        private void BindgvCustomerdetails()
        {
            try
            {
                var dsCustomer = AdminDL.Ins.SelectCustomerLogin(txtCustomermailid.Text);
                if (dsCustomer.Tables[0].Rows.Count > 0)
                {
                    gvCustomerdetails.DataSource = dsCustomer;
                    gvCustomerdetails.DataBind();
                    gvCustomerdetails.Visible = true;
                    lblMsg1.Visible = true;
                    lblMsg.Visible = true;
                    Bindgvorderdetails();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Email ID Not Registered');</script>",
                                                        false);
                    gvOrderdetails.Visible = false;
                    gvCustomerdetails.Visible = false;
                    lblMsg1.Visible = false;
                    lblMsg.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method for Displaying OrderDetails of Customer into Gridview through Customer Email ID
        /// </summary>
        private void Bindgvorderdetails()
        {
            try
            {
                var dsorderdetails = AdminDL.Ins.SearchCustomerorderhistory(txtCustomermailid.Text);
                if (dsorderdetails.Tables[0].Rows.Count > 0)
                {
                    gvOrderdetails.Visible = true;
                    gvOrderdetails.DataSource = dsorderdetails;
                    gvOrderdetails.DataBind();
                }
                else
                {
                    gvOrderdetails.Visible = false;
                }
                lblMsg.Text = dsorderdetails.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Displays Details of Customer and Orderdetails of Customer into GridView on Button Click
        /// </summary>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                BindgvCustomerdetails();
                txtCustomermailid.Text = "";
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}