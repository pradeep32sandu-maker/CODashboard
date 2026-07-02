using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using CommonDB;

namespace ProjectDL
{
   public class DeliveryPersonDl
    {
        private static DeliveryPersonDl _self = new DeliveryPersonDl();

        private DeliveryPersonDl()
        {
        }

        public static DeliveryPersonDl Ins
        {
            get { return _self; }
        }

        public DataSet GetCustomerOrderHistorybyOrderid(string OrderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CustomerorderdetailsbyOrderID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeliveryUpdateOrderStatusbyOid(string OrderId,string AdminUser, string OrderStatus,string RecipientName, string RecipientMsg)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AdminUser", SqlDbType.VarChar, 50, ParameterDirection.Input, AdminUser);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderStatus", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderStatus);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientName", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientMsg", SqlDbType.VarChar, 150, ParameterDirection.Input, RecipientMsg);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DeliveryUpdateOrderstatusbyOrderid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SearchEmailTemplate(int Tempid)
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@Tempid", SqlDbType.Int, 50, ParameterDirection.Input, Tempid);
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "sp_SelectEmailTemplateforDlvyPerson");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getordersforDeliveryPerson(string DeliveryPerson, string Startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryPerson", SqlDbType.VarChar, 50, ParameterDirection.Input, DeliveryPerson);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, Startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersdetailsbydeliveryPerson");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getordersforDeliveryPersonByOrderID(string DeliveryPerson, string OrderNo)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryPerson", SqlDbType.VarChar, 50, ParameterDirection.Input, DeliveryPerson);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderNo", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderNo);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersdetailsbydeliveryPersonByOrderNo");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet ShowOrderProductsforDlvyPerson(string OrderID)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectProductsByOrderIdDlvyPerson");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrderHistorybyOrderidforDlvyPerson(string OrderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShowDeliveryPersonorderbyOrderID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetDetailsforsignup(string Startdate, string enddate)
        {
            try 
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, Startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetSignupdetailsorderedvsunordered");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}
