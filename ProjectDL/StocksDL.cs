using System.Data;
using System.Data.SqlClient;
using CommonDB;
using System;

namespace ProjectDL
{
    public class StocksDL
    {
        private static readonly StocksDL Self = new StocksDL();

        private StocksDL()
        {
        }

        public static StocksDL Ins
        {
            get { return Self; }
        }
        public DataSet GetAllStockDetails(string ProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_GetAllStockDetails");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        public DataSet ProductsIsexistsInProducts(string ProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
               // Common.Ins.AddParamToSQLCmd(sqlCmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input, VendorCode);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_ProductsIsExistsInProducts");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertStockDetails(string ProductId, int StockQuantity, string CreatedBy)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@StockQuantity", SqlDbType.Int,50, ParameterDirection.Input, StockQuantity);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, CreatedBy);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_InsertStockDetails");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void InsertStockRelatedproducts(string ProductId, string RelatedProductId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@RelatedProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, RelatedProductId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_InsertStockRelativeProducts");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectStockDetails(string searchProduct)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@searchProduct", SqlDbType.VarChar, 50, ParameterDirection.Input, searchProduct);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_selectStockDetails");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectStockRelativeProducts(string searchProduct)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@searchProduct", SqlDbType.VarChar, 50, ParameterDirection.Input, searchProduct);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, ("sp_SelectStockRelatedProduct"));
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateStockDetails(string ProductId, int StockQuantity,string EditedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StockQuantity", SqlDbType.Int, 10, ParameterDirection.Input, StockQuantity);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateStockDetails");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataSet SelectStocksByStockId(int StockId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@StockId", SqlDbType.Int, 10, ParameterDirection.Input, StockId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectStocksByStockId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }


        public void DeleteSectionByStockId(string ProductId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeletestockbyProductId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void DeleteSectionByStockRelativeId(int StockRelativeId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@StockRelativeId", SqlDbType.Int, 50, ParameterDirection.Input, StockRelativeId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeletestockbyStockRelativeId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet StockIsexistsInProducts(string ProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_StockIsExistsInProducts");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet StockRelatedIsexistsInProducts(string ProductId,string RelatedProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@RelatedProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, RelatedProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_StockRelatedIsExistsInProducts");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ProductsIsexists(string ProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "Sp_ProductIsExists");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateProduct(string ProductId)
        {
            try
            {
                var sqlcmd = new SqlCommand();

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_UpdateProduct");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
