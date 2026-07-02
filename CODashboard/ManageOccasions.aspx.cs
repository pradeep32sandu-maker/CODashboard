using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;



namespace CODashboard
{
    public partial class ManageOccasions : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 19 &&
                        Session["PermissionString"].ToString().Substring(19 - 1, 1) == "1")
                    {
                       if(!IsPostBack)
                        {
                            BindGvOccasions();
                            btnUpdate.Visible = false;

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
            
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindGvOccasions()
         {
            try
              {
                var dsOccasion = ManageCityBasedContentDL.Ins.SelectAllOccasions();
                if(dsOccasion.Tables[0].Rows.Count >0)
                {
                    gvOccasions.DataSource = dsOccasion;
                    gvOccasions.DataBind();

                }
                else
                {
                    dsOccasion.Tables[0].Rows.Add(dsOccasion.Tables[0].NewRow());
                    gvOccasions.Rows[0].Cells[0].Text = "No Occasions Found";
                    gvOccasions.DataBind();
                }
            }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
           }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";
                var r = fupOccasionImage.FileName;
                var extension = Path.GetExtension(r);
                if (extension != null)
                {
                    var ext = extension.ToLower();
                    if (fupOccasionImage.FileName == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                          "<script language='javascript' type='text/javascript' >alert('Upload Image');</script>", false);
                    }

                    else if (fupOccasionImage.FileName != "")
                    {
                        if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                        {
                            var dsoccasion = ManageCityBasedContentDL.Ins.SearchOccasionNameWithOutId(txtOccasionName.Text);
                            if (dsoccasion.Tables[0].Rows.Count == 1)
                            {
                                if (txtOccasionName.Text == dsoccasion.Tables[0].Rows[0]["OccasionName"].ToString())
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                           "<script language='javascript' type='text/javascript' >alert('OccasionName Already Exists');</script>",
                                                                           false);
                                }
                            }
                            else if (dsoccasion.Tables[1].Rows[0][0].ToString() == "2")
                            {
                                var ssavepath = ConfigurationManager.AppSettings["OccasionImagesPath"];
                                var OccasionFile = fupOccasionImage.PostedFile;                               
                                if (txtOccasionName.Text != string.Empty)
                                {
                                    var fileExtension = Path.GetExtension(OccasionFile.FileName);                               
                                    ManageCityBasedContentDL.Ins.SaveOccasions(txtOccasionName.Text, fileExtension, txtSeoOccasionName.Text,txtRichSnippetContent.Text);
                                    dsoccasion = ManageCityBasedContentDL.Ins.SelectOccasionMaxID();
                                    var OccasionId = dsoccasion.Tables[0].Rows[0]["OccasionId"].ToString();
                                    var OccId = Convert.ToInt32(OccasionId);
                                    fupOccasionImage.PostedFile.SaveAs(Server.MapPath
                                        (ssavepath + OccId.ToString(CultureInfo.InvariantCulture) + fileExtension));
                                   
                                    lblMsg.Text = "New Occasion Created Successfully";
                                    lblMsg.Visible = true;
                                    txtOccasionName.Text = "";
                                    txtSeoOccasionName.Text = "";
                                    txtRichSnippetContent.Text = "";
                                    BindGvOccasions();
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                    "<script language='javascript' type='text/javascript' >alert('Can't blank OccasionName');</script>",
                                                                    false);

                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                "<script language='javascript' type='text/javascript' >alert('Upload Only .jpeg,.jpg,.gif Files');</script>",
                                                                false);
                        }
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
            Response.Redirect("manageOccasions.aspx");
            try
            {
                txtOccasionName.Text = string.Empty;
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
                lblMsg.Text = " ";
                var r = fupOccasionImage.FileName;
                var extension = Path.GetExtension(r);
                if (extension != null)
                {
                    var ext = extension.ToLower();
                    var ssavepath = ConfigurationManager.AppSettings["OccasionImagepath"];
                    var OccasionFile = fupOccasionImage.PostedFile;
                    {
                        if (txtOccasionName.Text != string.Empty)
                        {
                            if (fupOccasionImage.FileName != "")
                            {
                                if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                                {
                                    var fileExtension = Path.GetExtension(OccasionFile.FileName);
                                    fupOccasionImage.PostedFile.SaveAs(
                                        Server.MapPath(ssavepath + ViewState["OccasionID"] + fileExtension));
                                    ManageCityBasedContentDL.Ins.UpdateOccasionssByOccasionId(Convert.ToInt32(ViewState["OccasionId"].ToString()),
                                                                 txtOccasionName.Text, txtSeoOccasionName.Text,txtRichSnippetContent.Text);
                                    lblMsg.Text = "Occasion Updated Sucessfully";
                                    lblMsg.Visible = true;
                                    txtOccasionName.Text = "";
                                    txtSeoOccasionName.Text = "";
                                    txtRichSnippetContent.Text = "";
                                    btnUpdate.Visible = false;
                                    btnAdd.Visible = true;
                                 }
                              }
                            else
                            {
                                ManageCityBasedContentDL.Ins.UpdateOccasionssByOccasionId(Convert.ToInt32(ViewState["OccasionId"].ToString()),
                                         txtOccasionName.Text, txtSeoOccasionName.Text, txtRichSnippetContent.Text);

                                lblMsg.Text = "Occasion Updated Sucessfully";
                                lblMsg.Visible = true;
                                txtOccasionName.Text = "";
                                txtSeoOccasionName.Text = "";
                                txtRichSnippetContent.Text = "";
                                btnUpdate.Visible = false;
                                btnAdd.Visible = true;
                            }
                        }

                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                           "<script language='javascript' type='text/javascript' >alert('Uplaod Only ImageFiles');</script>",
                                                           false);
                      }
                    }
                    BindGvOccasions();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");

            }
        }

        protected void gvOccasions_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void gvOccasions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
           try
            {
                if(e.CommandName=="EditRow")
                {
                    lblMsg.Text = "";
                    var OccasionId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["OccasionId"] = OccasionId.ToString(CultureInfo.InvariantCulture);
                    var ds = ManageCityBasedContentDL.Ins.SelectOccasionsByOccasionId(OccasionId);
                    txtOccasionName.Text = ds.Tables[0].Rows[0]["OccasionName"].ToString();
                    txtSeoOccasionName.Text = ds.Tables[0].Rows[0]["SEOOccasionName"].ToString();
                    txtRichSnippetContent.Text = ds.Tables[0].Rows[0]["RichSnippetContent"].ToString();
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;
                }
                if(e.CommandName=="DeleteRow")
              {
                    lblMsg.Text = "";
                    var OccasionId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["OccasionId"] = OccasionId.ToString(CultureInfo.InvariantCulture);
                    ManageCityBasedContentDL.Ins.DeleteOccasionsByOccasionId(OccasionId);
                    BindGvOccasions();
                    lblMsg.Text = "Occasion Deleted Succesfully";
                    lblMsg.Visible = true;
                    txtOccasionName.Text = "";
                    btnUpdate.Visible = true;
                    btnAdd.Visible = true;
                }
                if(e.CommandName=="ViewStatus")
                {
                    lblMsg.Text = "";
                    var OccasionId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = ManageCityBasedContentDL.Ins.SelectAllOccasions();
                    var dr = ds.Tables[0].Select("OccasionId='" + OccasionId + " ' ");
                    foreach(var r in dr)
                    {
                        if(Convert.ToInt32(r["OccasionStatus"])==1)
                        {
                            const int OccasionStatus = 0;
                            ManageCityBasedContentDL.Ins.UpdateOccasionStatusByOccasionId(OccasionId, OccasionStatus);
                        }
                        else if(Convert.ToInt32(r["OccasionStatus"])==0)
                        {
                            const int OccasionStatus =1;
                            ManageCityBasedContentDL.Ins.UpdateOccasionStatusByOccasionId(OccasionId, OccasionStatus);
                        }
                    }
                }
                BindGvOccasions();
            }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvOccasions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvOccasions.PageIndex = e.NewPageIndex;
                BindGvOccasions();
            }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}
