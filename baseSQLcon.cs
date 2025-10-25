using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Data;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using static XLDataCovertA.models;

namespace XLDataCovertA
{
    internal class baseSQLcon:INotifyPropertyChanged
    {
        public baseSQLcon()
        {
            var v1 = new List<string>();
            strDataType = new List<string>();
            v1.Clear();
            v1.Add("nvarchar(10)");
            v1.Add("nvarchar(20)");
            v1.Add("nvarchar(30)");
            v1.Add("nvarchar(40)");
            v1.Add("nvarchar(50)");
            v1.Add("nvarchar(60)");
            v1.Add("nvarchar(70)");
            strDataType = v1;

            var v2 = new List<string>();
            v2.Clear();
            v2.Add("null");
            v2.Add("not null");
            strIsNull = v2;
        }

        #region 批量更新
        static SqlConnection conn;

        public static SqlConnection openSQLconn()
        {
            try { 
                conn = new SqlConnection("Password=123456;User ID=sa;Initial Catalog=FMCS_DB;Data Source=192.168.0.101");
                if(conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                }
              return conn;
            }
            catch (Exception ex) 
            {
                Debug.Print(ex.Message.ToString());
                return null;
            }
        }

        public static void updateSqlValue(SqlConnection cn, DataTable dt)
        {
            string strconn = "IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tempTableName]') AND type in (N'U')) CREATE TABLE[dbo].[tempTableName] (uDateTime nchar(40),uTagName nchar(50),uValues nchar(10))";
            using (SqlCommand cmd = new SqlCommand(strconn, cn))
            {
                cmd.ExecuteNonQuery();
            }

            using (SqlBulkCopy ubulk = new SqlBulkCopy(cn))
            {
                ubulk.DestinationTableName = "tempTableName";
                ubulk.ColumnMappings.Add("TagName", "uTagName");// 主键列映射
                ubulk.ColumnMappings.Add("TagTimeStamp", "uDateTime"); // 需要更新列映射
                ubulk.ColumnMappings.Add("TagValue", "uValues");

                ubulk.WriteToServer(dt); // 执行批量更新操
            }

            strconn = "MERGE INTO demoTable AS target USING tempTableName AS source ON target.uTagName = source.uTagName WHEN MATCHED THEN UPDATE SET target.uDateTime = source.uDateTime,target.uValues = source.uValues;";
            using (SqlCommand cmd = new SqlCommand(strconn, cn))
            {
                cmd.ExecuteNonQuery();
            }
            strconn = "drop table tempTableName";
            using (SqlCommand cmd = new SqlCommand(strconn, cn))
            {
                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region 正常功能

        private List<string> _strDataType;

        

        public List<string>  strDataType
        {
            get 
            { 
                return _strDataType; 
            }
            set 
            { 
                _strDataType = value; 
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs("strDataType"));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private List<string> _strIsNull;
        public List<string> strIsNull
        {
            get 
            { 
                return _strIsNull; 
            }
            set
            {
                _strIsNull = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("strIsNull"));
            }
        }

        public void createTable(string strTableName,List<sqlTableColumn> sqlList)
        {
            if((!string.IsNullOrEmpty(strTableName))&sqlList.Count>0)
            { 
                SqlConnection cj;
                string strTable="";
                int i = 0;
                for (i = 0; i < sqlList.Count; i++)
                {
                    if (i<sqlList.Count-1)
                        strTable += sqlList[i].ColumnName + " " + sqlList[i].ColumnType + " " + sqlList[i].ColumnIsNull + ",";
                    else
                        strTable += sqlList[i].ColumnName + " " + sqlList[i].ColumnType + " " + sqlList[i].ColumnIsNull;
                }

                cj = new SqlConnection("Password=123456;User ID=sa;Initial Catalog=FMCS_DB;Data Source=192.168.0.101");
                cj.Open();
                string strconn = "IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].["+ strTableName + "]') AND type in (N'U')) CREATE TABLE[dbo].["+ strTableName + "] ("+ strTable + ")";
                using (SqlCommand cmd = new SqlCommand(strconn, cj))
                {
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                }
            
                cj.Close();
                cj.Dispose();
            }
        }

        public string[] getSqlTables()
        {
            SqlConnection cj;
            cj = new SqlConnection("Password=123456;User ID=sa;Initial Catalog=FMCS_DB;Data Source=192.168.0.101");
            cj.Open();
            SqlCommand sqlCommand = new SqlCommand("select TABLE_NAME from INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = 'FMCS_DB'", cj);
            string[] restables=null;

            using(SqlDataReader reader = sqlCommand.ExecuteReader()) 
            {
                if (reader.HasRows)
                { 
                    
                    int i = 0;
                    while(reader.Read()) 
                    {
                        i++;
                    }
                    restables = new string[i];
                }
            }
            using (SqlDataReader reader = sqlCommand.ExecuteReader())
            {
                
                if (reader.HasRows)
                {
                    int i = 0;
                    while (reader.Read())
                    {
                        restables[i] = reader[0].ToString();
                        i++;
                    }
                }
            }
            //SqlDataReader dReader = 
            return restables;
        }

        public void insertTable(string tbn,DataTable tb)
        {
            SqlConnection cj;
            cj = new SqlConnection("Password=123456;User ID=sa;Initial Catalog=FMCS_DB;Data Source=192.168.0.101");
            cj.Open();
            using (SqlBulkCopy ubulk = new SqlBulkCopy(cj))
            {
                ubulk.DestinationTableName = tbn;
                ubulk.ColumnMappings.Add("TagName", "uTagName");// 主键列映射


                ubulk.WriteToServer(tb); // 执行批量更新操
            }
        }
        #endregion
    }


    public class sqlTableColumn : INotifyPropertyChanged
    {
        private string _ColumnName;
        public string ColumnName
        {
            get { return _ColumnName; }
            set
            {
                _ColumnName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ColumnName"));
            }
        }
        private string _ColumnType;
        public string ColumnType
        {
            get { return _ColumnType; }
            set
            {
                _ColumnType = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ColumnType"));
            }
        }
        private string _ColumnIsNull;
        public string ColumnIsNull
        {
            get { return _ColumnIsNull; }
            set
            {
                _ColumnIsNull = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ColumnIsNull"));
            }
        }

        public  event PropertyChangedEventHandler PropertyChanged;
    }
}
