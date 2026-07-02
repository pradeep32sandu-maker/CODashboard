using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class Vendor_Courier : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            showorderDetails();
        }
        private void showorderDetails()
        {
            try
            {
                DataSet ds = new DataSet();

                ds = OrderDL.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["oi"].ToString());


                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblOrderId.Text = ds.Tables[0].Rows[0]["OrderID"].ToString();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void SaveOrderStatus()
        {
            try
            {
                //GagBAL.OrderBL.Ins.InsertCourierdetails(Request.QueryString["oi"].ToString(), txtcourierid.Text,txtcomment.Text);
                OrderDL.Ins.InsertCourierdetails(lblOrderId.Text, txtcourierid.Text, txtcomment.Text, Session["Username"].ToString());
                lblmsg.Text = "Inserted Succesfully";
                ClearData();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ClearData()
        {
            try
            {
                txtcourierid.Text = "";
                txtcomment.Text = "";

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearData();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                SaveOrderStatus();
                Response.Redirect("vendor_Main.aspx");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}