using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class GreetingMessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 23 &&
                        Session["PermissionString"].ToString().Substring(23 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            if (Request.QueryString["orderid"] != null)
                            {
                                ShoworederDetails();
                            }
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

        private void ShoworederDetails()
        {
            try
            {
                var ds = OrderDL.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["orderid"]);
                if (ds.Tables[1].Rows.Count > 0 && ds.Tables[1].Rows[0]["message"].ToString() != string.Empty)
                {
                    carttable.Visible = true;
                    lblMessage.Text = ds.Tables[1].Rows[0]["message"].ToString();
                }
                else
                {
                    carttable.Visible = false;

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        //protected void btnPrint_Click(object sender, EventArgs e)
        //{
        //    Session["ctrl"] = carttable;
        //    ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('Print.aspx','PrintMe','height=1500px,width=1000px,scrollbars=1');</script>");
        //}
    }
}