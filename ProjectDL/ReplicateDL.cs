using System;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class ReplicateDL
    {
        private static ReplicateDL _self = new ReplicateDL();
        private ReplicateDL()
        {
        }
        public static ReplicateDL Ins
        {
            get { return _self; }
        }

        public void UpdateProductsinadmin(string productId, string VendorCode, int subCategoryId, string productName, string ProductMetaKeywords, string ProductMetaDescription, string description,
                                    decimal price, decimal BrandID, decimal discount, string DeliveryCode, decimal WeightId, string WeightClause, string EditedBy, int GroupId, string GroupValueId, string OptinPrice, string OptionImage,
                                    int GroupId1, string GroupValueId1, string OptinPrice1, string OptionImage1, int GroupId2, string GroupValueId2, string OptinPrice2, string OptionImage2, int GroupId3, string GroupValueId3, string OptinPrice3, string OptionImage3,
                                    int GroupId4, string GroupValueId4, string OptinPrice4, string OptionImage4, string ProductImgs, int AttNameId1, string AttValueId1, int AttNameId2, string AttValueId2, int AttNameId3, string AttValueId3, int AttNameId4, string AttValueId4, int AttNameId5, string AttValueId5, string RelationshipIdList, string OccasionIdList, string alt, string imagename)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            VendorCode);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            subCategoryId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            productName);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaKeywords", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaKeywords);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaDescription", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaDescription);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            description);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.Decimal, 50, ParameterDirection.Input, price);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@BrandID", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@discount", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            discount);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            DeliveryCode);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@WeightId", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            WeightId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@WeightClause", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                WeightClause);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EditedBy);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId1", SqlDbType.Int, 10, ParameterDirection.Input, GroupId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice1", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice1);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage1", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId2", SqlDbType.Int, 10, ParameterDirection.Input, GroupId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice2", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice2);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage2", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId3", SqlDbType.Int, 10, ParameterDirection.Input, GroupId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice3", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice3);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage3", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId4", SqlDbType.Int, 10, ParameterDirection.Input, GroupId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice4", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice4);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage4", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductImage", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductImgs);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId1", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId2", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId3", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId4", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId5);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId5);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@RelationshipIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            RelationshipIdList);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                OccasionIdList);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@AltImage", SqlDbType.VarChar, 500, ParameterDirection.Input,
                                            alt);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ImageName", SqlDbType.VarChar, 800, ParameterDirection.Input,
                                            imagename);
                Repcommon.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_UpdateProductTables");
                Repcommon.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void SaveProductsinadmin(string productId, string VendorCode, int subCategoryId, string productName, string ProductMetaKeywords, string ProductMetaDescription, string description,
                                         decimal price, int BrandID, decimal discount, string DeliveryCode, decimal WeightId, string WeightClause, string CreatedBy, int GroupId, string GroupValueId, string OptinPrice, string OptionImage,
                                         int GroupId1, string GroupValueId1, string OptinPrice1, string OptionImage1, int GroupId2, string GroupValueId2, string OptinPrice2, string OptionImage2, int GroupId3, string GroupValueId3, string OptinPrice3, string OptionImage3,
                                         int GroupId4, string GroupValueId4, string OptinPrice4, string OptionImage4, int AttNameId1, string AttValueId1, int AttNameId2, string AttValueId2, int AttNameId3, string AttValueId3, int AttNameId4, string AttValueId4, int AttNameId5, string AttValueId5, string RelationshipIdList, string OccasionIdList, string alt, string imagename, string imagename1)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            VendorCode);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            subCategoryId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            productName);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaKeywords", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaKeywords);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaDescription", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaDescription);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            description);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.Decimal, 50, ParameterDirection.Input, price);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@BrandID", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@discount", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            discount);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            DeliveryCode);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@WeightId", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            WeightId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@WeightClause", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                WeightClause);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId1", SqlDbType.Int, 10, ParameterDirection.Input, GroupId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice1", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice1);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage1", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId2", SqlDbType.Int, 10, ParameterDirection.Input, GroupId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice2", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice2);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage2", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId3", SqlDbType.Int, 10, ParameterDirection.Input, GroupId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice3", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice3);

                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage3", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId4", SqlDbType.Int, 10, ParameterDirection.Input, GroupId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice4", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage4", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId1);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId1", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId2);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId2", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId3);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId3", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId4);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@NameId4", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId5);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId5);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@RelationshipIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            RelationshipIdList);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                OccasionIdList);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@AltImage", SqlDbType.VarChar, 500, ParameterDirection.Input,
                                            alt);
                Repcommon.Ins.AddParamToSQLCmd(sqlcmd, "@ImageName", SqlDbType.VarChar, 800, ParameterDirection.Input,
                                           imagename);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SEOProductName", SqlDbType.VarChar, 800, ParameterDirection.Input, imagename1);
                Repcommon.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertProductTables");
                Repcommon.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
