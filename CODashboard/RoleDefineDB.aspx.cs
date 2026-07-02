using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class RoleDefineDB : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 13 &&
                        Session["PermissionString"].ToString().Substring(13 - 1, 1) == "1")
                    {
                        if (Session["UserName"] != null)
                        {
                            if (!IsPostBack)
                            {
                                ddlroles.Items.Insert(0, "Select Role");
                                Ddlrolesusertypes();
                                tdMessage.Visible = false;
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

        protected void Ddlrolesusertypes()
        {
            try
            {
                var dsroles = DashboardDL.Ins.BindRoles();
                if (dsroles.Tables[0].Rows.Count > 0)
                {
                    ddlroles.DataSource = dsroles;
                    ddlroles.DataTextField = "UserType";
                    ddlroles.DataValueField = "UserTypeId";
                    ddlroles.DataBind();
                    ddlroles.Items.Insert(0, new ListItem("Select Role"));
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        public void ShowAssignedRoles()
        {
            try
            {
                if (ddlroles.SelectedValue != "Select Role")
                {
                    chkRoles.Enabled = true;
                    btnRoleDefineAssign.Visible = false;
                    btnUpdateRoles.Visible = true;

                    var ds = DashboardDL.Ins.AssignRolesToUsers(ddlroles.SelectedValue);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        tdMessage.Visible = false;
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            var roles = row["Tablink"].ToString();
                            Array arr = roles.Split(',');
                            for (var i = 0; i <= chkRoles.Items.Count - 1; i++)
                            {
                                for (var j = 0; j <= arr.Length - 1; j++)
                                {
                                    if (arr.GetValue(j).ToString().Trim().ToLower() ==
                                        chkRoles.Items[i].Value.Trim().ToLower())
                                    {
                                        chkRoles.Items[i].Selected = true;
                                    }
                                }
                            }
                        }
                    }

                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        btnRoleDefineAssign.Visible = true;
                        tdMessage.Visible = true;
                        tdMessage.InnerText = "No Roles Assigned to" + " " + ddlroles.SelectedItem + "";
                        btnUpdateRoles.Visible = false;
                    }
                }
                else
                {
                    chkRoles.Enabled = false;
                    tdMessage.Visible = true;
                    tdMessage.InnerText = "Select A Role";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnShowAssignedRoles_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (ListItem li in chkRoles.Items)
                {
                    li.Selected = false;
                }
                ShowAssignedRoles();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void AssignRoles()
        {
            try
            {
                var checkboxlist = "";
                var checkedvalue = "";
                var permissionString = "";
                for (var i = 0; i <= chkRoles.Items.Count - 1; i++)
                {
                    if (chkRoles.Items[i].Selected)
                    {
                        permissionString = permissionString + "1";
                        checkboxlist += chkRoles.Items[i] + ",";
                        checkedvalue += chkRoles.Items[i].Value + ",";
                    }
                    else
                    {
                        permissionString = permissionString + "0";
                        tdMessage.InnerText = "Assign Atleast One";
                    }
                }
                if (checkboxlist.Length > 0 && checkedvalue.Length > 0)
                {
                    checkboxlist = checkboxlist.Substring(0, checkboxlist.Length - 1);
                    checkedvalue = checkedvalue.Substring(0, checkedvalue.Length - 1);
                    DashboardDL.Ins.SaveRoleAssign(ddlroles.SelectedValue, checkboxlist, checkedvalue, permissionString);
                    tdMessage.InnerText = "Roles Added Successfully";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnRoleDefineAssign_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlroles.SelectedValue != "Select Role")
                {
                    AssignRoles();
                }
                else
                {
                    chkRoles.Enabled = false;
                    tdMessage.InnerText = "Select A Role";
                }
                tdMessage.Visible = true;
                Ddlrolesusertypes();
                foreach (ListItem li in chkRoles.Items)
                {
                    li.Selected = false;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void UpdateRoles()
        {
            try
            {
                var permissionString = "";
                var checkboxlist = "";
                var checkedvalue = "";
                for (var i = 0; i <= chkRoles.Items.Count - 1; i++)
                {
                    if (chkRoles.Items[i].Selected)
                    {
                        permissionString = permissionString + "1";
                        checkboxlist += chkRoles.Items[i] + ",";
                        checkedvalue += chkRoles.Items[i].Value + ",";
                    }
                    else
                    {
                        permissionString = permissionString + "0";
                        tdMessage.InnerText = "Assign Atleast One";
                    }
                }
                if (checkboxlist.Length > 0 && checkedvalue.Length > 0)
                {
                    checkboxlist = checkboxlist.Substring(0, checkboxlist.Length - 1);
                    checkedvalue = checkedvalue.Substring(0, checkedvalue.Length - 1);
                }
                DashboardDL.Ins.UpdateRoleLinks(ddlroles.SelectedValue, checkboxlist, checkedvalue, permissionString);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdateRoles_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateRoles();
                foreach (ListItem li in chkRoles.Items)
                {
                    li.Selected = false;
                }
                btnRoleDefineAssign.Visible = true;
                btnUpdateRoles.Visible = false;
                tdMessage.Visible = true;
                tdMessage.InnerText = "Roles Updated Successfully";
                Ddlrolesusertypes();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}