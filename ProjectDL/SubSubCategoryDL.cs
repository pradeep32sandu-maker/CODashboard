using System;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class SubSubCategoryDL
    {
        private static readonly SubSubCategoryDL _self = new SubSubCategoryDL();

        private SubSubCategoryDL()
        {
        }

        public static SubSubCategoryDL Ins
        {
            get { return _self; }
        }

       
        public DataSet addonproducts(string ProductId, string ProductName, string SubCategoryName, string DeliveryCode,
                                     string Description, string Image, decimal Price, DateTime Createddate,
                                     string CreatedBy, int Status)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 100, ParameterDirection.Input,
                                            ProductName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryName", SqlDbType.VarChar, 5000,
                                            ParameterDirection.Input, SubCategoryName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryInfo", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            DeliveryCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            Description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Image", SqlDbType.VarChar, 500, ParameterDirection.Input, Image);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.VarChar, 50, ParameterDirection.Input, Price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Createddate", SqlDbType.DateTime, 50, ParameterDirection.Input,
                                            Createddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, Status);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Insertaddonproducts");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet updateaddonproducts(string ProductId, string ProductName, string SubCategoryName,
                                           string DeliveryCode, string Description, decimal Price, DateTime Editeddate,
                                           string EditedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 100, ParameterDirection.Input,
                                            ProductName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryName", SqlDbType.VarChar, 5000,
                                            ParameterDirection.Input, SubCategoryName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryCode", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            DeliveryCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            Description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.VarChar, 50, ParameterDirection.Input, Price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Editeddate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Editeddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EditedBy);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Updateaddonproducts");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectProductsByProductId(string ProductId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectProductByProductId");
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

       
        public DataSet BindDropdownSubSubCategories()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_BindDropdownSubSubCategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       

        public DataSet BindSubCategories(int SubCategoryname)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryname", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryname);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectProductsBySubCategoryID");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}