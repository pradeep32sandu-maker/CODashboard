using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CommonDB;
namespace ProjectDL
{
   public class HomePageProductsDL
    {
        private static readonly HomePageProductsDL Self = new HomePageProductsDL();

        private HomePageProductsDL()
        {
        }

        public static HomePageProductsDL Ins
        {
            get { return Self; }
        }

        public void SaveHomePageProducts(string IsHyderabad,string SectionName,string Sectiontype,string ProductId,string SectionUrl, string CreatedBy)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@IsHyderabad", SqlDbType.VarChar, 10, ParameterDirection.Input, IsHyderabad);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionName", SqlDbType.VarChar, 200, ParameterDirection.Input, SectionName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Sectiontype", SqlDbType.VarChar, 50, ParameterDirection.Input, Sectiontype);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionUrl", SqlDbType.VarChar, 500, ParameterDirection.Input, SectionUrl);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, CreatedBy);
           // Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.DateTime, 50, ParameterDirection.Input, CreatedDate);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_HomePageProductsDetails");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public DataSet SelectCityNameBasedOnProductId(string ProductId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SelectCityNameBasedOnProductId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd,ds);
            return (ds);
        }

        public DataSet SellectAllHomePageProducts()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_SelectAllHomePageProducts");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public DataSet GetHomePageProducts(string SectionName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionName", SqlDbType.VarChar, 200, ParameterDirection.Input, SectionName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetAllHomePageProducts");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public DataSet ProductCountList(string SectionName,string ProductId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SectionName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_CountProductID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);

        }
        public DataSet SelectSectionByPageId(string Sectionname)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Sectionname", SqlDbType.VarChar, 100, ParameterDirection.Input, Sectionname);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectSectionByPageId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public void UpdateHomePageProducts(string  SectionName, string SectionType, string SectionUrl,string ModifieddBy)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@SectionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SectionName);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@SectionType", SqlDbType.VarChar, 50, ParameterDirection.Input, SectionType);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@SectionUrl", SqlDbType.VarChar, 500, ParameterDirection.Input, SectionUrl);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@ModifieddBy", SqlDbType.VarChar, 50, ParameterDirection.Input, ModifieddBy);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_updatehomepageproductsdetails");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }
        public void UpdateSectionNameStatusByPageid(string SectionName, int Status)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SectionName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateSectionNameStatusByPageid");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public void DeleteSectionByPageId(string ProductId, string SectionName)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SectionName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteSectionByPageId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet SelectSectionType()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "Sp_SelectSectiontype");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectProductsBySectionType(string SectionName)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@SectionName", SqlDbType.VarChar, 100, ParameterDirection.Input, SectionName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_SelectProductsBySectionType");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        //public DataSet ProductIsExist(string ProductId)
        //{
        //    var SqlCmd = new SqlCommand();
        //    var ds = new DataSet();
        //    Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
        //    Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_ProductIsExist");
        //    Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
        //    return (ds);
        //}

    }
}
