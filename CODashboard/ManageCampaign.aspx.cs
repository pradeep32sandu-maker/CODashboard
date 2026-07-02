using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Collections.Generic;
using System.Data;

namespace CODashboard
{
    public partial class ManageCampaign : System.Web.UI.Page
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
                        if (!IsPostBack)
                        {
                            //Bindcheckboxlist();
                            BindGvCampaign();
                            BinddlCategoryList();
                            //BindCategorycheckboxlist();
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

        protected void BindFlowercheckboxlist()
        {
            try
            {
                var chebxFlower = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1002);
                if (chebxFlower.Tables[0].Rows.Count > 0)
                {
                    chkFlowerSubCategorylist.DataSource = chebxFlower;
                    chkFlowerSubCategorylist.DataTextField = chebxFlower.Tables[0].Columns["SubCategoryName"].ToString();
                    chkFlowerSubCategorylist.DataValueField = chebxFlower.Tables[0].Columns["SubCategoryId"].ToString();
                    chkFlowerSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindCakecheckboxlist()
        {
            try
            {
                var chebxCake = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1000);
                if (chebxCake.Tables[0].Rows.Count > 0)
                {
                    chkCakeSubCategorylist.DataSource = chebxCake;
                    chkCakeSubCategorylist.DataTextField = chebxCake.Tables[0].Columns["SubCategoryName"].ToString();
                    chkCakeSubCategorylist.DataValueField = chebxCake.Tables[0].Columns["SubCategoryId"].ToString();
                    chkCakeSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindChocolatecheckboxlist()
        {
            try
            {
                var chebxChocolate = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1001);
                if (chebxChocolate.Tables[0].Rows.Count > 0)
                {
                    chkChocolateSubCategorylist.DataSource = chebxChocolate;
                    chkChocolateSubCategorylist.DataTextField = chebxChocolate.Tables[0].Columns["SubCategoryName"].ToString();
                    chkChocolateSubCategorylist.DataValueField = chebxChocolate.Tables[0].Columns["SubCategoryId"].ToString();
                    chkChocolateSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindFruitcheckboxlist()
        {
            try
            {
                var chebxFruit = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1003);
                if (chebxFruit.Tables[0].Rows.Count > 0)
                {
                    chkFruitSubCategorylist.DataSource = chebxFruit;
                    chkFruitSubCategorylist.DataTextField = chebxFruit.Tables[0].Columns["SubCategoryName"].ToString();
                    chkFruitSubCategorylist.DataValueField = chebxFruit.Tables[0].Columns["SubCategoryId"].ToString();
                    chkFruitSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindSweetcheckboxlist()
        {
            try
            {
                var chebxSweet = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1004);
                if (chebxSweet.Tables[0].Rows.Count > 0)
                {
                    chkSweetSubCategorylist.DataSource = chebxSweet;
                    chkSweetSubCategorylist.DataTextField = chebxSweet.Tables[0].Columns["SubCategoryName"].ToString();
                    chkSweetSubCategorylist.DataValueField = chebxSweet.Tables[0].Columns["SubCategoryId"].ToString();
                    chkSweetSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindGiftcheckboxlist()
        {
            try
            {
                var chebxGift = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1006);
                if (chebxGift.Tables[0].Rows.Count > 0)
                {
                    chkGiftSubCategorylist.DataSource = chebxGift;
                    chkGiftSubCategorylist.DataTextField = chebxGift.Tables[0].Columns["SubCategoryName"].ToString();
                    chkGiftSubCategorylist.DataValueField = chebxGift.Tables[0].Columns["SubCategoryId"].ToString();
                    chkGiftSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindSnackcheckboxlist()
        {
            try
            {
                var chebxSnack = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(1005);
                if (chebxSnack.Tables[0].Rows.Count > 0)
                {
                    chkSanckSubCategorylist.DataSource = chebxSnack;
                    chkSanckSubCategorylist.DataTextField = chebxSnack.Tables[0].Columns["SubCategoryName"].ToString();
                    chkSanckSubCategorylist.DataValueField = chebxSnack.Tables[0].Columns["SubCategoryId"].ToString();
                    chkSanckSubCategorylist.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCampaign_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";

                    var CampaignID = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["CampaignID"] = CampaignID.ToString(CultureInfo.InvariantCulture);
                    var ds = OrderDL.Ins.SelectAllCampaign(CampaignID);
                    txtCampaignName.Text = ds.Tables[1].Rows[0]["CampaignName"].ToString();
                    txtCouponName.Text = ds.Tables[1].Rows[0]["CouponCode"].ToString();
                    txtDiscount.Text = ds.Tables[1].Rows[0]["Discount"].ToString();
                    txtStartDate.Text = ds.Tables[1].Rows[0]["StartDate"].ToString();
                    txtEndDate.Text = ds.Tables[1].Rows[0]["EndDate"].ToString();
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;



                }
                if (e.CommandName == "DeleteRow")
                {
                    lblMsg.Text = "";
                    var CampaignID = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["CampaignID"] = CampaignID.ToString(CultureInfo.InvariantCulture);
                    OrderDL.Ins.DeleteCampaignByCampaignID(CampaignID);
                    BindGvCampaign();
                    lblMsg.Text = "Campaign Deleted Successfully";
                    lblMsg.Visible = true;
                    btnUpdate.Visible = false;
                    btnAdd.Visible = true;
                }
                //if (e.CommandName == "ViewSubCategories")
                //{
                //    var categoryId = Convert.ToInt32(e.CommandArgument.ToString());
                //    Response.Redirect("ManageSubCategories.aspx?CategoryId=" + categoryId + "", false);
                //}
                if (e.CommandName == "ViewStatus")
                {
                    lblMsg.Text = "";
                    var CampaignID = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = OrderDL.Ins.SelectAllCampaign(0);
                    var dr = ds.Tables[0].Select("sno='" + CampaignID + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            OrderDL.Ins.UpdateCampaignStatusByCampaignid(CampaignID, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            OrderDL.Ins.UpdateCampaignStatusByCampaignid(CampaignID, status);
                        }
                    }
                }
                BindGvCampaign();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCampaign_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvCampaign.PageIndex = e.NewPageIndex;
                BindGvCampaign();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCampaign_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void LnkAllCake_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkCakeSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllCake.Visible = false;
            LnkNoCake.Visible = true;
        }

        protected void LnkNoCake_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkCakeSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoCake.Visible = false;
            LnkAllCake.Visible = true;
        }

        protected void LnkAllFlower_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkFlowerSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllFlower.Visible = false;
            LnkNoFlower.Visible = true;
        }

        protected void LnkNoFlower_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkFlowerSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoFlower.Visible = false;
            LnkAllFlower.Visible = true;
        }

        protected void LnkAllChocolate_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkChocolateSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllChocolate.Visible = false;
            LnkNoChocolate.Visible = true;
        }

        protected void LnkNoChocolate_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkChocolateSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoChocolate.Visible = false;
            LnkAllChocolate.Visible = true;
        }

        protected void LnkAllFruit_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkFruitSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllFruit.Visible = false;
            LnkNoFruit.Visible = true;
        }

        protected void LnkNoFruit_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkFruitSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoFruit.Visible = false;
            LnkAllFruit.Visible = true;
        }

        protected void LnkAllSweet_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkSweetSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllSweet.Visible = false;
            LnkNoSweet.Visible = true;
        }

        protected void LnkNoSweet_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkSweetSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoSweet.Visible = false;
            LnkAllSweet.Visible = true;
        }

        protected void LnkAllGift_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkGiftSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllGift.Visible = false;
            LnkNoGift.Visible = true;
        }

        protected void LnkNoGift_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkGiftSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoGift.Visible = false;
            LnkAllGift.Visible = true;
        }

        protected void LnkAllSnack_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkSanckSubCategorylist.Items)
            {
                li.Selected = true;
            }
            LnkAllSnack.Visible = false;
            LnkNoSnack.Visible = true;
        }

        protected void LnkNoSnack_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkSanckSubCategorylist.Items)
            {
                li.Selected = false;
            }
            LnkNoSnack.Visible = false;
            LnkAllSnack.Visible = true;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageCampaign.aspx");
            try
            {
                txtCampaignName.Text = String.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindGvCampaign()
        {
            try
            {
                var dsCampaign = OrderDL.Ins.SelectAllCampaign(0);
                if (dsCampaign.Tables[0].Rows.Count > 0)
                {
                    gvCampaign.DataSource = dsCampaign;
                    gvCampaign.DataBind();
                }
                else
                {
                    dsCampaign.Tables[0].Rows.Add(dsCampaign.Tables[0].NewRow());
                    gvCampaign.Rows[0].Cells[0].Text = "No Campaign Found";
                    gvCampaign.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BinddlCategoryList()
        {
            try
            {
                var list1 = new ListItem("Select Category", "0");
                var list2 = new ListItem("Cake", "1");
                var list3 = new ListItem("Flower", "2");
                var list4 = new ListItem("Chocolate", "3");
                var list5 = new ListItem("Snack", "4");
                var list6 = new ListItem("Fruit", "5");
                var list7 = new ListItem("Gift", "6");
                var list8 = new ListItem("Sweet", "7");
                ddlCategory.Items.Add(list1);
                ddlCategory.Items.Add(list2);
                ddlCategory.Items.Add(list3);
                ddlCategory.Items.Add(list4);
                ddlCategory.Items.Add(list5);
                ddlCategory.Items.Add(list6);
                ddlCategory.Items.Add(list7);
                ddlCategory.Items.Add(list8);

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ChkCake_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlCategory.SelectedItem.Text == "Cake")
                {
                    divCake.Visible = true;
                    BindCakecheckboxlist();
                    divCake.Focus();
                }
                else if (ddlCategory.SelectedItem.Text == "Flower")
                {
                    divFlower.Visible = true;
                    BindFlowercheckboxlist();
                    divFlower.Focus();
                }
                else if (ddlCategory.SelectedItem.Text == "Chocolate")
                {
                    divChocolate.Visible = true;
                    BindChocolatecheckboxlist();
                    divChocolate.Focus();
                }
                else if (ddlCategory.SelectedItem.Text == "Snack")
                {
                    divSnack.Visible = true;
                    BindSnackcheckboxlist();
                    focusSnack.Focus();
                }
                else if (ddlCategory.SelectedItem.Text == "Fruit")
                {
                    divFruit.Visible = true;
                    BindFruitcheckboxlist();
                    divFruit.Focus();
                }
                else if (ddlCategory.SelectedItem.Text == "Gift")
                {
                    divGift.Visible = true;
                    BindGiftcheckboxlist();
                    divGift.Focus();
                }
                else if (ddlCategory.SelectedItem.Text == "Sweet")
                {
                    divSweet.Visible = true;
                    BindSweetcheckboxlist();
                    divSweet.Focus();
                }
                else
                {


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {

                string SubCategoryIDList = "";
                foreach (ListItem li in chkCakeSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkFlowerSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkChocolateSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkFruitSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkSweetSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkGiftSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkSanckSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                if (ddlCategory.SelectedItem.Text != "Select Category" && SubCategoryIDList != string.Empty)
                {

                    OrderDL.Ins.SaveCampaign(txtCampaignName.Text, txtCouponName.Text, Convert.ToInt32(txtDiscount.Text), Convert.ToDecimal(1), txtStartDate.Text, txtEndDate.Text, SubCategoryIDList);
                    lblMsg.Visible = true;
                    lblMsg.Text = "New Campaign Created Successfully";
                    txtCampaignName.Text = string.Empty;
                    txtDiscount.Text = string.Empty;
                    txtCouponName.Text = string.Empty;
                    chkCakeSubCategorylist.Visible = false;
                    chkChocolateSubCategorylist.Visible = false;
                    chkFlowerSubCategorylist.Visible = false;
                    chkFruitSubCategorylist.Visible = false;
                    chkGiftSubCategorylist.Visible = false;
                    chkSanckSubCategorylist.Visible = false;
                    chkSweetSubCategorylist.Visible = false;
                    divCake.Visible = false;
                    BindGvCampaign();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "txtval", "<script language='javascript' type='text/javascript' >alert('Please Select Subcategory');</script>", false);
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
                string SubCategoryIDList = "";
                foreach (ListItem li in chkCakeSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkFlowerSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkChocolateSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkFruitSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkSweetSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkGiftSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                foreach (ListItem li in chkSanckSubCategorylist.Items)
                {
                    if (li.Selected)
                    {
                        SubCategoryIDList += li.Value + ",";
                    }
                }
                if (ddlCategory.SelectedItem.Text != "Select Category" && SubCategoryIDList != string.Empty)
                {
                    OrderDL.Ins.UpdateCampaignbyCampaignID(Convert.ToInt32(ViewState["CampaignID"]), txtCampaignName.Text, txtCouponName.Text, Convert.ToInt32(Convert.ToDecimal(txtDiscount.Text)), Convert.ToDecimal(1), txtStartDate.Text, txtEndDate.Text, SubCategoryIDList);
                    lblMsg.Visible = true;
                    lblMsg.Text = "Campaign Updated Successfully";
                    BindGvCampaign();
                    txtCampaignName.Text = "";
                    txtCouponName.Text = "";
                    txtDiscount.Text = "";
                    txtEndDate.Text = "";
                    txtStartDate.Text = "";
                    //ddlCategory.SelectedItem.Text = "Select Category";
                    ddlCategory.SelectedIndex = -1;
                    chkCakeSubCategorylist.ClearSelection();
                    chkFlowerSubCategorylist.ClearSelection();
                    chkChocolateSubCategorylist.ClearSelection();
                    chkFruitSubCategorylist.ClearSelection();
                    chkSweetSubCategorylist.ClearSelection();
                    chkGiftSubCategorylist.ClearSelection();
                    chkSanckSubCategorylist.ClearSelection();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "txtval", "<script language='javascript' type='text/javascript' >alert('Please Select Subcategory');</script>", false);
                }
            }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
   
        }
    }
}