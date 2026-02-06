using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Text;

namespace excel2json
{
    /// <summary>
    /// 针对 TypeDef.xlsx 生成 Go 枚举的专用生成器
    /// </summary>
    class GOTypeDefineGenerator
    {
        struct EnumField
        {
            public string name;  // 枚举名称
            public int value;    // 枚举值
            public string comment; // 注释
        }

        string mCode;
        int mHeaderRows = 0;
        public string code
        {
            get
            {
                return this.mCode;
            }
        }

        /// <summary>
        /// 构造函数：解析 TypeDef.xlsx 并生成 Go 枚举代码
        /// </summary>
        /// <param name="excelName">Excel 文件名（不含后缀）</param>
        /// <param name="excel">Excel 加载器实例</param>
        /// <param name="excludePrefix">排除前缀</param>
        public GOTypeDefineGenerator(string excelName, ExcelLoader excel, string excludePrefix, int header)
        {
            mHeaderRows = header;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("// Auto Generated Code By excel2json");
            sb.AppendLine("// https://neil3d.gitee.io/coding/excel2json.html");
            sb.AppendLine($"// Generate From {excelName}.xlsx");
            sb.AppendLine();

            sb.AppendLine("package config");

            // 遍历 Sheets，找到 TypeDef 表
            foreach (DataTable sheet in excel.Sheets)
            {
                sb.Append(_generateTypeDefEnum(sheet, excludePrefix));
            }

            mCode = sb.ToString();
        }

        /// <summary>
        /// 生成 TypeDef 表的 Go 枚举代码  格式1
        /// </summary>
        private string _generateTypeDefEnum2(DataTable sheet, string excludePrefix)
        {
            if (sheet.Columns.Count == 0 || sheet.Rows.Count < 2)
                return "";

            // 提取字段定义（假设：第一行=字段名，第二行=字段类型，第三行=注释）
            List<EnumField> enumFields = new List<EnumField>();
            DataRow nameRow = sheet.Rows[0];    // 枚举名称行
            DataRow valueRow = sheet.Rows[1];   // 枚举值行
            DataRow commentRow = sheet.Rows[2]; // 注释行

            foreach (DataColumn column in sheet.Columns)
            {
                string columnName = column.ToString();
                // 过滤排除前缀的列
                if (!string.IsNullOrEmpty(excludePrefix) && columnName.StartsWith(excludePrefix))
                    continue;

                // 解析枚举值（确保是整数）
                if (!int.TryParse(valueRow[column].ToString(), out int enumValue))
                    continue;

                enumFields.Add(new EnumField
                {
                    name = nameRow[column].ToString().Trim(),
                    value = enumValue,
                    comment = commentRow[column].ToString().Trim()
                });
            }

            // 生成 Go 枚举代码
            StringBuilder sb = new StringBuilder();
            // 包名可自定义，这里默认用 typedef

            sb.AppendLine();
            sb.AppendLine("// TypeDef 枚举定义");
            sb.AppendFormat("type {0} int", sheet.TableName);
            sb.AppendLine();
            sb.AppendLine("const (");

            foreach (var field in enumFields)
            {
                if (string.IsNullOrWhiteSpace(field.name))
                    continue;

                // Go 枚举规范：大写开头，注释换行
                sb.AppendFormat("\t{0}{1} TypeDef = {2}",
                    sheet.TableName, _toGoEnumName(field.name), field.value);
                if (!string.IsNullOrWhiteSpace(field.comment))
                {
                    sb.AppendLine($" // {field.comment}");
                }
                else
                {
                    sb.AppendLine();
                }
            }

            sb.AppendLine(")");
            sb.AppendLine();

            // 可选：生成 String() 方法（枚举转字符串）
            sb.AppendLine("// String 实现 TypeDef 的字符串序列化");
            sb.AppendLine("func (t TypeDef) String() string {");
            sb.AppendLine("\tswitch t {");
            foreach (var field in enumFields)
            {
                if (string.IsNullOrWhiteSpace(field.name))
                    continue;
                sb.AppendFormat("\tcase {0}:", _toGoEnumName(field.name));
                sb.AppendLine();
                sb.AppendFormat("\t\treturn \"{0}\"", field.name);
                sb.AppendLine();
            }
            sb.AppendLine("\tdefault:");
            sb.AppendLine("\t\treturn \"unknown\"");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        /// <summary>
        /// 生成 TypeDef 表的 Go 枚举代码 格式2
        /// </summary>
        private string _generateTypeDefEnum(DataTable sheet, string excludePrefix)
        {
            if (sheet.Columns.Count == 0 || sheet.Rows.Count < 2)
                return "";
            string TableName = GetValidGoTypeName(sheet.TableName);
            List<EnumField> enumFields = new List<EnumField>();

            for (int rowIndex = mHeaderRows - 1; rowIndex < sheet.Rows.Count; rowIndex++)
            {
                DataRow row = sheet.Rows[rowIndex];

                string enumName = row[0]?.ToString()?.Trim() ?? "";
                if (string.IsNullOrEmpty(enumName) || (excludePrefix.Length > 0 && enumName.StartsWith(excludePrefix)))
                {
                    continue;
                }
                // 解析枚举值（B列），非数字则跳过
                if (!int.TryParse(row[1]?.ToString()?.Trim() ?? "", out int enumValue))
                {
                    continue;
                }
                // 提取注释（C列）
                string enumComment = row[2]?.ToString()?.Trim() ?? "";

                enumFields.Add(new EnumField
                {
                    name = enumName,
                    value = enumValue,
                    comment = enumComment
                });
            }

            // 生成 Go 枚举代码
            StringBuilder sb = new StringBuilder();
            sb.AppendLine();

            sb.AppendFormat("type {0} int", TableName);
            sb.AppendLine();
            sb.AppendLine("const (");

            foreach (var field in enumFields)
            {
                if (string.IsNullOrWhiteSpace(field.name))
                    continue;

                // Go 枚举规范：大写开头，注释换行
                string TypeName = string.Concat(TableName, "_", _toGoEnumName(field.name));
                sb.AppendFormat("\t{0} {1} = {2}",
                    TypeName, TableName, field.value);
                if (!string.IsNullOrWhiteSpace(field.comment))
                {
                    sb.AppendLine($" // {field.comment}");
                }
                else
                {
                    sb.AppendLine();
                }
            }

            sb.AppendLine(")");
            sb.AppendLine();

            // 可选：生成 String() 方法（枚举转字符串）
            sb.AppendLine($"// String 实现 {TableName} 的字符串序列化");
            sb.AppendFormat("func (t {0}) String() string {{", TableName); // }} 是}的转义，避免和Format占位符冲突
            sb.AppendLine();
            sb.AppendLine("\tswitch t {");
            foreach (var field in enumFields)
            {
                if (string.IsNullOrWhiteSpace(field.name))
                    continue;
                string TypeName = string.Concat(TableName, "_", _toGoEnumName(field.name));
                sb.AppendFormat("\tcase {0}:", TypeName);
                sb.AppendLine();
                sb.AppendFormat("\t\treturn \"{0}\"", _toGoEnumName(field.name));
                sb.AppendLine();
            }
            sb.AppendLine("\tdefault:");
            sb.AppendLine("\t\treturn \"unknown\"");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }


        // 辅助方法1：规范化Sheet名称为Go合法标识符（解决特殊字符/空格/数字开头问题）
        private string GetValidGoTypeName(string sheetName)
        {
            if (string.IsNullOrWhiteSpace(sheetName))
                return "TypeDef";

            // 步骤1：替换所有非字母/数字/下划线的字符为下划线
            StringBuilder validName = new StringBuilder();
            foreach (char c in sheetName)
            {
                if (char.IsLetter(c) || char.IsDigit(c) || c == '_')
                {
                    validName.Append(c);
                }
                else
                {
                    validName.Append('_');
                }
            }

            string result = validName.ToString();

            // 步骤2：确保首字符是字母（Go标识符不能以数字/下划线开头）
            if (result.Length == 0)
                return "TypeDef";

            if (char.IsDigit(result[0]) || result[0] == '_')
            {
                result = "T_" + result; // 补前缀字母
            }

            // 步骤3：首字母大写（Go类型名规范）
            result = char.ToUpper(result[0]) + result.Substring(1);

            return result;
        }


        /// <summary>
        /// 转换为符合 Go 规范的枚举名称（首字母大写，移除特殊字符）
        /// </summary>
        private string _toGoEnumName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Unknown";

            // 简单处理：首字母大写，替换空格/下划线为驼峰
            name = name.Trim().Replace("_", " ").Replace("-", " ");
            string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder sb = new StringBuilder();
            foreach (var part in parts)
            {
                if (part.Length > 0)
                {
                    sb.Append(char.ToUpper(part[0]));
                    if (part.Length > 1)
                        sb.Append(part.Substring(1).ToLower());
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 保存 Go 枚举代码到文件
        /// </summary>
        public void SaveToFile(string filePath, Encoding encoding)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (TextWriter writer = new StreamWriter(fs, encoding))
            {
                writer.Write(mCode);
            }
        }
    }
}