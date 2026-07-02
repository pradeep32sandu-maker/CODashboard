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
using System.Net;

namespace CODashboard
{
    public partial class ManageProducts : System.Web.UI.Page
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
                        lblMsg.Text = "";
                        txtimagename.ReadOnly = false;
                        txtproductName.ReadOnly = false;
                        if (!IsPostBack)
                        {
                            BindOccasions();
                            BindDDlSubCategories();
                            BindRelationShips();
                            BindOptionsddl();
                            BindWeightClause();
                            BindAttibutesddl();
                            SelectAllBrands();
                            if (Request.QueryString["SubCategoryId"] != null)
                            {
                                ddlSubCategroyName.SelectedValue = Request.QueryString["SubCategoryId"];
                                ProductIdIncreement();
                            }
                            if (Request.QueryString["ProductId"] != null)
                            {
                                GetAllProductsByProductId();

                            }
                            AttMore2.Visible = false;
                            AttMore3.Visible = false;
                            AttMore4.Visible = false;
                            AttMore5.Visible = false;
                            More1.Visible = false;
                            More2.Visible = false;
                            More3.Visible = false;
                            More4.Visible = false;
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
                        txtKeyWords.Text = row["ProductMetaKeywords"].ToString();
                        txtDescription.Text = row["Description"].ToString();
                        ddlBrands.SelectedValue = row["BrandId"].ToString();
                        txtProductprice.Text = row["Price"].ToString();
                        txthalfprice.Text = row["HalfPrice"].ToString();
                        txtbakeryprice.Text = row["BakeryPrice"].ToString();
                      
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
                if (PrdRecipients.Length > 0)
                {
                    PrdRecipients = PrdRecipients.Substring(0, PrdRecipients.Length - 1);
                }


                string strImageName = txtimagename.Text;
                char[] chars = @"$%#@!*?;:~`+=()[]{}|\'<>,/^&"".".ToCharArray();
                for (int j = 0; j < chars.Length; j++)
                {
                    string strChar = chars.GetValue(j).ToString();
                    if (strImageName.Contains(strChar))
                    {
                        strImageName = strImageName.Replace(strChar, string.Empty);
                    }
                }
                strImageName = strImageName.Replace(" ", "-");
                strImageName = strImageName.Replace("--", "-");
                strImageName = strImageName.Replace("---", "-");
                strImageName = strImageName.Replace("----", "-");
                strImageName = strImageName.Replace("-----", "-");
                strImageName = strImageName.Replace("----", "-");
                strImageName = strImageName.Replace("---", "-");
                strImageName = strImageName.Replace("--", "-");

                //Run the code again...
                //Trim Start and End Spaces.
                strImageName = strImageName.Trim();

                //Trim "-" Hyphen
                strImageName = strImageName.Trim('-');

                // Check image name already exists or not
                DataSet dsImageName = ProductDl.Ins.GetProductImagewithName(strImageName);

                // If exists alert message
                if (dsImageName.Tables[0].Rows.Count > 0 && dsImageName.Tables[0].Rows[0]["ProductId"].ToString() != txtProductId.Text)
                {
                    lblerrormsg.Visible = true;
                    lblerrormsg.Text = "Image Name Already Exits";
                    return;
                }

                string Pid = txtProductId.Text;
                DataSet dsimagename = new DataSet();
                dsimagename = ProductDl.Ins.SelectproductimageNameByProductid(Pid);
                if (dsimagename.Tables[0].Rows.Count > 0 && dsimagename.Tables[0].Rows[0]["ProductImage"].ToString() != txtimagename.Text)
                {
                    string imagename = dsimagename.Tables[0].Rows[0]["ProductImage"].ToString();

                    var sourceDir = Server.MapPath("https://countryoven.com/ProductImages/Big/");

                    var imagepath = sourceDir + imagename;

                    DirectoryInfo diFiles = new DirectoryInfo(Server.MapPath("https://countryoven.com/ProductImages/Big/" + imagename + ".jpg"));

                    // Save Big Image Name in folder

                    DirectoryInfo diFilesBig = new DirectoryInfo(Server.MapPath("https://countryoven.com/ProductImages/Big/") + strImageName);
                    if (!File.Exists(diFilesBig.FullName))
                    {
                        File.Copy(Server.MapPath("https://countryoven.com/ProductImages/Big/") + diFiles.Name, Server.MapPath("https://countryoven.com/ProductImages/Big/") + strImageName + ".jpg");
                        File.Delete(imagepath + ".jpg");
                    }

                    // Save Small Image Name in folder

                    var sourceDir1 = Server.MapPath("https://countryoven.com/ProductImages/small/");

                    var imagepath1 = sourceDir1 + imagename;

                    DirectoryInfo diFiles1 = new DirectoryInfo(Server.MapPath("https://countryoven.com/ProductImages/small/" + imagename + ".jpg"));

                    DirectoryInfo diFilesSmall = new DirectoryInfo(Server.MapPath("https://countryoven.com/ProductImages/small/") + strImageName);
                    if (!File.Exists(diFilesSmall.FullName))
                    {
                        File.Copy(Server.MapPath("https://countryoven.com/ProductImages/small/") + diFiles1.Name, Server.MapPath("https://countryoven.com/ProductImages/small/") + strImageName + ".jpg");
                        File.Delete(imagepath1 + ".jpg");
                    }
                }

                if (fluProductSmallImage.PostedFile.FileName != string.Empty &&
                   fluBigImg.ToString() != string.Empty)
                {
                    if (smallext == ".jpg" || smallext == ".jpeg" || smallext == ".gif" && BigExt == ".jpg" || BigExt == ".jpeg")
                    {
                        var ssavepathSmlImg = ConfigurationManager.AppSettings["SmallImagesPath"];
                        fluProductSmallImage.PostedFile.SaveAs(
                            Server.MapPath(ssavepathSmlImg + strImageName + smallext));
                        var ssavepathBigImg = ConfigurationManager.AppSettings["BigImagesPath"];
                        fluBigImg.PostedFile.SaveAs(Server.MapPath(ssavepathBigImg + strImageName + BigImgExt));

                        // Update Product GAG

                        //ReplicateBL.Ins.UpdateProductsinadmin(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                        //                               txtproductName.Text, txtKeyWords.Text, txtDescription.Text, txtMetaDescrptn.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), Convert.ToDecimal(txtDiscount.Text), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                        //                               Session["UserName"].ToString(), Convert.ToInt32(txtLeadtime.Text), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                        //                               Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                        //                               txtProductId.Text, txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedItem.Value), hidatt2.Value, Convert.ToInt32(ddlattribute2.SelectedItem.Value), hidatt4.Value,
                        //                                   Convert.ToInt32(ddlattribute3.SelectedItem.Value), hidatt6.Value, Convert.ToInt32(ddlattribute4.SelectedItem.Value), hidatt8.Value, Convert.ToInt32(ddlattribute5.SelectedItem.Value), hidatt10.Value, Prdrelationships, Prdgeneraloccassion, txtaltimage.Text, strImageName);

                        // Update Product CO

                        ProductDl.Ins.UpdateProductsinadmin(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                         txtproductName.Text, txtKeyWords.Text, txtDescription.Text, txtMetaDescrptn.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToDecimal(txthalfprice.Text), Convert.ToDecimal(txtbakeryprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), Convert.ToDecimal(txtDiscount.Text), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                         Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                         Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                                                         txtProductId.Text, txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedItem.Value), hidatt2.Value, Convert.ToInt32(ddlattribute2.SelectedItem.Value), hidatt4.Value,
                                                             Convert.ToInt32(ddlattribute3.SelectedItem.Value), hidatt6.Value, Convert.ToInt32(ddlattribute4.SelectedItem.Value), hidatt8.Value, Convert.ToInt32(ddlattribute5.SelectedItem.Value), hidatt10.Value, Prdrelationships, Prdgeneraloccassion, txtaltimage.Text, strImageName);



                        ClearData();
                        lblMsg.Visible = true;
                        lblMsg.Text = "Product Updated Successfully";

                        btnSaveProduct.Text = "Save Product";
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
                    // Update Product GAG

                    //ReplicateBL.Ins.UpdateProductsinadmin(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                    //                               txtproductName.Text, txtKeyWords.Text, txtDescription.Text, txtMetaDescrptn.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), Convert.ToDecimal(txtDiscount.Text), ddlDeliveryInfo.SelectedValue.ToString(), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                    //                               Session["UserName"].ToString(), Convert.ToInt32(txtLeadtime.Text), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                    //                               Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                    //                               txtProductId.Text, txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedItem.Value), hidatt2.Value, Convert.ToInt32(ddlattribute2.SelectedItem.Value), hidatt4.Value,
                    //                                       Convert.ToInt32(ddlattribute3.SelectedItem.Value), hidatt6.Value, Convert.ToInt32(ddlattribute4.SelectedItem.Value), hidatt8.Value, Convert.ToInt32(ddlattribute5.SelectedItem.Value), hidatt10.Value, Prdrelationships, Prdgeneraloccassion, txtaltimage.Text, strImageName);

                    // Update Product CO

                    ProductDl.Ins.UpdateProductsinadmin(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                  txtproductName.Text, txtKeyWords.Text, txtDescription.Text, txtMetaDescrptn.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToDecimal(txthalfprice.Text), Convert.ToDecimal(txtbakeryprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), Convert.ToDecimal(txtDiscount.Text), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                  Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                  Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text,
                                                  txtProductId.Text, txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedItem.Value), hidatt2.Value, Convert.ToInt32(ddlattribute2.SelectedItem.Value), hidatt4.Value,
                                                          Convert.ToInt32(ddlattribute3.SelectedItem.Value), hidatt6.Value, Convert.ToInt32(ddlattribute4.SelectedItem.Value), hidatt8.Value, Convert.ToInt32(ddlattribute5.SelectedItem.Value), hidatt10.Value, Prdrelationships, Prdgeneraloccassion, txtaltimage.Text, strImageName);

                    ClearData();
                    lblMsg.Visible = true;
                    lblMsg.Text = "Product Updated Successfully";

                    btnSaveProduct.Text = "Save Product";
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

                string strImageName = txtimagename.Text;

                char[] chars = @"$%#@!*?;:~`+=()[]{}|\'<>,/^&"".".ToCharArray();
                for (int i = 0; i < chars.Length; i++)
                {
                    string strChar = chars.GetValue(i).ToString();
                    if (strImageName.Contains(strChar))
                    {
                        strImageName = strImageName.Replace(strChar, string.Empty);
                    }
                }
                strImageName = strImageName.Replace(" ", "-");
                strImageName = strImageName.Replace("--", "-");
                strImageName = strImageName.Replace("---", "-");
                strImageName = strImageName.Replace("----", "-");
                strImageName = strImageName.Replace("-----", "-");
                strImageName = strImageName.Replace("----", "-");
                strImageName = strImageName.Replace("---", "-");
                strImageName = strImageName.Replace("--", "-");

                //Run the code again...
                //Trim Start and End Spaces.
                strImageName = strImageName.Trim();

                //Trim "-" Hyphen
                strImageName = strImageName.Trim('-');

                // Check image name already exists or not
                DataSet dsImageName = ProductDl.Ins.GetProductImagewithName(strImageName);

                // If exists concate with number else update image name
                if (dsImageName.Tables[0].Rows.Count > 0)
                {
                    strImageName = strImageName + "-" + txtProductId.Text;
                }


                if (fluProductSmallImage.PostedFile.FileName != string.Empty &&
                    fluBigImg.ToString() != string.Empty)
                {
                    string Prdrelationships = "";
                    string Prdgeneraloccassion = "";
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
                    if (smallext == ".jpg" || smallext == ".jpeg" || smallext == ".gif" && BigExt == ".jpg" || BigExt == ".jpeg")
                    {
                        var ssavepathSmlImg = ConfigurationManager.AppSettings["SmallImagesPath"];
                        fluProductSmallImage.PostedFile.SaveAs(Server.MapPath(ssavepathSmlImg + strImageName + smallext));
                        var ssavepathBigImg = ConfigurationManager.AppSettings["BigImagesPath"];
                        fluBigImg.PostedFile.SaveAs(Server.MapPath(ssavepathBigImg + strImageName + BigExt));
                        //New Code
                        // Update Product Image To Live Server
                        //string username = "coven";
                        //string password = "abc@123";

                        ////For Small Image
                        //string ftpBaseAddress = ConfigurationManager.AppSettings["CompleteSmallImagesPath"];
                        //FtpWebRequest request = (FtpWebRequest)FtpWebRequest.Create(ftpBaseAddress + "/" + Path.GetFileName(fluProductSmallImage.PostedFile.FileName));
                        //request.Method = WebRequestMethods.Ftp.UploadFile;
                        //request.Credentials = new NetworkCredential(username, password);
                        //request.UsePassive = true;
                        //request.UseBinary = true;
                        //request.KeepAlive = false;
                        //using (Stream destination = request.GetRequestStream())
                        //{
                        //    fluProductSmallImage.PostedFile.InputStream.CopyTo(destination);
                        //    destination.Flush();
                        //}

                        ////For Big Image
                        //ftpBaseAddress = ConfigurationManager.AppSettings["CompleteBigImagesPath"];

                        //FtpWebRequest request1 = (FtpWebRequest)FtpWebRequest.Create(ftpBaseAddress + "/" + Path.GetFileName(fluBigImg.PostedFile.FileName));

                        //request1.Method = WebRequestMethods.Ftp.UploadFile;
                        //request1.Credentials = new NetworkCredential(username, password);
                        //request1.UsePassive = true;
                        //request1.UseBinary = true;
                        //request1.KeepAlive = false;

                        //using (Stream destination1 = request.GetRequestStream())
                        //{
                        //    fluBigImg.PostedFile.InputStream.CopyTo(destination1);
                        //    destination1.Flush();
                        //}

                        if (ddlWeightClause.SelectedItem.Text != "Select Weight")
                        {

                            ProductDl.Ins.SaveProductsinadmin(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                          txtproductName.Text, txtKeyWords.Text, txtMetaDescrptn.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToDecimal(txthalfprice.Text), Convert.ToDecimal(txtbakeryprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), Convert.ToDecimal(txtDiscount.Text), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                          Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                         Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text, txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedItem.Value), hidatt2.Value, Convert.ToInt32(ddlattribute2.SelectedItem.Value), hidatt4.Value,
                                                          Convert.ToInt32(ddlattribute3.SelectedItem.Value), hidatt6.Value, Convert.ToInt32(ddlattribute4.SelectedItem.Value), hidatt8.Value, Convert.ToInt32(ddlattribute5.SelectedItem.Value), hidatt10.Value,
                                                         Prdrelationships, Prdgeneraloccassion, txtaltimage.Text, strImageName, strImageName);

                        }
                        else
                        {
                            
                            ProductDl.Ins.SaveProductsinadmin(txtProductId.Text, txtVendorcode.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value),
                                                           txtproductName.Text, txtKeyWords.Text, txtMetaDescrptn.Text, txtDescription.Text, Convert.ToDecimal(txtProductprice.Text), Convert.ToDecimal(txthalfprice.Text), Convert.ToDecimal(txtbakeryprice.Text), Convert.ToInt32(ddlBrands.SelectedValue), Convert.ToDecimal(txtDiscount.Text), Convert.ToDecimal(txtWeight.Text), ddlWeightClause.SelectedItem.Text.ToString(),
                                                           Session["UserName"].ToString(), Convert.ToInt32(ddlProductOptns1.SelectedItem.Value), hidValue2.Value, txtPrice1.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn2.SelectedItem.Value), hidValue3.Value, txtPrice2.Text, txtProductId.Text,
                                                           Convert.ToInt32(ddlProductOptn3.SelectedItem.Value), hidValue4.Value, txtPrice3.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn4.SelectedItem.Value), hidValue5.Value, txtPrice4.Text, txtProductId.Text, Convert.ToInt32(ddlProductOptn5.SelectedItem.Value), hidValue6.Value, txtPrice5.Text, txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedItem.Value), hidatt2.Value, Convert.ToInt32(ddlattribute2.SelectedItem.Value), hidatt4.Value,
                                                           Convert.ToInt32(ddlattribute3.SelectedItem.Value), hidatt6.Value, Convert.ToInt32(ddlattribute4.SelectedItem.Value), hidatt8.Value, Convert.ToInt32(ddlattribute5.SelectedItem.Value), hidatt10.Value,
                                                            Prdrelationships, Prdgeneraloccassion, txtaltimage.Text, strImageName, strImageName);
                        }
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
                    ProductIdIncreement();
                }
                if (btnSaveProduct.Text == "Update Product")
                {
                    UpdateProduct();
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
                    txtProductprice.Text = txthalfprice.Text = txtbakeryprice.Text = txtMetaDescrptn.Text = txtPrice1.Text =
                    txtPrice2.Text = txtPrice3.Text = txtPrice4.Text = txtPrice5.Text =
                    txtDescription.Text = txtWeight.Text = txtDiscount.Text = "";
                txtProductOptn1.Text = txtProductOptn2.Text = txtProductOptn3.Text = txtProductOptn4.Text =
                txtProductOptn5.Text = "";
                txtattribute1.Text = txtattribute2.Text = txtattribute3.Text = txtattribute4.Text =
                txtattribute5.Text = "";
                hidatt1.Value = hidatt2.Value = hidatt3.Value = hidatt4.Value = hidatt5.Value = hidatt6.Value = hidatt7.Value = hidatt8.Value = hidatt9.Value = hidatt10.Value = "";
                hidVal2.Value = hidValue2.Value = hidValue3.Value = hidValue4.Value = hidValue5.Value =
                    hidValue6.Value = Hidden1.Value = Hidden2.Value = Hidden3.Value = Hidden4.Value = "";
                ddlSubCategroyName.SelectedIndex = 0;
                ddlWeightClause.SelectedIndex = 0;
                ddlProductOptns1.SelectedIndex = 0;
                ddlProductOptn2.SelectedIndex = 0;
                ddlProductOptn3.SelectedIndex = 0;
                ddlProductOptn4.SelectedIndex = 0;
                ddlProductOptn5.SelectedIndex = 0;
                ddlattribute1.SelectedIndex = 0; ddlattribute2.SelectedIndex = 0; ddlattribute3.SelectedIndex = 0; ddlattribute4.SelectedIndex = 0; ddlattribute5.SelectedIndex = 0;
                ddlBrands.SelectedIndex = 0;
                txtSearchProductId.Text = "";
                chkProductoccasions.ClearSelection();
                chkPrdrelationships.ClearSelection();
                btnSaveProduct.Text = "Save Product";
                txtaltimage.Text = string.Empty;
                txtimagename.Text = string.Empty;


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
                    Image1.ImageUrl = ssavepath + ds.Tables[0].Rows[0]["ProductId"].ToString() + ".jpg";
                    ddlSubCategroyName.SelectedValue = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();
                    txtProductId.Text = ds.Tables[0].Rows[0]["ProductId"].ToString();
                    txtVendorcode.Text = ds.Tables[0].Rows[0]["Vendorcode"].ToString();
                    txtproductName.Text = ds.Tables[0].Rows[0]["ProductName"].ToString();
                    txtKeyWords.Text = ds.Tables[0].Rows[0]["ProductMetaKeywords"].ToString();
                    txtMetaDescrptn.Text = ds.Tables[0].Rows[0]["ProductMetaDescription"].ToString();
                    txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                    txtWeight.Text = ds.Tables[0].Rows[0]["WeightID"].ToString();
                    ddlWeightClause.SelectedIndex = ddlWeightClause.Items.IndexOf(ddlWeightClause.Items.FindByText(ds.Tables[0].Rows[0]["WeightClause"].ToString()));
                    txtProductprice.Text = ds.Tables[0].Rows[0]["Price"].ToString();
                    txthalfprice.Text = ds.Tables[0].Rows[0]["HalfPrice"].ToString();
                    txtbakeryprice.Text = ds.Tables[0].Rows[0]["BakeryPrice"].ToString();
                    txtDiscount.Text = ds.Tables[0].Rows[0]["Discount"].ToString();
                    ddlBrands.SelectedIndex = ddlBrands.Items.IndexOf(ddlBrands.Items.FindByText(ds.Tables[0].Rows[0]["BrandName"].ToString()));
                    txtaltimage.Text = ds.Tables[0].Rows[0]["alt"].ToString();
                    txtaltimage.Text = ds.Tables[0].Rows[0]["alt"].ToString();
                    txtimagename.Text = ds.Tables[0].Rows[0]["ProductImage"].ToString();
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
            }
            catch (Exception)
            {

                throw;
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
        //------------------------------Products Options-----------------------------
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
            txtProductOptn1.Text = string.Empty;
            txtPrice1.Text = string.Empty;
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
            txtProductOptn2.Text = string.Empty;
            txtPrice2.Text = string.Empty;
            More1.Visible = false;
            lnkMore.Visible = true;
            Hidden1.Value = "";
            hidValue3.Value = "";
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
            txtProductOptn3.Text = string.Empty;
            txtPrice3.Text = string.Empty;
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
            txtProductOptn4.Text = string.Empty;
            txtPrice4.Text = string.Empty;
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
            txtProductOptn5.Text = string.Empty;
            txtPrice5.Text = string.Empty;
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
                        if (txtSearchProductId.Text != string.Empty)
                        {
                            LoadProductData();
                            LoadProductOptions();
                        }
                        txtSearchProductId.Visible = true;
                        txtSearchProductId.Text = "";
                        txtimagename.ReadOnly = true;
                        txtproductName.ReadOnly = true;
                        btnSaveProduct.Text = "Update Product";
                        lblMsg.Visible = false;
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
        //private void LoadProductOptions()
        //{
        //    try
        //    {
        //        var dsProductOptions = ReplicateBL.Ins.GetProductOptionsByProductId(txtSearchProductId.Text);
        //        string GroupId1 = "";
        //        string GroupId2 = "";
        //        string GroupId3 = "";
        //        string GroupId4 = "";
        //        int loadtime = 0;
        //        string checklst1 = "";
        //        string checklst2 = "";
        //        string checklst3 = "";
        //        string checklst4 = "";
        //        string checklst5 = "";
        //        string price1 = "";
        //        string price2 = "";
        //        string price3 = "";
        //        string price4 = "";
        //        string price5 = "";
        //        if (dsProductOptions.Tables[0].Rows.Count > 0)
        //        {
        //            string GroupId = dsProductOptions.Tables[0].Rows[0]["GroupId"].ToString();
        //            for (int i = 0; i < dsProductOptions.Tables[0].Rows.Count; i++)
        //            {
        //                string veticalid1 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                if (GroupId.ToString() == veticalid1.ToString())
        //                {
        //                    if (loadtime == 0)
        //                    {
        //                        ddlProductOptns1.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                        if (ddlProductOptns1.SelectedIndex != 0)
        //                        {
        //                            DataSet DSopts = ReplicateBL.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptns1.SelectedValue));

        //                            chklstProductOpts1.DataSource = DSopts;
        //                            chklstProductOpts1.DataTextField = "GroupValue";
        //                            chklstProductOpts1.DataValueField = "GroupValueId";
        //                            hidVal2.Value = chklstProductOpts1.DataValueField;
        //                            chklstProductOpts1.DataBind();
        //                        }
        //                        else
        //                        {
        //                            chklstProductOpts1.Items.Clear();
        //                            chklstProductOpts1.Items.Insert(0, "--Select--");
        //                        }
        //                    }
        //                    loadtime = 1;
        //                    checklst1 = checklst1.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
        //                    checklst1.Substring(0, checklst1.Length - 1);
        //                    price1 = price1.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
        //                    price1.Substring(0, price1.Length - 1);
        //                    More1.Visible = true;
        //                    lnkMore.Visible = true;
        //                    lnkDelete.Visible = true;
        //                    GroupId = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                }
        //                else
        //                {
        //                    if (GroupId1.ToString() == "")
        //                    {
        //                        GroupId1 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                        loadtime = 0;
        //                    }
        //                    if (GroupId1.ToString() == veticalid1.ToString())
        //                    {
        //                        if (loadtime == 0)
        //                        {
        //                            ddlProductOptn2.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                            if (ddlProductOptn2.SelectedIndex != 0)
        //                            {
        //                                DataSet DSopts = ReplicateBL.Ins.BindOptionsValuesChkBox(Convert.ToInt32(ddlProductOptn2.SelectedValue));
        //                                chklstProductOpts2.DataSource = DSopts;
        //                                chklstProductOpts2.DataTextField = "GroupValue";
        //                                chklstProductOpts2.DataValueField = "GroupValueId";
        //                                Hidden1.Value = chklstProductOpts2.DataValueField;
        //                                chklstProductOpts2.DataBind();
        //                            }
        //                            else
        //                            {
        //                                chklstProductOpts2.Items.Clear();
        //                                chklstProductOpts2.Items.Insert(0, "--Select--");
        //                            }
        //                        }
        //                        loadtime = 1;
        //                        checklst2 = checklst2.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
        //                        checklst2.Substring(0, checklst2.Length - 1);
        //                        price2 = price2.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
        //                        price2.Substring(0, price2.Length - 1);
        //                        More2.Visible = true;
        //                        LnkMore1.Visible = true;
        //                        lnkDelete1.Visible = true;
        //                        GroupId1 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                    }
        //                    else
        //                    {
        //                        if (GroupId2.ToString() == "")
        //                        {
        //                            GroupId2 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                            loadtime = 0;
        //                        }
        //                        if (GroupId2.ToString() == veticalid1.ToString())
        //                        {
        //                            if (loadtime == 0)
        //                            {
        //                                ddlProductOptn3.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                            }
        //                            loadtime = 1;
        //                            checklst3 = checklst3.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
        //                            checklst3.Substring(0, checklst3.Length - 1);
        //                            price3 = price3.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
        //                            price3.Substring(0, price3.Length - 1);
        //                            GroupId2 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                            More3.Visible = true;
        //                            lnkDelete2.Visible = true;
        //                            LnkMore2.Visible = true;
        //                        }
        //                        else
        //                        {
        //                            if (GroupId3.ToString() == "")
        //                            {
        //                                GroupId3 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                                loadtime = 0;
        //                            }
        //                            if (GroupId3.ToString() == veticalid1.ToString())
        //                            {
        //                                if (loadtime == 0)
        //                                {

        //                                    ddlProductOptn4.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();

        //                                }
        //                                loadtime = 1;
        //                                checklst4 = checklst4.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
        //                                checklst4.Substring(0, checklst4.Length - 1);
        //                                price4 = price4.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
        //                                price4.Substring(0, price4.Length - 1);
        //                                GroupId3 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                                More4.Visible = true;
        //                                lnkDelete3.Visible = true;
        //                                LnkMore3.Visible = true;
        //                            }
        //                            else
        //                            {
        //                                if (GroupId4.ToString() == "")
        //                                {
        //                                    GroupId4 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                                    loadtime = 0;
        //                                }
        //                                if (GroupId4.ToString() == veticalid1.ToString())
        //                                {
        //                                    if (loadtime == 0)
        //                                    {
        //                                        ddlProductOptn4.SelectedValue = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                                    }
        //                                    loadtime = 1;
        //                                    checklst5 = checklst5.ToString() + dsProductOptions.Tables[0].Rows[i]["GroupValueId"].ToString() + ",";
        //                                    checklst5.Substring(0, checklst5.Length - 1);
        //                                    price5 = price5.ToString() + dsProductOptions.Tables[0].Rows[i]["Price"].ToString() + ",";
        //                                    price5.Substring(0, price5.Length - 1);
        //                                    lnkDelete5.Visible = true;
        //                                    LnkMore4.Visible = true;
        //                                    GroupId4 = dsProductOptions.Tables[0].Rows[i]["GroupId"].ToString();
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            if (checklst1.ToString() != "")
        //            {
        //                setchecked(chklstProductOpts1, checklst1, price1, txtProductOptn1, txtPrice1);
        //                hidVal2.Value = txtProductOptn1.Text;
        //                hidValue2.Value = checklst1;

        //            }
        //            if (checklst2.ToString() != "")
        //            {
        //                setchecked(chklstProductOpts2, checklst2, price2, txtProductOptn2, txtPrice2);
        //                Hidden1.Value = txtProductOptn2.Text;
        //                hidValue3.Value = checklst2;

        //            }
        //            if (checklst3.ToString() != "")
        //            {
        //                setchecked(chklstProductOpts3, checklst3, price3, txtProductOptn3, txtPrice3);
        //                Hidden2.Value = txtProductOptn3.Text;
        //                hidValue4.Value = checklst3;

        //            }
        //            if (checklst4.ToString() != "")
        //            {
        //                setchecked(chklstProductOpts4, checklst4, price4, txtProductOptn4, txtPrice4);
        //                Hidden3.Value = txtProductOptn4.Text;
        //                hidValue5.Value = checklst4;
        //            }
        //            if (checklst5.ToString() != "")
        //            {
        //                setchecked(chklstProductOpts5, checklst5, price5, txtProductOptn5, txtPrice5);
        //                Hidden4.Value = txtProductOptn5.Text;
        //                hidValue6.Value = checklst5;
        //            }

        //        }
        //        if (dsProductOptions.Tables[1].Rows.Count > 0)
        //        {
        //            int count = dsProductOptions.Tables[1].Rows.Count;
        //            if (count >= 5)
        //            {
        //                More4.Visible = true;
        //                More3.Visible = true;
        //                More2.Visible = true;
        //                More1.Visible = true;
        //                More.Visible = true;
        //                LnkMore4.Visible = true;
        //                lnkMore.Visible = true;
        //                LnkMore1.Visible = true;
        //                LnkMore2.Visible = true;
        //                LnkMore3.Visible = true;
        //                lnkDelete5.Visible = true;
        //                lnkDelete.Visible = true;
        //                lnkDelete1.Visible = true;
        //                lnkDelete2.Visible = true;
        //                lnkDelete3.Visible = true;
        //            }
        //            else if (count == 4)
        //            {
        //                More4.Visible = false;
        //                lnkMore.Visible = true;
        //                LnkMore1.Visible = true;
        //                LnkMore2.Visible = true;
        //                LnkMore3.Visible = true;
        //                lnkDelete3.Visible = true;
        //                lnkDelete.Visible = true;
        //                lnkDelete1.Visible = true;
        //                lnkDelete2.Visible = true;
        //            }
        //            else if (count == 3)
        //            {
        //                More4.Visible = false;
        //                More3.Visible = false;
        //                LnkMore2.Visible = true;
        //                lnkMore.Visible = true;
        //                LnkMore1.Visible = true;
        //                lnkDelete2.Visible = true;
        //                lnkDelete.Visible = true;
        //                lnkDelete1.Visible = true;
        //            }
        //            else if (count == 2)
        //            {
        //                More4.Visible = false;
        //                More3.Visible = false;
        //                More2.Visible = false;
        //                lnkDelete1.Visible = true;
        //                LnkMore1.Visible = true;
        //                lnkDelete1.Visible = true;
        //                lnkDelete.Visible = true;
        //                lnkMore.Visible = true;
        //            }
        //            else
        //            {
        //                More4.Visible = false;
        //                More3.Visible = false;
        //                More2.Visible = false;
        //                More1.Visible = false;
        //                lnkDelete.Visible = true;
        //                lnkMore.Visible = true;
        //            }
        //        }
        //        else
        //        {
        //            More4.Visible = false;
        //            More3.Visible = false;
        //            More2.Visible = false;
        //            More1.Visible = false;
        //            lnkDelete.Visible = true;
        //            lnkMore.Visible = true;
        //        }
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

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
        //-----------------------------------For Attributes-----------------------------
        protected void ddlattribute1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlattribute1.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindAttributeValues(Convert.ToInt32(ddlattribute1.SelectedValue));

                chkattribute1.DataSource = DSopts;
                chkattribute1.DataTextField = "Value";
                chkattribute1.DataValueField = "ValueId";
                chkattribute1.DataBind();
            }
            else
            {
                chkattribute1.Items.Clear();
                chkattribute1.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlattribute2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlattribute2.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindAttributeValues(Convert.ToInt32(ddlattribute2.SelectedValue));

                chkattribute2.DataSource = DSopts;
                chkattribute2.DataTextField = "Value";
                chkattribute2.DataValueField = "ValueId";
                chkattribute2.DataBind();
            }
            else
            {
                chkattribute2.Items.Clear();
                chkattribute2.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlattribute3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlattribute3.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindAttributeValues(Convert.ToInt32(ddlattribute3.SelectedValue));

                chkattribute3.DataSource = DSopts;
                chkattribute3.DataTextField = "Value";
                chkattribute3.DataValueField = "ValueId";
                chkattribute3.DataBind();
            }
            else
            {
                chkattribute3.Items.Clear();
                chkattribute3.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlattribute4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlattribute4.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindAttributeValues(Convert.ToInt32(ddlattribute4.SelectedValue));

                chkattribute4.DataSource = DSopts;
                chkattribute4.DataTextField = "Value";
                chkattribute4.DataValueField = "ValueId";
                chkattribute4.DataBind();
            }
            else
            {
                chkattribute4.Items.Clear();
                chkattribute4.Items.Insert(0, "--Select--");
            }
        }
        protected void ddlattribute5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlattribute5.SelectedIndex != 0)
            {
                DataSet DSopts = ProductDl.Ins.BindAttributeValues(Convert.ToInt32(ddlattribute5.SelectedValue));

                chkattribute5.DataSource = DSopts;
                chkattribute5.DataTextField = "Value";
                chkattribute5.DataValueField = "ValueId";
                chkattribute5.DataBind();
            }
            else
            {
                chkattribute5.Items.Clear();
                chkattribute5.Items.Insert(0, "--Select--");
            }
        }
        protected void BindAttibutesddl()
        {
            try
            {
                var DsAtt = ProductDl.Ins.BindAttributesddl();
                if (DsAtt.Tables[0].Rows.Count != 0)
                {
                    ddlattribute1.DataSource = DsAtt;
                    ddlattribute1.DataTextField = "Name";
                    ddlattribute1.DataValueField = "Nameid";
                    ddlattribute1.DataBind();
                    ddlattribute2.DataSource = DsAtt;
                    ddlattribute2.DataTextField = "Name";
                    ddlattribute2.DataValueField = "Nameid";
                    ddlattribute2.DataBind();
                    ddlattribute3.DataSource = DsAtt;
                    ddlattribute3.DataTextField = "Name";
                    ddlattribute3.DataValueField = "Nameid";
                    ddlattribute3.DataBind();
                    ddlattribute4.DataSource = DsAtt;
                    ddlattribute4.DataTextField = "Name";
                    ddlattribute4.DataValueField = "Nameid";
                    ddlattribute4.DataBind();
                    ddlattribute5.DataSource = DsAtt;
                    ddlattribute5.DataTextField = "Name";
                    ddlattribute5.DataValueField = "Nameid";
                    ddlattribute5.DataBind();
                }
                ddlattribute1.Items.Insert(0, new ListItem("Select Attibutes", "0"));
                ddlattribute2.Items.Insert(0, new ListItem("Select Attibutes", "0"));
                ddlattribute3.Items.Insert(0, new ListItem("Select Attibutes", "0"));
                ddlattribute4.Items.Insert(0, new ListItem("Select Attibutes", "0"));
                ddlattribute5.Items.Insert(0, new ListItem("Select Attibutes", "0"));


            }
            catch (Exception ex)
            {
                throw ex;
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
                        lnkMore.Visible = true;
                        LnkMore1.Visible = true;
                        LnkMore2.Visible = true;
                        LnkMore3.Visible = true;
                        lnkDelete5.Visible = true;
                        lnkDelete.Visible = true;
                        lnkDelete1.Visible = true;
                        lnkDelete2.Visible = true;
                        lnkDelete3.Visible = true;
                    }
                    else if (count == 4)
                    {
                        More4.Visible = false;
                        lnkMore.Visible = true;
                        LnkMore1.Visible = true;
                        LnkMore2.Visible = true;
                        LnkMore3.Visible = true;
                        lnkDelete3.Visible = true;
                        lnkDelete.Visible = true;
                        lnkDelete1.Visible = true;
                        lnkDelete2.Visible = true;
                    }
                    else if (count == 3)
                    {
                        More4.Visible = false;
                        More3.Visible = false;
                        LnkMore2.Visible = true;
                        lnkMore.Visible = true;
                        LnkMore1.Visible = true;
                        lnkDelete2.Visible = true;
                        lnkDelete.Visible = true;
                        lnkDelete1.Visible = true;
                    }
                    else if (count == 2)
                    {
                        More4.Visible = false;
                        More3.Visible = false;
                        More2.Visible = false;
                        lnkDelete1.Visible = true;
                        LnkMore1.Visible = true;
                        lnkDelete1.Visible = true;
                        lnkDelete.Visible = true;
                        lnkMore.Visible = true;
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
        protected void lnkbtnAttAdd1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlattribute1.SelectedValue != "" && chkattribute1.SelectedValue != "" && ddlattribute1.SelectedValue != "Select Attributes" && chkattribute1.SelectedValue != "--Select--")
                {
                    txtattrprice2.Visible = true;
                    lnkbtnAttAdd1.Visible = false;
                    AttMore2.Visible = true;
                    AttMore3.Visible = false;
                    AttMore4.Visible = false;
                    AttMore5.Visible = false;
                    txtattribute1.Text = hidatt1.Value;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Attribute Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void lnkbtnAttRem1_Click(object sender, EventArgs e)
        {
            if (ddlattribute1.SelectedIndex != 0)
            {
                var dsAttributes = ProductDl.Ins.DeleteAttributesbyNameId(txtProductId.Text, Convert.ToInt32(ddlattribute1.SelectedValue));
            }
            ddlattribute1.SelectedIndex = -1;
            chkattribute1.SelectedIndex = -1;
            txtattribute1.Text = string.Empty;
            txtattrprice1.Text = string.Empty;
            AttMore1.Visible = true;
            hidatt1.Value = "";
            hidatt2.Value = "";
        }
        protected void lnkbtnAttAdd2_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlattribute2.SelectedValue != "" && chkattribute2.SelectedValue != "" && ddlattribute2.SelectedValue != "Select Attributes" && chkattribute2.SelectedValue != "--Select--")
                {
                    txtattrprice3.Visible = true;
                    lnkbtnAttAdd1.Visible = false;
                    lnkbtnAttAdd2.Visible = false;
                    AttMore3.Visible = true;
                    AttMore4.Visible = false;
                    AttMore5.Visible = false;
                    txtattribute2.Text = hidatt3.Value;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Attribute Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void lnkbtnAttRem2_Click(object sender, EventArgs e)
        {
            if (ddlattribute2.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteAttributesbyNameId(txtProductId.Text, Convert.ToInt32(ddlattribute2.SelectedValue));
            }
            ddlattribute2.SelectedIndex = -1;
            chkattribute2.SelectedIndex = -1;
            txtattribute2.Text = string.Empty;
            txtattrprice2.Text = string.Empty;
            AttMore2.Visible = false;
            lnkbtnAttAdd1.Visible = true;
            hidatt3.Value = "";
            hidatt4.Value = "";
            lnkbtnAttRem1.Visible = true;
        }
        protected void lnkbtnAttAdd3_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlattribute3.SelectedValue != "" && chkattribute3.SelectedValue != "" && ddlattribute3.SelectedValue != "Select Attributes" && chkattribute3.SelectedValue != "--Select--")
                {
                    txtPrice4.Visible = true;
                    lnkbtnAttAdd1.Visible = false;
                    lnkbtnAttAdd2.Visible = false;
                    lnkbtnAttAdd3.Visible = false;
                    AttMore3.Visible = false;
                    AttMore4.Visible = true;
                    AttMore5.Visible = false;
                    txtattribute3.Text = hidatt5.Value;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Attribute Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void lnkbtnAttRem3_Click(object sender, EventArgs e)
        {
            if (ddlattribute3.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteAttributesbyNameId(txtProductId.Text, Convert.ToInt32(ddlattribute3.SelectedValue));
            }
            ddlattribute3.SelectedIndex = -1;
            chkattribute3.SelectedIndex = -1;
            txtattribute3.Text = string.Empty;
            txtattrprice3.Text = string.Empty;
            AttMore3.Visible = false;
            lnkbtnAttAdd2.Visible = true;
            hidatt5.Value = "";
            hidatt6.Value = "";
            lnkbtnAttRem2.Visible = true;
        }
        protected void lnkbtnAttAdd4_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlattribute4.SelectedValue != "" && chkattribute4.SelectedValue != "" && ddlattribute4.SelectedValue != "Select Attributes" && chkattribute4.SelectedValue != "---Select---")
                {
                    txtattrprice4.Visible = true;
                    lnkbtnAttAdd1.Visible = false;
                    lnkbtnAttAdd2.Visible = false;
                    lnkbtnAttAdd3.Visible = false;
                    lnkbtnAttAdd4.Visible = false;
                    AttMore5.Visible = true;
                    txtattribute4.Text = hidatt7.Value;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Attribute Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void lnkbtnAttRem4_Click(object sender, EventArgs e)
        {
            if (ddlattribute4.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteAttributesbyNameId(txtProductId.Text, Convert.ToInt32(ddlattribute4.SelectedValue));
            }
            ddlattribute4.SelectedIndex = -1;
            chkattribute4.SelectedIndex = -1;
            txtattribute4.Text = string.Empty;
            txtattrprice4.Text = string.Empty;
            AttMore4.Visible = false;
            lnkbtnAttAdd3.Visible = true;
            hidatt7.Value = "";
            hidatt8.Value = "";
            lnkbtnAttRem3.Visible = true;
        }
        protected void lnkbtnAttAdd5_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlattribute5.SelectedValue != "" && chkattribute5.SelectedValue != "" && ddlattribute5.SelectedValue != "Select Attributes" && chkattribute5.SelectedValue != "---Select---")
                {
                    txtattrprice5.Visible = true;
                    lnkbtnAttAdd1.Visible = false;
                    lnkbtnAttAdd2.Visible = false;
                    lnkbtnAttAdd3.Visible = false;
                    lnkbtnAttAdd4.Visible = false;
                    lnkbtnAttAdd5.Visible = true;
                    txtProductOptn5.Text = Hidden3.Value;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Select Attribute Values');</script>", false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void lnkbtnAttRem5_Click(object sender, EventArgs e)
        {
            if (ddlattribute5.SelectedIndex != 0)
            {
                var dsoptions = ProductDl.Ins.DeleteAttributesbyNameId(txtProductId.Text, Convert.ToInt32(ddlattribute5.SelectedValue));
            }
            ddlattribute5.SelectedIndex = -1;
            chkattribute5.SelectedIndex = -1;
            txtattribute5.Text = string.Empty;
            txtattrprice5.Text = string.Empty;
            AttMore5.Visible = false;
            lnkbtnAttAdd4.Visible = true;
            hidatt9.Value = "";
            hidatt10.Value = "";
            lnkbtnAttRem4.Visible = true;
        }
    }
}