using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class PreviousOrders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 1 &&
                        Session["PermissionString"].ToString().Substring(1 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            Session.Remove("SearchValue");
                            Session.Remove("SearchText");

                            HtmlGenericControl listart = (HtmlGenericControl)Master.FindControl("listartdate");
                            HtmlGenericControl liend = (HtmlGenericControl)Master.FindControl("lienddate");
                            HtmlGenericControl lisearch = (HtmlGenericControl)Master.FindControl("lisearchbutton");
                            HtmlGenericControl liselectdates = (HtmlGenericControl)Master.FindControl("liselectdates");
                            HtmlGenericControl liTo = (HtmlGenericControl)Master.FindControl("lito");
                            listart.Visible = true;
                            liend.Visible = true;
                            lisearch.Visible = true;
                            liselectdates.Visible = true;
                            liTo.Visible = true;

                            if (Session["UserType"].ToString() == "Associate")
                            {
                                Session["DropdownCity"] = Session["Associate"];
                            }

                            BindOrderDetails();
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

        private void BindOrderDetails()
        {
            try
            {
                string associate, startdate, enddate, sd, ed;

                if (Session["StartDate1"] != null && Session["EndDate1"] != null)
                {
                    startdate = Session["StartDate1"].ToString();
                    enddate = Session["EndDate1"].ToString();
                }
                else
                {
                    startdate = DateTime.Today.Date.ToString("MM/dd/yyyy");
                    enddate = DateTime.Today.Date.ToString("MM/dd/yyy");
                }

                if (Session["DropdownCity"].ToString() != "No Associate")
                {
                    associate = Session["DropdownCity"].ToString();
                }
                else
                {
                    associate = "0";
                }

                var dsCoOrders = DashboardDL.Ins.GetOrderStatusbyDates(startdate, enddate, associate);

                // Yesterday  Orders  Count
                var ds2ndadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-2).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-2).ToString("MM/dd/yyy"), associate);
                lbl2nddaycount.Text = ds2ndadvanceorders.Tables[0].Rows.Count.ToString();
                lbl2nd.Text = DateTime.Today.Date.AddDays(-1).ToString("dd/MM/yyyy");
                // day Before Yesterday Orders  Count
                var ds3rdadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-3).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-3).ToString("MM/dd/yyy"), associate);
                lbl3rddaycount.Text = ds3rdadvanceorders.Tables[0].Rows.Count.ToString();
                lbl3rd.Text = DateTime.Today.Date.AddDays(-2).ToString("dd/MM/yyyy");
                // 4rd day Orders  Count
                var ds4thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-4).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-4).ToString("MM/dd/yyy"), associate);
                lbl4thdaycount.Text = ds4thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl4th.Text = DateTime.Today.Date.AddDays(-3).ToString("dd/MM/yyyy");
                // 5th day Orders  Count
                var ds5thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-5).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-5).ToString("MM/dd/yyy"), associate);
                lbl5thdaycount.Text = ds5thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl5th.Text = DateTime.Today.Date.AddDays(-4).ToString("dd/MM/yyyy");
                // 6th day Orders  Count
                var ds6thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-6).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-6).ToString("MM/dd/yyy"), associate);
                lbl6thdaycount.Text = ds6thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl6th.Text = DateTime.Today.Date.AddDays(-5).ToString("dd/MM/yyyy");
                // 7th day Orders  Count
                var ds7thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-7).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-7).ToString("MM/dd/yyy"), associate);
                lbl7thdaycount.Text = ds7thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl7th.Text = DateTime.Today.Date.AddDays(-6).ToString("dd/MM/yyyy");
                // 8th day Orders  Count
                var ds8thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-8).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-8).ToString("MM/dd/yyy"), associate);
                lbl8thdaycount.Text = ds8thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl8th.Text = DateTime.Today.Date.AddDays(-7).ToString("dd/MM/yyyy");
                // 9th day Orders  Count
                var ds9thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-9).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-9).ToString("MM/dd/yyy"), associate);
                lbl9thdaycount.Text = ds9thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl9th.Text = DateTime.Today.Date.AddDays(-8).ToString("dd/MM/yyyy");
                // 10th day Orders  Count
                var ds10thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-10).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-10).ToString("MM/dd/yyy"), associate);
                lbl10thdaycount.Text = ds10thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl10th.Text = DateTime.Today.Date.AddDays(-9).ToString("dd/MM/yyyy");
                // 11th day Orders  Count
                var ds11thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-11).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-11).ToString("MM/dd/yyy"), associate);
                lbl11thdaycount.Text = ds11thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl11th.Text = DateTime.Today.Date.AddDays(-10).ToString("dd/MM/yyyy");
                // 12th day Orders  Count
                var ds12thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-12).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-12).ToString("MM/dd/yyy"), associate);
                lbl12thdaycount.Text = ds12thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl12th.Text = DateTime.Today.Date.AddDays(-11).ToString("dd/MM/yyyy");
                // 13th day Orders  Count
                var ds13thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-13).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-13).ToString("MM/dd/yyy"), associate);
                lbl13thdaycount.Text = ds13thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl13th.Text = DateTime.Today.Date.AddDays(-12).ToString("dd/MM/yyyy");
                // 14th day Orders  Count
                var ds14thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-14).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-14).ToString("MM/dd/yyy"), associate);
                lbl14thdaycount.Text = ds14thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl14th.Text = DateTime.Today.Date.AddDays(-13).ToString("dd/MM/yyyy");
                // 15th day Orders  Count
                var ds15thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-15).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-15).ToString("MM/dd/yyy"), associate);
                lbl15thdaycount.Text = ds15thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl15th.Text = DateTime.Today.Date.AddDays(-14).ToString("dd/MM/yyyy");
                // 16th day Orders  Count
                var ds16thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-16).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-16).ToString("MM/dd/yyy"), associate);
                lbl16thdaycount.Text = ds16thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl16th.Text = DateTime.Today.Date.AddDays(-15).ToString("dd/MM/yyyy");
                // 17th day Orders  Count
                var ds17thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-17).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-17).ToString("MM/dd/yyy"), associate);
                lbl17thdaycount.Text = ds17thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl17th.Text = DateTime.Today.Date.AddDays(-16).ToString("dd/MM/yyyy");
                //18th day Orders  Count
                var ds18thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-18).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-18).ToString("MM/dd/yyy"), associate);
                lbl18thdaycount.Text = ds18thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl18th.Text = DateTime.Today.Date.AddDays(-17).ToString("dd/MM/yyyy");
                //19th day Orders  Count
                var ds19thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-19).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-19).ToString("MM/dd/yyy"), associate);
                lbl19thdaycount.Text = ds19thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl19th.Text = DateTime.Today.Date.AddDays(-18).ToString("dd/MM/yyyy");
                //20th day Orders  Count
                var ds20thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-20).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-20).ToString("MM/dd/yyy"), associate);
                lbl20thdaycount.Text = ds20thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl20th.Text = DateTime.Today.Date.AddDays(-19).ToString("dd/MM/yyyy");
                //21th day Orders  Count
                var ds21thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-21).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-21).ToString("MM/dd/yyy"), associate);
                lbl21thdaycount.Text = ds21thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl21th.Text = DateTime.Today.Date.AddDays(-20).ToString("dd/MM/yyyy");
                //22th day Orders  Count
                var ds22thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-22).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-22).ToString("MM/dd/yyy"), associate);
                lbl22thdaycount.Text = ds22thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl22th.Text = DateTime.Today.Date.AddDays(-21).ToString("dd/MM/yyyy");
                //23th day Orders  Count
                var ds23thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-23).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-23).ToString("MM/dd/yyy"), associate);
                lbl23thdaycount.Text = ds23thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl23th.Text = DateTime.Today.Date.AddDays(-22).ToString("dd/MM/yyyy");
                //24th day Orders  Count
                var ds24thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-24).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-24).ToString("MM/dd/yyy"), associate);
                lbl24thdaycount.Text = ds24thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl24th.Text = DateTime.Today.Date.AddDays(-23).ToString("dd/MM/yyyy");
                //25th day Orders  Count
                var ds25thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-25).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-25).ToString("MM/dd/yyy"), associate);
                lbl25thdaycount.Text = ds25thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl25th.Text = DateTime.Today.Date.AddDays(-24).ToString("dd/MM/yyyy");
                //26th day Orders  Count
                var ds26thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-26).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-26).ToString("MM/dd/yyy"), associate);
                lbl26thdaycount.Text = ds26thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl26th.Text = DateTime.Today.Date.AddDays(-25).ToString("dd/MM/yyyy");
                //27th day Orders  Count
                var ds27thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-27).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-27).ToString("MM/dd/yyy"), associate);
                lbl27thdaycount.Text = ds27thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl27th.Text = DateTime.Today.Date.AddDays(-26).ToString("dd/MM/yyyy");
                //28th day Orders  Count
                var ds28thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-28).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-28).ToString("MM/dd/yyy"), associate);
                lbl28thdaycount.Text = ds28thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl28th.Text = DateTime.Today.Date.AddDays(-27).ToString("dd/MM/yyyy");
                //29th day Orders  Count
                var ds29thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-29).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-29).ToString("MM/dd/yyy"), associate);
                lbl29thdaycount.Text = ds29thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl29th.Text = DateTime.Today.Date.AddDays(-28).ToString("dd/MM/yyyy");
                //30th day Orders  Count
                var ds30thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-30).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-30).ToString("MM/dd/yyy"), associate);
                lbl30thdaycount.Text = ds30thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl30th.Text = DateTime.Today.Date.AddDays(-29).ToString("dd/MM/yyyy");
                //31th day Orders  Count
                var ds31thadvanceorders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.AddDays(-31).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-31).ToString("MM/dd/yyy"), associate);
                lbl31thdaycount.Text = ds31thadvanceorders.Tables[0].Rows.Count.ToString();
                lbl31th.Text = DateTime.Today.Date.AddDays(-30).ToString("dd/MM/yyyy");

                // Avg Daily Orders per month
                sd = DateTime.Today.Date.ToString("MM/dd/yyyy");
                ed = DateTime.Today.Date.ToString("MM/dd/yyy");

                int total = Convert.ToInt32(lbl2nddaycount.Text) + Convert.ToInt32(lbl3rddaycount.Text) + Convert.ToInt32(lbl4thdaycount.Text)
                    + Convert.ToInt32(lbl5thdaycount.Text) + Convert.ToInt32(lbl6thdaycount.Text) + Convert.ToInt32(lbl7thdaycount.Text)
                    + Convert.ToInt32(lbl8thdaycount.Text) + Convert.ToInt32(lbl9thdaycount.Text) + Convert.ToInt32(lbl10thdaycount.Text)
                    + Convert.ToInt32(lbl11thdaycount.Text) + Convert.ToInt32(lbl12thdaycount.Text) + Convert.ToInt32(lbl13thdaycount.Text)
                    + Convert.ToInt32(lbl14thdaycount.Text) + Convert.ToInt32(lbl15thdaycount.Text) + Convert.ToInt32(lbl16thdaycount.Text)
                    + Convert.ToInt32(lbl17thdaycount.Text) + Convert.ToInt32(lbl18thdaycount.Text) + Convert.ToInt32(lbl19thdaycount.Text)
                    + Convert.ToInt32(lbl20thdaycount.Text) + Convert.ToInt32(lbl21thdaycount.Text) + Convert.ToInt32(lbl22thdaycount.Text)
                    + Convert.ToInt32(lbl23thdaycount.Text) + Convert.ToInt32(lbl24thdaycount.Text) + Convert.ToInt32(lbl25thdaycount.Text)
                    + Convert.ToInt32(lbl26thdaycount.Text) + Convert.ToInt32(lbl27thdaycount.Text) + Convert.ToInt32(lbl28thdaycount.Text)
                    + Convert.ToInt32(lbl29thdaycount.Text) + Convert.ToInt32(lbl30thdaycount.Text) + Convert.ToInt32(lbl31thdaycount.Text);

                lblTotalOrder.Text = Convert.ToString(total);
                var dsAvgDailyOrder = DashboardDL.Ins.GetAvgOrdersPerMonth(sd, ed, associate);

                if (associate == "0" || associate == "Hyderabad")
                {
                    txtAvgCount.Visible = true;
                    txttotalCount.Visible = false;
                    int CoAvgDailyOrder = Convert.ToInt32(dsAvgDailyOrder.Tables[0].Rows[0]["avgorderpermonth"].ToString());
                    lblAvgCount.Text = Convert.ToString(CoAvgDailyOrder);
                }
                else
                {
                    txtAvgCount.Visible = false;
                    txttotalCount.Visible = true;
                    int CoAvgDailyOrder = Convert.ToInt32(dsAvgDailyOrder.Tables[1].Rows[0]["totalorderpermonth"].ToString());
                    lblAvgCount.Text = Convert.ToString(CoAvgDailyOrder);
                }
                var dslast30daysrevenue = DashboardDL.Ins.GetOrderStatusbyDates(DateTime.Today.Date.AddDays(-31).ToString("MM/dd/yyyy"), DateTime.Today.Date.AddDays(-1).ToString("MM/dd/yyyy"), associate);
                if (Convert.ToInt32(Session["UserTypeId"]) != 103 && Convert.ToInt32(Session["UserTypeId"]) != 102)
                {
                    // Revenue Count
                    if (dslast30daysrevenue.Tables[3].Rows[0]["Totalamount"].ToString() == "")
                    {
                        dslast30daysrevenue.Tables[3].Rows[0]["Totalamount"] = 0;
                    }

                    txtRevenue.Visible = true;
                    txtUnordered.Visible = false;
                    rupeesymbol.Visible = true;

                    decimal CoRevenue = Convert.ToDecimal(dslast30daysrevenue.Tables[3].Rows[0]["Totalamount"].ToString());
                    decimal amount = CoRevenue;

                    lblRevenue.Text = Convert.ToString(Convert.ToInt32(amount));
                }
                else
                {
                    // Unordered Customers Count
                    idunorder.Attributes.Add("href", "UnorderCustomers.aspx");

                    txtRevenue.Visible = false;
                    txtUnordered.Visible = true;
                    rupeesymbol.Visible = false;

                    var dsOrders = OrderDL.Ins.GetUnOrderCustomers();
                    lblRevenue.Text = dsOrders.Tables[0].Rows.Count.ToString();
                }


            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }



        protected void btnHidden_OnClick(object sender, EventArgs e)
        {
            if (divid.Value == "MainContent_div2")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl2nd.Text);
            }
            if (divid.Value == "MainContent_div3")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl3rd.Text);
            }
            if (divid.Value == "MainContent_div4")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl4th.Text);
            }
            if (divid.Value == "MainContent_div5")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl5th.Text);
            }
            if (divid.Value == "MainContent_div6")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl6th.Text);
            }
            if (divid.Value == "MainContent_div7")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl7th.Text);
            }
            if (divid.Value == "MainContent_div8")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl8th.Text);
            }
            if (divid.Value == "MainContent_div9")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl9th.Text);
            }
            if (divid.Value == "MainContent_div10")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl10th.Text);
            }
            if (divid.Value == "MainContent_div11")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl11th.Text);
            }
            if (divid.Value == "MainContent_div12")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl12th.Text);
            }
            if (divid.Value == "MainContent_div13")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl13th.Text);
            }
            if (divid.Value == "MainContent_div14")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl14th.Text);
            }
            if (divid.Value == "MainContent_div15")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl15th.Text);
            }
            if (divid.Value == "MainContent_div16")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl16th.Text);
            }
            if (divid.Value == "MainContent_div17")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl17th.Text);
            }
            if (divid.Value == "MainContent_div18")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl18th.Text);
            }
            if (divid.Value == "MainContent_div19")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl19th.Text);
            }
            if (divid.Value == "MainContent_div20")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl20th.Text);
            }
            if (divid.Value == "MainContent_div21")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl21th.Text);
            }
            if (divid.Value == "MainContent_div22")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl22th.Text);
            }
            if (divid.Value == "MainContent_div23")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl23th.Text);
            }
            if (divid.Value == "MainContent_div24")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl24th.Text);
            }
            if (divid.Value == "MainContent_div25")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl25th.Text);
            }
            if (divid.Value == "MainContent_div26")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl26th.Text);
            }
            if (divid.Value == "MainContent_div27")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl27th.Text);
            }
            if (divid.Value == "MainContent_div28")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl28th.Text);
            }
            if (divid.Value == "MainContent_div29")
            {
                Response.Redirect("/advanceorderdelivery.aspx?date=" + lbl29th.Text);
            }
            if (divid.Value == "MainContent_div30")
            {
                Response.Redirect("advanceorderdelivery.aspx?date=" + lbl30th.Text);
            }
            if (divid.Value == "MainContent_div31")
            {
                Response.Redirect("advanceorderdelivery.aspx?date=" + lbl31th.Text);
            }
            if (divid.Value == "MainContent_div31")
            {
                Response.Redirect("advanceorderdelivery.aspx?date=" + lbl31th.Text);
            }
        }
    }
}