using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class ManageAddonProduct : System.Web.UI.Page
    {
        string extens = "";
        string end = "";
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
                            Bindcheckboxlist();
                            BindcheckboxCitylist();
                            ProductIdIncreement();
                            btnUpdate.Visible = true;
                            btnreset.Visible = true;
                            //BindDdlCategories();
                            chkblist.Visible = true;
                            chkCityList.Visible = true;


                        }
                        if (Request.QueryString["ProductId"] != null)
                        {
                            GetAllProductsByProductId();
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

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchProductId.Text == string.Empty)
                {
                    txtProductName.Text = txtDescription.Text = txtPrice.Text = "";
                    chkblist.Items.Clear();
                    Bindcheckboxlist();
                    BindcheckboxCitylist();
                    btnAdd.Visible = true;
                    btnUpdate.Visible = false;
                    lblMessage.Visible = false;
                    Image1.Visible = true;
                    lblstatus.Visible = false;
                    chkblist.Visible = true;
                    chkCityList.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Enter ProductId');</script>",
                                                        false);
                }
                else
                {
                    if (txtSearchProductId.Text != string.Empty)
                    {
                        var dsaddonproducts = DashboardDL.Ins.selectaddonproductsbyaddonproductid(txtSearchProductId.Text);
                        if (dsaddonproducts.Tables[0].Rows.Count != 0)
                        {
                            txtProductid.Text = dsaddonproducts.Tables[0].Rows[0]["AddOnProductId"].ToString();
                            txtProductName.Text = dsaddonproducts.Tables[0].Rows[0]["productname"].ToString();
                            var ssavepath = ConfigurationManager.AppSettings["AddOnProducts"];
                            Image1.Visible = true;
                            Image1.ImageUrl = ssavepath + dsaddonproducts.Tables[0].Rows[0]["Image"].ToString();
                            txtDescription.Text = dsaddonproducts.Tables[0].Rows[0]["description"].ToString();
                            txtPrice.Text = dsaddonproducts.Tables[0].Rows[0]["price"].ToString();
                            lblUplImg.Text = dsaddonproducts.Tables[0].Rows[0]["Image"].ToString();

                            for (var i = 0; i <= chkblist.Items.Count - 1; i++)
                            {
                                DataRow[] foundRows;
                                foundRows = dsaddonproducts.Tables[0].Select("SubCategoryId = " + chkblist.Items[i].Value + "");
                                if (foundRows.Length > 0)
                                {
                                    chkblist.Items[i].Selected = true;
                                }
                            }

                            for (var i = 0; i <= chkCityList.Items.Count - 1; i++)
                            {
                                DataRow[] foundRows;
                                foundRows = dsaddonproducts.Tables[0].Select("cityid = " + chkCityList.Items[i].Value + "");
                                if (foundRows.Length > 0)
                                {
                                    chkCityList.Items[i].Selected = true;
                                }
                            }
                            var mySmallImagefile = ImageUpload.PostedFile;
                            var sSmallImageFname = Path.GetExtension(mySmallImagefile.FileName);
                            ImageUpload.PostedFile.SaveAs(Server.MapPath(ssavepath + txtProductid.Text + sSmallImageFname));
                            LinkButton2.Visible = true;
                            LinkButton1.Visible = false;
                            txtSearchProductId.Text = "";
                            btnAdd.Visible = false;
                            btnUpdate.Visible = true;
                            btnreset.Visible = true;
                            lblMessage.Visible = false;
                            lblstatus.Visible = false;
                        }

                        else
                        {
                            ProductIdIncreement();
                            txtSearchProductId.Text = "";
                            txtProductName.Text = txtDescription.Text = txtPrice.Text = "";
                            chkblist.Items.Clear();
                            Bindcheckboxlist();
                            BindcheckboxCitylist();
                            lblMessage.Visible = false;
                            Image1.Visible = true;
                            lblstatus.Visible = false;
                            btnAdd.Visible = true;
                            btnUpdate.Visible = false;
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                "<script language='javascript' type='text/javascript' >alert('ProductId Does Not Exist');</script>",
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

        protected void Bindcheckboxlist()
        {
            try
            {
                var chebx = SubCategoryDL.Ins.SelectSubCategoriesBySubCategoryName();
                if (chebx.Tables[0].Rows.Count > 0)
                {
                    chkblist.DataSource = chebx;
                    chkblist.DataTextField = chebx.Tables[0].Columns["SubCategoryName"].ToString();
                    chkblist.DataValueField = chebx.Tables[0].Columns["SubCategoryId"].ToString();
                    chkblist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void Addproduct()
        {
            try
            {
                var ssavepath = ConfigurationManager.AppSettings["AddOnProducts"];
                var mySmallImagefile = ImageUpload.PostedFile;
                var validateSmallImage = mySmallImagefile.ContentType;
                var strSmallImageValidate = validateSmallImage.Split('/');
                const int status = 1;
                var SubCatcheckboxlist = "";
                var Citycheckboxlist = "";
                if (strSmallImageValidate[0] == "image")
                {
                    var sSmallImageFname = Path.GetExtension(mySmallImagefile.FileName);
                    ImageUpload.PostedFile.SaveAs(Server.MapPath(ssavepath + txtProductid.Text + sSmallImageFname));
                    lblstatus.Visible = false;
                    for (var i = 0; i <= chkCityList.Items.Count - 1; i++)
                    {
                        if (chkCityList.Items[i].Selected)
                        {
                            Citycheckboxlist = chkCityList.Items[i].Value;
                            for (var x = 0; x <= chkblist.Items.Count - 1; x++)
                            {
                                if (chkblist.Items[x].Selected)
                                {
                                    SubCatcheckboxlist = chkblist.Items[x].Value;
                                    DashboardDL.Ins.addonproducts(txtProductid.Text, txtProductName.Text, Convert.ToInt32(SubCatcheckboxlist).ToString(), Convert.ToInt32(Citycheckboxlist), txtDescription.Text, txtProductid.Text + sSmallImageFname, Convert.ToDecimal(txtPrice.Text),
                                                                Session["UserName"].ToString(), status);
                                }
                            }

                        }
                    }

                    lblMessage.Visible = true;
                    lblMessage.Text = "Product Added Successfully";
                    txtProductid.Text = txtProductName.Text = txtDescription.Text = txtPrice.Text = "";
                    chkblist.Items.Clear();
                    Bindcheckboxlist();
                    BindcheckboxCitylist();
                    //BindDdlCategories();
                    Image1.Visible = false;
                    LinkButton2.Visible = false;
                    LinkButton1.Visible = true;
                    ProductIdIncreement();

                }
                else
                {
                    lblstatus.Visible = true;
                    lblstatus.Text = "Please select Image file !";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx", false);
            }
        }

        protected void Updateproduct()
        {
            try
            {
                if (ImageUpload.FileName != "")
                {
                    var ssavepath = ConfigurationManager.AppSettings["AddOnProducts"];
                    var mySmallImagefile = ImageUpload.PostedFile;
                    var validateSmallImage = mySmallImagefile.ContentType;
                    var strSmallImageValidate = validateSmallImage.Split('/');
                    var sSmallImageFname = Path.GetExtension(mySmallImagefile.FileName);
                    ImageUpload.PostedFile.SaveAs(Server.MapPath(ssavepath + txtProductid.Text + sSmallImageFname));
                }
                ProductDl.Ins.DeleteAddonproductByProductid(txtProductid.Text);
                const int status = 1;
                var SubCatcheckboxlist = "";
                var Citycheckboxlist = "";
                lblstatus.Visible = false;
                for (var i = 0; i <= chkCityList.Items.Count - 1; i++)
                {
                    if (chkCityList.Items[i].Selected)
                    {
                        Citycheckboxlist = chkCityList.Items[i].Value;
                        for (var x = 0; x <= chkblist.Items.Count - 1; x++)
                        {
                            if (chkblist.Items[x].Selected)
                            {
                                SubCatcheckboxlist = chkblist.Items[x].Value;
                                DashboardDL.Ins.addonproducts(txtProductid.Text, txtProductName.Text, Convert.ToInt32(SubCatcheckboxlist).ToString(), Convert.ToInt32(Citycheckboxlist), txtDescription.Text, txtProductid.Text + ".jpg", Convert.ToDecimal(txtPrice.Text),
                                                               Session["UserName"].ToString(), status);

                                //SubCategoryDL.Ins.updateaddonproducts(txtProductid.Text, txtProductName.Text, Convert.ToInt32(SubCatcheckboxlist).ToString(), Convert.ToInt32(Citycheckboxlist).ToString(), txtDescription.Text, lblUplImg.Text, Convert.ToDecimal(txtPrice.Text),
                                //                                     Session["UserName"].ToString(), status);
                            }
                        }

                    }
                }

                lblMessage.Visible = true;
                lblMessage.Text = "Product Updated Successfully";
                txtProductid.Text = txtProductName.Text = txtDescription.Text = txtPrice.Text = "";
                chkblist.Items.Clear();
                Bindcheckboxlist();
                BindcheckboxCitylist();
                Image1.Visible = false;
                LinkButton2.Visible = false;
                LinkButton1.Visible = true;
                ProductIdIncreement();


            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx", false);
            }
        }

        protected void Updateproduct1()
        {
            try
            {
                //ProjectBL.ProductBl.Ins.DeleteAddonproductByProductid(txtProductid.Text);
                int i;
                var checkboxlist1 = "";
                var checkboxlist2 = "";
                var checkboxlist3 = "";
                // string deliverycode = "a,g,f";
                const int status = 1;
                var ssavepath = ConfigurationManager.AppSettings["AddOnProducts"];
                var mySmallImagefile = ImageUpload.PostedFile;
                var sSmallImageFname = Path.GetExtension(mySmallImagefile.FileName);
                ImageUpload.PostedFile.SaveAs(Server.MapPath(ssavepath + txtProductid.Text + sSmallImageFname));
                lblstatus.Visible = false;
                if (ImageUpload.FileName == string.Empty)
                {
                    for (i = 0; i <= chkblist.Items.Count - 1; i++)
                    {
                        for (i = 0; i <= chkCityList.Items.Count - 1; i++)
                        {
                            if (chkblist.Items[i].Selected)
                            {
                                if (chkCityList.Items[i].Selected)
                                {
                                    checkboxlist1 = chkblist.Items[i].Value;
                                    checkboxlist3 = chkCityList.Items[i].Value;
                                    SubCategoryDL.Ins.updateaddonproducts(txtProductid.Text, txtProductName.Text, Convert.ToInt32(checkboxlist1).ToString(), Convert.ToInt32(checkboxlist3).ToString(), txtDescription.Text, lblUplImg.Text, Convert.ToDecimal(txtPrice.Text),
                                                                     Session["UserName"].ToString(), status);
                                }
                            }

                            else
                            {
                                checkboxlist2 = chkblist.Items[i].Value;
                                SubCategoryDL.Ins.removeaddonproducts(txtProductid.Text, Convert.ToInt32(checkboxlist2).ToString());
                            }
                        }
                    }
                }
                else
                    for (i = 0; i <= chkblist.Items.Count - 1; i++)
                    {
                        for (i = 0; i <= chkCityList.Items.Count - 1; i++)
                        {
                            if (chkblist.Items[i].Selected)
                            {
                                if (chkCityList.Items[i].Selected)
                                {
                                    checkboxlist1 = chkblist.Items[i].Value;
                                    checkboxlist3 = chkCityList.Items[i].Value;
                                    SubCategoryDL.Ins.updateaddonproducts(txtProductid.Text, txtProductName.Text, Convert.ToInt32(checkboxlist1).ToString(), Convert.ToInt32(checkboxlist3).ToString(), txtDescription.Text, txtProductid.Text + sSmallImageFname, Convert.ToDecimal(txtPrice.Text),
                                                                     Session["UserName"].ToString(), status);
                                }
                            }

                            else
                            {
                                checkboxlist2 = chkblist.Items[i].Value;
                                SubCategoryDL.Ins.removeaddonproducts(txtProductid.Text, Convert.ToInt32(checkboxlist2).ToString());
                            }
                        }
                    }
                lblMessage.Visible = true;
                lblMessage.Text = "Product Updated Successfully !";
                txtProductid.Text = txtProductName.Text = txtDescription.Text = txtPrice.Text = "";
                chkblist.Items.Clear();
                Bindcheckboxlist();
                BindcheckboxCitylist();
                Image1.Visible = false;
                LinkButton2.Visible = false;
                LinkButton1.Visible = true;
                ProductIdIncreement();
                btnAdd.Visible = true;
                btnUpdate.Visible = false;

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
                if (ImageUpload.FileName == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('upload image');</script>",
                                                            false);
                }
                else if (ImageUpload.FileName != "")
                {
                    Addproduct();
                }
            }
            catch (Exception ex)
            {
                Session["gagerror"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("errormessage.aspx");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                Updateproduct();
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
                var ds = SubCategoryDL.Ins.MaxAddonProductId();

                var pid = ds.Tables[0].Rows[0]["MaxProductID"].ToString();
                if (pid == string.Empty)
                {
                    const int prodId = 100;
                    txtProductid.Text = "GAGADD" + prodId;
                }
                else
                {
                    var lastdigits = pid.Substring(6);
                    var inCid = Convert.ToInt32(lastdigits);
                    inCid++;
                    txtProductid.Text = "GAGADD" + inCid.ToString(CultureInfo.InvariantCulture);
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtProductName.Text = txtDescription.Text = txtPrice.Text = "";
            chkblist.Items.Clear();
            Bindcheckboxlist();
            BindcheckboxCitylist();
            btnUpdate.Visible = false;
            btnAdd.Visible = true;
            lblMessage.Visible = false;
            Image1.Visible = false;
            lblstatus.Visible = false;
            LinkButton1.Visible = true;
            LinkButton2.Visible = false;
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkblist.Items)
            {
                li.Selected = true;
            }
            chkblist.Visible = true;
            LinkButton1.Visible = false;
            LinkButton2.Visible = true;
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkblist.Items)
            {
                li.Selected = false;
            }
            LinkButton2.Visible = false;
            LinkButton1.Visible = true;
        }


        private void GetAllProductsByProductId()
        {
            var dsaddonproducts = ProductDl.Ins.SelectAddonProductsByProductId(Request.QueryString["ProductId"]);
            if (dsaddonproducts.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in dsaddonproducts.Tables[0].Rows)
                {
                    txtProductid.Text = row["AddonProductid"].ToString();
                    txtProductName.Text = row["productname"].ToString();
                    var subcatagory = Request.QueryString["UserName"];
                    string[] arr = subcatagory.Split(',');
                    foreach (ListItem item in this.chkblist.Items)
                    {
                        foreach (string s in arr)
                        {
                            if (item.Text == s)
                            {
                                item.Selected = true;
                            }
                        }
                    }
                    var ssavepath = ConfigurationManager.AppSettings["AddOnProducts"];
                    Image1.ImageUrl = ssavepath + row["Image"];
                    Image1.Visible = true;
                    txtDescription.Text = row["description"].ToString();
                    txtPrice.Text = row["price"].ToString();
                    LinkButton2.Visible = true;
                    LinkButton1.Visible = false;
                }

                btnAdd.Visible = false;
                btnUpdate.Visible = true;
                btnreset.Visible = true;
                lblMessage.Visible = false;
                lblstatus.Visible = false;
            }
        }

        protected void BindcheckboxCitylist()
        {
            try
            {
                var chkCitybx = CategoryDl.Ins.GetCitiesByPriority();
                if (chkCitybx.Tables[0].Rows.Count > 0)
                {
                    chkCityList.DataSource = chkCitybx;
                    chkCityList.DataTextField = chkCitybx.Tables[0].Columns["CityName"].ToString();
                    chkCityList.DataValueField = chkCitybx.Tables[0].Columns["cityid"].ToString();
                    chkCityList.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void lnkAllCity_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkCityList.Items)
            {
                li.Selected = true;
            }
            chkCityList.Visible = true;
            lnkAllCity.Visible = false;
            lnkRemoveCity.Visible = true;

        }
        protected void lnkRemoveCity_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkCityList.Items)
            {
                li.Selected = false;
            }
            lnkRemoveCity.Visible = false;
            lnkAllCity.Visible = true;
        }

        //private void BindDdlCategories()
        //{
        //    try
        //    {
        //        var dscategory = CategoryDl.Ins.SelectAllCategoriesStatus();
        //        if (dscategory.Tables[0].Rows.Count > 0)
        //        {
        //            ddlCategoryName.DataSource = dscategory;
        //            ddlCategoryName.DataTextField = "CategoryName";
        //            ddlCategoryName.DataValueField = "CategoryId";
        //            ddlCategoryName.DataBind();
        //            ddlCategoryName.Items.Insert(0, "Select Category Name");
        //        }
        //        else
        //        {
        //            ddlCategoryName.Items.Insert(0, "Select Category Name");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }
        //}
    }
}