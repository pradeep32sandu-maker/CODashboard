using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class Userrole : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 11 &&
                        Session["PermissionString"].ToString().Substring(11 - 1, 1) == "1")
                    {
                        BindRoles();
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

        protected void btnAddRole_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRole.Text == "")
                {
                    lblmessage.Visible = true;
                    lblmessage.Text = "Enter a Role Name";
                }
                else
                {
                    lblmessage.Visible = false;
                    var ds = DashboardDL.Ins.SaveNewRole(txtRole.Text);
                    if (ds.Tables[0].Columns.Count > 1)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Role Name Already Exists!');</script>",
                                                            false);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Role Created Successfully');</script>",
                                                            false);
                    }
                    txtRole.Text = "";
                    BindRoles();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindRoles()
        {
            try
            {
                var dsroles = DashboardDL.Ins.BindRoles();
                if (dsroles.Tables[0].Rows.Count == 0)
                {
                    dsroles.Tables[0].Rows.Add(dsroles.Tables[0].NewRow());
                    grdvRole.DataSource = dsroles;
                    grdvRole.DataBind();
                    var colCount = grdvRole.Rows[0].Cells.Count;
                    grdvRole.Rows[0].Cells.Clear();
                    grdvRole.Rows[0].Cells.Add(new TableCell());
                    grdvRole.Rows[0].Cells[0].ColumnSpan = colCount;
                    grdvRole.Rows[0].Cells[0].Text = "No Roles Found";
                }
                else
                {
                    grdvRole.DataSource = dsroles;
                    grdvRole.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void grdvRole_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    var roleId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["UserTypeId"] = Convert.ToInt32(roleId.ToString(CultureInfo.InvariantCulture));
                    var ds = DashboardDL.Ins.SelectUsersByUserTypeId(roleId);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        btnRoleUpdate.Text = "UPDATE";
                        txtRole.Text = ds.Tables[0].Rows[0]["usertype"].ToString();
                        btnRoleUpdate.Visible = true;
                        btnAddRole.Visible = false;
                    }
                }
                if (e.CommandName == "DeleteRow")
                {
                    var roleId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["UserTypeId"] = roleId.ToString(CultureInfo.InvariantCulture);
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >returnconfirm('Are You Sure To Delete the {0} record');</script>",
                                                        false);
                    DashboardDL.Ins.DeleteUserTypeByUserTypeId(roleId);
                    btnRoleUpdate.Visible = false;
                    btnAddRole.Visible = true;
                    BindRoles();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void grdvRole_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                grdvRole.PageIndex = e.NewPageIndex;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnRoleUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnRoleUpdate.Text == "UPDATE")
                {
                    if (txtRole.Text != "")
                    {
                        lblmessage.Visible = false;
                        var dsRole = DashboardDL.Ins.UpdateUserType(Convert.ToInt32(ViewState["UserTypeId"].ToString()), txtRole.Text);
                        if (dsRole != 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                "<script language='javascript' type='text/javascript' >alert('User Name Already Exists');</script>",
                                                                false);
                        }
                        else
                        {
                            DashboardDL.Ins.UpdateUserTypeByUserTypeId(Convert.ToInt32(ViewState["UserTypeId"].ToString()), txtRole.Text);
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                "<script language='javascript' type='text/javascript' >alert('Updated Successfully');</script>",
                                                                false);
                        }
                        txtRole.Text = "";
                        BindRoles();
                        btnRoleUpdate.Visible = false;
                        btnAddRole.Visible = true;
                    }
                    else
                    {
                        lblmessage.Visible = true;
                        lblmessage.Text = "Enter a Role Name";
                        btnRoleUpdate.Visible = false;
                        btnAddRole.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}