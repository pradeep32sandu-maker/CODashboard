using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;


namespace CODashboard
{
    public partial class Main : System.Web.UI.Page
    {
        public class CountryCounts
        {
            public string Country { get; set; }
            public int Total { get; set; }
        }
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

                // Orders Received Count
                //int CoOrdersRecv = Convert.ToInt32(dsCoOrders.Tables[0].Rows[0]["OrdersReceived"].ToString());
                //lblReceivedCount.Text = Convert.ToString(CoOrdersRecv);
                if (associate == "0")
                {
                    if (dsCoOrders.Tables[0].Rows.Count > 0)
                    {
                        Gvnoofodrec.DataSource = dsCoOrders.Tables[0];
                        Gvnoofodrec.DataBind();
                        int SumOfNewCust = 0;
                        int SumOfOldCust = 0;
                        if (dsCoOrders.Tables[0].Compute("SUM(NewCust)", string.Empty).ToString() != "")
                        {
                            SumOfNewCust = Convert.ToInt32(dsCoOrders.Tables[0].Compute("SUM(NewCust)", string.Empty));
                        }
                        if (dsCoOrders.Tables[0].Compute("SUM(OldCust)", string.Empty).ToString() != "")
                        {
                            SumOfOldCust = Convert.ToInt32(dsCoOrders.Tables[0].Compute("SUM(OldCust)", string.Empty));
                        }
                        int TotalCount = SumOfNewCust + SumOfOldCust;
                        lblReceivedCount.Text = TotalCount.ToString();
                        NoReceivedCount.Visible = false;
                        OrderReceivedCount.Visible = true;
                        // Ip Based Region Count
                        string lCustomerIp = string.Empty;
                        string VisitorCountry = string.Empty;
                        int India = 0, USA = 0, UK = 0, Canada = 0, Australia = 0, UAE = 0,Newzeland=0, Singapore=0, MEXICO = 0, Others = 0;
                        foreach (DataRow dr in dsCoOrders.Tables[11].Rows)
                        {

                            if (dr["IpCountry"].ToString() == "IN")
                            {
                                India++;
                            }
                            else if (dr["IpCountry"].ToString() == "US")
                            {
                                USA++;
                            }
                            else if (dr["IpCountry"].ToString() == "GB")
                            {
                                UK++;
                            }
                            else if (dr["IpCountry"].ToString() == "CA")
                            {
                                Canada++;
                            }
                            else if (dr["IpCountry"].ToString() == "AU")
                            {
                                Australia++;
                            }
                            else if (dr["IpCountry"].ToString() == "AE")
                            {
                                UAE++;
                            }
                            else if (dr["IpCountry"].ToString() == "MX")
                            {
                                MEXICO++;
                            }
                            else if (dr["IpCountry"].ToString() == "NZ")
                            {
                                Newzeland++;
                            }
                            else if (dr["IpCountry"].ToString() == "SG")
                            {
                                Singapore++;
                            }
                            else if (dr["IpCountry"].ToString() == "Others")
                            {
                                Others++;
                            }

                            else
                            {
                                Others++;
                            }
                        }

                        List<CountryCounts> lstCountryCounts = new List<CountryCounts>();
                        if (India > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "India", Total = India });
                        }
                        if (USA > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "USA", Total = USA });
                        }
                        if (Australia > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "Australia", Total = Australia });
                        }
                        if (UK > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "UK", Total = UK });
                        }
                        if (Canada > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "Canada", Total = Canada });
                        }
                        if (UAE > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "UAE", Total = UAE });
                        }
                        if (Newzeland > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "Newzeland", Total = Newzeland });
                        }
                        if (MEXICO > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "MEXICO", Total = MEXICO });
                        }
                        if (Singapore > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "Singapore", Total = Singapore });
                        }
                        if (Others > 0)
                        {
                            lstCountryCounts.Add(new CountryCounts { Country = "Others", Total = Others });
                        }
                        GvRegions.DataSource = lstCountryCounts;
                        GvRegions.DataBind();


                    }
                    else
                    {
                        NoReceivedCount.Visible = true;
                        OrderReceivedCount.Visible = false;


                    }
                }
                else
                {
                    int CoOrdersRecv = Convert.ToInt32(dsCoOrders.Tables[0].Rows[0]["OrdersReceived"].ToString());
                    lblReceivedCount.Text = Convert.ToString(CoOrdersRecv);

                }


                // Orders Delivered Count
                int CoOrdersDelv = Convert.ToInt32(dsCoOrders.Tables[1].Rows[0]["OrdersDelivered"].ToString());
                lblDeliveredCount.Text = Convert.ToString(CoOrdersDelv);


                // Ready for Delivery Count
                int CoOrdersReadyforDeliveryCount = Convert.ToInt32(dsCoOrders.Tables[2].Rows[0]["ReadyforDelivery"].ToString());
                lblReadyforDeliveryCount.Text = Convert.ToString(CoOrdersReadyforDeliveryCount);


                if (Convert.ToInt32(Session["UserTypeId"]) != 103 && Convert.ToInt32(Session["UserTypeId"]) != 102)
                {
                    // Revenue Count
                    if (dsCoOrders.Tables[3].Rows[0]["Totalamount"].ToString() == "")
                    {
                        dsCoOrders.Tables[3].Rows[0]["Totalamount"] = 0;
                    }

                    txtRevenue.Visible = true;
                    txtUnordered.Visible = false;
                    rupeesymbol.Visible = true;

                    decimal CoRevenue = Convert.ToDecimal(dsCoOrders.Tables[3].Rows[0]["Totalamount"].ToString());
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

                // Issues Count
                int CoIssues = Convert.ToInt32(dsCoOrders.Tables[4].Rows[0]["Issues"].ToString());
                lblIssues.Text = Convert.ToString(CoIssues);


                // Midnight Orders Count
                int CoMidnightOrder = Convert.ToInt32(dsCoOrders.Tables[6].Rows[0]["MidnightOrders"].ToString());
                lblMidnightDeliveryCount.Text = Convert.ToString(CoMidnightOrder);

                // Instant Orders Count
                int CoInstantOrder = Convert.ToInt32(dsCoOrders.Tables[8].Rows[0]["instantOrders"].ToString());
                lblInstantDeliveryCount.Text = Convert.ToString(CoInstantOrder);

                // Timing Delivery Orders Count
                if (dsCoOrders.Tables[9].Rows.Count > 0)
                {
                    gvTimingDeliveryOrders.DataSource = dsCoOrders.Tables[9];
                    gvTimingDeliveryOrders.DataBind();
                    int sum = 0;
                    foreach (DataRow dr in dsCoOrders.Tables[9].Rows)
                    {
                        sum += Convert.ToInt32(dr["Orders"]);
                    }
                    lblTimingDeliveryCount.Text = sum.ToString();
                    NoTimingOrders.Visible = false;
                    TimingOrders.Visible = true;
                    lblTimingDeliveryCount.Visible = true;
                }
                else
                {
                    NoTimingOrders.Visible = true;
                    TimingOrders.Visible = false;
                }
                //Last Delivery count

                int LastMinOrder = Convert.ToInt32(dsCoOrders.Tables[10].Rows[0]["LastMinOrders"].ToString());
                lblLastMinDeliveryCount.Text = Convert.ToString(LastMinOrder);



                // Next Day Delivery Count
                var dsNextDayOrders = DashboardDL.Ins.GetNextDayOrdersbyDates(DateTime.Today.Date.ToString("MM/dd/yyyy"), DateTime.Today.Date.ToString("MM/dd/yyy"), associate);
                lblNxtDayDeliveryCount.Text = dsNextDayOrders.Tables[0].Rows.Count.ToString();


                // Avg Daily Orders per month

                sd = DateTime.Today.Date.ToString("MM/dd/yyyy");
                ed = DateTime.Today.Date.ToString("MM/dd/yyy");
                var dsAvgDailyOrder = DashboardDL.Ins.GetAvgOrdersPerMonth(sd, ed, associate);

                if (associate == "0" || associate == "Hyderabad" || associate == "Madhapur-Bakery" || associate == "Kukatpally-Bakery")
                {
                    txtAvgCount.Visible = true;
                    txttotalCount.Visible = false;
                    int CoAvgDailyOrder = Convert.ToInt32(dsAvgDailyOrder.Tables[0].Rows[0]["avgorderpermonth"].ToString());
                    lblAvgCount.Text = Convert.ToString(CoAvgDailyOrder);
                    if (associate == "Hyderabad" || associate == "Madhapur-Bakery" || associate == "Kukatpally-Bakery")
                    {
                        int CoCODOrder = Convert.ToInt32(dsAvgDailyOrder.Tables[2].Rows[0]["CashOnDelivery"].ToString());
                        lblAssociatesCODCount.Text = Convert.ToString(CoCODOrder);
                    }
                }
                else
                {
                    txtAvgCount.Visible = false;
                    txttotalCount.Visible = true;
                    int CoAvgDailyOrder = Convert.ToInt32(dsAvgDailyOrder.Tables[1].Rows[0]["totalorderpermonth"].ToString());
                    lblAvgCount.Text = Convert.ToString(CoAvgDailyOrder);
                }


                // Dispatched Orders Count
                int CoDispatchedOrder = Convert.ToInt32(dsCoOrders.Tables[7].Rows[0]["OrdersDispatched"].ToString());
                lblDispatchedCount.Text = Convert.ToString(CoDispatchedOrder);

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}