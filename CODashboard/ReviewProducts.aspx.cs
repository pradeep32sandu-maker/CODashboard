using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;
using System.Configuration;

namespace CODashboard
{
    public partial class ReviewProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 18 &&
                        Session["PermissionString"].ToString().Substring(18 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {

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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchProductId.Text != string.Empty)
                {
                    var ds = ProductDl.Ins.SelectAdminProductsByProductId(txtSearchProductId.Text);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (txtSearchProductId.Text != string.Empty)
                        {
                            Session["ProductId"] = txtSearchProductId.Text;
                            tdProducts.Visible = true;
                            BindOccasions();
                            BindRelationShips();
                            LoadProductData();
                            BindgvProductsPrice();
                        }
                        txtSearchProductId.Visible = true;
                        txtSearchProductId.Text = "";
                    }

                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('ProductId does not exists');</script>",
                                                            false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Enter ProductId');</script>",
                                                        false);
                }

            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void LoadProductData()
        {
            try
            {
                var ds = ProductDl.Ins.SelectAdminProductsByProductId(txtSearchProductId.Text);
                //Bind Products Data
                if (ds.Tables[0].Rows.Count > 0)
                {
                    var ssavepath = ConfigurationManager.AppSettings["BigImagesPath"];
                    Image1.Visible = true;
                    Image1.ImageUrl = ssavepath + ds.Tables[0].Rows[0]["ProductImage"].ToString() + ".jpg";
                    lblProductId.Text = ds.Tables[0].Rows[0]["ProductId"].ToString();
                    lblVendorCode.Text = ds.Tables[0].Rows[0]["Vendorcode"].ToString();
                    lblProductName.Text = ds.Tables[0].Rows[0]["ProductName"].ToString();
                    lblSubcategoryName.Text = ds.Tables[0].Rows[0]["Subcategoryname"].ToString();
                    lblStatus.Text = ds.Tables[0].Rows[0]["Stuatus1"].ToString();
                    lblmetakeyword.Text = ds.Tables[0].Rows[0]["ProductMetaKeywords"].ToString();
                    lblmetaDescription.Text = ds.Tables[0].Rows[0]["ProductMetaDescription"].ToString();
                    lblDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                    lblDiscount.Text = ds.Tables[0].Rows[0]["Discount"].ToString() + " %";
                    lblAltImage.Text = ds.Tables[0].Rows[0]["alt"].ToString();
                    lblImageName.Text = ds.Tables[0].Rows[0]["ProductImage"].ToString();
                    lblVendoreName.Text = ds.Tables[0].Rows[0]["BrandName"].ToString();
                    if(ds.Tables[0].Rows[0]["EditedBy"].ToString()!="")
                    lblUpdatedBy.Text = ds.Tables[0].Rows[0]["EditedBy"].ToString();
                    else
                        lblUpdatedBy.Text = ds.Tables[0].Rows[0]["CreatedBy"].ToString();
                    if (ds.Tables[0].Rows[0]["EditedDate"].ToString() != "")
                        lblUpdatedDate.Text = ds.Tables[0].Rows[0]["EditedDate"].ToString();
                    else
                        lblUpdatedDate.Text = ds.Tables[0].Rows[0]["CreatedDate"].ToString();
                    //txtaltimage.Text = ds.Tables[0].Rows[0]["alt"].ToString();
                    //txtaltimage.Text = ds.Tables[0].Rows[0]["alt"].ToString();
                    //txtimagename.Text = ds.Tables[0].Rows[0]["ProductImage"].ToString();
                }
                //Bind Relationship Data
                if (ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        foreach (ListItem item in this.chkPrdrelationships.Items)
                        {
                            var RelationshipId = row["RelationshipId"].ToString();
                            if (item.Value == RelationshipId)
                            {
                                item.Selected = true;
                            }
                        }

                    }
                }
                //Bind Occassions Data
                if (ds.Tables[2].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        foreach (ListItem item in this.chkProductoccasions.Items)
                        {
                            var OccasionId = row["OccasionId"].ToString();
                            if (item.Value == OccasionId)
                            {
                                item.Selected = true;
                            }
                            item.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void BindOccasions()
        {
            try
            {
                var chebx = ProductDl.Ins.BindOccasionsRecipientsRelationshipSunsigns();
                if (chebx.Tables[0].Rows.Count > 0)
                {
                    chkProductoccasions.DataSource = chebx.Tables[0];
                    chkProductoccasions.DataTextField = chebx.Tables[0].Columns["OccasionName"].ToString();
                    chkProductoccasions.DataValueField = chebx.Tables[0].Columns["OccasionId"].ToString();
                    chkProductoccasions.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindRelationShips()
        {
            try
            {
                var chebx = ProductDl.Ins.BindOccasionsRecipientsRelationshipSunsigns();
                if (chebx.Tables[2].Rows.Count > 0)
                {
                    chkPrdrelationships.DataSource = chebx.Tables[2];
                    chkPrdrelationships.DataTextField = chebx.Tables[2].Columns["RelationShipName"].ToString();
                    chkPrdrelationships.DataValueField = chebx.Tables[2].Columns["RelationshipId"].ToString();
                    chkPrdrelationships.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindgvProductsPrice()
        {
            try
            {
                var ds = DashboardDL.Ins.SelectCityBasePriceByProductId(Convert.ToString(Session["ProductId"]));
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    gvReviewProducts.DataSource = ds;
                    gvReviewProducts.DataBind();
                    var colCount = gvReviewProducts.Rows[0].Cells.Count;
                    gvReviewProducts.Rows[0].Cells.Clear();
                    gvReviewProducts.Rows[0].Cells.Add(new TableCell());
                    gvReviewProducts.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvReviewProducts.Rows[0].Cells[0].Text = "No CityBased Price Found.";
                }
                else
                {
                    gvReviewProducts.DataSource = ds;
                    gvReviewProducts.DataBind();
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnStatus_Click(object sender, EventArgs e)
        {
            if (Session["ProductId"].ToString() != null)
            {
                DashboardDL.Ins.ChangeProductsStatus(Convert.ToString(Session["ProductId"]));
                tdProducts.Visible = false;
                if (lblStatus.Text == "Active")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                            "<script language='javascript' type='text/javascript' >alert('This Product in Inactive Mode');</script>",
                            false);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                            "<script language='javascript' type='text/javascript' >alert('Product Uploaded successfully');</script>",
                                            false);
                }

            }

        }
        protected void gvReviewProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewStatus")
                {
                    var CityBaseId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = DashboardDL.Ins.SelectCityBasePriceByProductId(Convert.ToString(Session["ProductId"]));
                    var dr = ds.Tables[0].Select("sno='" + CityBaseId + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            DashboardDL.Ins.UpdateCityBasedProductStatusByCityBasedid(CityBaseId, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            DashboardDL.Ins.UpdateCityBasedProductStatusByCityBasedid(CityBaseId, status);
                        }
                    }
                    BindgvProductsPrice();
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