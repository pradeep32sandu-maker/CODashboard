using System.Data;
using System.Data.SqlClient;
using CommonDB;
using System;

namespace ProjectDL
{
    public class CategoryDl
    {
        private static readonly CategoryDl Self = new CategoryDl();


        private CategoryDl()
        {
        }

        public static CategoryDl Ins
        {
            get { return Self; }
        }

        public void SaveCategory(string CategoryName, string ImageName, string Createdby, string SEOCategoryName)
        {
             
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input,CategoryName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ImageName", SqlDbType.VarChar, 50, ParameterDirection.Input, ImageName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, Createdby);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SEOCategoryName", SqlDbType.VarChar, 100, ParameterDirection.Input, SEOCategoryName);
           //Common.Ins.AddParamToSQLCmd(SqlCmd, "@RichSnippetContent", SqlDbType.VarChar, 5000, ParameterDirection.Input, RichSnippetContent);
            //Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryTitle", SqlDbType.VarChar, 5000, ParameterDirection.Input, CategoryTitle);
            //Common.Ins.AddParamToSQLCmd(SqlCmd, "@Categorycontent", SqlDbType.VarChar, -1, ParameterDirection.Input, content);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_InsertManageCategories");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet SelectCategoryMaxID()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectCategoryMaxID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectAllCategories()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllCategories");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }


        public DataSet SelectCategoriesByCategoryId(int CategoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, CategoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectCategoriesByCategoryId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        
        public void DeleteCategoriesByCategoryId(int categoryId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, categoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteCategoriesByCategoryId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void UpdateCategoriesByCategoryId(int categoryId,string ImageName, string categoryName, string SeoCategoryName, string EditedBy)
        {
            var sqlCmd = new SqlCommand();
             Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageName", SqlDbType.VarChar, 50, ParameterDirection.Input, ImageName);
             Common.Ins.AddParamToSQLCmd(sqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, categoryId);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@CategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input, categoryName);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@SEOCategoryName", SqlDbType.VarChar, 100, ParameterDirection.Input, SeoCategoryName);
           // Common.Ins.AddParamToSQLCmd(sqlCmd, "@Keywords", SqlDbType.VarChar, 5000, ParameterDirection.Input, Keywords);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
           // Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageName", SqlDbType.VarChar, 50, ParameterDirection.Input, ImageName);
           // Common.Ins.AddParamToSQLCmd(sqlCmd, "@Categorycontent", SqlDbType.VarChar, -1, ParameterDirection.Input, content);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "Sp_UpdateCategoryByCategoryID");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }
         
               
        public DataSet SearchCategoryNameWithOutId(string categoryName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Categoryname", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                        categoryName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SearchCategoryNameWithOutID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void UpdateCategoryStatusByCategoryid(int CategoryId, int Status,string EditedBy)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, CategoryId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCategoryStatusByCategoryid");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet SelectAllCategoriesStatus()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllCategoriesStatus");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

       
        public DataSet SelectAllOccasions()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllOccasions");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectOccasionByOccasionId(int OccasionID)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionID", SqlDbType.Int, 10, ParameterDirection.Input, OccasionID);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectOccasionByOccasionId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }



        public void UpdateOccasionContent(string OccasionName, string Title, string MetaKeywords, string MetaDescription, string FooterContent, string EditedBy)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionName", SqlDbType.VarChar, 500, ParameterDirection.Input, OccasionName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@FooterContent", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterContent);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateOccasionContent");
            Common.Ins.ExecuteScalarCmd(SqlCmd);


        }
        

        public DataSet GetCitiesByPriority()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetCitiesByPriority");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void InsertContentByCategory(int CategoryId, int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CategoryId", SqlDbType.Int, 50, ParameterDirection.Input, CategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FooterDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterDescription);
              
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertContentByCategory");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        


        public DataSet SelectCityWiseCategoryContent(int categoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@categoryId", SqlDbType.Int, 50, ParameterDirection.Input, categoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectCityWiseCategoryContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }


        public DataSet SelectCategoryWiseContent(int categoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@categoryId", SqlDbType.Int, 50, ParameterDirection.Input, categoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetManageCitiesWiseContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        

        public DataSet SelectOccasionWiseContent(int OccasionId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionId", SqlDbType.Int, 50, ParameterDirection.Input, OccasionId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetOccasionWiseContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        //public DataSet SelectFlavourWiseContent(int FlavourId)
        //{
        //    var SqlCmd = new SqlCommand();
        //    var ds = new DataSet();
        //    Common.Ins.AddParamToSQLCmd(SqlCmd, "@FlavourId", SqlDbType.Int, 50, ParameterDirection.Input, FlavourId);
        //    Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetFlavourWiseContent");
        //    Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
        //    return (ds);
        //}

        public DataSet SelectCategoryWiseContentBySubCategoryId(int SubcategoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryId", SqlDbType.Int, 50, ParameterDirection.Input, SubcategoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetManageCitiesWiseContentBySubcategoryId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet WithinCatSubCatExistsCantDeleted(int categoryId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryId", SqlDbType.Int, 50, ParameterDirection.Input, categoryId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "Sp_WithinCatSubCatExistsCantDeleted");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public DataSet GetProductDetailsByProductId(string ProductId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetProductDetailsByProductId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
    }



}