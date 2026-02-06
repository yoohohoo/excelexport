using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace excel2json
{

    internal partial class CSTypeDefineGenerator // 可整合到你的C#生成类中
    {
        // 枚举字段结构（和之前保持一致）
        struct EnumField
        {
            public string name;    // 枚举名称（A列）
            public int value;      // 枚举值（B列）
            public string comment; // 枚举注释（C列）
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
        public CSTypeDefineGenerator(string excelName, ExcelLoader excel, string excludePrefix, int header)
        {
            mHeaderRows = header;
            //-- 创建代码字符串
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("//");
            sb.AppendLine("// Auto Generated Code By excel2json");
            sb.AppendLine("// https://neil3d.gitee.io/coding/excel2json.html");
            sb.AppendLine("// 1. 每个 Sheet 形成一个 Struct 定义, Sheet 的名称作为 Struct 的名称");
            sb.AppendLine("// 2. 表格约定：第一行是变量名称，第二行是变量类型, 第三行是注释");
            sb.AppendLine();
            sb.AppendFormat("// Generate From {0}.xlsx", excelName);
            sb.AppendLine();
            sb.AppendLine();

            for (int i = 0; i < excel.Sheets.Count; i++)
            {
                DataTable sheet = excel.Sheets[i];
                sb.Append(_generateTypeDefEnumForCSharp(sheet, excludePrefix));
            }

            sb.AppendLine();
            sb.AppendLine("// End of Auto Generated Code");

            mCode = sb.ToString();
        }

        /// <summary>
        /// 基于TypeDef.xlsx的Sheet生成C#枚举代码
        /// </summary>
        /// <param name="sheet">Excel Sheet数据</param>
        /// <param name="excludePrefix">排除前缀</param>
        /// <returns>生成的C#枚举代码字符串</returns>
        private string _generateTypeDefEnumForCSharp(DataTable sheet, string excludePrefix)
        {
            // 1. 校验Sheet有效性：至少4行（3行表头+1行数据）、至少3列（A/B/C）
            if (sheet == null || sheet.Rows.Count < 4 || sheet.Columns.Count < 3)
                return "// 无效的TypeDef Sheet：行数不足4行或列数不足3列\n";

            // 2. 规范化枚举类型名（符合C# Pascal命名规范，处理特殊字符）
            string enumTypeName = GetValidCSharpEnumName(sheet.TableName);

            // 3. 提取枚举数据（从第4行开始，rowIndex=3）
            List<EnumField> enumFields = new List<EnumField>();
            for (int rowIndex = mHeaderRows-1; rowIndex < sheet.Rows.Count; rowIndex++)
            {
                DataRow row = sheet.Rows[rowIndex];

                // 过滤空名称或带排除前缀的枚举
                string enumName = row[0]?.ToString()?.Trim() ?? "";
                if (string.IsNullOrEmpty(enumName) ||
                    (!string.IsNullOrEmpty(excludePrefix) && enumName.StartsWith(excludePrefix)))
                {
                    continue;
                }

                // 解析枚举值（B列，索引1），非数字则跳过
                if (!int.TryParse(row[1]?.ToString()?.Trim() ?? "", out int enumValue))
                {
                    continue;
                }

                // 提取注释（C列，索引2）
                string enumComment = row[2]?.ToString()?.Trim() ?? "";

                enumFields.Add(new EnumField
                {
                    name = enumName,
                    value = enumValue,
                    comment = enumComment
                });
            }

            // 无有效枚举数据则返回提示
            if (enumFields.Count == 0)
                return $"// {sheet.TableName} 无有效枚举数据\n";

            // 4. 生成C#枚举代码
            StringBuilder sb = new StringBuilder();
            // 添加必要的命名空间引用注释（提示用户）
            sb.AppendLine("// 需引用：using System.ComponentModel;");
            sb.AppendLine();

            // 定义枚举（默认int类型，可改为byte/short等）
            sb.AppendFormat("public enum {0} : int", enumTypeName);
            sb.AppendLine();
            sb.AppendLine("{");

            // 生成枚举成员（带Description特性存储注释）
            foreach (var field in enumFields)
            {
                if (string.IsNullOrWhiteSpace(field.name))
                    continue;

                // 转换为C#规范的枚举成员名（Pascal命名）
                string csharpEnumMemberName = _toCSharpEnumMemberName(field.name);

                // 添加Description特性（有注释时）
                if (!string.IsNullOrWhiteSpace(field.comment))
                {
                    sb.AppendLine($"\t/// <summary>");
                    sb.AppendLine($"\t/// {field.comment}");
                    sb.AppendLine($"\t/// </summary>");
                    sb.AppendLine($"\t[Description(\"{field.comment}\")]");
                }

                // 枚举成员（指定值）
                sb.AppendFormat("\t{0} = {1},", csharpEnumMemberName, field.value);
                sb.AppendLine();
            }

            sb.AppendLine("}");
            sb.AppendLine();

            // 可选：生成枚举扩展方法（方便通过值/名称获取注释）
            sb.AppendLine("/// <summary>");
            sb.AppendLine("/// " + enumTypeName + " 枚举扩展方法");
            sb.AppendLine("/// </summary>");
            sb.AppendLine("public static class " + enumTypeName + "Extensions");
            sb.AppendLine("{");
            sb.AppendLine("\t/// <summary>");
            sb.AppendLine("\t/// 获取枚举成员的描述（Description特性）");
            sb.AppendLine("\t/// </summary>");
            sb.AppendLine("\t/// <param name=\"enumValue\">枚举值</param>");
            sb.AppendLine("\t/// <returns>描述文本</returns>");
            sb.AppendLine("\tpublic static string GetDescription(this " + enumTypeName + " enumValue)");
            sb.AppendLine("\t{");
            sb.AppendLine("\t\tvar field = enumValue.GetType().GetField(enumValue.ToString());");
            sb.AppendLine("\t\tif (field == null) return enumValue.ToString();");
            sb.AppendLine("\t\tvar attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));");
            sb.AppendLine("\t\treturn attribute != null ? attribute.Description : enumValue.ToString();");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        /// <summary>
        /// 规范化枚举类型名（符合C# Pascal命名规范，处理特殊字符）
        /// </summary>
        private string GetValidCSharpEnumName(string sheetName)
        {
            if (string.IsNullOrWhiteSpace(sheetName))
                return "TypeDef";

            // 步骤1：替换所有非字母/数字的字符为下划线
            StringBuilder validName = new StringBuilder();
            foreach (char c in sheetName)
            {
                if (char.IsLetter(c) || char.IsDigit(c))
                {
                    validName.Append(c);
                }
                else
                {
                    validName.Append('_');
                }
            }

            string result = validName.ToString();

            // 步骤2：确保首字符是字母（C#标识符不能以数字开头）
            if (result.Length == 0)
                return "TypeDef";

            if (char.IsDigit(result[0]))
            {
                result = "T_" + result; // 补前缀字母
            }

            // 步骤3：转为Pascal命名（首字母大写，后续单词首字母大写）
            result = result.Trim('_');
            if (result.Length == 0)
                return "TypeDef";

            // 处理下划线分隔的名称（如 hero_type → HeroType）
            string[] parts = result.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder pascalName = new StringBuilder();
            foreach (var part in parts)
            {
                if (part.Length > 0)
                {
                    pascalName.Append(char.ToUpper(part[0]));
                    if (part.Length > 1)
                        pascalName.Append(part.Substring(1).ToLower());
                }
            }

            return pascalName.ToString();
        }

        /// <summary>
        /// 转换为符合C#规范的枚举成员名（Pascal命名）
        /// </summary>
        private string _toCSharpEnumMemberName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Unknown";

            // 处理下划线/空格分隔的名称（如 zhanshi → Zhanshi，hero_type → HeroType）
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

            string memberName = sb.ToString();
            // 避免C#关键字冲突（如 if/else 等）
            if (IsCSharpKeyword(memberName))
            {
                memberName = "@" + memberName;
            }

            return memberName;
        }

        /// <summary>
        /// 简单判断是否为C#关键字（避免枚举成员名冲突）
        /// </summary>
        private bool IsCSharpKeyword(string name)
        {
            var keywords = new HashSet<string>
            {
                "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
                "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
                "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
                "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is",
                "lock", "long", "namespace", "new", "null", "object", "operator", "out", "override",
                "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte",
                "sealed", "short", "sizeof", "stackalloc", "static", "string", "struct", "switch",
                "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe",
                "ushort", "using", "virtual", "void", "volatile", "while"
            };
            return keywords.Contains(name.ToLower());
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