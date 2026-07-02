using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using AjaxControlToolkit;
using ProjectDL;

namespace CODashboard
{
    public partial class Vendor_ManageProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PermissionString"] != null)
            {
                if (Session["PermissionString"].ToString().Length >= 2 &&
                    Session["PermissionString"].ToString().Substring(2 - 1, 1) == "1")
                {
                    lblMsg.Text = "";
                    if (Session["UserTypeId"].ToString() == "100" && Session["UserType"].ToString() == "Admin")
                    {
                        if (!IsPostBack)
                        {
                            BindOccasions();
                            BindDDlSubCategories();
                            SelectAllGiftDeleiveryInfo();
                            BindRecipients();
                            BindSunSigns();
                            BindRelationShips();
                            BindOptionsddl();
                            BindWeightClause();
                            BindHeightClause();
                            SelectAllBrands();
                            BindLengthClause();
                            if (Request.QueryString["SubCategoryId"] != null)
                            {
                                ddlSubCategroyName.SelectedValue = Request.QueryString["SubCategoryId"];
                                ProductIdIncreement();
                            }
                            if (Request.QueryString["ProductId"] != null)
                            {
                                GetAllProductsByProductId();

                            }
                        }

                        More1.Visible = false;
                        More2.Visible = false;
                        More3.Visible = false;
                        More4.Visible = false;
                    }
                    else if (Session["UserTypeId"].ToString() == "108" && Session["UserType"].ToString() == "Vendor")
                    {
                        if (!IsPostBack)
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Logged in as Vendor";
                            BindOccasions();
                            BindDDlSubCategories();
                            SelectAllGiftDeleiveryInfo();
                            BindRecipients();
                            BindSunSigns();
                            BindRelationShips();
                            BindOptionsddl();
                            BindWeightClause();
                            BindHeightClause();
                            SelectAllBrands();
                            BindLengthClause();
                            trdiscount.Visible = false;
                            trMetadescription.Visible = false;

                            if (Request.QueryString["ProductId"] != null)
                            {
                                GetAllProductsByProductId();
                            }
                        }
                    }
                }
                else
                {
                    Response.Redirect("login.aspx", false);
                }
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }
        }
        private void SelectAllBrands()
        {
            try
            {
                var ds = AdminDL.Ins.SelectAllBrands();
                if (ds.Tables[0].Rows.Count <= 0) return;
                ddlBrands.DataSource = ds;
                ddlBrands.DataTextField = "BrandName";
                ddlBrands.DataValueField = "BrandId";
                ddlBrands.DataBind();
                ddlBrands.Items.Insert(0, "Select Brand");

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void SelectAllGiftDeleiveryInfo()
        {
            try
            {
                var ds = ProductDl.Ins.SelectAllGiftDeliveryInfo();
                if (ds.Tables[0].Rows.Count <= 0) return;
                ddlDeliveryInfo.DataSource = ds;
                ddlDeliveryInfo.DataTextField = "DeliveryInfoName";
                ddlDeliveryInfo.DataValueField = "DeliveryInfoCode";
                ddlDeliveryInfo.DataBind();
                ddlDeliveryInfo.Items.Insert(0, "Select DeliveryInfo");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void GetAllProductsByProductId()
        {
            try
            {
                var ds = ProductDl.Ins.SelectAdminProductsByProductId(Request.QueryString["ProductId"]);
                if (ds.Tables[0].Rows.Count != 0)
                {

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        ddlSubCategroyName.SelectedValue = row["SubCategoryId"].ToString();
                        txtProductId.Text = row["ProductId"].ToString();
                        txtproductName.Text = row["ProductName"].ToString();
                        txtKeyWords.Text = row["Keywords"].ToString();
                        txtDescription.Text = row["Description"].ToString();
                        ddlBrands.SelectedValue = row["BrandID"].ToString();
                        txtProductprice.Text = row["Price"].ToString();
                        ddlDeliveryInfo.SelectedValue = row["DeliveryCode"].ToString();
                    }
                }
                btnSaveProduct.Text = "Update Product";
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void UpdateProduct()
        {
            try
            {
                var SmallImg = fluProductSmallImage.FileName;
                var SmallImgExtension = Path.GetExtension(SmallImg);
                var smallext = SmallImgExtension.ToLower();
                var BigImg = fluBigImg.FileName;
                var BigImgExt = Path.GetExtension(BigImg);
                var BigExt = BigImgExt.ToLower();
                int i;
                string Prdrelationships = "";
                string Prdgeneraloccassion = "";
                string PrdSunsigns = "";
                string PrdRecipients = "";
                for (i = 0; i <= chkPrdrelationships.Items.Count - 1; i++)
                {
                    if (chkPrdrelationships.Items[i].Selected == true)
                    {
                        Prdrelationships += chkPrdrelationships.Items[i].Value + ",";
                    }
                }
                if (Prdrelationships.Length > 0)
                {
                    Prdrelationships = Prdrelationships.Substring(0, Prdrelationships.Length - 1);
                }
                for (i = 0; i <= chkProductoccasions.Items.Count - 1; i++)
                {
                    if (chkProductoccasions.Items[i].Selected == true)
                    {
                        Prdgeneraloccassion += chkProductoccasions.Items[i].Value + ",";
                    }
                }
                if (Prdgeneraloccassion.Length > 0)
                {
                    Prdgeneraloccassion = Prdgeneraloccassion.Substring(0, Prdgeneraloccassion.Length - 1);
                }
                for (i = 0; i <= chkPrdSunsigns.Items.Count - 1; i++)
                {
                    if (chkPrdrelationships.Items[i].Selected == true)
                    {
                        PrdSunsigns += chkPrdSunsigns.Items[i].Value + ",";
                    }
                }
                if (PrdSunsigns.Length > 0)
                {
                    PrdSunsigns = PrdSunsigns.Substring(0, PrdSunsigns.Length - 1);
                }
                for (i = 0; i <= chkPrdRecipients.Items.Count - 1; i++)
                {
                    if (chkPrdRecipients.Items[i].Selected == true)
                    {
                        PrdRecipients += chkPrdRecipients.Items[i].Value + ",";
                    }
                }
                if (PrdRecipients.Length > 0)
                {
                    PrdRecipients = PrdRecipients.Substring(0, PrdRecipients.Length - 1);
                }
                if (fluProductSmallImage.PostedFile.FileName != string.Empty &&
                   fluBigImg.ToString() != string.Empty)
                {
                    if (smallext == ".jpg" || smallext == ".jpeg" || smallext == ".gif" && BigExt == ".jpg" || BigExt == ".jpeg")
                    {
                        var ssavepathSmlImg = ConfigurationManager.AppSettings["SmallImagesPath"];
                        fluProductSmallImage.PostedFile.SaveAs(
                            Server.MapPath(ssavepathSmlImg + txtProductId.Text + smallext));
                        var ssavepathBigImg = ConfigurationManager.AppSettings["BigImagesPath"];
                        fluBigImg.PostedFile.SaveAs(Server.MapPath(ssavepathBigImg + txtProductId.Text + BigImgExt));
                        if (Session["UserTypeId"].ToString() == "108" && Session["UserType"].ToString() == "Vendor")
                        {
                            ProductDl.Ins.UpdateProductsinadminforVendor(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                           txtproductName.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                           Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                           Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                                                           txtProductId.Text, txtProductId.Text, PrdSunsigns, Prdrelationships, Prdrelationships, Prdgeneraloccassion);
                        }
                        else
                            ProductDl.Ins.UpdateProductsinadminforVendor(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                           txtproductName.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                           Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                           Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                                                           txtProductId.Text, txtProductId.Text, PrdSunsigns, Prdrelationships, Prdrelationships, Prdgeneraloccassion);



                        ClearData();
                        lblMsg.Visible = true;
                        lblMsg.Text = "Product Updated Successfully";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Uplaod Images');</script>",
                                                            false);
                    }
                }
                else
                {
                    if (Session["UserTypeId"].ToString() == "108" && Session["UserType"].ToString() == "Vendor")
                    {
                        ProductDl.Ins.UpdateProductsinadminforVendor(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                       txtproductName.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                       Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                       Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                                                       txtProductId.Text, txtProductId.Text, PrdSunsigns, Prdrelationships, Prdrelationships, Prdgeneraloccassion);
                    }
                    else
                        ProductDl.Ins.UpdateProductsinadminforVendor(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                       txtproductName.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                       Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                       Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                                                       txtProductId.Text, txtProductId.Text, PrdSunsigns, Prdrelationships, Prdrelationships, Prdgeneraloccassion);
                    ClearData();
                    lblMsg.Visible = true;
                    lblMsg.Text = "Product Updated Successfully";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void SaveProduct()
        {
            try
            {
                var SmallImg = fluProductSmallImage.FileName;
                var SmallImgExtension = Path.GetExtension(SmallImg);
                var smallext = SmallImgExtension.ToLower();
                var BigImg = fluBigImg.FileName;
                var BigImgExt = Path.GetExtension(BigImg);
                var BigExt = BigImgExt.ToLower();
                if (fluProductSmallImage.PostedFile.FileName != string.Empty &&
                    fluBigImg.ToString() != string.Empty)
                {
                    string Prdrelationships = "";
                    string Prdgeneraloccassion = "";
                    string PrdSunsigns = "";
                    string PrdRecipients = "";
                    foreach (ListItem li in chkPrdrelationships.Items)
                    {
                        if (li.Selected)
                        {
                            Prdrelationships += li.Value + ",";
                        }
                    }
                    foreach (ListItem li in chkProductoccasions.Items)
                    {
                        if (li.Selected)
                        {
                            Prdgeneraloccassion += li.Value + ",";
                        }
                    }
                    foreach (ListItem li in chkPrdSunsigns.Items)
                    {
                        if (li.Selected)
                        {
                            PrdSunsigns += li.Value + ",";
                        }
                    }
                    foreach (ListItem li in chkPrdRecipients.Items)
                    {
                        if (li.Selected)
                        {
                            PrdRecipients += li.Value + ",";
                        }
                    }
                    if (smallext == ".jpg" || smallext == ".jpeg" || smallext == ".gif" && BigExt == ".jpg" || BigExt == ".jpeg")
                    {
                        var ssavepathSmlImg = ConfigurationManager.AppSettings["SmallImagesPath"];
                        fluProductSmallImage.PostedFile.SaveAs(
                            Server.MapPath(ssavepathSmlImg + txtProductId.Text + smallext));
                        var ssavepathBigImg = ConfigurationManager.AppSettings["BigImagesPath"];
                        fluBigImg.PostedFile.SaveAs(Server.MapPath(ssavepathBigImg + txtProductId.Text + BigExt));
                        if (Session["UserTypeId"].ToString() == "108" && Session["UserType"].ToString() == "Vendor")
                        {
                            ProductDl.Ins.SaveProductsinadminforVendor(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                           txtproductName.Text, ddlSubCategroyName.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedIndex.ToString(),
                                                           Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                           Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text, txtProductId.Text,
                                                           PrdSunsigns, Prdrelationships, Prdrelationships, Prdgeneraloccassion);


                        }
                        else
                            ProductDl.Ins.SaveProductsinadminforVendor(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                           txtproductName.Text, ddlSubCategroyName.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedIndex.ToString(),
                                                           Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                           Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text, txtProductId.Text,
                                                           PrdSunsigns, Prdrelationships, Prdrelationships, Prdgeneraloccassion);
                        ClearData();
                        lblMsg.Visible = true;
                        lblMsg.Text = "Product Added Successfully";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Uplaod Images');</script>",
                                                            false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Uplaod Only  ImageFiles');</script>",
                                                        false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void ProductIdIncreement()
        {
            try
            {
                txtProductId.Visible = true;
                if (ddlSubCategroyName.SelectedIndex == 0) return;
                var dsSubCategoryName = SubCategoryDL.Ins.BindDropdownSubCategories();
                if (dsSubCategoryName.Tables[0].Rows.Count != 0)
                {
                    var datarow =
                        dsSubCategoryName.Tables[0].Select("SubCategoryId='" + ddlSubCategroyName.SelectedValue +
                                                              "'");

                    foreach (var r in datarow)
                    {
                        var categoryKeyWord = r["CategoryKeyWord"].ToString();

                        var dsmaxproductid = ProductDl.Ins.SelectMaxProductId(categoryKeyWord);
                        var pid = dsmaxproductid.Tables[0].Rows[0]["MaxProductID"].ToString();
                        if (pid == string.Empty)
                        {
                            const int prodId = 100;
                            txtProductId.Text = categoryKeyWord + prodId;
                        }
                        else
                        {
                            var lastdigits = pid;
                            var inCid = Convert.ToInt32(lastdigits);
                            inCid++;
                            txtProductId.Text = categoryKeyWord + inCid.ToString(CultureInfo.InvariantCulture);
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
        protected void btnSaveProduct_Click1(object sender, EventArgs e)
        {
            try
            {
                if (btnSaveProduct.Text == "Save Product")
                {

                    SaveProduct();
                }
                if (btnSaveProduct.Text == "Update Product")
                {

                    if (ddlWeightClause.SelectedIndex == 0 && txtWeight.Text != "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                "<script language='javascript' type='text/javascript' >alert('Select the Weight Clause for the Product');</script>",
                                                false);
                    }
                    else
                    {
                        UpdateProduct();

                        btnSaveProduct.Text = "Save Product";
                        ClearData();
                        ProductIdIncreement();
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click1(object sender, EventArgs e)
        {
            try
            {
                ClearData();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void ClearData()
        {
            try
            {
                txtProductId.Text =
                    txtproductName.Text =
                    txtKeyWords.Text = txtVendorcode.Text =
                    txtProductprice.Text = txtMetaDescrptn.Text = txtPrice1.Text =
                    txtPrice2.Text = txtPrice3.Text = txtPrice4.Text = txtPrice5.Text =
                    txtDescription.Text =txtWeight.Text = txtDiscount.Text = "";
                txtProductOptn1.Text = txtProductOptn2.Text = txtProductOptn3.Text = txtProductOptn4.Text =
                txtProductOptn5.Text = "";
                hidVal2.Value = hidValue2.Value = hidValue3.Value = hidValue4.Value = hidValue5.Value =
                    hidValue6.Value = Hidden1.Value = Hidden2.Value = Hidden3.Value = Hidden4.Value = "";
                ddlSubCategroyName.SelectedIndex = 0;
                ddlWeightClause.SelectedIndex = 0;
                ddlLength.SelectedIndex = 0;
                ddlHeight.SelectedIndex = 0;
                ddlProductOptns1.SelectedIndex = 0;
                ddlProductOptn2.SelectedIndex = 0;
                ddlProductOptn3.SelectedIndex = 0;
                ddlProductOptn4.SelectedIndex = 0;
                ddlProductOptn5.SelectedIndex = 0;
                ddlBrands.SelectedIndex = 0;
                txtSearchProductId.Text = "";
                ddlDeliveryInfo.SelectedIndex = 0;
                chkProductoccasions.ClearSelection();
                chkPrdSunsigns.ClearSelection();
                chkPrdrelationships.ClearSelection();
                chkPrdRecipients.ClearSelection();
                btnSaveProduct.Text = "Save Product";


            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void BindDDlSubCategories()
        {
            try
            {
                lblMsg.Text = "";
                var ds = SubCategoryDL.Ins.SelectAllSubCategoriesByStatus();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = ds;
                    ddlSubCategroyName.DataTextField = "SubCategoryName";
                    ddlSubCategroyName.DataValueField = "SubCategoryID";
                    ddlSubCategroyName.DataBind();
                    ddlSubCategroyName.Items.Insert(0, "Select SubCategory");
                }
                else
                {
                    ddlSubCategroyName.Items.Insert(0, "Select SubCategory");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void ddlSubCategroyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ProductIdIncreement();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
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

        protected void BindRecipients()
        {
            try
            {
                var chebx = ProductDl.Ins.BindOccasionsRecipientsRelationshipSunsigns();
                if (chebx.Tables[1].Rows.Count > 0)
                {
                    chkPrdRecipients.DataSource = chebx.Tables[1];
                    chkPrdRecipients.DataTextField = chebx.Tables[1].Columns["RecipientName"].ToString();
                    chkPrdRecipients.DataValueField = chebx.Tables[1].Columns["RecipientId"].ToString();
                    chkPrdRecipients.DataBind();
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

        protected void BindSunSigns()
        {
            try
            {
                var chebx = ProductDl.Ins.BindOccasionsRecipientsRelationshipSunsigns();
                if (chebx.Tables[2].Rows.Count > 0)
                {
                    chkPrdSunsigns.DataSource = chebx.Tables[3];
                    chkPrdSunsigns.DataTextField = chebx.Tables[3].Columns["SunsignName"].ToString();
                    chkPrdSunsigns.DataValueField = chebx.Tables[3].Columns["SunsignId"].ToString();
                    chkPrdSunsigns.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindOptionsddl()
        {
            try
            {
                var DSopts = ProductDl.Ins.BindOptionsddl();
                if (DSopts.Tables[0].Rows.Count != 0)
                {
                    ddlProductOptns1.DataSource = DSopts;
                    ddlProductOptns1.DataTextField = "GroupName";
                    ddlProductOptns1.DataValueField = "Groupid";
                    ddlProductOptns1.DataBind();
                    ddlProductOptn2.DataSource = DSopts;
                    ddlProductOptn2.DataTextField = "GroupName";
                    ddlProductOptn2.DataValueField = "Groupid";
                    ddlProductOptn2.DataBind();
                    ddlProductOptn3.DataSource = DSopts;
                    ddlProductOptn3.DataTextField = "GroupName";
                    ddlProductOptn3.DataValueField = "Groupid";
                    ddlProductOptn3.DataBind();
                    ddlProductOptn4.DataSource = DSopts;
                    ddlProductOptn4.DataTextField = "GroupName";
                    ddlProductOptn4.DataValueField = "Groupid";
                    ddlProductOptn4.DataBind();
                    ddlProductOptn5.DataSource = DSopts;
                    ddlProductOptn5.DataTextField = "GroupName";
                    ddlProductOptn5.DataValueField = "Groupid";
                    ddlProductOptn5.DataBind();
                }
                ddlProductOptns1.Items.Insert(0, new ListItem("Select Options", "0"));
                ddlProductOptn2.Items.Insert(0, new ListItem("Select Options", "0"));
                ddlProductOptn3.Items.Insert(0, new ListItem("Select Options", "0"));
                ddlProductOptn4.Items.Insert(0, new ListItem("Select Options", "0"));
                ddlProductOptn5.Items.Insert(0, new ListItem("Select Options", "0"));


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void BindWeightClause()
        {
            try
            {
                DataSet dsweightCls = ProductDl.Ins.BindWeightClause();
                ddlWeightClause.DataSource = dsweightCls;
                ddlWeightClause.DataTextField = "Code";
                ddlWeightClause.DataValueField = "WeightId";
                ddlWeightClause.DataBind();
                ddlWeightClause.Items.Insert(0, "Select Weight");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void BindHeightClause()
        {
            try
            {
                DataSet dsLengthCls = ProductDl.Ins.BindHeightClause();
                ddlHeight.DataSource = dsLengthCls;
                ddlHeight.DataTextField = "HeightClause";
                ddlHeight.DataValueField = "HeightId";
                ddlHeight.DataBind();
                ddlHeight.Items.Insert(0, "Select Height");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void BindLengthClause()
        {
            try
            {
                DataSet dsLengthCls = ProductDl.Ins.BindLengthClause();
                ddlLength.DataSource = dsLengthCls;
                ddlLength.DataTextField = "LengthClause";
                ddlLength.DataValueField = "LengthID";
                ddlLength.DataBind();
                ddlLength.Items.Insert(0, "Select Length");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void lnkSelectAllRecipients_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkPrdRecipients.Items)
            {
                ul.Selected = true;
            }
        }
        protected void lnkUnSelectAllRecipients_Click(object sender, EventArgs e)
        {

            foreach (ListItem ul in chkPrdRecipients.Items)
            {
                ul.Selected = false;
            }
        }
        protected void lnkSelectallgrnoccasion_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkProductoccasions.Items)
            {
                ul.Selected = true;
            }
        }
        protected void lnkUnselectallgrnoccasion_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkProductoccasions.Items)
            {
                ul.Selected = false;
            }
        }
        protected void lnkSelectAllRelationship_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkPrdrelationships.Items)
            {
                ul.Selected = true;
            }
        }
        protected void lnkUnSelectAllRelationship_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkPrdrelationships.Items)
            {
                ul.Selected = false;
            }
        }
        protected void lnkSelectAllSunSigns_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkPrdSunsigns.Items)
            {
                ul.Selected = true;
            }
        }
        protected void lnkUnSelectAllSunSigns_Click(object sender, EventArgs e)
        {
            foreach (ListItem ul in chkPrdSunsigns.Items)
            {
                ul.Selected = false;
            }
        }
        protected void ddlProductOptns1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductOptns1.SelectedIndex != 0)
            {
                // lnkDelete.Visible = true;
                DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptns1.SelectedValue));

                chklstProductOpts1.DataSource = DSopts;
                chklstProductOpts1.DataTextField = "GroupValue";
                chklstProductOpts1.DataValueField = "GroupValueId";
                hidVal2.Value = chklstProductOpts1.DataValueField;
                chklstProductOpts1.DataBind();
            }
            else
            {
                chklstProductOpts1.Items.Clear();
                chklstProductOpts1.Items.Insert(0, "--Select--");
            }

        }
        protected void ddlProductOptn2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductOptn2.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptn2.SelectedValue));

                chklstProductOpts2.DataSource = DSopts;
                chklstProductOpts2.DataTextField = "GroupValue";
                chklstProductOpts2.DataValueField = "GroupValueId";
                chklstProductOpts2.DataBind();
            }
            else
            {
                chklstProductOpts2.Items.Clear();
                chklstProductOpts2.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlProductOptn3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductOptn3.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptn3.SelectedValue));

                chklstProductOpts3.DataSource = DSopts;
                chklstProductOpts3.DataTextField = "GroupValue";
                chklstProductOpts3.DataValueField = "GroupValueId";
                chklstProductOpts3.DataBind();
            }
            else
            {
                chklstProductOpts3.Items.Clear();
                chklstProductOpts3.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlProductOptn4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductOptn4.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptn4.SelectedValue));

                chklstProductOpts4.DataSource = DSopts;
                chklstProductOpts4.DataTextField = "GroupValue";
                chklstProductOpts4.DataValueField = "GroupValueId";
                chklstProductOpts4.DataBind();
            }
            else
            {
                chklstProductOpts4.Items.Clear();
                chklstProductOpts4.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlProductOptn5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductOptn5.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptn5.SelectedValue));

                chklstProductOpts5.DataSource = DSopts;
                chklstProductOpts5.DataTextField = "GroupValue";
                chklstProductOpts5.DataValueField = "GroupValueId";
                chklstProductOpts5.DataBind();
            }
            else
            {
                chklstProductOpts5.Items.Clear();
                chklstProductOpts5.Items.Insert(0, "--Select--");
            }
        }
        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            if (ddlProductOptns1.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteOptionsbyOptionId(txtProductId.Text, Convert.ToInt32(ddlProductOptns1.SelectedValue));
            }
            ddlProductOptns1.SelectedIndex = -1;
            chklstProductOpts1.SelectedIndex = -1;
            More.Visible = true;
            Hidden1.Value = "";
            hidVal2.Value = "";

        }
        protected void lnkDelete1_Click(object sender, EventArgs e)
        {
            if (ddlProductOptn2.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteOptionsbyOptionId(txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedValue));
            }
            ddlProductOptn2.SelectedIndex = -1;
            chklstProductOpts2.SelectedIndex = -1;
            More1.Visible = false;
            lnkMore.Visible = true;
            Hidden1.Value = "";
            hidValue3.Value = "";
            txtProductOptn2.Text = "";
            lnkDelete.Visible = true;
        }
        protected void lnkDelete2_Click(object sender, EventArgs e)
        {
            if (ddlProductOptn3.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteOptionsbyOptionId(txtProductId.Text, Convert.ToInt32(ddlProductOptn3.SelectedValue));
            }
            ddlProductOptn3.SelectedIndex = -1;
            chklstProductOpts3.SelectedIndex = -1;
            More2.Visible = false;
            LnkMore1.Visible = true;
            lnkDelete1.Visible = true;
            Hidden2.Value = "";
            hidValue4.Value = "";
            txtProductOptn3.Text = "";

        }
        protected void lnkDelete3_Click(object sender, EventArgs e)
        {
            if (ddlProductOptn4.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteOptionsbyOptionId(txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedValue));
            }
            ddlProductOptn4.SelectedIndex = -1;
            chklstProductOpts4.SelectedIndex = -1;
            More3.Visible = false;
            LnkMore2.Visible = true;
            lnkDelete2.Visible = true;
            Hidden3.Value = "";
            hidValue5.Value = "";
            txtProductOptn4.Text = "";
        }
        protected void lnkDelete4_Click(object sender, EventArgs e)
        {
            if (ddlProductOptn5.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteOptionsbyOptionId(txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedValue));
            }
            ddlProductOptn5.SelectedIndex = -1;
            chklstProductOpts5.SelectedIndex = -1;
            More4.Visible = false;
            LnkMore3.Visible = true;
            lnkDelete3.Visible = true;
            Hidden4.Value = "";
            hidValue6.Value = "";
            txtProductOptn5.Text = "";

        }
        protected void lnkMore_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlProductOptns1.SelectedValue != "" && chklstProductOpts1.SelectedValue != "" && ddlProductOptns1.SelectedValue != "Select Options" && chklstProductOpts1.SelectedValue != "Select Options")
                {
                    if (txtPrice1.Text != "")
                    {
                        txtPrice2.Visible = true;
                        lnkMore.Visible = false;
                        More1.Visible = true;
                        More2.Visible = false;
                        More3.Visible = false;
                        More4.Visible = false;
                        txtProductOptn1.Text = hidVal2.Value;

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Provide Price for Option Values Selected');</script>", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Option Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void LnkMore1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlProductOptn2.SelectedValue != "" && chklstProductOpts2.SelectedValue != "" && ddlProductOptn2.SelectedValue != "Select Options" && chklstProductOpts2.SelectedValue != "Select Options")
                {
                    if (txtPrice2.Text != "")
                    {
                        txtPrice3.Visible = true;
                        LnkMore1.Visible = false;
                        lnkDelete1.Visible = false;
                        More2.Visible = true;
                        More3.Visible = false;
                        More4.Visible = false;
                        txtProductOptn2.Text = Hidden1.Value;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Provide Price for Option Values Selected');</script>", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Option Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void LnkMore2_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlProductOptn3.SelectedValue != "" && chklstProductOpts3.SelectedValue != "" && ddlProductOptn3.SelectedValue != "Select Options" && chklstProductOpts3.SelectedValue != "Select Options")
                {
                    if (txtPrice3.Text != "")
                    {
                        txtPrice4.Visible = true;
                        LnkMore1.Visible = false;
                        LnkMore2.Visible = false;
                        lnkDelete2.Visible = false;
                        More3.Visible = true;
                        More4.Visible = false;
                        txtProductOptn3.Text = Hidden2.Value;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Provide Price for Option Values Selected');</script>", false);
                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Option Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void LnkMore3_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlProductOptn4.SelectedValue != "" && chklstProductOpts4.SelectedValue != "" && txtPrice4.Text != "" && ddlProductOptn4.SelectedValue != "Select Options" && chklstProductOpts4.SelectedValue != "Select Options")
                {
                    if (txtPrice4.Text != "")
                    {
                        txtPrice5.Visible = true;
                        LnkMore1.Visible = false;
                        LnkMore2.Visible = false;
                        LnkMore3.Visible = false;
                        lnkDelete3.Visible = false;
                        More4.Visible = true;
                        txtProductOptn4.Text = Hidden3.Value;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Provide Price for Option Values Selected');</script>", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Option Values');</script>", false);
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void LnkMore4_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlProductOptn5.SelectedValue != "" && chklstProductOpts5.SelectedValue != "" && ddlProductOptn5.SelectedValue != "Select Options" && chklstProductOpts5.SelectedValue != "Select Options")
                {
                    if (txtPrice5.Text != "")
                    {
                        LnkMore1.Visible = false;
                        LnkMore2.Visible = false;
                        LnkMore3.Visible = false;
                        lnkDelete3.Visible = false;
                        More4.Visible = true;
                        txtProductOptn5.Text = Hidden3.Value;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Provide Price for Option Values Selected');</script>", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Option Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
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
                        ////lblWeight.Visible = true;
                        ////lblWeight.Text = ds.Tables[0].Rows[0]["WeightId"].ToString();
                        if (txtSearchProductId.Text != string.Empty)
                        {
                            LoadProductData();
                            LoadProductOptions();
                        }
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
                txtSearchProductId.Visible = true;
                txtSearchProductId.Text = "";
                btnSaveProduct.Text = "Update Product";
                lblMsg.Visible = false;
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void LoadProductOptions()
        {
            try
            {
                var dsProductOptions = ProductDl.Ins.GetProductOptionsByProductId(txtSearchProductId.Text);
                string GroupId1 = "";
                string GroupId2 = "";
                string GroupId3 = "";
                string GroupId4 = "";
                int loadtime = 0;
                string checklst1 = "";
                string checklst2 = "";
                string checklst3 = "";
                string checklst4 = "";
                string checklst5 = "";
                string price1 = "";
                string price2 = "";
                string price3 = "";
                string price4 = "";
                string price5 = "";
                if (dsProductOptions.Tables[0].Rows.Count > 0)
                {
                    string GroupId = dsProductOptions.Tables[0].Rows[0]["GroupId"].ToString();
                    for (int i = 0; i < dsProductOptions.Tables[0].Rows.Count; i++)
                    {
                        string veticalid1 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                        if (GroupId.ToString() == veticalid1.ToString())
                        {
                            if (loadtime == 0)
                            {
                                ddlProductOptns1.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                if (ddlProductOptns1.SelectedIndex != 0)
                                {
                                    DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptns1.SelectedValue));

                                    chklstProductOpts1.DataSource = DSopts;
                                    chklstProductOpts1.DataTextField = "GroupValue";
                                    chklstProductOpts1.DataValueField = "GroupValueId";
                                    hidVal2.Value = chklstProductOpts1.DataValueField;
                                    chklstProductOpts1.DataBind();
                                }
                                else
                                {
                                    chklstProductOpts1.Items.Clear();
                                    chklstProductOpts1.Items.Insert(0, "--Select--");
                                }
                            }
                            loadtime = 1;
                            checklst1 = checklst1.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
                            checklst1.Substring(0, checklst1.Length - 1);
                            price1 = price1.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
                            price1.Substring(0, price1.Length - 1);
                            More1.Visible = true;
                            lnkMore.Visible = true;
                            lnkDelete.Visible = true;
                            GroupId = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                        }
                        else
                        {
                            if (GroupId1.ToString() == "")
                            {
                                GroupId1 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                loadtime = 0;
                            }
                            if (GroupId1.ToString() == veticalid1.ToString())
                            {
                                if (loadtime == 0)
                                {
                                    ddlProductOptn2.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                    if (ddlProductOptn2.SelectedIndex != 0)
                                    {
                                        DataSet DSopts = ProductDl.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptn2.SelectedValue));
                                        chklstProductOpts2.DataSource = DSopts;
                                        chklstProductOpts2.DataTextField = "GroupValue";
                                        chklstProductOpts2.DataValueField = "GroupValueId";
                                        Hidden1.Value = chklstProductOpts2.DataValueField;
                                        chklstProductOpts2.DataBind();
                                    }
                                    else
                                    {
                                        chklstProductOpts2.Items.Clear();
                                        chklstProductOpts2.Items.Insert(0, "--Select--");
                                    }
                                }
                                loadtime = 1;
                                checklst2 = checklst2.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
                                checklst2.Substring(0, checklst2.Length - 1);
                                price2 = price2.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
                                price2.Substring(0, price2.Length - 1);
                                More2.Visible = true;
                                LnkMore1.Visible = true;
                                lnkDelete1.Visible = true;
                                GroupId1 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                            }
                            else
                            {
                                if (GroupId2.ToString() == "")
                                {
                                    GroupId2 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                    loadtime = 0;
                                }
                                if (GroupId2.ToString() == veticalid1.ToString())
                                {
                                    if (loadtime == 0)
                                    {
                                        ddlProductOptn3.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                    }
                                    loadtime = 1;
                                    checklst3 = checklst3.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
                                    checklst3.Substring(0, checklst3.Length - 1);
                                    price3 = price3.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
                                    price3.Substring(0, price3.Length - 1);
                                    GroupId2 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                    More3.Visible = true;
                                    lnkDelete2.Visible = true;
                                    LnkMore2.Visible = true;
                                }
                                else
                                {
                                    if (GroupId3.ToString() == "")
                                    {
                                        GroupId3 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                        loadtime = 0;
                                    }
                                    if (GroupId3.ToString() == veticalid1.ToString())
                                    {
                                        if (loadtime == 0)
                                        {

                                            ddlProductOptn4.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();

                                        }
                                        loadtime = 1;
                                        checklst4 = checklst4.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
                                        checklst4.Substring(0, checklst4.Length - 1);
                                        price4 = price4.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
                                        price4.Substring(0, price4.Length - 1);
                                        GroupId3 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                        More4.Visible = true;
                                        lnkDelete3.Visible = true;
                                        LnkMore3.Visible = true;
                                    }
                                    else
                                    {
                                        if (GroupId4.ToString() == "")
                                        {
                                            GroupId4 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                            loadtime = 0;
                                        }
                                        if (GroupId4.ToString() == veticalid1.ToString())
                                        {
                                            if (loadtime == 0)
                                            {
                                                ddlProductOptn4.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                            }
                                            loadtime = 1;
                                            checklst5 = checklst5.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
                                            checklst5.Substring(0, checklst5.Length - 1);
                                            price5 = price5.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
                                            price5.Substring(0, price5.Length - 1);
                                            lnkDelete5.Visible = true;
                                            LnkMore4.Visible = true;
                                            GroupId4 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (checklst1.ToString() != "")
                    {
                        setchecked(chklstProductOpts1, checklst1, price1, txtProductOptn1, txtPrice1);
                        hidVal2.Value = txtProductOptn1.Text;
                        hidValue2.Value = checklst1;

                    }
                    if (checklst2.ToString() != "")
                    {
                        setchecked(chklstProductOpts2, checklst2, price2, txtProductOptn2, txtPrice2);
                        Hidden1.Value = txtProductOptn2.Text;
                        hidValue3.Value = checklst2;

                    }
                    if (checklst3.ToString() != "")
                    {
                        setchecked(chklstProductOpts3, checklst3, price3, txtProductOptn3, txtPrice3);
                        Hidden2.Value = txtProductOptn3.Text;
                        hidValue4.Value = checklst3;

                    }
                    if (checklst4.ToString() != "")
                    {
                        setchecked(chklstProductOpts4, checklst4, price4, txtProductOptn4, txtPrice4);
                        Hidden3.Value = txtProductOptn4.Text;
                        hidValue5.Value = checklst4;
                    }
                    if (checklst5.ToString() != "")
                    {
                        setchecked(chklstProductOpts5, checklst5, price5, txtProductOptn5, txtPrice5);
                        Hidden4.Value = txtProductOptn5.Text;
                        hidValue6.Value = checklst5;
                    }

                }
                if (dsProductOptions.Tables[1].Rows.Count > 0)
                {
                    int count = dsProductOptions.Tables[1].Rows.Count;
                    if (count >= 5)
                    {
                        More4.Visible = true;
                        More3.Visible = true;
                        More2.Visible = true;
                        More1.Visible = true;
                        More.Visible = true;
                        LnkMore4.Visible = true;
                        lnkMore.Visible = false;
                        LnkMore1.Visible = false;
                        LnkMore2.Visible = false;
                        LnkMore3.Visible = false;
                        lnkDelete5.Visible = true;
                        lnkDelete.Visible = false;
                        lnkDelete1.Visible = false;
                        lnkDelete2.Visible = false;
                        lnkDelete3.Visible = false;
                    }
                    else if (count == 4)
                    {
                        More4.Visible = false;
                        lnkMore.Visible = false;
                        LnkMore1.Visible = false;
                        LnkMore2.Visible = false;
                        LnkMore3.Visible = true;
                        lnkDelete3.Visible = true;
                        lnkDelete.Visible = false;
                        lnkDelete1.Visible = false;
                        lnkDelete2.Visible = false;
                    }
                    else if (count == 3)
                    {
                        More4.Visible = false;
                        More3.Visible = false;
                        LnkMore2.Visible = true;
                        lnkMore.Visible = false;
                        LnkMore1.Visible = false;
                        lnkDelete2.Visible = true;
                        lnkDelete.Visible = false;
                        lnkDelete1.Visible = false;
                    }
                    else if (count == 2)
                    {
                        More4.Visible = false;
                        More3.Visible = false;
                        More2.Visible = false;
                        lnkDelete1.Visible = true;
                        LnkMore1.Visible = true;
                        lnkDelete1.Visible = true;
                        lnkDelete.Visible = false;
                        lnkMore.Visible = false;
                    }
                    else
                    {
                        More4.Visible = false;
                        More3.Visible = false;
                        More2.Visible = false;
                        More1.Visible = false;
                        lnkDelete.Visible = true;
                        lnkMore.Visible = true;
                    }
                }
                else
                {
                    More4.Visible = false;
                    More3.Visible = false;
                    More2.Visible = false;
                    More1.Visible = false;
                    lnkDelete.Visible = true;
                    lnkMore.Visible = true;
                }


            }
            catch (Exception)
            {

                throw;
            }
        }
        private void setchecked(CheckBoxList lstprefDepts1, string checklist1, string price, TextBox txtgroupValues, TextBox txtPrice)
        {
            txtPrice.Text = string.Empty;
            txtgroupValues.Text = string.Empty;
            ArrayList values = new ArrayList();
            string[] checkvalues = checklist1.Split(new char[] { ',' });
            string[] pricevaluesData = price.Split(new char[] { ',' });
            foreach (string item in checkvalues)
            {
                values.Add(item);
            }
            foreach (string item in pricevaluesData)
            {
                if (item != "")
                    txtPrice.Text = txtPrice.Text + item + ",";
            }
            txtPrice.Text = txtPrice.Text.Substring(0, txtPrice.Text.Length - 1);
            foreach (ListItem li in lstprefDepts1.Items)
            {
                if (values.Contains(li.Value))
                {
                    li.Selected = true;
                    txtgroupValues.Text = txtgroupValues.Text + li.Text + ",";

                }
                else
                {
                    li.Selected = false;
                }

            }
            if (txtgroupValues.Text != "")
            {
                txtgroupValues.Text = txtgroupValues.Text.Substring(0, txtgroupValues.Text.Length - 1);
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
                    var ssavepath = ConfigurationManager.AppSettings["SmallImagesPath"];
                    Image1.Visible = true;
                    Image1.ImageUrl = ssavepath + ds.Tables[0].Rows[0]["ProductId"].ToString() + ".gif";
                    ddlSubCategroyName.SelectedValue = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();
                    txtProductId.Text = ds.Tables[0].Rows[0]["ProductId"].ToString();
                    txtVendorcode.Text = ds.Tables[0].Rows[0]["Vendorcode"].ToString();
                    txtproductName.Text = ds.Tables[0].Rows[0]["ProductName"].ToString();
                    txtKeyWords.Text = ds.Tables[0].Rows[0]["ProductMetaKeywords"].ToString();
                    txtMetaDescrptn.Text = ds.Tables[0].Rows[0]["ProductMetaDescription"].ToString();
                    txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                    var str = ds.Tables[0].Rows[0]["WeightID"].ToString();
                    if (str.Length == 3)
                    {
                        txtWeight.Text = (str.Length - 1).ToString();
                        ddlWeightClause.SelectedIndex = ddlWeightClause.Items.IndexOf(ddlWeightClause.Items.FindByText(ds.Tables[0].Rows[0]["WeightId"].ToString()));
                    }
                    if (str.Length == 2)
                    {
                        txtWeight.Text = (str.Length - 1).ToString();
                        ddlWeightClause.SelectedIndex = ddlWeightClause.Items.IndexOf(ddlWeightClause.Items.FindByText(ds.Tables[0].Rows[0]["WeightId"].ToString()));
                    }
                    //ddlWeightClause.SelectedItem.Text = row["WeightId"].ToString();
                    txtProductprice.Text = ds.Tables[0].Rows[0]["Price"].ToString();
                    txtDiscount.Text = ds.Tables[0].Rows[0]["Discount"].ToString();
                    ddlBrands.SelectedIndex = ddlBrands.Items.IndexOf(ddlBrands.Items.FindByText(ds.Tables[0].Rows[0]["BrandName"].ToString()));
                    ddlDeliveryInfo.SelectedIndex = ddlDeliveryInfo.Items.IndexOf(ddlDeliveryInfo.Items.FindByText(ds.Tables[0].Rows[0]["DeliveryInfoName"].ToString()));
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
                        }
                    }
                }
                //Bind Sunsigns Data
                if (ds.Tables[3].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[3].Rows)
                    {
                        foreach (ListItem item in this.chkPrdSunsigns.Items)
                        {
                            var Sunsigns = row["SunsignId"].ToString();
                            if (item.Value == Sunsigns)
                            {
                                item.Selected = true;
                            }
                        }
                    }
                }
                //Bind Recipient Data
                if (ds.Tables[4].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[4].Rows)
                    {
                        foreach (ListItem item in this.chkPrdRecipients.Items)
                        {
                            var RecipientId = row["RecipientId"].ToString();
                            if (item.Value == RecipientId)
                            {
                                item.Selected = true;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}