using ProjectDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{  
    public partial class ManageTransactionId : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtTransactionId.Visible = false;
            btnUpdate.Visible = false;
            lblTransactionId.Visible = false;
            //BindTransactionDetails();
        }


        protected void btnsearch_Click(object sender, EventArgs e)
        {
            if (txtOrderNumber.Text != string.Empty)
            {
                var ds = ManageCityBasedContentDL.Ins.GetOrderDetails((txtOrderNumber.Text));
                if (ds.Tables[0].Rows.Count != 0)
                {
                    gvOrderdetails.DataSource = ds;
                    gvOrderdetails.DataBind();
                    lblMsg1.Visible = false;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                    "<script language='javascript' type='text/javascript' >alert('OrderId or EmailId you have entered doesnot exits');</script>",
                                                        false);
                }
            }

            else
            {
                lblMsg1.Visible = true;
            }

        }

        protected void BindTransactionDetails()
        {
            try
            {
                var ds = ManageCityBasedContentDL.Ins.GetOrderDetails(Convert.ToInt32(ViewState["SNo"]).ToString());
                gvOrderdetails.DataSource = ds;
                gvOrderdetails.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }



        protected void gvOrderdetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "EditRow")
                {
                    txtTransactionId.Visible = true;
                    lblTransactionId.Visible = true;
                    lblMsg.Visible = false;
                    ViewState["SNo"] = Convert.ToInt32(e.CommandArgument.ToString());
                    ds = ManageCityBasedContentDL.Ins.GetOrderDetails(Convert.ToInt32( ViewState["SNo"]).ToString());
                    var dr = ds.Tables[0].Select("SNo='" + e.CommandArgument + "'");
                   
                    foreach (var r in dr)
                    {
                        lblTransactionId.Visible = true;
                        txtTransactionId.Text = r["TransactionId"].ToString();
                       
                    }
                   
                    btnUpdate.Visible = true;

                }

                //if(e.CommandName=="DeleteRow")
                //{
                //    ViewState["SNo"] = Convert.ToInt32(e.CommandArgument.ToString());
                //    ManageCityBasedContentDL.Ins.DeleteSectionBySNo(Convert.ToInt32(ViewState["SNo"]));
                //    lblMsg.Visible = true;
                //    lblMsg.Text = "Deleted Successfully";
                //    BindTransactionDetails();
                //}
                
                
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdate_Click1(object sender, EventArgs e)
        {
            try
            {
               ManageCityBasedContentDL.Ins.UpdateTransactionDetails(Convert.ToInt32(ViewState["SNo"]), txtTransactionId.Text);
                lblMsg.Visible = true;
                lblMsg.Text = "Updated Successfully";
                BindTransactionDetails();
            }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}