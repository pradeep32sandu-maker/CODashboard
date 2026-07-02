using System;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class SubCategoryDL
    {
        private static readonly SubCategoryDL _self = new SubCategoryDL();

        private SubCategoryDL()
        {
        }

        public static SubCategoryDL Ins
        {
            get { return _self; }
        }

        public void SaveSubCategory(int CategoryId ,string subCategoryname, string ImageName, string CreatedBy ,string SEOSubCategoryName)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, CategoryId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            subCategoryname);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ImageName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ImageName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@MetaKeywords", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                //                            MetaKeywords);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SEOSubCategoryName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                           SEOSubCategoryName);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryTitle", SqlDbType.VarChar, -1, ParameterDirection.Input,
                //                            SubCategoryTitle);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryFooterContent", SqlDbType.VarChar, -1, ParameterDirection.Input,
                //                            content);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_InsertManageSubCategories");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public DataSet SelectSubCategoryMaxID()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetMaxSubCategoryId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectSubCategoriesByCategoryID(int CategoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, CategoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectSubCategoriesByCategoryID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }


        public DataSet SearchSubCategoryNameWithOutID(string SubCategoryName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                        SubCategoryName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SearchSubCategoryNameWithOutID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }


        public void DeleteSubCategoriesBySubCategoryId(int SubCategoryId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                        SubCategoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeletesubCategoriesBySubCatId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }


        public DataSet SelectAllSubCategories()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllSubCategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UpdateSubCategoryBySubCatID(int SubCategoryId, int CategoryId, string subCategoryname, string SEOSubCategoryName,
                                              string EditedBy)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SEOSubCategoryName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            SEOSubCategoryName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            subCategoryname);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                           CategoryId);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@Keywords", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                //                            Keywords);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EditedBy);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryTitle", SqlDbType.VarChar, -1, ParameterDirection.Input,
                //                           SubCategoryTitle);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryFooterContent", SqlDbType.VarChar, -1, ParameterDirection.Input,
                //                           content);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateSubCategoryBySubCategoryID");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateSubCategoryStatusBySubCatID(int SubCategoryId, int Status,string EditedBy)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, Status);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@EditedBy", SqlDbType.VarChar, 10, ParameterDirection.Input, EditedBy);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "sp_UpdateSubCategoryStatusBySubCategoryid");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet SelectProductsByProductId(string productId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectProductByProductId");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public DataSet SelectSubCategoriesBySubCategoryName()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "sp_selectsubcategoriesbysubcategoryname");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet MaxAddonProductId()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectMaxiProductID");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet updateaddonproducts(string AddOnProductId, string ProductName, string SubCategoryId, string cityId,
                                            string Description, string Image, decimal Price, string EditedBy, int status)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            AddOnProductId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 100, ParameterDirection.Input,
                                            ProductName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 100,
                                            ParameterDirection.Input, SubCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@cityId", SqlDbType.Int, 100, ParameterDirection.Input,
                                           cityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            Description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Image", SqlDbType.VarChar, 500, ParameterDirection.Input, Image);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.VarChar, 50, ParameterDirection.Input, Price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EditedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, status);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Updateaddonproducts");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        public DataSet BindDropdownSubCategories()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_BindDropdownSubCategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectAllSubCategoriesByStatus()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SeleAllSubCategoriesByStatus");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet BindSubCategoriesforAdmin(int SubCategoryId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryID", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectProductsBySubCategoryIDAdmin");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //-------------------------------------------------------------------------------
        public DataSet SelectSubCategories()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "sp_selectsubcategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectSubCategoriesByAssociateId(int AssociateID)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@AssociateId", SqlDbType.Int, 10, ParameterDirection.Input, AssociateID);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectSubCategoriesByAssociateID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public DataSet SelectAllAssociatePercentageSubCategories(int Sno)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Sno", SqlDbType.Int, 10, ParameterDirection.Input, Sno);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllSubCatofAssocPer");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectVendorPercentageByBrandId(int BrandID)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BrandId", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectVendorPercentageByBrandId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public DataSet SelectAllVendorPercentage()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectVendorPercentage");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public DataSet removeaddonproducts(string AddOnProductId, string SubCategoryId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            AddOnProductId);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 100,
                                            ParameterDirection.Input, SubCategoryId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Removeaddonproducts");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertContentBySubCategory(int SubCategoryId, int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 50, ParameterDirection.Input, SubCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FooterDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterDescription);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertContentBySubCategory");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertContentByOccasion(int OccasionId, int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionId", SqlDbType.Int, 50, ParameterDirection.Input, OccasionId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FooterDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterDescription);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertContentByOccasion");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectCityWiseSubCategoryContent(int SubcategoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubcategoryId", SqlDbType.Int, 50, ParameterDirection.Input, SubcategoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectCityWiseSubCategoryContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

    }

}