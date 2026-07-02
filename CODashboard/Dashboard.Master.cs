using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.Configuration;

namespace CODashboard
{
    public partial class Dashboard : System.Web.UI.MasterPage
    {
        private readonly object LiManageFlavourContent;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                txtsearch.Attributes.Add("onkeydown", "javascript:if((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)){document.getElementById('" + btnSearch.ClientID + "').click();return false;}else return true;");

                if (!IsPostBack)
                {
                    GetallAssociates();
                    if (Session["UserName"] != null)
                    {
                        logout.Style.Add("display", "inherit");
                        divcountryoven.Style.Add("display", "none");
                        middlesection.Style.Add("display", "inherit");
                        homestrip.Style.Add("display", "inherit");
                        HeadLoginName.Text = Session["AdminName"].ToString();
                        if (Session["StartDate1"] != null && Session["EndDate1"] != null)
                        {
                            txtStartDate.Text = Session["StartDate1"].ToString();
                            txtEndDate.Text = Session["EndDate1"].ToString();
                        }
                        else
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                        }

                        if (Session["SearchValue"] != null && Session["SearchText"] != null)
                        {
                            ddlsearch.SelectedIndex = Convert.ToInt32(Session["SearchValue"]);
                            txtsearch.Text = Session["SearchText"].ToString();
                        }
                        else
                        {
                            ddlsearch.SelectedIndex = 0;
                            txtsearch.Text = string.Empty;
                        }

                    }

                    else
                    {
                        logout.Style.Add("display", "none");
                        middlesection.Style.Add("display", "none");
                        homestrip.Style.Add("display", "none");
                        txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                        txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");

                    }

                }

                if (ddlcities.SelectedIndex == 0)
                {
                    Session["DropdownCity"] = "No Associate";
                }


                if (Session["PermissionString"] != null && Session["PermissionString"].ToString().Length > 0)
                {
                    if (Session["PermissionString"].ToString().Length >= 1 &&
                        Session["PermissionString"].ToString().Substring(1 - 1, 1) == "1")
                    {
                        LiMainDashboard.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 2 &&
                        Session["PermissionString"].ToString().Substring(2 - 1, 1) == "1")
                    {
                        LiManagement.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 3 &&
                        Session["PermissionString"].ToString().Substring(3 - 1, 1) == "1")
                    {
                        LiNextDayDelivery.Visible = true;
                        LiCurrentDayDelivery.Visible = true;
                        LiDelivered.Visible = true;
                        LiReadyforDelivery.Visible = true;
                        LiPriviousDayDelivery.Visible = true;
                    }

                    //if (Session["PermissionString"].ToString().Length >= 4 &&
                    //    Session["PermissionString"].ToString().Substring(4 - 1, 1) == "1")
                    //{
                    //    LiIssusAndReturn.Visible = true;
                    //}

                    if (Session["PermissionString"].ToString().Length >= 5 &&
                        Session["PermissionString"].ToString().Substring(5 - 1, 1) == "1")
                    {
                        LiAnalytics.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 6 &&
                        Session["PermissionString"].ToString().Substring(6 - 1, 1) == "1")
                    {
                        LiFinance.Visible = true;
                        //LiManageCorporate.Visible = true;
                        LiManageCOWalletAccount.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 7 &&
                        Session["PermissionString"].ToString().Substring(7 - 1, 1) == "1")
                    {
                        LiAssociateFinance.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 8 &&
                        Session["PermissionString"].ToString().Substring(8 - 1, 1) == "1")
                    {
                        LiProcurement.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 9 &&
                        Session["PermissionString"].ToString().Substring(9 - 1, 1) == "1")
                    {
                        LiCODTracking.Visible = true;
                        LiReports.Visible = true;
                        Licategorywisesales.Visible = true;
                        LiDaywiseOrderFlow.Visible = true;
                        LiNewVsOldOrders.Visible = true;
                        LiOccasionWiseOrdersBreakUp.Visible = true;
                        LiHomeProductsSalesPerformance.Visible = true;
                        LiSKUWiseAnalytics.Visible = true;
                        LiCategoryGrowth.Visible = true;
                        LiLocationWiseOrderBreakUp.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 10 &&
                        Session["PermissionString"].ToString().Substring(10 - 1, 1) == "1")
                    {
                        LiNewuser.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 11 &&
                        Session["PermissionString"].ToString().Substring(11 - 1, 1) == "1")
                    {
                        LiUserrole.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 12 &&
                        Session["PermissionString"].ToString().Substring(12 - 1, 1) == "1")
                    {
                        LiEmailTemplates.Visible = true;
                        LiManageTransactions.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 13 &&
                        Session["PermissionString"].ToString().Substring(13 - 1, 1) == "1")
                    {
                        LiRoleDefineDB.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 14 &&
                        Session["PermissionString"].ToString().Substring(14 - 1, 1) == "1")
                    {
                        LiMaintainusers.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 15 &&
                        Session["PermissionString"].ToString().Substring(15 - 1, 1) == "1")
                    {
                        LiManageCities.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 16 &&
                        Session["PermissionString"].ToString().Substring(16 - 1, 1) == "1")
                    {
                        Lireminder.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 17 &&
                        Session["PermissionString"].ToString().Substring(17 - 1, 1) == "1")
                    {
                        LiHomeBanner.Visible = true;
                        //LiSubcategoryImage.Visible = true;
                        LiHomePageProducts.Visible = true;
                        LiDeliveryTimingBlock.Visible = true;
                        
                        //LiUpdateXML.Visible = true;
                        //LiCampaignCoupons.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 18 &&
                        Session["PermissionString"].ToString().Substring(18 - 1, 1) == "1")
                    {
                        LiManageProducts.Visible = true;
                        LiManageAddonProduct.Visible = true;
                        LiAddAddonProducts.Visible = true;
                        LiManageProductPricebyCity.Visible = true;
                        LiReviewProducts.Visible = true;
                        LiManageStocks.Visible = true;
                        LiEmailRemainders.Visible = true;
                        LiProductAllotment.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 19 &&
                        Session["PermissionString"].ToString().Substring(19 - 1, 1) == "1")
                    {
                        LiManageCategories.Visible = true;
                        LiManagecategoryContent.Visible = true;
                        LiViewCategoryContent.Visible = true;
                        LiManageOccasions.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 20 &&
                        Session["PermissionString"].ToString().Substring(20 - 1, 1) == "1")
                    {
                        LiManageSubCategories.Visible = true;
                        LiManageSubCategoriesContent.Visible = true;
                        LiViewSubCategoriesContent.Visible = true;   
                        LiManageOccasionContent.Visible = true;
                        LiManageCityContent.Visible = true;
                        LiManageSpecialContent.Visible = true;
                        LiManageByFlavourContent.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 21 &&
                        Session["PermissionString"].ToString().Substring(21 - 1, 1) == "1")
                    {
                        LiSEOManageProducts.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 22 &&
                        Session["PermissionString"].ToString().Substring(22 - 1, 1) == "1")
                    {


                    }

                    if (Session["PermissionString"].ToString().Length >= 23 &&
                        Session["PermissionString"].ToString().Substring(23 - 1, 1) == "1")
                    {
                        LiAssociateMain.Visible = true;
                        LiAsociatesPhotoCake.Visible = true;
                        Licakesheet.Visible = true;
                        Liflowersheet.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 24 &&
                        Session["PermissionString"].ToString().Substring(24 - 1, 1) == "1")
                    {
                        LiManageCustomerCare.Visible = true;
                        LiPhotoCake.Visible = true;
                        LiSignupDetails.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 25 &&
                        Session["PermissionString"].ToString().Substring(25 - 1, 1) == "1")
                    {
                        LiVendorMain.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 26 &&
                        Session["PermissionString"].ToString().Substring(26 - 1, 1) == "1")
                    {
                        LiSearchProducts.Visible = true;
                        //LiViewAddress.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 27 &&
                        Session["PermissionString"].ToString().Substring(27 - 1, 1) == "1")
                    {
                        LiSearchAddOnProducts.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 28 &&
                        Session["PermissionString"].ToString().Substring(28 - 1, 1) == "1")
                    {
                        LiUnorderCustomers.Visible = true;
                        LiPaymentPagedrop.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 29 &&
                        Session["PermissionString"].ToString().Substring(29 - 1, 1) == "1")
                    {
                        LiAssociateContactUs.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 30 &&
                        Session["PermissionString"].ToString().Substring(30 - 1, 1) == "1")
                    {
                        //LiDeliveryRegistrationform.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 31 &&
                        Session["PermissionString"].ToString().Substring(31 - 1, 1) == "1")
                    {
                        LiAssignOrderidtoDeliveryPerson.Visible = true;
                        LiSearchAddOnProducts.Visible = true;

                    }

                    if (Session["PermissionString"].ToString().Length >= 32 &&
                        Session["PermissionString"].ToString().Substring(32 - 1, 1) == "1")
                    {
                        LiChangePassword.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 33 &&
                        Session["PermissionString"].ToString().Substring(33 - 1, 1) == "1")
                    {
                        LiAssociatePercentage.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 34 &&
                        Session["PermissionString"].ToString().Substring(34 - 1, 1) == "1")
                    {
                        LiVendorPercentage.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 35 &&
                        Session["PermissionString"].ToString().Substring(35 - 1, 1) == "1")
                    {
                        LiAssociateInvoice.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 36 &&
                        Session["PermissionString"].ToString().Substring(36 - 1, 1) == "1")
                    {
                        LiVendorInvoice.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 37 &&
                        Session["PermissionString"].ToString().Substring(37 - 1, 1) == "1")
                    {
                        LiSearchCustomer.Visible = true;
                    }

                    if (Session["PermissionString"].ToString().Length >= 38 &&
                        Session["PermissionString"].ToString().Substring(38 - 1, 1) == "1")
                    {
                        LiReviewsUpdate.Visible = true;
                    }
                    if (Session["PermissionString"].ToString().Length >= 39 &&
                        Session["PermissionString"].ToString().Substring(39 - 1, 1) == "1")
                    {
                        LiWalletRefund.Visible = true;
                        LiManageCampaign.Visible = true;
                        LiRefferalcandy.Visible = true;
                    }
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
                    ddlcities.DataSource = dsAssociate;
                    ddlcities.DataTextField = "AssociateName";
                    ddlcities.DataValueField = "AssociateName";
                    ddlcities.DataBind();
                    ddlcities.Items.Insert(0, "All Associates");

                    GetAssociate();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void LoginStatus_LoggedOut(object sender, EventArgs e)
        {
            Session.Abandon();
        }


        protected void btnSearch_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (ddlsearch.SelectedIndex == 0)
                {
                    Page.RegisterStartupScript("Searchby", "<script>alert('Please Select any Searchby option');</script>");
                }

                else if (ddlsearch.SelectedValue != "0" && txtsearch.Text != "")
                {
                    Session["SearchValue"] = Convert.ToInt32(ddlsearch.SelectedValue);
                    Session["SearchText"] = txtsearch.Text;
                    Response.Redirect("Searchbymenu.aspx", false);
                }
            }
            catch (Exception ex)
            {
                ErrorLogHelper.LogException(ex);
            }
        }

        protected void ddlcities_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcities.SelectedIndex != 0)
            {
                Session["DropdownCity"] = ddlcities.SelectedItem;
                Response.Redirect("Main.aspx", false);
            }
            else
            {
                Session["DropdownCity"] = "No Associate";
                Response.Redirect("Main.aspx", false);
            }
        }
        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {
            Session["StartDate1"] = txtStartDate.Text;
            Session["EndDate1"] = txtEndDate.Text;
            Response.Redirect("Main.aspx", false);
        }

        protected void GetAssociate()
        {
            try
            {
                if (Session["DropdownCity"] != null)
                {
                    ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));

                    if (Session["UserType"].ToString() == "Associate")
                    {
                        Session["DropdownCity"] = Session["Associate"];
                        ddlcities.Enabled = false;
                        lblsearch.Visible = ddlsearchby.Visible = txtdbsearch.Visible = searchimage.Visible = true;
                        liAdmin.Visible = liMisc.Visible = false;
                        if (Session["DropdownCity"].ToString() == "Hyderabad")
                        {
                            LiAssignOrderidtoDeliveryPerson.Visible = true;
                        }
                        else
                        {
                            LiAssignOrderidtoDeliveryPerson.Visible = false;
                        }
                    }

                    else if (Session["UserType"].ToString() == "Finance")
                    {
                        ddlcities.Enabled = false;
                        LiOrders.Visible = liAdmin.Visible = liMisc.Visible = liOthers.Visible = false;
                    }

                    else if (Session["UserType"].ToString() == "Vendor")
                    {
                        ddlcities.Enabled = lblsearch.Visible = ddlsearchby.Visible = txtdbsearch.Visible = searchimage.Visible = false;
                        LiOrders.Visible = liaccounts.Visible = liAdmin.Visible = liMisc.Visible = false;
                    }

                    else if (Session["UserType"].ToString() == "Admin User")
                    {
                        ddlcities.Enabled = lblsearch.Visible = ddlsearchby.Visible = txtdbsearch.Visible = searchimage.Visible = false;
                        LiOrders.Visible = liaccounts.Visible = false;
                    }

                    else if (Session["UserType"].ToString() == "BakeryWallet")
                    {
                        ddlcities.Enabled = lblsearch.Visible = ddlsearchby.Visible = txtdbsearch.Visible = searchimage.Visible = false;
                        LiOrders.Visible = liaccounts.Visible = false;
                    }
                    else if (Session["UserType"].ToString() == "SEO")
                    {
                        ddlcities.Enabled = lblsearch.Visible = ddlsearchby.Visible = txtdbsearch.Visible = searchimage.Visible = false;
                        LiOrders.Visible = liaccounts.Visible = liAdmin.Visible = liOthers.Visible = false;
                    }

                    else if (Session["UserType"].ToString() == "Delivery")
                    {
                        liAdmin.Visible = liMisc.Visible = false;
                    }

                    else if (Session["UserType"].ToString() == "Inventory")
                    {
                        liAdmin.Visible = liMisc.Visible = false;
                    }

                    else if (Session["UserType"].ToString() == "Partner")
                    {
                        liAdmin.Visible = liMisc.Visible = false;
                        LiAssociateMain.Visible = false;
                        LiAsociatesPhotoCake.Visible = false;
                        Licakesheet.Visible = false;
                        Liflowersheet.Visible = false;
                        
                    }

                    else if (Session["UserType"].ToString() == "Customercare")
                    {
                        liAdmin.Visible = liMisc.Visible = false;
                    }
                }
                else
                {
                    Session["DropdownCity"] = "No Associate";
                    ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx", false);
            }
        }
    }
}