using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace excel2json
{
    internal class GODefineGenerator
    {
        struct FieldDef
        {
            public string name;
            public string type;
            public string comment;
        }

        string mCode;

        public string code
        {
            get
            {
                return this.mCode;
            }
        }

        public GODefineGenerator(string excelName, ExcelLoader excel, string excludePrefix)
        {
            //-- 创建代码字符串
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("//");
            sb.AppendLine("// Auto Generated Code By excel2json");
            sb.AppendLine("// https://neil3d.gitee.io/coding/excel2json.html");
            sb.AppendLine("// 1. 每个 Sheet 形成一个 Struct 定义, Sheet 的名称作为 Struct 的名称");
            sb.AppendLine("// 2. 表格约定：第一行是变量名称，第二行是变量类型");
            sb.AppendLine();
            sb.AppendFormat("// Generate From {0}.xlsx", excelName);
            sb.AppendLine();
            sb.AppendLine();

            sb.AppendLine("package config");

            sb.AppendLine();
            sb.AppendLine("import (");
            sb.AppendLine("\t\"encoding/json\"");
            sb.AppendLine("\t\"os\"");
            sb.AppendLine("\t\"fmt\"");
            sb.AppendLine(")");
            sb.AppendLine();

            List<string> sheetNames = new List<string>();



            for (int i = 0; i < excel.Sheets.Count; i++)
            {
                DataTable sheet = excel.Sheets[i];

                string sheetCode = _exportSheet(sheet, excludePrefix);
                if (!string.IsNullOrEmpty(sheetCode))
                {
                    sb.Append(sheetCode);
                    sheetNames.Add(sheet.TableName);
                }

              //  sb.Append(_exportSheet(sheet, excludePrefix));
            }

            // 为每个Sheet生成加载函数
            foreach (string sheetName in sheetNames)
            {
                sb.Append(_generateLoadFunction(sheetName));
                sb.Append(_generateGetByIDFunction(sheetName));
            }

            sb.AppendLine();
            sb.AppendLine("// End of Auto Generated Code");

            mCode = sb.ToString();
        }

        private string _exportSheet(DataTable sheet, string excludePrefix)
        {
            if (sheet.Columns.Count < 0 || sheet.Rows.Count < 2)
                return "";

            string sheetName = sheet.TableName;
            if (excludePrefix.Length > 0 && sheetName.StartsWith(excludePrefix))
                return "";

            // get field list
            List<FieldDef> fieldList = new List<FieldDef>();
            DataRow typeRow = sheet.Rows[0];
            DataRow commentRow = sheet.Rows[1];

            foreach (DataColumn column in sheet.Columns)
            {
                // 过滤掉包含指定前缀的列
                string columnName = column.ToString();
                if (excludePrefix.Length > 0 && columnName.StartsWith(excludePrefix))
                    continue;

                FieldDef field;
                field.name = column.ToString();
                field.type = typeRow[column].ToString();
                field.comment = commentRow[column].ToString();

                fieldList.Add(field);
            }

            // export as string
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("type {0} struct\r\n{{", sheet.TableName);
            sb.AppendLine();

            foreach (FieldDef field in fieldList)
            {
               // sb.AppendFormat("\t{1} {0} // {2}", field.type, field.name, field.comment);
                sb.AppendFormat("\t{1} {0} `json:\"{1}\"` // {2}",field.type, field.name, field.comment);
                sb.AppendLine();
            }

            sb.Append('}');
            sb.AppendLine();
            sb.AppendLine();

            // 2. 生成该结构体的全局数组
            string arrayName = $"{sheetName}List";
            sb.AppendFormat("var {0} []{1}", arrayName, sheetName);
            sb.AppendLine();
            // 3. 生成ID映射的Map（Key为int类型，Value为结构体指针）
            string mapName = $"{sheetName}Map";
            sb.AppendFormat("var {0} map[int]*{1}\n\n", mapName, sheetName);

            
            sb.AppendLine();

            return sb.ToString();
        }

        /// <summary>
        /// 生成加载JSON配置的函数
        /// </summary>
        private string _generateLoadFunction(string sheetName)
        {
            StringBuilder sb = new StringBuilder();

            // 函数名：Load + Sheet名 + Config
            string funcName = $"Load{sheetName}Config";
            // 数组名
            string arrayName = $"{sheetName}List";
            // JSON文件名（默认和Sheet名一致）
            string jsonFileName = $"{sheetName}.json";

            string mapName = $"{sheetName}Map";

            sb.AppendFormat("func {0}(jsonFilePath string) error {{", funcName);
            sb.AppendLine();

            // 函数内部逻辑：读取文件 -> 反序列化JSON -> 填充数组
            sb.AppendLine("\t// 读取JSON文件内容");
            sb.AppendLine("\tfileData, err := os.ReadFile(jsonFilePath)");
            sb.AppendLine("\tif err != nil {");
            sb.AppendFormat("\t\treturn fmt.Errorf(\"读取{0}配置文件失败: %w\", err)", sheetName);
            sb.AppendLine("\t}");
            sb.AppendLine();

            sb.AppendLine("\t// 反序列化JSON到数组");
            sb.AppendFormat("\terr = json.Unmarshal(fileData, &{0})", arrayName);
            sb.AppendLine();
            sb.AppendLine("\tif err != nil {");
            sb.AppendFormat("\t\treturn fmt.Errorf(\"解析{0}配置JSON失败: %w\", err)", sheetName);
            sb.AppendLine("\t}");
            sb.AppendLine();

            // 3. 初始化Map并填充数据（如果存在Map定义）
            sb.AppendLine($"\t// 初始化{sheetName}Map并填充数据");
            sb.AppendFormat("\t{0} = make(map[int]*{1}, len({2}))", mapName, sheetName, arrayName);
            sb.AppendLine();
            sb.AppendFormat("\tfor idx := range {0} {{", arrayName);
            sb.AppendLine();
            sb.AppendFormat("\t\titem := &{0}[idx]", arrayName);
            sb.AppendLine();
            sb.AppendFormat("\t\t{0}[item.ID] = item", mapName);
            sb.AppendLine("\t}");
            sb.AppendLine();

            sb.AppendFormat("\tfmt.Printf(\"成功加载{0}配置，共%d条数据\\n\", len({1}))", sheetName, arrayName);
            sb.AppendLine("\treturn nil");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine();

            return sb.ToString();
        }

        /// <summary>
        /// 生成根据ID查询数据的方法
        /// </summary>
        private string _generateGetByIDFunction(string sheetName)
        {
            string funcName = $"Get{sheetName}ByID";
            string mapName = $"{sheetName}Map";
            string returnType = sheetName;

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("func {0}(id int) *{1} {{", funcName, returnType);
            sb.AppendLine();

            // 1. 从Map中查询数据
            sb.AppendFormat("\titem, exists := {0}[id]", mapName);
            sb.AppendLine();
            sb.AppendLine("\tif !exists {");
            sb.AppendLine($"\t\tfmt.Printf(\"警告：{sheetName}配置中未找到ID为%d的数据\\n\", id)");
            sb.AppendLine("\t\treturn nil");
            sb.AppendLine("\t}");
            sb.AppendLine();

            // 2. 返回查询结果
            sb.AppendLine("\treturn item");
            sb.AppendLine("}");
            sb.AppendLine();

            return sb.ToString();
        }

        public void SaveToFile(string filePath, Encoding encoding)
        {
            //-- 保存文件
            using (FileStream file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                using (TextWriter writer = new StreamWriter(file, encoding))
                    writer.Write(mCode);
            }
        }

    }

}
