using System;
using System.Web.UI;

namespace CODashboard
{
    public partial class flowersheet : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 22 &&
                        Session["PermissionString"].ToString().Substring(22 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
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
        /// Gets the details of the cake orders on the Selected date on Button Click
        /// </summary>
        protected void btnSend_Click(object sender, EventArgs e)
        {
            Session["flowersheet"] = txtStartDate.Text;
#pragma warning disable 612,618
            Page.RegisterStartupScript("str",
#pragma warning restore 612,618
 "<script language='javascript'>window.open('flowersheetForm.aspx');</script>");
        }
    }
}