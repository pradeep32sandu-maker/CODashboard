using System;
using System.Data;
using System.Web.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class Newuser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 10 &&
                        Session["PermissionString"].ToString().Substring(10 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            if (Request.QueryString["username"] != null)
                            {
                                txtUserName.ReadOnly = true;
                                GetAllUsersbyUsername();
                            }

                            BindRoles();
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
        /// Binds all the UserType to the dropdown list.
        /// </summary>
        private void BindRoles()
        {
            try
            {
                var dsroles = DashboardDL.Ins.BindRoles();
                if (dsroles.Tables[0].Rows.Count > 0)
                {
                    ddlRole.DataSource = dsroles;
                    ddlRole.DataTextField = "UserType";
                    ddlRole.DataValueField = "UserTypeId";
                    ddlRole.DataBind();
                    ddlRole.Items.Insert(0, new ListItem("Select Role"));
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Gets all the users associated with the UserType
        /// </summary>
        private void GetAllUsersbyUsername()
        {
            try
            {
                var ds = AdminDL.Ins.GetUsersByUsername(Request.QueryString["username"]);
                if (ds.Tables[0].Rows.Count != 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        txtUserName.Text = row["Username"].ToString();
                        txtPassword.Text = row["Password"].ToString();
                        txtFullName.Text = row["Adminname"].ToString();
                        txtEmailAddress.Text = row["Email"].ToString();
                        ddlRole.SelectedValue = row["usertypeid"].ToString();
                        btnSave.Visible = false;
                        btnUpdate.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void BtnSaveClick(object sender, EventArgs e)
        {
            try
            {
                if (ddlRole.SelectedValue != "Select Role")
                {
                    //SendMail();
                    var ds = AdminDL.Ins.SaveNewUsers(txtUserName.Text, txtPassword.Text, txtFullName.Text,
                                                          txtEmailAddress.Text, ddlRole.SelectedValue);
                    if (ds.Tables[0].Columns.Count > 1)
                    {
                        lblFailureText.Text = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('User Name Already Exists!');</script>",
                                                            false);
                    }
                    else
                    {
                        lblFailureText.Text = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('User Created Successfully');</script>",
                                                            false);
                        ClearAll();
                    }
                }
                else
                {
                    lblFailureText.Text = "Please Select A Role";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void ClearAll()
        {
            txtFullName.Text = string.Empty;
            txtUserName.Text = string.Empty;
            txtEmailAddress.Text = string.Empty;
            txtPassword.Text = string.Empty;
            ddlRole.SelectedIndex = 0;
        }

        protected void BtnUpdateClick(object sender, EventArgs e)
        {
            try
            {
                if (ddlRole.SelectedValue != "Select Role")
                {
                    SendMail();
                    AdminDL.Ins.UpdateUserDetailsByUserName(txtUserName.Text, txtPassword.Text, txtFullName.Text,
                                                            txtEmailAddress.Text, ddlRole.SelectedValue);
                    btnSave.Visible = true;
                    btnUpdate.Visible = false;
                    lblFailureText.Text = "";
                    ClearAll();
                }
                else
                {
                    lblFailureText.Text = "Please Select A Role";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void SendMail()
        {
            if (txtEmailAddress.Text != "")
            {
                var mailbody = "Dear '" + txtFullName.Text +
                                  "',<br><br><div align='center'><b><u>Login Details</u></b><br><div align='left'><br><font color='#CC3333'>Your Username :'" +
                                  txtUserName.Text + "'</font><br><font color='#CC3333'>Your Password :'" +
                                  txtPassword.Text +
                                  "'</font><br><br><font color='#CC3333'><sub style='background-color: rgb(102, 204, 255);'>Note:Please memorize these details and delete this mail for security reasons</sub></font><br><br>Regards,<br>Country Oven Team.<br></div></div>";
                var mail = new MailMessage();
                mail.To = txtEmailAddress.Text;
                mail.Subject = "Login Details";
                mail.From = "reminder@Country Oven";
                mail.BodyFormat = MailFormat.Html;
                mail.Body = mailbody;
                SmtpMail.SmtpServer = "";
                SmtpMail.Send(mail);
            }
        }
        protected void btnreset_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
    }
}