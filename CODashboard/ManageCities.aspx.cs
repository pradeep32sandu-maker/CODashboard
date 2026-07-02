using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class ManageCities : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 15 &&
                        Session["PermissionString"].ToString().Substring(15 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindddlStates();
                            BindgvDeliveryDetails();
                            //BindddlDeliveryCode();
                            BindddlAssociates();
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

        private void BindddlStates()
        {
            try
            {
                var dsstates = AdminDL.Ins.SelectAllStates();
                if (dsstates.Tables[0].Rows.Count > 0)
                {
                    ddlState.DataSource = dsstates;
                    ddlState.DataTextField = "StateName";
                    ddlState.DataValueField = "StateId";
                    ddlState.DataBind();
                    ddlState.Items.Insert(0, "Select State");
                }
                else
                {
                    ddlState.Items.Insert(0, "Select State");
                }
                lblMsg.Text = "";
                btnUpdate.Text = "Add";
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        //private void BindddlDeliveryCode()
        //{
        //    try
        //    {
        //        var dsstates = AdminDL.Ins.SelectDeliveryCode();
        //        if (dsstates.Tables[0].Rows.Count > 0)
        //        {
        //            ddlDelivery.DataSource = dsstates;
        //            ddlDelivery.DataTextField = "DeliveryCode";
        //            ddlDelivery.DataBind();
        //            ddlDelivery.Items.Insert(0, "Select Delivery code");
        //        }
        //        else
        //        {
        //            ddlDelivery.Items.Insert(0, "Select Delivery code");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }
        //}


        private void BindddlAssociates()
        {
            try
            {
                var dsAssociate = AdminDL.Ins.GetAssociates();
                if (dsAssociate.Tables[0].Rows.Count > 0)
                {
                    ddlAssociate.DataSource = dsAssociate;
                    ddlAssociate.DataTextField = "AssociateName";
                    ddlAssociate.DataValueField = "AssociateId";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Insert(0, "Select Associate");
                    //ddlAssociate.Items.Add(new ListItem("Others", "100"));

                }
                else
                {
                    ddlAssociate.Items.Insert(0, "Select Associate");
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        private void BindgvDeliveryDetails()
        {
            try
            {
                if (ddlState.SelectedItem.Value != "Select State")
                {
                    var ds = AdminDL.Ins.GetDeliiveryDetailsbyStateID(Convert.ToInt32(ddlState.SelectedValue));
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                        gvDeliveryDetails.DataSource = ds;
                        gvDeliveryDetails.DataBind();
                        int colCount = gvDeliveryDetails.Rows[0].Cells.Count;
                        gvDeliveryDetails.Rows[0].Cells.Clear();
                        gvDeliveryDetails.Rows[0].Cells.Add(new TableCell());
                        gvDeliveryDetails.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvDeliveryDetails.Rows[0].Cells[0].Text = "No SubCategories Found.";
                    }
                    else
                    {
                        gvDeliveryDetails.DataSource = ds;
                        gvDeliveryDetails.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlState.SelectedItem.Value != "Select State")
                {
                    lblMsg.Text = "";
                    BindgvDeliveryDetails();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvDeliveryDetails_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void gvDeliveryDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvDeliveryDetails.PageIndex = e.NewPageIndex;
                BindgvDeliveryDetails();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvDeliveryDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                DataSet ds;
                if (e.CommandName == "ViewStatus")
                {
                    ds = AdminDL.Ins.SelectAllCities();
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"].ToString()) == 1)
                        {
                            const int status = 0;
                            AdminDL.Ins.UpdateCityStatusbycityid(Convert.ToInt32(e.CommandArgument.ToString()), status);
                        }
                        else
                        {
                            const int status = 1;
                            AdminDL.Ins.UpdateCityStatusbycityid(Convert.ToInt32(e.CommandArgument.ToString()), status);
                        }
                    }
                    BindgvDeliveryDetails();
                }
                if (e.CommandName == "PhotoOption")
                {
                    ds = AdminDL.Ins.SelectAllCities();
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["DigitalPhoto"].ToString()) == 1)
                        {
                            const int digitalPhoto = 0;
                            AdminDL.Ins.UpdateDigitalPhotoOption(Convert.ToInt32(e.CommandArgument.ToString()),
                                                                 digitalPhoto);
                        }
                        else
                        {
                            const int digitalPhoto = 1;
                            AdminDL.Ins.UpdateDigitalPhotoOption(Convert.ToInt32(e.CommandArgument.ToString()),
                                                                 digitalPhoto);
                        }
                    }
                    BindgvDeliveryDetails();
                }
                if (e.CommandName == "DeleteRow")
                {
                    var cityId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["CityId"] = cityId.ToString(CultureInfo.InvariantCulture);
                    AdminDL.Ins.DeleteByCityId(cityId);
                    BindgvDeliveryDetails();
                    lblMsg.Text = "Deleted Successfully";
                    lblMsg.Visible = true;
                }
                if (e.CommandName == "TimingOption")
                {
                    ds = AdminDL.Ins.SelectAllCities();
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Deliverytime"].ToString()) == 1)
                        {
                            const int deliverytime = 0;
                            AdminDL.Ins.UpdateDeliverytime(Convert.ToInt32(e.CommandArgument.ToString()), deliverytime);
                        }
                        else
                        {
                            const int deliverytime = 1;
                            AdminDL.Ins.UpdateDeliverytime(Convert.ToInt32(e.CommandArgument.ToString()), deliverytime);
                        }
                    }
                    BindgvDeliveryDetails();
                }
                if (e.CommandName == "EditRow")
                {
                    divAdd.Visible = true;
                    btnUpdate.Text = "Update";

                    ViewState["CityId"] = Convert.ToInt32(e.CommandArgument.ToString());

                    ds = AdminDL.Ins.SelectAllCities();

                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    BindgvDeliveryDetails();
                    foreach (DataRow r in dr)
                    {
                        txtCityid.Text = r["CityId"].ToString();
                        txtCity.Text = r["CityName"].ToString();
                        //txtRate.Text = r["Rate"].ToString();
                        ddlAssociate.SelectedIndex = ddlAssociate.Items.IndexOf(ddlAssociate.Items.FindByText(r["AssociateName"].ToString()));
                        //ddlDelivery.SelectedValue = r["DeliveryCode"].ToString();
                        lblMsg.Text = "";
                    }
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdate.Text = "Add";
                if (ddlState.SelectedItem.Text != "Select State")
                {
                    divAdd.Visible = true;
                    lblMsg.Text = "";
                    ddlAssociate.SelectedItem.Text = "Select Associate";
                    txtCity.Text = "";
                    //txtRate.Text = "";
                    //ddlDelivery.SelectedItem.Text = "Select Delivery code";
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Select any State";
                }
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
                string associate;
                if (ddlAssociate.SelectedItem.Text == "Others")
                {
                    txtOtherAssociate.Visible = true;
                    associate = txtOtherAssociate.Text;
                }
                else
                {
                    txtOtherAssociate.Visible = false;
                    associate = ddlAssociate.SelectedItem.Text;
                }
                if (btnUpdate.Text == "Update")
                {
                    AdminDL.Ins.SearchCitybyCityName(txtCity.Text, Convert.ToInt32(ddlState.SelectedValue));

                    AdminDL.Ins.updateCityDetails(Convert.ToInt32(txtCityid.Text), txtCity.Text, Convert.ToInt32(ddlAssociate.SelectedValue).ToString());
                    lblMsg.Text = "Updated Successfully";
                    lblMsg.Visible = true;
                    BindgvDeliveryDetails();
                }
                else if (btnUpdate.Text == "Add")
                {
                    if (txtCity.Text != string.Empty)
                    {
                        DataSet dsSearchCity = AdminDL.Ins.SearchCitybyCityName(txtCity.Text,
                                                                                Convert.ToInt32(ddlState.SelectedValue));
                        if (dsSearchCity.Tables[0].Rows.Count > 0)
                        {
                            lblMsg.Text = "CityName Already Exists";
                            lblMsg.Visible = true;
                        }
                        else
                        {
                            AdminDL.Ins.AddNewCityDetails(Convert.ToInt32(ddlState.SelectedValue), txtCity.Text,
                                                           Convert.ToInt32(ddlAssociate.SelectedValue).ToString());

                            BindgvDeliveryDetails();
                            lblMsg.Text = "City Added Successfully";
                            lblMsg.Visible = true;
                        }

                    }
                }
                txtCity.Text = "";
                txtCityid.Text = "";
                txtOtherAssociate.Text = "";
                //txtRate.Text = "";
                ddlAssociate.SelectedIndex = 0;
                //ddlDelivery.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlAssociate_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlAssociate.SelectedItem.Text == "Others")
                {
                    assother.Visible = true;
                    DataSet ds = AdminDL.Ins.MaxcityId();
                    txtCityid.Text = ds.Tables[0].Rows[0][0].ToString();

                }
                else
                {
                    assother.Visible = false;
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