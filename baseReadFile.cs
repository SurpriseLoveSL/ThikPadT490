using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLDataCovertA
{
    internal class baseReadFile
    {
        public string strFilePath {  get; set; }
        public string strFileName { get; set; }

        
        public string[][] readFile(string filePath)
        { 
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            StreamReader streamReader = new StreamReader(fs);
            string strLine = "";
            string[][] csvValues =null;
            int n = 0;
            while ((strLine = streamReader.ReadLine()) != null) 
            {
                n++;
            }
            streamReader.BaseStream.Seek(0, SeekOrigin.Begin);
            csvValues=new string[n][];
            n = 0;
            while ((strLine = streamReader.ReadLine()) != null)
            {
                csvValues[n] = new string[3];
                csvValues[n] = strLine.Split(',');
                n++;
            }

            return csvValues;
           
        }
    }
}
