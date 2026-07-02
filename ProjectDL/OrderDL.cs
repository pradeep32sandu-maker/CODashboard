using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using CommonDB;

namespace ProjectDL
{
    public class OrderDL
    {
        private static OrderDL _self = new OrderDL();

        private OrderDL()
        {
        }

        public static OrderDL Ins
        {
            get { return _self; }
        }

        public DataSet GetAssociateName(string usr1)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input, usr1);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_associatenamebyusername");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getrecOrdersbyassociate1(string startdate, string enddate, string Associatename)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ordersbyassociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet getdelOrdersbyassociate1(string startdate, string enddate, string Associatename)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_deliveredordersbyassociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet UpdateSameDayTiming(int SNo, string Time, string UpdatedBy, string Time12hours)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Time", SqlDbType.VarChar, 50, ParameterDirection.Input, Time);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Time12hours", SqlDbType.VarChar, 50, ParameterDirection.Input, Time12hours);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateSameDayTiming");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet UpdateStopDeliveryTiming(int SNo, string Date, string UpdatedBy, string Reason)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Date", SqlDbType.VarChar, 50, ParameterDirection.Input, Date);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, 50, ParameterDirection.Input, Reason);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateStopDeliverExclusiveDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetSameDaytiming()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Selectsamedaytiming");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetTimingDeliveryExclusionDates()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectTimingDeliveryExclusionDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetStopDeliveryExclusiveDates()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectStopDeliveryExclusiveDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateForRefund(string OrderId, string Reason, string RefundType)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, 150, ParameterDirection.Input, Reason);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RefundType", SqlDbType.VarChar, 200, ParameterDirection.Input, RefundType);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateForRefund");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateRefundByorderId(string orderid1, Decimal Refund, string reason)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, orderid1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@refundAmount", SqlDbType.Decimal, 50, ParameterDirection.Input, Refund);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@reason", SqlDbType.VarChar, 5000, ParameterDirection.Input, reason);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateRefundByOrderId");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet AddTimingDeliveryBlock(string CityName,string Date, string Reason, string UpdatedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Date", SqlDbType.VarChar, 50, ParameterDirection.Input, Date);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityName", SqlDbType.VarChar, 50, ParameterDirection.Input, CityName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, 1000, ParameterDirection.Input, Reason);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_AddTimingDeliveryBlockDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet DeleteTimingDeliveryExclusionDates(int SNo)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DeleteTimingDeliveryExclusionDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet DeleteStopDeliveryExclusionDates(int SNo)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DeleteStopDeliveryExclusionDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet UpdateTimingDeliveryDate(int SNo, string Date, string Reason, string UpdatedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Date", SqlDbType.VarChar, 50, ParameterDirection.Input, Date);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, 50, ParameterDirection.Input, Reason);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateTimingDeliveryDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
       

        public DataSet GetrefundsbyDates(string StartDate, string EndDate, string Associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 50, ParameterDirection.Input, Associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Getrefunds");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet UpdateUnOrderCustomerRemarks(int SNo, string Remarks, string UpdatedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Remarks", SqlDbType.VarChar, 1000, ParameterDirection.Input, Remarks);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateUnOrderCustomerRemarks");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetcouponsbyDates(string StartDate, string EndDate, string Associate, string CouponName, int status)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 50, ParameterDirection.Input, Associate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CouponName", SqlDbType.VarChar, 50, ParameterDirection.Input, CouponName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@status", SqlDbType.Bit, 2, ParameterDirection.Input, status);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Getcoupons");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GettopsellingsbyDates(string StartDate, string EndDate, int SubcategoryID)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubcategoryID", SqlDbType.Int, 10, ParameterDirection.Input, SubcategoryID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Gettopsellingsbydates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      

        public DataSet GetCustomerOrderHistorybyOrderid(string OrderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShoworderbyOrderID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        public DataSet Getsmscontent(int id, string orderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Id", SqlDbType.VarChar, 50, ParameterDirection.Input, id);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, orderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_getsmscontent");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      
        public DataSet GetCustomerOrderHistorybyOrderidAdmin(string OrderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShoworderbyOrderIDbyAdmin");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetUnOrderCustomerOrderHistorybyOrderidAdmin(string OrderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetUnOrderCustomerOrderHistorybyOrderid");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetCourierOrderHistorybyOrderid(string OrderId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShowCourierByOrderID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        public DataSet ShowOrderStatus(string OrderID)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShowOrderstatus");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ShowOrderProducts(string OrderID)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectOrderProductsByOrderId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void InsertCourierdetails(string OrderId, string courierid, string Remarks, string Vendors)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CourierID", SqlDbType.VarChar, 50, ParameterDirection.Input, courierid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Comment", SqlDbType.VarChar, 50, ParameterDirection.Input, Remarks);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input, Vendors);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertCourierdetails");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrdersbyDates(string StartDate, string EndDate, string Associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 50, ParameterDirection.Input, Associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetEmailList(string OrderIdList)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderIdList", SqlDbType.VarChar, -1, ParameterDirection.Input, OrderIdList);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetEmailIds");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetUnOrderCustomers()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                sqlcmd.CommandTimeout = 0;
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UnOrderCustomers");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrdersbyDeliveryDate(string StartDate, string EndDate, string Associate)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 50, ParameterDirection.Input, Associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersbyDeliverDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateOrderStatusbyOid(string OrderId, string OrderStatus)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderStatus", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderStatus);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateOrderstatusbyOrderid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
        public void InsertOrderStatus(string invoice, string OrderId, string StatusChangedby, string orderStatus, string Remarks, string Receivedby, string receivervcomments, string DeliveryDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@invoice", SqlDbType.VarChar, 50, ParameterDirection.Input, invoice);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StatusChangedby", SqlDbType.VarChar, 50, ParameterDirection.Input, StatusChangedby);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderStatus", SqlDbType.VarChar, 50, ParameterDirection.Input, orderStatus);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Remarks", SqlDbType.VarChar, 100, ParameterDirection.Input, Remarks);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecivedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, Receivedby);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Recivercomments", SqlDbType.VarChar, 150, ParameterDirection.Input, receivervcomments);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryDate", SqlDbType.VarChar, 50, ParameterDirection.Input, DeliveryDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertOrderStatus");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertCourierdetails(string OrderId, string courierid, string Remarks)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CourierID", SqlDbType.VarChar, 50, ParameterDirection.Input, courierid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Comment", SqlDbType.VarChar, 50, ParameterDirection.Input, Remarks);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertCourierdetails");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SearchOrdersbyOidTranId(string OrderId)
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "sp_SearchOrdersbyOidTranID");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      

        public DataSet getFutureordersforAssociate(string Associatename)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Associates", SqlDbType.VarChar, 50, ParameterDirection.Input, Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetFutureOrdersforAssociates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      

        public DataSet CustomerOrderCount(decimal CustomerId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Customerid", SqlDbType.Decimal, 20, ParameterDirection.Input, CustomerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CustomerOrderCount");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        



        public DataSet getrecOrdersbyassociate(string startdate, string enddate, string Associatename)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "ordersbyassociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getdelOrdersbyassociate(string startdate, string enddate, string Associatename)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "deliveredordersbyassociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getOrdersbyassociate(string startdate, string enddate, string associate, int stat)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@stat", SqlDbType.Int, 1000, ParameterDirection.Input, stat);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "SP_ordersforassociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getOrdersbydate(string startdate, string enddate)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "ordersbydate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getproductsbyprderid(string orderid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderid", SqlDbType.VarChar, 50, ParameterDirection.Input, orderid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_productsbyorderid");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

     

        public DataSet getOrdersbydate(string startdate, string enddate, string associate)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "ordersbydate1");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        public void UpdateOrderdetailsbyorderid(string orderid, string CustomerComments, string RecipientFirstName, string RecipientLastName, string RecipientEmail, string RecipientPhone,
                                 string RecipientMobile, string RecipientAddress1, string RecipientAddress2, string RecipientLandMark,
                                 string RecipientCity, string RecipientState, string RecipientCountry, string RecipientZipCode, DateTime deliverydate)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, orderid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerComments", SqlDbType.VarChar, 1000, ParameterDirection.Input, CustomerComments);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientFirstName", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientFirstName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientLastName", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientLastName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientPhone", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientPhone);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientMobile", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientMobile);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientAddress1", SqlDbType.VarChar, 500, ParameterDirection.Input, RecipientAddress1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientAddress2", SqlDbType.VarChar, 500, ParameterDirection.Input, RecipientAddress2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientLandMark", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientLandMark);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientCity", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientCity);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientState", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientState);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientCountry", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientCountry);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientZipCode", SqlDbType.VarChar, 50, ParameterDirection.Input, RecipientZipCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@deliverydate", SqlDbType.DateTime, 20, ParameterDirection.Input, deliverydate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Updateorderdetailsbyorderid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public void Updateorderproductmessagebyorderid(string orderId, string Message)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, orderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Message", SqlDbType.VarChar, 500, ParameterDirection.Input, Message);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Updateorderproductmessagebyorderid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetAssociates()
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "getassociates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

             
       
        
        public DataSet GetOrderbyBrands(string StartDate, string EndDate, string Vendor)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@vendor", SqlDbType.VarChar, 50, ParameterDirection.Input, Vendor);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersByBrands");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrderbyBrandsDeliveryDate(string StartDate, string EndDate, string Vendor)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@vendor", SqlDbType.VarChar, 50, ParameterDirection.Input, Vendor);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersByBrandsDeliveryDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ShowOrderProductsByBrands(string OrderID)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectOrderProductsByBrandOrderId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

              

        public DataSet BindCakeSheet(string StartDate)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "USP_CakeSheet");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

            
      
        public DataSet selectCutomershopping(decimal customerid, string sessionId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerId", SqlDbType.Decimal, 30, ParameterDirection.Input, customerid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@sessionId", SqlDbType.VarChar, 50, ParameterDirection.Input, sessionId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SELECTCustomerShoppingCart");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      

        public void UpdateForwardEmailByorderId(string orderid1, string email)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, orderid1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EmailId", SqlDbType.VarChar, 50, ParameterDirection.Input, email);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateForwardEmailByOrderId");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetrefundsbyOrderid(string orderid)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderid", SqlDbType.VarChar, 50, ParameterDirection.Input, orderid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_refundbyorderid");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



      
        public void InsertintoSamedayBlock(string Place, string blocktime, string usrname, string Reason)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Place", SqlDbType.VarChar, 200, ParameterDirection.Input, Place);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@blocktime", SqlDbType.VarChar, 200, ParameterDirection.Input, blocktime);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@usrname", SqlDbType.VarChar, 200, ParameterDirection.Input, usrname);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, -1, ParameterDirection.Input, Reason);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertintoSamedayBlock");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetSamedayBlock()
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetSamedayBlock");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetSamedayBlocksmscontent(int id)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Id", SqlDbType.VarChar, 50, ParameterDirection.Input, id);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetSamedayBlocksmscontent");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       

        public DataSet GetMultiAddressbyDate(string Date)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Date", SqlDbType.VarChar, 100, ParameterDirection.Input, Date);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetMultiAddressbyDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateForWallet(string OrderId, string Reason, Decimal Amount)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, 5000, ParameterDirection.Input, Reason);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Amount", SqlDbType.Decimal, 50, ParameterDirection.Input, Amount);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateForWallet");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        public DataSet SelectAllCampaign(int CampaignID)
        {
            SqlCommand sqlcmd = new SqlCommand();
            DataSet ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(sqlcmd, "@CampaignID", SqlDbType.Int, 50, ParameterDirection.Input, CampaignID);
            Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetAllCampaign");
            Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
            return ds;
        }

        public void SaveCampaign(string CampaignName, string Coupon, int Discount, decimal FlatAmount, string StartDate, string EndDate, string SubCategoryIDList)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CampaignName", SqlDbType.VarChar, 200, ParameterDirection.Input, CampaignName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Coupon", SqlDbType.VarChar, 200, ParameterDirection.Input, Coupon);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Discount", SqlDbType.Int, 200, ParameterDirection.Input, Discount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FlatAmount", SqlDbType.Decimal, 50, ParameterDirection.Input, FlatAmount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 200, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 200, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryIDList", SqlDbType.VarChar, -1, ParameterDirection.Input, SubCategoryIDList);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SaveCampaignCoupon");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteCampaignByCampaignID(int CampaignID)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CampaignID", SqlDbType.Int, 50, ParameterDirection.Input, CampaignID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DeleteCampaignByCampaignID");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateCampaignStatusByCampaignid(int CampaignID, int status)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CampaignID", SqlDbType.Int, 50, ParameterDirection.Input, CampaignID);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Status", SqlDbType.Int, 50, ParameterDirection.Input, status);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateCampaignStatusByCampaignid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateCampaignbyCampaignID(int CampaignId, string CampaignName, string Coupon, int Discount, decimal FlatAmount, string StartDate, string EndDate, string SubCategoryIDList)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CampaignID", SqlDbType.Int, 50, ParameterDirection.Input, CampaignId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CampaignName", SqlDbType.VarChar, 200, ParameterDirection.Input, CampaignName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Coupon", SqlDbType.VarChar, 200, ParameterDirection.Input, Coupon);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Discount", SqlDbType.Int, 200, ParameterDirection.Input, Discount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FlatAmount", SqlDbType.Decimal, 50, ParameterDirection.Input, FlatAmount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 200, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 200, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryIDList", SqlDbType.VarChar, -1, ParameterDirection.Input, SubCategoryIDList);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateCampaignbyCampaignID");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        public DataSet GetCustomerDetailsbyEmailid(string CustomerEmail)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerEmail);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShowCustomerDetailsbyEmail");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void RouteOrderstoBakery(string OrderId, string BakeryName)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BakeryName", SqlDbType.VarChar, 50, ParameterDirection.Input, BakeryName);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_RouteOrderstoBakerybyOrderid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetUnOrderCustomers(string startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                sqlcmd.CommandTimeout = 0;
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UnOrderCustomersNew");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetCategoryWiseSales(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CategorySales");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetOrderProduct(string StartDate, string EndDate, string CategoryId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Categoryid", SqlDbType.Int, 50, ParameterDirection.Input, CategoryId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SKUWiseAnalysis");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetCategoryGroth(string AStartDate, string AEndDate, string BStartDate, string BEndDate, string Categoryid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AStartdate", SqlDbType.VarChar, 50, ParameterDirection.Input, AStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AEnddate", SqlDbType.VarChar, 50, ParameterDirection.Input, AEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BStartdate", SqlDbType.VarChar, 50, ParameterDirection.Input, BStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BEnddate", SqlDbType.VarChar, 50, ParameterDirection.Input, BEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CategoryId", SqlDbType.Int, 50, ParameterDirection.Input, Categoryid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CategoryGrowth");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        public DataSet GetHomePageSales(string AStartDate, string AEndDate, string BStartDate, string BEndDate, string RowName, string Associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate1", SqlDbType.VarChar, 50, ParameterDirection.Input, BStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate1", SqlDbType.VarChar, 50, ParameterDirection.Input, BEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Rowname", SqlDbType.VarChar, 50, ParameterDirection.Input, RowName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 50, ParameterDirection.Input, Associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_HomepageRow_WiseOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetOccasionWiseSales(string AStartDate, string AEndDate, string BStartDate, string BEndDate, string OccName)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PrestartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, BStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PreEndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, BEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionName", SqlDbType.VarChar, 50, ParameterDirection.Input, OccName);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_OccasionwiseOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetNewVsOldCustomerOrders(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_NewvsOldOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetLocationWiseOrders(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_LocationwiseOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet GetCategoryWiseSalesByReceivedDate(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CategorySalesByReceivedDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrderProductByReceivedDate(string StartDate, string EndDate, string CategoryId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Categoryid", SqlDbType.Int, 50, ParameterDirection.Input, CategoryId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SKUWiseAnalysisByReceivedDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetCategoryGrowthByReceivedDate(string AStartDate, string AEndDate, string BStartDate, string BEndDate, string Categoryid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AStartdate", SqlDbType.VarChar, 50, ParameterDirection.Input, AStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AEnddate", SqlDbType.VarChar, 50, ParameterDirection.Input, AEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BStartdate", SqlDbType.VarChar, 50, ParameterDirection.Input, BStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BEnddate", SqlDbType.VarChar, 50, ParameterDirection.Input, BEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CategoryId", SqlDbType.Int, 50, ParameterDirection.Input, Categoryid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CategoryGrowthByReceivedDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetNewVsOldCustomerOrdersByDelivberyDate(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_NewvsOldOrdersByDelivberyDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOccasionWiseSalesByReceivedDate(string AStartDate, string AEndDate, string BStartDate, string BEndDate, string OccName)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PrestartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, BStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PreEndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, BEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionName", SqlDbType.VarChar, 50, ParameterDirection.Input, OccName);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_OccasionwiseOrdersByReceivedDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetHomePageSalesByReceivedDate(string AStartDate, string AEndDate, string BStartDate, string BEndDate, string RowName, string Associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, AEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate1", SqlDbType.VarChar, 50, ParameterDirection.Input, BStartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate1", SqlDbType.VarChar, 50, ParameterDirection.Input, BEndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Rowname", SqlDbType.VarChar, 50, ParameterDirection.Input, RowName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 50, ParameterDirection.Input, Associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_HomepageRow_WiseOrdersByReceivedDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetLocationWiseOrdersByDeliveryDate(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_LocationwiseOrdersByDeliveryDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public DataSet CashOnDeliveryCustomers(string startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                sqlcmd.CommandTimeout = 0;
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CashOnDeliveryCustomers");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet UpdateCODCustomerTXNID(int SNo, string Remarks, string UpdatedBy, string TransactionId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 50, ParameterDirection.Input, SNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Remarks", SqlDbType.VarChar, 1000, ParameterDirection.Input, Remarks);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@TransactionId", SqlDbType.VarChar, 100, ParameterDirection.Input, TransactionId);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateCODCustomerTXNID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetDaywiseOrderbyReceivedDate(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DaywiseOrderbyReceivedDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetDaywiseOrderByDelivberyDate(string StartDate, string EndDate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DaywiseOrderByDelivberyDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertintoStopDeliveryExclusiveDates(string CityName, string StopDate, string usrname, string Reason)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityName", SqlDbType.VarChar, 200, ParameterDirection.Input, CityName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Date", SqlDbType.VarChar, 200, ParameterDirection.Input, StopDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 200, ParameterDirection.Input, usrname);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Reason", SqlDbType.VarChar, -1, ParameterDirection.Input, Reason);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertintoStopDeliveryExclusiveDates");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
