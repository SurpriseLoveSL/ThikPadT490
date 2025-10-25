using Opc.Ua.Client;
using Opc.Ua;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Web;
using System.Data.SqlClient;
using System.ComponentModel;
using static XLDataCovertA.models;
using System.Windows;
using System.Data;
using System.Windows.Documents;
using Microsoft.Win32;
using Org.BouncyCastle.Utilities;

namespace XLDataCovertA
{
    internal class models:INotifyPropertyChanged
    {
        #region  参数定义
        public struct stuData01 
        { 
           public string TimeStamp {  get; set; } 
           public string TagName {  get; set; }
           public string TagValue { get; set; }
        
           public string TagComment {  get; set; }

        }

        public struct csvFileData
        { 
            public string TagName { get; set; }

            public string TagAddr { get; set; }
            public string TagComment { get; set; }
        
        }
        private string _sqlselectTableName;
        public string sqlselectTableName
        {
            get { return _sqlselectTableName; } 
            set { _sqlselectTableName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("sqlselectTableName"));
            }
        
        }
        private string[] _sqlTables;
        public string[] sqlTables
        {
            get { return _sqlTables; }
            set
            {
                _sqlTables = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("sqlTables"));
            }
        }
        private string _sqlTableName;
        public string sqlTableName
        { 
            get { return _sqlTableName; }
            set { 
                _sqlTableName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("sqlTableName"));
            }
        }

        private string _sqlColumnName;
        public string sqlColumnName
        {
            get { return _sqlColumnName; }
            set { 
                    _sqlColumnName = value;
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs("sqlColumnName"));
                }
        }
        private string _sqlColumnType;
        public string sqlColumnType
        {
            get { return _sqlColumnType; }
            set
            {
                _sqlColumnType = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("sqlColumnType"));
            }
        }
        private string _sqlColumnIsNull;
        public string sqlColumnIsNull
        {
            get { return _sqlColumnIsNull; }
            set
            {
                _sqlColumnIsNull = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("sqlColumnIsNull"));
            }
        }
        private List<stuData01> _stuData01s;
        public  List<stuData01> stuData01s {
            get { return _stuData01s; }
            set {  _stuData01s = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("stuData01s"));
            }
                }

        private List<csvFileData> _csvData01s;
        public List<csvFileData> csvData01s
        { 
            get { return _csvData01s; }
            set { _csvData01s = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("csvData01s"));
            }
        }

        private sqlTableColumn _sqlColumn;
        public sqlTableColumn SqlColumn
        {
            get { return _sqlColumn; }
            set { 
                    _sqlColumn = value;
                    PropertyChanged?.Invoke(this,new PropertyChangedEventArgs("SqlColumn"));
                }
        }

        private List<sqlTableColumn> _sqlColumns;

        public List<sqlTableColumn> sqlColumns 
        {
            get { return _sqlColumns; }
            set { 
                    _sqlColumns = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("sqlColumns"));
                }
        }
        public List<stuData01> stuData02s { get; set; }

        public  baseCommand uCommand01 { get; set; }
        public baseCommand uCommand02 { get; set; }
        public baseCommand uCommand03 { get; set; }
        public baseCommand CommandOpenCsvFile { get; set; }
        public baseCommand CommandAddsqlColumn {  get; set; }

        public baseCommand CommandSqlCreateTable { get; set; }
        public baseCommand CommandGetSqlTable { get; set; }
        public baseCommand CommandInsertTable { get; set; }
        public  SqlConnection sqluconnection { get; set; }
        public static SqlCommand sqlcomm { get; set; }

        private baseSQLcon _uSQLcon;
        public baseSQLcon uSQLconn
        { 
            get { return _uSQLcon; } 
            set { _uSQLcon = value;} 
        }

        
        opcUAconnect uUAconnect;

        public event PropertyChangedEventHandler PropertyChanged;
        public baseReadFile ubaseReadFile { get; set; }

        private string _strCsvFileParh="";

        public string strCsvFileParh
        {
            get { return _strCsvFileParh; }
            set { 
                _strCsvFileParh = value; 
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs("strCsvFileParh"));
            }
        }


        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public models()
        {
            uCommand01 = new baseCommand()
            {
                doExcute = comannd01,
                doCanExcute = canExcute
            };
            uCommand02 = new baseCommand()
            {
                doExcute = comannd02,
                doCanExcute = canExcute
            };
            uCommand03 = new baseCommand()
            {
                doExcute = comannd03,
                doCanExcute = canExcute
            };
            CommandOpenCsvFile = new baseCommand()
            {
                doExcute = commandOpenCsvFile,
                doCanExcute = canExcute
            };
            CommandAddsqlColumn = new baseCommand()
            {
                doExcute = commandAddSqlColumn,
                doCanExcute = canExcute
            };
            CommandSqlCreateTable = new baseCommand()
            {
                doExcute = commandCreateTable,
                doCanExcute = canExcute
            };
            CommandGetSqlTable = new baseCommand()
            {
                doExcute = commandGetSqlTable,
                doCanExcute = canExcute
            };
            csvData01s = new List<csvFileData>();
            sqluconnection = baseSQLcon.openSQLconn();
            int i = 1;
            stuData01s = new List<stuData01>();
            stuData02s = new List<stuData01>();
            stuData01s.Clear();
            stuData02s.Clear();
            var uiu = new stuData01();
            for(i = 1; i < 1000; i++)
            {
                if (i < 10)
                    uiu.TagName = "Tag000" + i.ToString();
                if (i >= 10 & i < 100)
                    uiu.TagName = "Tag00" + i.ToString();
                if (i >= 100 & i < 1000)
                    uiu.TagName = "Tag0" + i.ToString();
                if (i >= 1000)
                    uiu.TagName = "Tag" + i.ToString();
                stuData01s.Add(uiu);
            }
            ubaseReadFile = new baseReadFile();
            uSQLconn = new baseSQLcon();
            SqlColumn = new sqlTableColumn();
            sqlColumns = new List<sqlTableColumn>();
        }

        public  void InitializeTimer()
        {
            System.Timers.Timer timer = new System.Timers.Timer(1000);
            timer.Elapsed += Timer_Elapsed;
            timer.AutoReset = true;
            timer.Enabled = true;
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            DataTable tb =new DataTable();
            tb.Columns.Add("TagTimeStamp",typeof(string));
            tb.Columns.Add("TagName", typeof(string));
            tb.Columns.Add("TagValue", typeof(string));
            
            foreach (stuData01 vr in stuData01s.ToList())
            {
                tb.Rows.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),vr.TagName,vr.TagValue);
               // baseSQLcon.updateSqlValue(sqluconnection, sqlcomm, vr.TagName, vr.TagValue);
            }
            baseSQLcon.updateSqlValue(sqluconnection,tb);
        }

        
        private  void Mi_Notification(MonitoredItem monitoredItem, MonitoredItemNotificationEventArgs e)
        {
            var item = e.NotificationValue as MonitoredItemNotification;
            var ia = monitoredItem.StartNodeId.ToString().Split('.');

            //List<stuData01> iaia = new List<stuData01>();
            //stuData01 stData=new stuData01();

            int i = 0;
            for (i = 0; i < stuData01s.Count; i++)
            {
                if (stuData01s[i].TagName == ia[2])
                {
                    stuData01 dii=new stuData01();
                    dii = stuData01s[i];
                    dii.TagValue = item.Value.ToString();
                    stuData01s[i] = dii;
                }
            }
                       
            //iaia.Add(stData);
            //stuData01s = new List<stuData01>();
            //stuData01s = stuData02s;
             
            Debug.Print(monitoredItem.StartNodeId.ToString() + ":" + item.Value);
        }

        public void comannd01(object obj)
        {
           
            if (strCsvFileParh.Substring((strCsvFileParh.Length - 3)>0?(strCsvFileParh.Length - 3):0) == "csv")
            {
                string[][] strings = ubaseReadFile.readFile(strCsvFileParh);
                List<csvFileData> d1s = new List<csvFileData>();
                d1s.Clear();
                foreach (string[] f in strings)
                {
                    csvFileData r = new csvFileData();
                    r.TagName = f[0];
                    r.TagAddr = f[1];
                    r.TagComment = f[2];
                    d1s.Add(r);
                }
                csvData01s = d1s;
            }
            else
                MessageBox.Show("请先择CSV文件", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void comannd02(object obj)
        {
            opcUAconnect.des += Mi_Notification;
            opcUAconnect.opcUA_Client();
            
        }
        public void comannd03(object obj)
        {

            InitializeTimer();
        }

        public void commandOpenCsvFile(object obj)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.DefaultExt = ".csv";
            openFileDialog.Filter = "CSV documents (.csv)|*.csv";
            bool? res = openFileDialog.ShowDialog();
            if (res==true)
            {
                strCsvFileParh = openFileDialog.FileName;
            }
        }
        public void commandAddSqlColumn(object obj)
        {
            if (!string.IsNullOrEmpty(sqlColumnName) & !string.IsNullOrEmpty(sqlColumnType) & !string.IsNullOrEmpty(sqlColumnIsNull))
            { 
                bool bf=false;
                var v = new List<sqlTableColumn>();
                if (sqlColumns.Count > 0)
                { 
                    foreach(var RT in sqlColumns)
                    {
                            v.Add(RT);
                        if(RT.ColumnName == sqlColumnName)
                            bf = true;
                    }
                }
                var up = new sqlTableColumn();
                if(!bf)
                {
                    up.ColumnName = sqlColumnName;
                    up.ColumnType = sqlColumnType; 
                    up.ColumnIsNull = sqlColumnIsNull;
                    v.Add(up); 
                }
                sqlColumns = v;
            }
        }
        public void commandCreateTable(object obj)
        {
            if ((!string.IsNullOrEmpty(sqlTableName)) & (sqlColumns.Count>0))
                uSQLconn.createTable(sqlTableName, sqlColumns);
        }
        public void commandGetSqlTable(object obj)
        {
            //string[] ta;
            sqlTables = uSQLconn.getSqlTables();
        }
        public void commandInsertTable(object obj)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("TableName",typeof(string));
            foreach(var t in csvData01s)
            {
                dt.Rows.Add(t.TagName);
            }
            uSQLconn.insertTable(sqlselectTableName,dt);
           
        }
        public bool canExcute(object obj)
        {
            return true;
        }
    }
}
