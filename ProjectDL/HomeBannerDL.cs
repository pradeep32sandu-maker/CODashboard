using System;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class HomeBannerDL
    {
        private static readonly HomeBannerDL Self = new HomeBannerDL();

        private HomeBannerDL()
        {
        }

        public static HomeBannerDL Ins
        {
            get { return Self; }
        }

        public void SaveHomePageBanner(int CityId, string ImageTitle, string altimagetitle, int priority, string createdby, string imageName, string bannerLink)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@imagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, ImageTitle);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@altimagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, altimagetitle);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@priority", SqlDbType.Int, 10, ParameterDirection.Input, priority);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@createdby", SqlDbType.VarChar, 50, ParameterDirection.Input, createdby);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@imageName", SqlDbType.VarChar, 50, ParameterDirection.Input, imageName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@bannerLink", SqlDbType.VarChar, 50, ParameterDirection.Input, bannerLink);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_insertstartpagepromotion");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }


        public void SaveSubcategoryImage(string ImageTitle, string altimagetitle, int priority, string createdby, string imageName, string bannerLink)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@imagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, ImageTitle);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@altimagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, altimagetitle);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@priority", SqlDbType.Int, 10, ParameterDirection.Input, priority);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@createdby", SqlDbType.VarChar, 50, ParameterDirection.Input, createdby);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@imageName", SqlDbType.VarChar, 50, ParameterDirection.Input, imageName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@imageLink", SqlDbType.VarChar, 50, ParameterDirection.Input, bannerLink);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_insertSubcategoryImage");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        
        public void UpdateHomePageBanner(int promotionID, string imagetitle, string imageName, string altimagetitle, string bannerLink, int priority, string createdby)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@promotionID", SqlDbType.Int, 10, ParameterDirection.Input, promotionID);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@imagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, imagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@imageName", SqlDbType.VarChar, 50, ParameterDirection.Input, imageName);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@altimagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, altimagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@bannerLink", SqlDbType.VarChar, 200, ParameterDirection.Input, bannerLink);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@priority", SqlDbType.Int, 10, ParameterDirection.Input, priority);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@createdby", SqlDbType.VarChar, 50, ParameterDirection.Input, createdby);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_updatestartpagepromotion");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }

        public void UpdateSubCategoryImage(int ImageId, string imagetitle, string imageName, string altimagetitle, string ImageLink, int priority, string createdby)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageId", SqlDbType.Int, 10, ParameterDirection.Input, ImageId);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@imagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, imagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@imageName", SqlDbType.VarChar, 50, ParameterDirection.Input, imageName);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@altimagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, altimagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageLink", SqlDbType.VarChar, 200, ParameterDirection.Input, ImageLink);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@priority", SqlDbType.Int, 10, ParameterDirection.Input, priority);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@createdby", SqlDbType.VarChar, 50, ParameterDirection.Input, createdby);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_UpdateSubCategoryImage");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }
        public void UpdateHomePageBannerWithoutImage(int promotionID, string imagetitle, string altimagetitle, string bannerLink, int priority, string createdby)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@promotionID", SqlDbType.Int, 10, ParameterDirection.Input, promotionID);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@imagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, imagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@altimagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, altimagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@bannerLink", SqlDbType.VarChar, 200, ParameterDirection.Input, bannerLink);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@priority", SqlDbType.Int, 10, ParameterDirection.Input, priority);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@createdby", SqlDbType.VarChar, 50, ParameterDirection.Input, createdby);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_updatestartpagepromotionWithoutImage");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }

        public void UpdateSubCategoryImageWithoutImage(int ImageId, string imagetitle, string altimagetitle, string ImageLink, int priority, string createdby)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageId", SqlDbType.Int, 10, ParameterDirection.Input, ImageId);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@imagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, imagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@altimagetitle", SqlDbType.VarChar, 200, ParameterDirection.Input, altimagetitle);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageLink", SqlDbType.VarChar, 200, ParameterDirection.Input, ImageLink);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@priority", SqlDbType.Int, 10, ParameterDirection.Input, priority);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@createdby", SqlDbType.VarChar, 50, ParameterDirection.Input, createdby);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_UpdateSubCategoryImageWithoutImage");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }
        

        public DataSet SelectAllBanner()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllBanner");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectAllSubCategoryImage()
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectAllSubcategoryImage");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public DataSet SelectBannerByBannerId(int BannerId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BannerId", SqlDbType.Int, 10, ParameterDirection.Input, BannerId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectBannerByBannerId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet SelectImageByImageId(int ImageId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Imageid", SqlDbType.Int, 10, ParameterDirection.Input, ImageId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectImageByImageId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }
        public void DeleteBannerByBannerId(int BannerId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BannerId", SqlDbType.Int, 10, ParameterDirection.Input, BannerId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteBannerByBannerId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void DeleteImageByImageId(int ImageId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ImageId", SqlDbType.Int, 10, ParameterDirection.Input, ImageId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteImageByImageId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public void UpdateBannerStatusByBannerid(int BannerId, int Status)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BannerId", SqlDbType.Int, 10, ParameterDirection.Input, BannerId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateBannerStatusByBannerId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void UpdateImageStatusByImageId(int ImageId, int Status)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ImageId", SqlDbType.Int, 10, ParameterDirection.Input, ImageId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateImageStatusByImageId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
       
        
    }
}
