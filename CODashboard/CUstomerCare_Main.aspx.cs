using System;
using System.Data;
using System.Web.UI;
using ProjectDL;

namespace CODashboard
{
    public partial class CUstomerCare_Main : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 24 &&
                        Session["PermissionString"].ToString().Substring(24 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            GetallAssociates();
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            rdoDeliveryDate.Checked = true;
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

        private void GetallAssociates()
        {
            try
            {
                DataSet dsAssociate = AdminDL.Ins.selectAllAssociates();
                if (dsAssociate.Tables[0].Rows.Count > 0)
                {
                    ddlAssociate.DataSource = dsAssociate;
                    ddlAssociate.DataTextField = "AssociateName";
                    ddlAssociate.DataValueField = "Username";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Add("Outside Associate");
                    ddlAssociate.Items.Add("Other Countries");
                    ddlAssociate.Items.Insert(0, "All Associates");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSearchOrders_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtEndDate.Text != string.Empty && txtStartDate.Text != string.Empty)
                {
                    Session["Keyword"] = txtKeyWord.Text;
                    if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
                    {
                        if (rdoDeliveryDate.Checked)
                        {
                            Session["StartDate"] = txtStartDate.Text;
                            Session["EndDate"] = txtEndDate.Text;
                            Session["Searchmethod"] = rdoDeliveryDate.Text;
                        }
                        else if (rdoRecivedDate.Checked)
                        {
                            Session["StartDate"] = txtStartDate.Text;
                            Session["EndDate"] = txtEndDate.Text;
                            Session["Searchmethod"] = rdoRecivedDate.Text;
                        }

                        if (ddlAssociate.SelectedItem.Text == "Outside Associate")
                        {
                            Session["Associate"] = "";
                            Session["Keyword"] = "";
                            Response.Redirect("Customer_newordersdisplay.aspx?OA=1", false);
                        }

                        else if (ddlAssociate.SelectedIndex != 0)
                        {
                            Session["Associate"] = ddlAssociate.SelectedItem;
                            Response.Redirect("Customer_newordersdisplay.aspx", false);
                        }
                        else
                        {
                            Session["Associate"] = "No Associate";
                            Response.Redirect("Customer_newordersdisplay.aspx", false);
                        }
                    }
                    else
                    {
                        Page.RegisterStartupScript("Dates",
                                                   "<script>alert('Select DeliveryDate or Recived Date');</script>");
                    }


                }
                else
                {
                    Page.RegisterStartupScript("Dates2", "<script>alert('Please enter Dates');</script>");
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