using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using ProjectDL;
using System.Data;



namespace CODashboard
{
    public partial class HomePageProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindSectionTypes();
                // BindHomePageProducts();
            }
        }


        private void BindHomePageProducts()
        {
            try
            {
                var dsHomePageProducts = HomePageProductsDL.Ins.SellectAllHomePageProducts();
                if (dsHomePageProducts.Tables[0].Rows.Count >= 1)
                {
                    gvcitywiseproducts.DataSource = dsHomePageProducts;
                    gvcitywiseproducts.DataBind();
                }
                else
                {
                    //lHomePageProducts.Tables[0].Rows.Add(lHomePageProducts.Tables[0].NewRow());
                    gvcitywiseproducts.DataSource = dsHomePageProducts;
                    gvcitywiseproducts.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void BindHomePageProductsCityWise()
        {
            try
            {
                var dsHomePageProducts = HomePageProductsDL.Ins.GetHomePageProducts(ddlSectiontype.SelectedValue.ToString());
                if (dsHomePageProducts.Tables[0].Rows.Count >= 1)
                {
                    gvcitywiseproducts.DataSource = dsHomePageProducts;
                    gvcitywiseproducts.DataBind();
                }
                else
                {
                    //lHomePageProducts.Tables[0].Rows.Add(lHomePageProducts.Tables[0].NewRow());
                    gvcitywiseproducts.DataSource = dsHomePageProducts;
                    gvcitywiseproducts.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindSectionTypes()
        {
            try
            {
                var dsSectiontypes = HomePageProductsDL.Ins.SelectSectionType();
                if (dsSectiontypes.Tables[0].Rows.Count > 0)
                {
                    ddlSectiontype.DataSource = dsSectiontypes;
                    ddlSectiontype.DataTextField = "SectionName";
                    //ddlSectiontype.DataValueField = "PageId";
                    ddlSectiontype.DataBind();
                    ddlSectiontype.Items.Insert(0, "Select Section Name");

                }
                else
                {
                    ddlSectiontype.Items.Insert(0, "Select Section Type");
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

                if (txtSectionName.Text != string.Empty && txtSectionType.Text != string.Empty && txtProductId.Text != string.Empty)
                {

                    var dshomepageproducts = HomePageProductsDL.Ins.ProductCountList(txtSectionName.Text, txtProductId.Text);
                 
                    if (CheckHyd.Checked)
                    {

                        if (dshomepageproducts.Tables[0].Rows.Count <= 0)
                        {

                            string IsHyderabad = "True";
                            HomePageProductsDL.Ins.SaveHomePageProducts(IsHyderabad, txtSectionName.Text, txtSectionType.Text, txtProductId.Text, txtSectionUrl.Text, Session["UserName"].ToString());

                            lblMsg.Text = "Created Successfully";
                            lblMsg.Visible = true;
                            txtSectionName.Text = "";
                            txtSectionType.Text = "";
                            txtProductId.Text = "";
                            txtSectionUrl.Text = "";
                            CheckHyd.Checked = false;
                            BindHomePageProducts();
                            BindSectionTypes();
                        }

                        else
                        {
                            lblMsg.Text = "Record Is Alredy Exist";
                            lblMsg.Visible = true;
                        }
                    }
                    else
                    {
                        if (dshomepageproducts.Tables[0].Rows.Count <= 0)
                        {

                            string IsHyderabad = "False";
                            HomePageProductsDL.Ins.SaveHomePageProducts(IsHyderabad, txtSectionName.Text, txtSectionType.Text, txtProductId.Text, txtSectionUrl.Text, Session["UserName"].ToString());

                            lblMsg.Text = "Created Successfully";
                            lblMsg.Visible = true;
                            txtSectionName.Text = "";
                            txtSectionType.Text = "";
                            txtProductId.Text = "";
                            txtSectionUrl.Text = "";
                            CheckHyd.Checked = false;
                            BindHomePageProducts();
                            BindSectionTypes();
                        }

                        else
                        {
                            lblMsg.Text = "Record Is Alredy Exist";
                            lblMsg.Visible = true;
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

        protected void gvHomePageProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    var lSectionName = e.CommandArgument.ToString();
                    ViewState["SectionName"] = lSectionName.ToString(CultureInfo.InvariantCulture);
                    var lHomePagePageId = HomePageProductsDL.Ins.SelectSectionByPageId(lSectionName);
                    txtProductId.Text = lHomePagePageId.Tables[0].Rows[0]["ProductId"].ToString();
                    txtProductId.Enabled = false;
                    txtSectionName.Text = lHomePagePageId.Tables[0].Rows[0]["SectionName"].ToString();
                    txtSectionType.Text = lHomePagePageId.Tables[0].Rows[0]["SectionType"].ToString();
                    txtSectionUrl.Text = lHomePagePageId.Tables[0].Rows[0]["SectionUrl"].ToString();
                    CheckHyd.Checked = Convert.ToBoolean(lHomePagePageId.Tables[0].Rows[0]["IsHyderabad"].ToString());
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;
                }
                if (e.CommandName == "ViewStatus")
                {
                    lblMsg.Text = "";
                    var lSectionName = e.CommandArgument.ToString();
                    var ds = HomePageProductsDL.Ins.SellectAllHomePageProducts();
                    var dr = ds.Tables[0].Select("SectionName='" + lSectionName + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            HomePageProductsDL.Ins.UpdateSectionNameStatusByPageid(lSectionName, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            HomePageProductsDL.Ins.UpdateSectionNameStatusByPageid(lSectionName, status);
                        }
                    }
                    BindSelectedDropDownData();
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
                if (CheckHyd.Checked)
                {
                    if (txtSectionName.Text != string.Empty)
                    {

                        HomePageProductsDL.Ins.UpdateHomePageProducts(ViewState["SectionName"].ToString(), txtSectionType.Text, txtSectionUrl.Text, Session["UserName"].ToString());
                        BindSelectedDropDownData();
                        lblMsg.Text = "Updated Successfully";
                        lblMsg.Visible = true;
                        txtSectionName.Text = "";
                        txtSectionType.Text = "";
                        txtSectionUrl.Text = "";
                        CheckHyd.Checked = false;
                    }
                    else
                    {
                        lblMsg.Text = "Updated Failed";
                        lblMsg.Visible = true;
                    }
                }
                else
                {
                    if (txtSectionName.Text != string.Empty)
                    {

                        HomePageProductsDL.Ins.UpdateHomePageProducts(ViewState["SectionName"].ToString(), txtSectionType.Text, txtSectionUrl.Text, Session["UserName"].ToString());
                        BindSelectedDropDownData();
                        lblMsg.Text = "Updated Successfully";
                        lblMsg.Visible = true;
                        txtSectionName.Text = "";
                        txtSectionType.Text = "";
                        txtSectionUrl.Text = "";
                        CheckHyd.Checked = false;
                    }
                    else
                    {
                        lblMsg.Text = "Updated Failed";
                        lblMsg.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlSectiontype_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlSectiontype.SelectedIndex == 0) return;
                BindSelectedDropDownData();
                BindHomePageProductsCityWise();

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        public void BindSelectedDropDownData()
        {
            var dsSectiontypes = HomePageProductsDL.Ins.SelectSectionType();
            if (dsSectiontypes.Tables[0].Rows.Count > 0)
            {
                var dsSelectProductsBySectionType = HomePageProductsDL.Ins.SelectProductsBySectionType(ddlSectiontype.SelectedValue.ToString());
                gvHomePageProducts.Visible = true;
                gvHomePageProducts.DataSource = dsSelectProductsBySectionType;
                gvHomePageProducts.DataBind();
            }
            else
            {
                lblMsg.Visible = true;
                lblMsg.Text = "No Data Found";
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSectionName.Text = "";
            txtSectionType.Text = "";
            txtProductId.Text = "";
            txtSectionUrl.Text = "";
            CheckHyd.Checked = false;
        }
        protected void gvcitywiseproducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                lblMsg.Text = "";
                var ProductId = e.CommandArgument.ToString();
                ViewState["ProductId"] = ProductId.ToString(CultureInfo.InvariantCulture);
                HomePageProductsDL.Ins.DeleteSectionByPageId(ProductId, ddlSectiontype.SelectedValue.ToString());
                lblMsg.Text = "Deleted Successfully";
                lblMsg.Visible = true;
                BindHomePageProductsCityWise();

            }
        }
    }
}