using System;
using System.Data;
using System.Web.Mail;
using System.Web.UI;
using ProjectDL;
using System.Text;
using System.IO;
using System.Configuration;

namespace CODashboard
{
    public partial class reminder : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 16 &&
                        Session["PermissionString"].ToString().Substring(16 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtSelectedDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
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


        private void SendRemindersByDate()
        {
            DataSet ds;
            try
            {
                int promoCode = 0;
                if (chkPromoCode.Checked)
                {
                    promoCode = 1;
                }
                ds = AdminDL.Ins.SelectEmail(txtSelectedDate.Text, promoCode);
                var ssavepathSmlImg = System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath); ;
                StringBuilder sb = new StringBuilder();
                foreach (DataColumn col in ds.Tables[0].Columns)
                {
                    sb.Append(col.ColumnName + ',');
                }
                sb.Remove(sb.Length - 1, 1);
                sb.Append(Environment.NewLine);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                    {
                        sb.Append(row[i].ToString() + ",");
                    }

                    sb.Append(Environment.NewLine);
                }
                File.WriteAllText("C:\\inetpub\\Projects\\Dashboard\\reminder.csv", sb.ToString());

                //File.WriteAllText("D:\\Country Oven with Dashboard\\CountryOvenWeb\\Admin\\reminder.csv", sb.ToString());

                lblMessage.Text = "downloaded Successfully";

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        protected void imgbtnSendReminder_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (txtSelectedDate.Text != null)
                {
                    SendRemindersByDate();
                }
                else
                {
                    lblMessage.Text = "Please select date";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}