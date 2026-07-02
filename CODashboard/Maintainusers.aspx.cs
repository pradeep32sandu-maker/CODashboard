using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;

namespace CODashboard
{
    public partial class Maintainusers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 14 &&
                        Session["PermissionString"].ToString().Substring(14 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindRolesinDdl();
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


        protected void BindRolesinDdl()
        {
            try
            {
                var dsroles = DashboardDL.Ins.BindRoles();
                if (dsroles.Tables[0].Rows.Count <= 0) return;
                ddlRole.DataSource = dsroles;
                ddlRole.DataTextField = "UserType";
                ddlRole.DataValueField = "UserTypeId";
                ddlRole.DataBind();
                ddlRole.Items.Insert(0, new ListItem("Show All Users", "1"));
                ddlRole.Items.Insert(0, new ListItem("-Select Role-", "0"));
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void LoadUsers()
        {
            try
            {
                var dsUserRole = ddlRole.SelectedValue == "1" ? DashboardDL.Ins.GetAllUsers() : DashboardDL.Ins.GetUsersByRoleID(Convert.ToInt32(ddlRole.SelectedValue),2);

                if (dsUserRole.Tables[0].Rows.Count > 0)
                {
                    divResults.Visible = true;
                    gdUsers.Visible = true;
                    gdUsers.DataSource = dsUserRole.Tables[0];
                    gdUsers.DataBind();
                }
                else
                {
                    gdUsers.DataSource = null;
                    gdUsers.DataBind();
                    divResults.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void gdUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gdUsers.PageIndex = e.NewPageIndex;
            LoadUsers();
        }

        protected void btnSearch_Click1(object sender, EventArgs e)
        {
            if (ddlRole.SelectedValue == "0")
            {
                gdUsers.Visible = false;
                DivMessage.Visible = true;
                DivMessage.InnerText = "Please select a User";
            }
            else
            {
                if(ddlRole.SelectedValue != "1")
                {
                    divStatus.Visible = true;
                }
                //ddlStatus.Items.FindByText("--Status--").Selected = true;
                DivMessage.Visible = false;
                LoadUsers();
            }
        }

        protected void gdUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Status")
            {
                var ds = DashboardDL.Ins.GetAllUsers();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    DataRow[] dr = ds.Tables[0].Select("UserName='" + e.CommandArgument.ToString() + "'");
                    foreach (DataRow row in dr)
                    {
                        if (row["Activestatus"].ToString() == "Active")
                        {
                            int status = 0;

                            AdminDL.Ins.UpdateUserStatusByUserTypeId(e.CommandArgument.ToString(), status);
                        }
                        else
                        {
                            const int status = 1;
                            AdminDL.Ins.UpdateUserStatusByUserTypeId(e.CommandArgument.ToString(), status);
                        }
                    }
                    LoadUsers();
                }
            }
            if (e.CommandName == "EditRow")
            {
                Response.Redirect("Newuser.aspx?username=" + e.CommandArgument + "", false);
            }
            if (e.CommandName == "DeleteRow")
            {
                var userName = e.CommandArgument.ToString();
                ViewState["username"] = userName;
                AdminDL.Ins.DeleteAdminUsersByUserName(userName);
                LoadUsers();
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedItem.Value=="1")
            {
                int Status = 1;
                var dsUserRole = ddlRole.SelectedValue == "1" ? DashboardDL.Ins.GetAllUsers() : DashboardDL.Ins.GetUsersByRoleID(Convert.ToInt32(ddlRole.SelectedValue),Status);

                if (dsUserRole.Tables[0].Rows.Count > 0)
                {
                    divResults.Visible = true;
                    gdUsers.Visible = true;
                    gdUsers.DataSource = dsUserRole.Tables[0];
                    gdUsers.DataBind();
                }
                else
                {
                    gdUsers.DataSource = null;
                    gdUsers.DataBind();
                    divResults.Visible = false;
                }
            }
            else if(ddlStatus.SelectedItem.Value == "0")
            {
                int Status = 0;
                var dsUserRole = ddlRole.SelectedValue == "1" ? DashboardDL.Ins.GetAllUsers() : DashboardDL.Ins.GetUsersByRoleID(Convert.ToInt32(ddlRole.SelectedValue), Status);

                if (dsUserRole.Tables[0].Rows.Count > 0)
                {
                    divResults.Visible = true;
                    gdUsers.Visible = true;
                    gdUsers.DataSource = dsUserRole.Tables[0];
                    gdUsers.DataBind();
                }
                else
                {
                    gdUsers.DataSource = null;
                    gdUsers.DataBind();
                    divResults.Visible = false;
                }

            }
            else
            {
                var dsUserRole = ddlRole.SelectedValue == "1" ? DashboardDL.Ins.GetAllUsers() : DashboardDL.Ins.GetUsersByRoleID(Convert.ToInt32(ddlRole.SelectedValue),2);

                if (dsUserRole.Tables[0].Rows.Count > 0)
                {
                    divResults.Visible = true;
                    gdUsers.Visible = true;
                    gdUsers.DataSource = dsUserRole.Tables[0];
                    gdUsers.DataBind();
                }
                else
                {
                    gdUsers.DataSource = null;
                    gdUsers.DataBind();
                    divResults.Visible = false;
                }

            }

        }
    }
}