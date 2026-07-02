using System;
using System.Web.UI;
using ProjectDL;

namespace CODashboard
{
    public partial class AdminchangePassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 32 &&
                        Session["PermissionString"].ToString().Substring(32 - 1, 1) == "1")
                    {
                        if (IsPostBack) return;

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
        ///Button submits the User Credentials and Changes the Password when clicked.
        /// </summary>
        protected void btnSubmit_Click1(object sender, EventArgs e)
        {
            try
            {
                if (txtCurrentPassword.Text == string.Empty) return;
                var dsUserLogin = AdminDL.Ins.UserLogin(Session["UserName"].ToString(), txtCurrentPassword.Text);
                if (dsUserLogin.Tables[0].Rows.Count > 0)
                {
                    AdminDL.Ins.UpdateAdminUsers(Session["UserName"].ToString(), txtNewPassword.Text);
                    txtConfirmPassword.Text = txtCurrentPassword.Text = txtNewPassword.Text = "";
                    tdMessage.InnerText = "Updated Succesfully";
                }
                else
                    tdMessage.InnerText = "Please enter correct credentials";
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnreset_Click(object sender, EventArgs e)
        {
            txtConfirmPassword.Text = txtCurrentPassword.Text = txtNewPassword.Text = "";
        }
    }
}