using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBase_EReport;
using System.Data;

namespace Bus_EReport
{
    public class SampleDespatch
    {
        private string strQry = string.Empty;


        public string RecordHeadAdd(string sf_code, string divition_code, string transMonth, string transYear)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            string trans_month_year = string.Empty;

            trans_month_year = "15" + "-" + transMonth + "-" + transYear;
            DateTime trans_month_year2 = Convert.ToDateTime(trans_month_year.ToString());

            trans_month_year = trans_month_year2.Month + "-" + trans_month_year2.Day + "-" + trans_month_year2.Year;
            
            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);
                //strQry = "SELECT ISNULL(MAX(sf_Sl_No),0)+1 FROM mas_salesforce WHERE Sf_Code !='admin'";
                //sf_sl_no = db.Exec_Scalar(strQry);

                int transSlNo = this.RecordExistSampleDespatchHead(sf_code, Convert.ToString(Division_Code), transMonth, transYear);
                if (transSlNo > 0)
                {
                    this.RecordDelete_SampleDespatchDetails(Convert.ToString(transSlNo));
                    this.RecordDelete_SampleDespatchHead(Convert.ToString(transSlNo));
                }

                strQry = " INSERT INTO [Trans_Sample_Despatch_Head]([Sf_Code] ,[Division_Code] ,[Trans_Month] ,[Trans_Year] ,[Created_Date],Trans_month_year) " +
                       " VALUES ( '" + sf_code + "' , '" + Division_Code + "', '" + transMonth + "', '" + transYear + "', getdate(),'" + trans_month_year + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Trans_sl_No) FROM Trans_Sample_Despatch_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            //}
            //else
            //{
            //    return "Dup";
            //}

        }

        public string RecordDetailsAdd(string TransSlNo, string sf_code, string divition_code, string productCode, int Quantity)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();
            
            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Sample_Despatch_Details]([Trans_sl_No],[Division_Code],[Product_Code],[Despatch_Qty]) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (iReturn > 0)
            {
                return iReturn.ToString();
            }
            else
            {
                return "0";
            }
        }

        public int RecordDelete_SampleDespatchHead(string TransSlNo)
        {
            int iReturn = -1;
            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "DELETE FROM Trans_Sample_Despatch_Head WHERE Trans_sl_No = '" + TransSlNo + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;

        }

        public int RecordDelete_SampleDespatchDetails(string TransSlNo)
        {
            int iReturn = -1;
            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "DELETE FROM Trans_Sample_Despatch_Details WHERE Trans_sl_No = '" + TransSlNo + "' ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;

        }

        public int RecordUpdate_SampleDespatchHead(string TransSlNo)
        {
            int iReturn = -1;
            try
            {

                DB_EReporting db = new DB_EReporting();

                strQry = "UPDATE Trans_Sample_Despatch_Head " +
                            " SET Updated_Date = getdate() " +
                            " WHERE Trans_sl_No = '" + TransSlNo + "' ";


                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;

        }

        public DataSet GetSampleDespatchProducts(string sf_code, string month, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC sp_DCR_SampleDespatch_Products '" + sf_code + "','" + month + "','" + year + "' ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }

        public DataSet GetSampleDespatchStatus(string sf_code, string month, string year)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "EXEC sp_DCR_SampleDespatch_Status '" + sf_code + "','" + month + "','" + year + "' ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }

        public int RecordExistSampleDespatchHead(string sfCode,string divCode, string strmonth, string stryear)
        {

            int iTransSlNo = 0;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "Select Trans_sl_No from Trans_Sample_Despatch_Head WHERE Sf_Code = '" + sfCode + "' AND Division_Code='" + divCode + "' AND Trans_Month='" + strmonth + "' AND Trans_Year ='" + stryear + "' ";
                iTransSlNo = db.Exec_Scalar(strQry);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iTransSlNo;
        }
        public string Recorddelete(string sf_code, string division_code, string transMonth, string transYear)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);
                //strQry = "SELECT ISNULL(MAX(sf_Sl_No),0)+1 FROM mas_salesforce WHERE Sf_Code !='admin'";
                //sf_sl_no = db.Exec_Scalar(strQry);

                int transSlNo = this.RecordExistSampleDespatchHead(sf_code, Convert.ToString(Division_Code), transMonth, transYear);
                if (transSlNo > 0)
                {
                    this.RecordDelete_SampleDespatchDetails(Convert.ToString(transSlNo));
                    this.RecordDelete_SampleDespatchHead(Convert.ToString(transSlNo));
                }

                //strQry = " INSERT INTO [Trans_Sample_Despatch_Head]([Sf_Code] ,[Division_Code] ,[Trans_Month] ,[Trans_Year] ,[Created_Date]) " +
                //       " VALUES ( '" + sf_code + "' , '" + Division_Code + "', '" + transMonth + "', '" + transYear + "', getdate()) ";

                //iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Trans_sl_No) FROM Trans_Sample_Despatch_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            //}
            //else
            //{
            //    return "Dup";
            //}

        }
        public string RecordDetailsAddedit(string TransSlNo, string sf_code, string divition_code, string productCode, int Quantity, string saleunit, string pid)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Sample_Despatch_Details]([Trans_sl_No],[Division_Code],[Product_Code],[Despatch_Qty],[Product_Sale_Unit],[productc]) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "','" + saleunit + "','" + pid + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (iReturn > 0)
            {
                return iReturn.ToString();
            }
            else
            {
                return "0";
            }
        }
        public string RecordDetailsAddsampleinsert(string TransSlNo, string sf_code, string divition_code, string productCode, int Quantity, string saleunit, string prdid, string prdtsampleunt)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Sample_Despatch_Details]([Trans_sl_No],[Division_Code],[Product_Code],[Despatch_Qty],[Product_Sale_Unit],[productc],[Productsaleunit]) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "','" + saleunit + "','" + prdid + "','" + prdtsampleunt + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (iReturn > 0)
            {
                return iReturn.ToString();
            }
            else
            {
                return "0";
            }
        }
        public string RecordHeadAdd_Upl(string sf_code, string divition_code, string transMonth, string transYear)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);
                //strQry = "SELECT ISNULL(MAX(sf_Sl_No),0)+1 FROM mas_salesforce WHERE Sf_Code !='admin'";
                //sf_sl_no = db.Exec_Scalar(strQry);

                //int transSlNo = this.RecordExistSampleDespatchHead(sf_code, Convert.ToString(Division_Code), transMonth, transYear);
                //if (transSlNo > 0)
                //{
                //    this.RecordDelete_SampleDespatchDetails(Convert.ToString(transSlNo));
                //    this.RecordDelete_SampleDespatchHead(Convert.ToString(transSlNo));
                //}

                strQry = " INSERT INTO [Trans_Sample_Despatch_Head]([Sf_Code] ,[Division_Code] ,[Trans_Month] ,[Trans_Year] ,[Created_Date]) " +
                       " VALUES ( '" + sf_code + "' , '" + Division_Code + "', '" + transMonth + "', '" + transYear + "', getdate()) ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (iReturn > 0)
            {
                strQry = "SELECT MAX(Trans_sl_No) FROM Trans_Sample_Despatch_Head";
                iReturn = db.Exec_Scalar(strQry);
            }
            return iReturn.ToString();
            //}
            //else
            //{
            //    return "Dup";
            //}

        }

        public string RecordDetailsAddsampleinsert_Upl(string TransSlNo, string sf_code, string productCode, int Quantity, string saleunit, string prdid, string SamplePrice)
        {
            int iReturn = -1;
            string strSfCode = string.Empty;
            DB_EReporting db = new DB_EReporting();

            try
            {
                int Division_Code = -1;

                strQry = "select division_code from Mas_Salesforce_AM where Sf_Code = '" + sf_code + "' ";
                Division_Code = db.Exec_Scalar(strQry);

                strQry = " INSERT INTO [Trans_Sample_Despatch_Details]([Trans_sl_No],[Division_Code],[Product_Code],[Despatch_Qty],[Product_Sale_Unit],[productc],[Productsaleunit],Sample_Price) " +
                       " VALUES ( '" + TransSlNo + "' , '" + Division_Code + "', '" + productCode + "', '" + Quantity + "','" + saleunit + "','" + prdid + "','1','" + SamplePrice + "') ";

                iReturn = db.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (iReturn > 0)
            {
                return iReturn.ToString();
            }
            else
            {
                return "0";
            }
        }
        public DataSet Get_product_SlNo(string div_code, string Product_Name)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select Product_Code_SlNo from Mas_Product_Detail where Division_Code='" + div_code + "' and Product_Detail_Name like '%" + Product_Name + "%' and Product_Active_Flag=0 ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public DataSet sampleAckneedmgr(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select Prod_SampleQty_Validation_Needed from Admin_Setups_MGR where Division_Code='" + div_code + "'";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public DataSet sampleAckneedbase(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select Prod_SampleQty_Validation_Needed from Admin_Setups where Division_Code='" + div_code + "'";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public DataSet Get_product_SlNo(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select Product_Code_SlNo,sample_erp_code from Mas_Product_Detail where Division_Code='" + div_code + "' and Product_Active_Flag=0 ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public DataSet sampleAck(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = "select sample_Ack from Setup_Others where Division_Code='" + div_code + "' ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public DataSet GetSampleNotification(string div_code, string cdate)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsSF = null;
            strQry = " Exec GetSampleNotification '" + div_code + "','" + cdate + "'  ";

            try
            {
                dsSF = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSF;
        }
        public int InsertPushNotification_Sample(int div_code, string sf_codes, string sf_names, string day1, string day2)
        {
            DB_EReporting db_ER = new DB_EReporting();

            int iReturn = -1;

            int trans_sl_no = -1;

            strQry = "SELECT ISNULL(MAX(Trans_Sl_No),0)+1 FROM Mas_Notification";
            trans_sl_no = db_ER.Exec_Scalar(strQry);

            strQry = "Insert into Mas_Notification (Trans_Sl_No,Division_Code,SF_Code,SF_Name,Notification_Message,Notification_Sent_Date,Notification_From_Date,Notification_To_Date) values('" + trans_sl_no + "','" + div_code + "','" + sf_codes + "','" + sf_names + "','Sample Uploaded. Kindly do Master Sync - Sample Only',getdate(),'" + day1 + "','" + day2 + "') ";

            // iReturn = db_ER.ExecQry(strQry);


            try
            {
                iReturn = db_ER.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }
        public int RecordUpdate_Stock_Adjustment_Sample(string div_code, string sf_code, string sf_name, string gift_code, string gift_name, int month, int year, string Despatch_Qty, string Closing, string StckAdjust)
        {
            DB_EReporting db_ER = new DB_EReporting();
            int iReturn = -1;
            DataSet dsSF = null;

            try
            {
                strQry = "Insert into Sample_Stock_Adjustment (Sf_Code,Sf_Name,Division_Code,Created_Date,Trans_Month,Trans_Year,Product_Code,Product_Name,Despatch_Qty,Closing_Qty,Adjustment_Qty) values('" + sf_code + "','" + sf_name + "','" + div_code + "',getdate(),'" + month + "','" + year + "','" + gift_code + "','" + gift_name + "','" + Despatch_Qty + "','" + Closing + "','" + StckAdjust + "') ";
                iReturn = db_ER.ExecQry(strQry);

                strQry = "update b set despatch_qty=despatch_qty-'" + StckAdjust + "' from  Trans_Sample_Despatch_Head a, Trans_Sample_Despatch_Details b where " +
                      " a.trans_sl_no = b.trans_sl_no and a.sf_code = '" + sf_code + "' and productc = '" + gift_code + "' " +
                      " and Trans_Month ='" + month + "' and trans_year = '" + year + "' and a.division_code='" + div_code + "' ";


                iReturn = db_ER.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }

        public DataSet getsampleEntry(string div_code)
        {
            DB_EReporting db_ER = new DB_EReporting();

            DataSet dsDivision = null;


            strQry = "select sample_Ack from Setup_Others where Division_Code='" + div_code + "' and sample_Ack='N'";


            try
            {
                dsDivision = db_ER.Exec_DataSet(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsDivision;
        }

        public int InsertUpdateSample_AS_ON_Date(string sf_code, string div_code, string product_code, string Despatch_Qty)
        {
            DB_EReporting db_ER = new DB_EReporting();

            int iReturn = -1;

            int transSlNo = this.RecordExistSampleAson(sf_code, div_code, product_code);
            if (transSlNo > 0)
            {
                strQry = "UPDATE Trans_Sample_Stock_FFWise_AsonDate SET  Sample_AsonDate = CASE WHEN Sample_AsonDate < 0 THEN 0 ELSE Sample_AsonDate END + '" + Despatch_Qty + "' where cast(Division_Code as varchar) = '" + div_code + "' and SF_Code = '" + sf_code + "' and Prod_Detail_Sl_No = '" + product_code + "' ";
            }
            else
            {
                strQry = "Insert Trans_Sample_Stock_FFWise_AsonDate (SF_Code,Prod_Detail_Sl_No,Sample_AsonDate,Division_Code) values('" + sf_code + "','" + product_code + "','" + Despatch_Qty + "','" + div_code + "') ";
            }


            try
            {
                iReturn = db_ER.ExecQry(strQry);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iReturn;
        }

        public int RecordExistSampleAson(string sf_code, string div_code, string product_code)
        {

            int iTransSlNo = 0;
            try
            {
                DB_EReporting db = new DB_EReporting();

                strQry = "select count(Prod_Detail_Sl_No) as Prod_Detail_Sl_No from Trans_Sample_Stock_FFWise_AsonDate where cast(Division_Code as varchar) ='" + div_code + "' and SF_Code ='" + sf_code + "' and Prod_Detail_Sl_No = '" + product_code + "' ";
                iTransSlNo = db.Exec_Scalar(strQry);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iTransSlNo;
        }
        //public int RecordExistSampleAson(string sf_code, string div_code, string product_code)
        //{

        //    int iTransSlNo = 0;
        //    try
        //    {
        //        DB_EReporting db = new DB_EReporting();

        //        strQry = "select Sample_AsonDate,Prod_Detail_Sl_No from Trans_Sample_Stock_FFWise_AsonDate where cast(Division_Code as varchar) ='" + div_code + "'  and SF_Code ='" + sf_code + "'  and Prod_Detail_Sl_No = '" + product_code + "' ";
        //        iTransSlNo = db.Exec_Scalar(strQry);

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return iTransSlNo;
        //}
    }
}
