using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using AjaxControlToolkit;
using ProjectDL;
using System.Net;

namespace CODashboard
{
    public partial class DeliveryRegistrationform : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 30 &&
                        Session["PermissionString"].ToString().Substring(30 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindGvEmployeeDetails();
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
        protected void btnSaveEmp_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnSaveEmp.Text == "Save")
                {
                    SaveEmployeeDetails();
                }
                if (btnSaveEmp.Text == "Update")
                {
                    UpdateEmployeeDetails();
                }
            }
            catch
            {
            }

        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtAddress.Text = string.Empty;
            txtBikeNo.Text = string.Empty;
            txtCarNo.Text = string.Empty;
            txtDOB.Text = string.Empty;
            txtDOJ.Text = string.Empty;
            //txtEmpID.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtEmpName.Text = string.Empty;
            txtEmpNickName.Text = string.Empty;
            txtMobileNo1.Text = string.Empty;
            txtMobileNo2.Text = string.Empty;
            txtPhoneNo.Text = string.Empty;
            txtQualification.Text = string.Empty;
            txtSearchDeliveryEmp.Text = string.Empty;
            BindGvEmployeeDetails();
            mproducts.Visible = false;
        }
        protected void btnRegistration_Click(object sender, EventArgs e)
        {
            empdiv.Visible = false;
            Image.Visible = false;
            mproducts.Visible = true;
            txtAddress.Text = string.Empty;
            txtBikeNo.Text = string.Empty;
            txtCarNo.Text = string.Empty;
            txtDOB.Text = string.Empty;
            txtDOJ.Text = string.Empty;
            txtEmpName.Text = string.Empty;
            txtEmpNickName.Text = string.Empty;
            txtMobileNo1.Text = string.Empty;
            txtMobileNo2.Text = string.Empty;
            txtPhoneNo.Text = string.Empty;
            txtQualification.Text = string.Empty;
            txtSearchDeliveryEmp.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtDesc.Text = string.Empty;
            btnSaveEmp.Text = "Save";
            btnReset.Visible = true;
            var ds = DashboardDL.Ins.SelectEmployeeID();
            if (ds.Tables[0].Rows.Count != 0)
            {
                string sno = ds.Tables[0].Rows[0]["snonext"].ToString();
                txtEmpID.Text = "COEMP00" + sno;
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Image.Visible = true;
            empdiv.Visible = false;
            GetEmployeeDetails(txtSearchDeliveryEmp.Text);
            txtSearchDeliveryEmp.Visible = true;
            btnReset.Visible = true;
            btnSaveEmp.Text = "Update";


        }
        public void SaveEmployeeDetails()
        {
            try
            {

                if (fluEmpImage.FileName != "")
                {
                    var fileExtension = Path.GetExtension(fluEmpImage.FileName);
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".gif")
                    {
                        var ssavepath = ConfigurationManager.AppSettings["EmployeeImagePath"];
                        fluEmpImage.PostedFile.SaveAs(
                                   Server.MapPath(ssavepath + txtEmpID.Text + fileExtension));
                        DashboardDL.Ins.SaveEmployeeDetails(txtEmpID.Text, txtEmpName.Text, txtEmpNickName.Text, txtEmpID.Text + fileExtension,
                            txtMobileNo1.Text, txtMobileNo2.Text, txtPhoneNo.Text, txtAddress.Text, txtQualification.Text, txtDOB.Text, txtDOJ.Text, txtBikeNo.Text, txtCarNo.Text, txtDesc.Text, txtEmail.Text);
                        //lblMsg.Text = "New Employe Data Inserted Successfully";
                        lblMsg.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Please Note the Employee ID: " + txtEmpID.Text + " for future using purpose');</script>",
                                                            false);
                        BindGvEmployeeDetails();
                        mproducts.Visible = false;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Upload Only .jpeg,.jpg,.gif Files');</script>",
                                                            false);
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Please Upload Profile Picture');</script>",
                                                            false);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateEmployeeDetails()
        {
            try
            {
                if (fluEmpImage.FileName != "")
                {
                    var fileExtension = Path.GetExtension(fluEmpImage.FileName);
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".gif")
                    {
                        var ssavepath = ConfigurationManager.AppSettings["EmployeeImagePath"];
                        fluEmpImage.PostedFile.SaveAs(
                                   Server.MapPath(ssavepath + txtEmpID.Text + fileExtension));
                        DashboardDL.Ins.UpdateEmployeeDetails(txtEmpID.Text, txtEmpName.Text, txtEmpNickName.Text, txtEmpID.Text + fileExtension,
                            txtMobileNo1.Text, txtMobileNo2.Text, txtPhoneNo.Text, txtAddress.Text, txtQualification.Text, txtDOB.Text, txtDOJ.Text, txtBikeNo.Text, txtCarNo.Text, txtDesc.Text, txtEmail.Text);
                        lblMsg.Text = "Employee Registration Form Updated Successfully";
                        lblMsg.Visible = true;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Uplaod Only .jpg .jpeg .gifFiles');</script>",
                                                            false);
                    }
                }
                else
                {
                    DashboardDL.Ins.UpdateEmployeeDetailsWithoutImage(txtEmpID.Text, txtEmpName.Text, txtEmpNickName.Text,
                            txtMobileNo1.Text, txtMobileNo2.Text, txtPhoneNo.Text, txtAddress.Text, txtQualification.Text, txtDOB.Text, txtDOJ.Text, txtBikeNo.Text, txtCarNo.Text, txtDesc.Text, txtEmail.Text);
                    lblMsg.Text = "Employee Registration Form Updated Successfully";
                    lblMsg.Visible = true;

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        public void GetEmployeeDetails(string empId)
        {
            DataSet ds = DashboardDL.Ins.getemployeedetails(txtSearchDeliveryEmp.Text);
            if (ds.Tables[0].Rows.Count > 0)
            {
                var ssavepath = ConfigurationManager.AppSettings["EmployeeImagePath"];
                mproducts.Visible = true;
                txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                txtBikeNo.Text = ds.Tables[0].Rows[0]["BikeNo"].ToString();
                txtCarNo.Text = ds.Tables[0].Rows[0]["CarNo"].ToString();
                txtDOB.Text = ds.Tables[0].Rows[0]["DOB"].ToString();
                txtDOJ.Text = ds.Tables[0].Rows[0]["DOJ"].ToString();
                txtEmpID.Text = ds.Tables[0].Rows[0]["EmployeeID"].ToString();
                txtMobileNo2.Text = ds.Tables[0].Rows[0]["MobileNo2"].ToString();
                txtEmpName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                txtEmpNickName.Text = ds.Tables[0].Rows[0]["EmpNickName"].ToString();
                txtMobileNo1.Text = ds.Tables[0].Rows[0]["MobileNo1"].ToString();
                txtPhoneNo.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
                txtQualification.Text = ds.Tables[0].Rows[0]["Qualification"].ToString();
                txtDesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0]["EmailID"].ToString();
                Image.ImageUrl = ssavepath + ds.Tables[0].Rows[0]["Image"].ToString();

            }
            else
            {
                mproducts.Visible = false;
                txtSearchDeliveryEmp.Visible = true;
                //txtSearchDeliveryEmp.Text = txtSearchDeliveryEmp.Text;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Enter Valid Employee ID');</script>", false);
            }
        }
        private void BindGvEmployeeDetails()
        {
            try
            {
                empdiv.Visible = true;
                string empId = "";
                var dsEmpDetails = DashboardDL.Ins.getemployeedetails(empId);
                if (dsEmpDetails.Tables[1].Rows.Count > 0)
                {
                    gvEmpreg.DataSource = dsEmpDetails.Tables[1];
                    gvEmpreg.DataBind();
                }
                else
                {
                    //dsBanner.Tables[0].Rows.Add(dsBanner.Tables[0].NewRow());
                    //gvHomeBanner.Rows[0].Cells[0].Text = "No Banners Found";
                    //gvHomeBanner.DataBind();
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