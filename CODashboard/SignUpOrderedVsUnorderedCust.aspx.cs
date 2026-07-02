using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class SignUpOrderedVsUnorderedCust : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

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

                BindSignupdetails();
                
            }
        }

        private void BindSignupdetails()
        {
            try
            { 
                var dsSignedUp = ProjectDL.DeliveryPersonDl.Ins.GetDetailsforsignup(txtStartDate.Text, txtEndDate.Text);
                if(dsSignedUp.Tables[0].Rows.Count>0)
                {
                    GVSignupDetails.DataSource = dsSignedUp;
                    GVSignupDetails.DataBind();
                    lblTotalOrders.Text = dsSignedUp.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    lblTotalOrders.Text = dsSignedUp.Tables[0].Rows.Count.ToString();
                    lblMsg.Text = "No results found for selected date";
                
                }
            }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            BindSignupdetails();
        }
       
        //private void BindCustdetails()
        //{
        //    try
        //    {
        //        var dsCustdetails=ProjectDL.DeliveryPersonDl.Ins.GetDetailsforsignup
        //    }
        //    catch(Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }
        //}
    }
}