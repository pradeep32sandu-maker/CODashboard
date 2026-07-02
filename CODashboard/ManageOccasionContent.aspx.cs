using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;


namespace CODashboard
{
    public partial class ManageOccasionContent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {

                    if (Session["PermissionString"].ToString().Length >= 20 &&
                        Session["PermissionString"].ToString().Substring(20 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            //BindDdlOccasions();
                            BindDDlOccasions();
                            button2.Visible = false;
                            btnsave.Visible = false;
                           // txtOccasionName.Visible = false;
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
        private void BindDDlOccasions()
        {
            try
            {
                lblMsg.Text = "";
                var ds = CategoryDl.Ins.SelectAllOccasions();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddloccasion.DataSource = ds;
                    ddloccasion.DataTextField = "OccasionName";
                    ddloccasion.DataValueField = "OccasionId";
                    ddloccasion.DataBind();
                    ddloccasion.Items.Insert(0, "Select Occasion Name");
                }
                else
                {
                    ddloccasion.Items.Insert(0, "Select Occasion Name");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void Save(object sender, EventArgs e)
        {
            if (Session["OccasionId"] != null && Session["OccasionId"].ToString() != string.Empty)
            {
                string InvalidCityNames = string.Empty;
                bool iscitySelected = false;
                foreach (RepeaterItem item in this.OccasionRepeater.Items)
                {
                    CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                    if (chk.Checked)
                    {
                        iscitySelected = true;
                        if ((item.FindControl("txtTitle") as TextBox).Text == string.Empty && (item.FindControl("txtMetaKeywords") as TextBox).Text == string.Empty && (item.FindControl("txtMetaDescription") as TextBox).Text == string.Empty && (item.FindControl("txtFooterDescription") as TextBox).Text == string.Empty && (item.FindControl("txtClassification") as TextBox).Text == string.Empty)
                        {
                            InvalidCityNames += (item.FindControl("lblCityName") as Label).Text + ",";
                        }
                    }
                }
                if (!iscitySelected)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Select Atleast One City')", true);
                }
                else if (string.IsNullOrEmpty(InvalidCityNames))
                {
                    foreach (RepeaterItem item in this.OccasionRepeater.Items)
                    {
                        CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                        if (chk.Checked)
                        {
                            string Title = (item.FindControl("txtTitle") as TextBox).Text;
                            string MetaKeywords = (item.FindControl("txtMetaKeywords") as TextBox).Text;
                            string MetaDescription = (item.FindControl("txtMetaDescription") as TextBox).Text;
                            string FooterDescription = (item.FindControl("txtFooterDescription") as TextBox).Text;
                           
                            string CityName = (item.FindControl("lblCityName") as Label).Text;
                            DataSet dscitycode = ProductDl.Ins.GetCityCodebycityName(CityName);
                            int CityId = Convert.ToInt32(dscitycode.Tables[0].Rows[0]["CityId"].ToString());
                            this.SaveData(Convert.ToInt32(Session["OccasionId"]), CityId, Title, MetaKeywords, MetaDescription, FooterDescription);
                            chk.Checked = false;
                        }
                    }
                   // txtOccasionName.Text = "";
                    //imgProduct.ImageUrl = "";
                    //Session["OccasionId"] = null;
                    //ddloccasion.SelectedItem.Text = "Select Occasion";
                    ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert(' Data Saved Successfully');</script>", false);
                }
                else
                {
                    string citieslist = "alert('Please fill Data for Cities : " + InvalidCityNames + "')";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", citieslist, true);

                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Choose Occasion');</script>", false);

            }
        }

        private void SaveData(int OccasionId, int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            //insert or Update City wise Sub Category Content into contentbysubcategory Table
            SubCategoryDL.Ins.InsertContentByOccasion(OccasionId, CityId, Title, MetaKeywords, MetaDescription, FooterDescription);

        }

        protected void ddloccasion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddloccasion.SelectedItem.Value != "Select Occasion")
                {
                    var dsOccasionName = CategoryDl.Ins.SelectAllOccasions();
                    if (dsOccasionName.Tables[0].Rows.Count != 0)
                    {
                        var datarow = dsOccasionName.Tables[0].Select("OccasionId='" + ddloccasion.SelectedValue + "'");
                        foreach (var r in datarow)
                        {
                            var OccasionId = r["OccasionId"].ToString();
                            //txtOccasionName.Visible = true;
                            //txtOccasionName.Text = ddloccasion.SelectedItem + "(" + OccasionId + ")";
                            Session["OccasionId"] = OccasionId.ToString();
                            button2.Visible = true;
                            btnsave.Visible = true;
                        }
                    }
                    else
                    {

                    }
                }
                BindSelectedOccasionData();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindSelectedOccasionData()
        {
            try
            {
                var ds = CategoryDl.Ins.SelectOccasionWiseContent(Convert.ToInt32(Session["OccasionId"].ToString()));
                OccasionRepeater.DataSource = ds;
                OccasionRepeater.DataBind();

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

     

        //protected void btnReset_Click(object sender, EventArgs e)
        //{
        //    txtTitle.Text = string.Empty;
        //    txtKeywords.Text = string.Empty;
        //    txtDescription.Text = string.Empty;
        //    txtContent.Text = string.Empty;
        //}
        //protected void btnupdate_Click(object sender, EventArgs e)
        //{
        //    if (ddloccasion.SelectedItem.Text != "Select Occasion")
        //    {
        //        CategoryDl.Ins.UpdateOccasionContent(ddloccasion.SelectedItem.Text, txtTitle.Text, txtKeywords.Text, txtDescription.Text, txtContent.Text, Session["userName"].ToString());
        //        BindDDlOccasions();
        //        lblMsg.Visible = true;

        //        lblMsg.Text = "Updated Successfully";
        //    }
        //    else
        //    {
        //        lblMsg.Text = "Please Select Occasion";
        //    }
        //}


    }
}