using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using ProjectDL;

namespace CODashboard
{
    public partial class EmailTemplates : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 12 &&
                        Session["PermissionString"].ToString().Substring(12 - 1, 1) == "1")
                    {
                        BindEmailTemplates();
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
        /// Method to bind all the existing email templates
        /// </summary>
        protected void BindEmailTemplates()
        {
            try
            {

                var ds = AdminDL.Ins.BindEmailTemplates();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    grdvwEmailTemplates.DataSource = ds;
                    grdvwEmailTemplates.DataBind();
                    var colCount = grdvwEmailTemplates.Rows[0].Cells.Count;
                    grdvwEmailTemplates.Rows[0].Cells.Clear();
                    grdvwEmailTemplates.Rows[0].Cells.Add(new TableCell());
                    grdvwEmailTemplates.Rows[0].Cells[0].ColumnSpan = colCount;
                    grdvwEmailTemplates.Rows[0].Cells[0].Text = "No Roles Found";
                }
                else
                {
                    grdvwEmailTemplates.DataSource = ds;
                    grdvwEmailTemplates.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void grdvwEmailTemplates_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    divMessage.Visible = false;
                    divEdit.Visible = true;
                    divSubmit.Visible = true;
                    var templateId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["Id"] = Convert.ToInt32(templateId.ToString(CultureInfo.InvariantCulture));
                    var ds = AdminDL.Ins.SelectEmailTemplateById(templateId);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        btnSubmit.Text = "UPDATE";
                        txtTitle.Text = ds.Tables[0].Rows[0]["Title"].ToString();
                        txtSubject.Text = ds.Tables[0].Rows[0]["Subject"].ToString();
                        TextBox1.Text = Server.HtmlDecode(ds.Tables[0].Rows[0]["Body"].ToString());
                    }
                }
                if (e.CommandName == "DeleteRow")
                {
                    divMessage.Visible = false;
                    var templateId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["Id"] = templateId.ToString(CultureInfo.InvariantCulture);
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >returnconfirm('Are You Sure To Delete the record');</script>",
                                                        false);
                    AdminDL.Ins.DeleteEmailTemplateByTemplateID(templateId);
                    BindEmailTemplates();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void grdvwEmailTemplates_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                divMessage.Visible = false;
                grdvwEmailTemplates.PageIndex = e.NewPageIndex;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnSubmit.Text == "UPDATE")
                {
                    divGridView.Visible = true;
                    AdminDL.Ins.UpdateEmailTemplates(Convert.ToInt32(ViewState["Id"].ToString()), txtTitle.Text,
                                                     txtSubject.Text, Server.HtmlDecode(TextBox1.Text), DateTime.Now,
                                                     Session["UserName"].ToString());
                    BindEmailTemplates();
                    txtTitle.Text = txtSubject.Text = TextBox1.Text = string.Empty;
                }
                else
                {
                    btnSubmit.Text = "SUBMIT";


                    if (txtTitle.Text != "" && txtSubject.Text != "" && TextBox1.Text != "")
                    {
                        AdminDL.Ins.AddNewEmailTemplate(txtTitle.Text, txtSubject.Text, TextBox1.Text, DateTime.Now,
                                                        Session["UserName"].ToString());
                        txtTitle.Text = txtSubject.Text = TextBox1.Text = string.Empty;
                        BindEmailTemplates();
                    }
                    else
                    {
                        divMessage.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            divMessage.Visible = false;
            divEdit.Visible = false;
            divSubmit.Visible = false;
            txtTitle.Text = txtSubject.Text = TextBox1.Text = "";
        }

        protected void imgbtnAddNewTemplate_Click(object sender, ImageClickEventArgs e)
        {
            divMessage.Visible = false;
            txtTitle.Text = txtSubject.Text = TextBox1.Text = "";
            divSubmit.Visible = true;
            divEdit.Visible = true;
            btnSubmit.Text = "SUBMIT";
        }
    }
}