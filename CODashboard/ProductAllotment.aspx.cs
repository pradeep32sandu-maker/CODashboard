using System;
using ProjectDL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{
    public partial class ProductAllotment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMsg.Visible = false;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtProductId.Text!=string.Empty)
                {
                    var dsProductExists = StocksDL.Ins.ProductsIsexists(txtProductId.Text);
                    if (dsProductExists.Tables[0].Rows.Count>0)
                    {
                         StocksDL.Ins.UpdateProduct(txtProductId.Text);
                        lblMsg.Visible = true;
                        lblMsg.Text = "Updated Successfully";
                        txtProductId.Text = "";
                    }
                    else
                    {
                        lblMsg.Text = "Invalid ProductId";
                        lblMsg.Visible = true;
                    }
                }
                else
                {
                    lblMsg.Text = "ProductId you have entered doesn't exists";
                    lblMsg.Visible = true;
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