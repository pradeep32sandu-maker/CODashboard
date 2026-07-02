using System.Data;
using System.Data.SqlClient;
using CommonDB;
using System;

namespace ProjectDL
{
    public class ManageCityBasedContentDL
    {
        private static readonly ManageCityBasedContentDL Self = new ManageCityBasedContentDL();


        private ManageCityBasedContentDL()
        {
        }

        public static ManageCityBasedContentDL Ins
        {
            get { return Self; }
        }
        public DataSet SelectAllCities()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_BindAllCities");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectAllSpecialPages()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_GetAllSpecialPages");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet SelectAllFlavourPages()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_GetAllFlavourPages");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void InsertContentByCity(int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FooterDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterDescription);
             
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertContentByCity");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertContentBySpecialPages(int CityId, string PageName, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PageName", SqlDbType.VarChar, 50, ParameterDirection.Input, PageName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FooterDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterDescription);
          
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertContentBySpecialPages");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertContentByFlavourPages(int CityId, string FlavourName, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FlavourName", SqlDbType.VarChar, 50, ParameterDirection.Input, FlavourName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Title", SqlDbType.VarChar, -1, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaKeywords", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MetaDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, MetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FooterDescription", SqlDbType.VarChar, -1, ParameterDirection.Input, FooterDescription);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertContentByFlavourPages");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectCityWiseContent(int CityId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectCityWiseContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectSpecialPageWiseContent(string PageName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@PageName", SqlDbType.VarChar, 50, ParameterDirection.Input, PageName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetSpecialPageWiseContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

      

        public DataSet SelectFlavourWiseContent(string FlavourName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@FlavourName", SqlDbType.VarChar, 50, ParameterDirection.Input, FlavourName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetFlavourWiseContent");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet GetOrderDetails(string SearchKeyword)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SearchKeyword", SqlDbType.VarChar, 100, ParameterDirection.Input, SearchKeyword);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetorderDetails");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        //public DataSet OrderIsExistsOrNot(string OrderId)
        //{
        //    try
        //    {
        //        var sqlCmd = new SqlCommand();
        //        var ds = new DataSet();
        //        Common.Ins.AddParamToSQLCmd(sqlCmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
        //        // Common.Ins.AddParamToSQLCmd(sqlCmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input, VendorCode);
        //        Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "Sp_OrderisExistsorNot");
        //        Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
        //        return (ds);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public void DeleteSectionBySNo(int SNo)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SNo", SqlDbType.Int, 10, ParameterDirection.Input, SNo);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteSectionBySNo");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void UpdateTransactionDetails(int SNo,string TransactionId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
               
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@TransactionId", SqlDbType.VarChar, 100, ParameterDirection.Input, TransactionId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateTransactionDetails");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
          

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataSet SearchOccasionNameWithOutId(string OccasionName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                        OccasionName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SearchOccasionNameWithOutId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void SaveOccasions(string OccasionName, string OccasionImage, string SEOOccasionName, string RichSnippetContent)
        {

            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionName", SqlDbType.VarChar, 50, ParameterDirection.Input, OccasionName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OccasionImage);
           // Common.Ins.AddParamToSQLCmd(SqlCmd, "@RichSnippetBanner", SqlDbType.VarChar, 50, ParameterDirection.Input, RichSnippetBanner);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SEOOccasionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SEOOccasionName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@RichSnippetContent", SqlDbType.VarChar, 5000, ParameterDirection.Input, RichSnippetContent);
            //Common.Ins.AddParamToSQLCmd(SqlCmd, "@CategoryTitle", SqlDbType.VarChar, 5000, ParameterDirection.Input, CategoryTitle);
            //Common.Ins.AddParamToSQLCmd(SqlCmd, "@Categorycontent", SqlDbType.VarChar, -1, ParameterDirection.Input, content);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_InsertManageOccasions");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet SelectOccasionMaxID()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_selectOccasionMaxID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void UpdateOccasionssByOccasionId(int OccasionId, string OccasionName, string SEOOccasionName, string RichSnippetContent)
        {
            var sqlCmd = new SqlCommand();
           // Common.Ins.AddParamToSQLCmd(sqlCmd, "@OccasionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OccasionImage);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@OccasionId", SqlDbType.Int, 10, ParameterDirection.Input, OccasionId);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@OccasionName", SqlDbType.VarChar, 50, ParameterDirection.Input, OccasionName);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@SEOOccasionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SEOOccasionName);
             Common.Ins.AddParamToSQLCmd(sqlCmd, "@RichSnippetContent", SqlDbType.VarChar, 5000, ParameterDirection.Input, RichSnippetContent);
           // Common.Ins.AddParamToSQLCmd(sqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
            // Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageName", SqlDbType.VarChar, 50, ParameterDirection.Input, ImageName);
            // Common.Ins.AddParamToSQLCmd(sqlCmd, "@Categorycontent", SqlDbType.VarChar, -1, ParameterDirection.Input, content);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_UpdateOccasionByOccasionId");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }

        public DataSet SelectAllOccasions()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetallOccasions");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void DeleteOccasionsByOccasionId(int OccasionId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionId", SqlDbType.Int, 10, ParameterDirection.Input, OccasionId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteOccasionsByOccasionId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet SelectOccasionsByOccasionId(int OccasionId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionId", SqlDbType.Int, 10, ParameterDirection.Input, OccasionId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectOccasionsByOccasionId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void UpdateOccasionStatusByOccasionId(int OccasionId, int OccasionStatus)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionId", SqlDbType.Int, 10, ParameterDirection.Input, OccasionId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OccasionStatus", SqlDbType.Bit, 10, ParameterDirection.Input, OccasionStatus);
            //Common.Ins.AddParamToSQLCmd(SqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateOccasionStatusByOccasionId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }


        public void InsertSpecialPage(string PageName)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@PageName", SqlDbType.VarChar, 100, ParameterDirection.Input, PageName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_createNewSpecialPage");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void InsertFlavourPage(string FlavourName)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@FlavourName", SqlDbType.VarChar, 100, ParameterDirection.Input, FlavourName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_createNewFlavourPage");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

    }
}
