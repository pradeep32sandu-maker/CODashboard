using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;


namespace CODashboard
{
    public partial class ManageReferralCandy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtCustomerEmail.Text!= string.Empty && txtRefferedCustomerEmail.Text!= string.Empty && txtAmount.Text!= string.Empty &&  txtOrderId.Text!= string.Empty)
                {
                    DataSet ds=ReferralCandyDL.Ins.GetRefferalCandy(txtCustomerEmail.Text, txtRefferedCustomerEmail.Text, txtOrderId.Text);
                    if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0 && ds.Tables[2].Rows.Count > 0)
                    {
                        if(ds.Tables[3].Rows.Count <= 0)
                        {
                            ReferralCandyDL.Ins.SaveRefferalCandy(txtCustomerEmail.Text, txtRefferedCustomerEmail.Text, Convert.ToInt32(txtAmount.Text), txtOrderId.Text);
                            lblMsg.Visible = true;
                            lblMsg.Text = "Added Refferad amount to Customer Wallet";
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "CashBack Alredy Provided to the Order";
                        }

                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Invalid Details";
                    }
                }
                else
                {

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