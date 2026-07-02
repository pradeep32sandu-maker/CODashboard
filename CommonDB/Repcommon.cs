using System;
using System.Data;
using System.Data.SqlClient;

namespace CommonDB
{
    public class Repcommon
    {
         private static readonly Repcommon _self = new Repcommon();
        private readonly string connectionstring;

        private Repcommon()
        {
            // live database connection String 
            //connectionstring = "data source=180.179.52.160; uid=gayathri; password=snit@009; database=CO;";
            //Local Database Connection String
            //connectionstring="data source=.;trusted_connection=true;database=CO;";

            connectionstring = System.Configuration.ConfigurationManager.ConnectionStrings["replicatecoconnectionstring"].ConnectionString;

        }

        public static Repcommon Ins
        {
            get { return _self; }
        }

        public void SetCommandType(SqlCommand SqlCmd, CommandType cmdType, string cmdText)
        {
            SqlCmd.CommandType = cmdType;
            SqlCmd.CommandText = cmdText;
        }

        public void AddParamToSQLCmd(SqlCommand sqlCmd, string paramId, SqlDbType sqlType, int paramSize,
                                     ParameterDirection paramDirection, object paramvalue)
        {
            // Validate Parameter Properties
            if (sqlCmd == null)
                throw (new ArgumentNullException("sqlCmd"));
            if (paramId == string.Empty)
                throw (new ArgumentOutOfRangeException("paramId"));

            // Add Parameter
            var newSqlParam = new SqlParameter();
            newSqlParam.ParameterName = paramId;
            newSqlParam.SqlDbType = sqlType;
            newSqlParam.Direction = paramDirection;

            if (paramSize > 0)
                newSqlParam.Size = paramSize;

            if (paramvalue != null)
                newSqlParam.Value = paramvalue;

            sqlCmd.Parameters.Add(newSqlParam);
        }

        public Object ExecuteScalarCmd(SqlCommand sqlCmd)
        {
            // Validate Command Properties
            if (connectionstring == string.Empty)
                throw (new ArgumentOutOfRangeException("connectionstring"));

            if (sqlCmd == null)
                throw (new ArgumentNullException("sqlCmd"));

            Object result = null;

            using (var cn = new SqlConnection(connectionstring))
            {
                sqlCmd.Connection = cn;
                cn.Open();
                result = sqlCmd.ExecuteScalar();
            }

            return result;
        }

        public DataSet ExecuteAdapterCmd(SqlCommand sqlCmd, DataSet lcDs)
        {
            if (connectionstring == string.Empty)
                throw (new ArgumentOutOfRangeException("connectionstring"));

            if (sqlCmd == null)
                throw (new ArgumentNullException("sqlCmd"));

            using (var cn = new SqlConnection(connectionstring))
            {
                sqlCmd.Connection = cn;
                cn.Open();
                var lcAdapter = new SqlDataAdapter();
                lcAdapter.SelectCommand = sqlCmd;
                lcAdapter.Fill(lcDs);
                return (lcDs);
            }
        }
    
    }
}
