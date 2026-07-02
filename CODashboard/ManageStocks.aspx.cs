using ProjectDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

  
namespace CODashboard
{
    public partial class ManageStocks : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) 
        {
            btnUpdate.Visible = false;
            lblRelatedProductId.Visible = false;
            txtRelatedProductId.Visible = false;
            btnAddRelatedProduct.Visible = false;
            lblRelatedProducts.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtProductId.Text != string.Empty && txtStockQuantity.Text != string.Empty)
                {
                    var dsProductExist = StocksDL.Ins.ProductsIsexistsInProducts(txtProductId.Text);
                    if (dsProductExist.Tables[0].Rows.Count > 0)
                    {
                        var dsStockDetails = StocksDL.Ins.GetAllStockDetails(txtProductId.Text);
                        if (dsStockDetails.Tables[0].Rows.Count == 0)
                        {
                            StocksDL.Ins.InsertStockDetails(txtProductId.Text, Convert.ToInt32(txtStockQuantity.Text),Session["UserName"].ToString());
                            lblMsg.Visible = true;
                            lblMsg.Text = "Added Stock Successfully";
                            lblRelatedProductId.Visible = false;
                            txtRelatedProductId.Text = "";
                            txtProductId.Text = "";
                            txtStockQuantity.Text = "";
                            btnAdd.Visible = true;
                            gvStockdetails.Visible = false;
                            gvReleatedProducts.Visible = false;
                            lblmsg1.Visible = false;
                        }
                        else
                        {
                            lblMsg.Text = "StockQuantity Already Exists";
                            lblMsg.Visible = true;
                            lblmsg1.Visible = false;
                            gvStockdetails.Visible = false;
                            gvReleatedProducts.Visible = false;
                            txtProductId.Text = "";
                            txtStockQuantity.Text = "";
                        }
                      }
                    else
                    {
                        lblMsg.Text = "ProductId you have entered doesn't exists";
                    }
                }
                else
                {
                    lblMsg.Text = "You Entered Invalid Product";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        private void BindStockDetails(string searchProduct)
        {
            try
            {
                var ds = StocksDL.Ins.SelectStockDetails(searchProduct);
                gvStockdetails.DataSource = ds;
                gvStockdetails.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindStockRelativeProducts(string searchProduct)
        {
            try
            {
                var ds = StocksDL.Ins.SelectStockRelativeProducts(searchProduct);
                gvReleatedProducts.DataSource = ds;
                gvReleatedProducts.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvStockdetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    var StockId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["StockId"] = StockId.ToString(CultureInfo.InvariantCulture);
                    var ds = StocksDL.Ins.SelectStocksByStockId(StockId);
                    txtProductId.Text = ds.Tables[0].Rows[0]["ProductId"].ToString();
                    txtStockQuantity.Text = ds.Tables[0].Rows[0]["StockQuantity"].ToString();
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;
                    lblRelatedProductId.Visible = true;
                    txtRelatedProductId.Visible = true;
                    btnAddRelatedProduct.Visible = true;

                }
                if (e.CommandName == "DeleteRow")
                {
                    var StockId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["StockId"] = StockId.ToString(CultureInfo.InvariantCulture);
                    var ds = StocksDL.Ins.SelectStocksByStockId(StockId);
                    txtProductId.Text = ds.Tables[0].Rows[0]["ProductId"].ToString();
                    StocksDL.Ins.DeleteSectionByStockId(txtProductId.Text);
                    BindStockRelativeProducts(txtProductId.Text);
                    lblMsg.Visible = true;
                    lblMsg.Text = "Deleted Successfully";
                    txtProductId.Text = "";
                    txtStockQuantity.Text = "";
                    BindStockDetails(txtProductId.Text);
                    lblmsg1.Visible = false;
                    txtSearchProductId.Text = "";
                    btnAdd.Visible = true;
                   
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvReleatedProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "DeleteRow")
                {
                    var StockRelativeId = Convert.ToInt32(e.CommandArgument.ToString());
                    StocksDL.Ins.DeleteSectionByStockRelativeId(StockRelativeId);
                    if (txtSearchProductId.Text != null)
                    {
                        BindStockRelativeProducts(txtSearchProductId.Text);
                    }
                    lblMsg.Visible = true;
                    lblMsg.Text = "Deleted Successfully";
                    txtProductId.Text = "";
                    txtStockQuantity.Text = "";
                    lblmsg1.Visible = false;
                    txtSearchProductId.Text = "";
                    btnAdd.Visible = true;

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
                StocksDL.Ins.UpdateStockDetails(txtProductId.Text, int.Parse(txtStockQuantity.Text), Session["UserName"].ToString());
                lblMsg.Visible = true;
                lblMsg.Text = "Updated Successfully";
                BindStockDetails(txtProductId.Text);
                BindStockRelativeProducts(txtProductId.Text);
                btnAddRelatedProduct.Visible = true;
                lblRelatedProductId.Visible = true;
                txtRelatedProductId.Visible = true;
                lblmsg1.Visible = false;
                btnAdd.Visible = false;
                txtProductId.Text = "";
                txtStockQuantity.Text = "";
                btnAdd.Visible = true;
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
                    var dsProductExist = StocksDL.Ins.StockIsexistsInProducts(txtSearchProductId.Text);
                    if (dsProductExist.Tables[0].Rows.Count > 0)
                    {
                        BindStockDetails(txtSearchProductId.Text);
                        BindStockRelativeProducts(txtSearchProductId.Text);
                        Session["ProductId"] = dsProductExist.Tables[0].Rows[0]["ProductId"].ToString();
                        Session["SearchProductId"] = txtSearchProductId.Text;
                        lblRelatedProductId.Visible = true;
                        txtRelatedProductId.Visible = true;
                        btnAddRelatedProduct.Visible = true;
                        txtProductId.Text = "";
                        txtStockQuantity.Text = "";
                        lblMsg2.Text = "";
                        lblMsg.Visible = false;
                        //txtSearchProductId.Text = "";
                        gvStockdetails.Visible = true;
                        gvReleatedProducts.Visible = true;
                        lblmsg1.Visible = false;
                    }
                    else
                    {
                        lblMsg2.Text = "Stock Doesn't exists";
                        gvStockdetails.Visible = false;
                        gvReleatedProducts.Visible = false;
                    }
                }
                else
                {
                    lblMsg2.Text = "Enter ProductId to Search";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnAddRelatedProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRelatedProductId.Text != string.Empty)
                {
                    var dsProductExist = StocksDL.Ins.StockRelatedIsexistsInProducts(Session["ProductId"].ToString(),txtRelatedProductId.Text);
                    if (dsProductExist.Tables[0].Rows.Count <= 0)
                    {
                        StocksDL.Ins.InsertStockRelatedproducts(Session["ProductId"].ToString(), Convert.ToString(txtRelatedProductId.Text));
                        lblmsg1.Visible = true;
                        lblmsg1.Text = "Related Product Added Successfully";
                        BindStockRelativeProducts(Session["SearchProductId"].ToString());
                        lblRelatedProductId.Visible = false;
                        txtRelatedProductId.Text = "";
                        btnAddRelatedProduct.Visible = true;
                        lblRelatedProductId.Visible = true;
                        txtRelatedProductId.Visible = true;
                        txtRelatedProductId.Text = "";
                    }
                    else
                    {
                        lblmsg1.Visible = true;
                        lblmsg1.Text = "Related Product Already Exists";
                        txtRelatedProductId.Text = "";
                        btnAddRelatedProduct.Visible = true;
                        lblRelatedProductId.Visible = true;
                        txtRelatedProductId.Visible = true;
                        txtRelatedProductId.Text = "";
                    }

                }
                else
                {
                    lblmsg1.Visible = true;
                    lblmsg1.Text = "Enter Related product";
                    lblRelatedProductId.Visible = true;
                    txtRelatedProductId.Visible = true;
                    btnAddRelatedProduct.Visible = true;

                }
            }
            catch (Exception ex)
            {
                Session["gagerror"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("errormessage.aspx");
            }
        }
    }
}