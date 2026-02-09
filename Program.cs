using CommandLine;
using ExcelDataReader.Log;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;


namespace excel2json
{
    /// <summary>
    /// 应用程序
    /// </summary>
    sealed partial class Program
    {
        /// <summary>
        /// 应用程序入口
        /// </summary>
        /// <param name="args">命令行参数</param>
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length <= 0)
            {
                //-- GUI MODE ----------------------------------------------------------
                Console.WriteLine("Launch excel2json GUI Mode...");
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new GUI.MainForm());
            }
            else
            {
                //-- COMMAND LINE MODE -------------------------------------------------

                //-- 分析命令行参数
                //var options = new Options();
                //var parser = new CommandLine.Parser(with => with.HelpWriter = Console.Error);

                //if (parser.ParseArgumentsStrict(args, options, () => Environment.Exit(-1)))
                //{
                //    //-- 执行导出操作
                //    try
                //    {
                //        DateTime startTime = DateTime.Now;
                //        Run(options);
                //        //-- 程序计时
                //        DateTime endTime = DateTime.Now;
                //        TimeSpan dur = endTime - startTime;
                //        Console.WriteLine(
                //            string.Format("[{0}]：\tConversion complete in [{1}ms].",
                //            Path.GetFileName(options.ExcelPath),
                //            dur.TotalMilliseconds)
                //            );
                //    }
                //    catch (Exception exp)
                //    {
                //        Console.WriteLine("Error: " + exp.Message);
                //    }
                //}


                // 你的 Program 类内部相关代码
                var options = new Options(); // 外层变量（若后续无其他用途，可直接删除，见方案2）
                var parser = new CommandLine.Parser(with => with.HelpWriter = Console.Error);

                // 修正：解析参数
                var parseResult = parser.ParseArguments<Options>(args);

                // 修正：内层参数名改为 parsedOptions，避免与外层 options 冲突
                parseResult.WithParsed(parsedOptions =>
                {
                    //-- 执行导出操作
                    try
                    {
                        DateTime startTime = DateTime.Now;
                        Run(parsedOptions); // 注意：这里也要改为 parsedOptions
                                            //-- 程序计时
                        DateTime endTime = DateTime.Now;
                        TimeSpan dur = endTime - startTime;
                        Console.WriteLine(
                            string.Format("[{0}]：\tConversion complete in [{1}ms].",
                            Path.GetFileName(parsedOptions.ExcelPath), // 这里也改为 parsedOptions
                            dur.TotalMilliseconds)
                        );
                    }
                    catch (Exception exp)
                    {
                        Console.WriteLine("Error: " + exp.Message);
                    }
                })
                .WithNotParsed(errors =>
                {
                    Environment.Exit(-1);
                });
            }// end of else
        }

        /// <summary>
        /// 根据命令行参数，执行Excel数据导出工作
        /// </summary>
        /// <param name="options">命令行参数</param>
        private static void Run(Options options)
        {

            //-- Excel File 
            string excelPath = options.ExcelPath;
            string excelName = Path.GetFileNameWithoutExtension(options.ExcelPath);

            //-- Header
            int header = options.HeaderRows;

            //-- Encoding
            Encoding cd = new UTF8Encoding(false);
            if (options.Encoding != "utf8-nobom")
            {
                foreach (EncodingInfo ei in Encoding.GetEncodings())
                {
                    Encoding e = ei.GetEncoding();
                    if (e.HeaderName == options.Encoding)
                    {
                        cd = e;
                        break;
                    }
                }
            }

            //-- Date Format
            string dateFormat = options.DateFormat;

            //-- Export path
            string exportPath;
            if (options.JsonPath != null && options.JsonPath.Length > 0)
            {
                exportPath = options.JsonPath;
            }
            else
            {
                exportPath = Path.ChangeExtension(excelPath, ".json");
            }

            //-- Load Excel
            ExcelLoader excel = new ExcelLoader(excelPath, header);

            //-- export
            JsonExporter exporter = new JsonExporter(excel, options.Lowcase, options.ExportArray, dateFormat, options.ForceSheetName, header, options.ExcludePrefix, options.CellJson, options.AllString);
            exporter.SaveToFile(exportPath, cd);

            //-- 生成C#定义文件
            if (options.CSharpPath != null && options.CSharpPath.Length > 0)
            {
                if (excelName == options.TypeDefFile)
                {
                    Console.WriteLine("Generate CS define file...{0}", excelName);
                    CSTypeDefineGenerator generator = new CSTypeDefineGenerator(excelName, excel, options.ExcludePrefix, header);
                    generator.SaveToFile(options.CSharpPath, cd);
                }
                else
                {
                    CSDefineGenerator generator = new CSDefineGenerator(excelName, excel, options.ExcludePrefix);
                    generator.SaveToFile(options.CSharpPath, cd);
                }
                    
            }

            //-- 生成GO定义文件
            if (options.GOharpPath != null && options.GOharpPath.Length > 0)
            {

                Console.WriteLine("Generate GO define file...{0}  --- {1}", excelName, options.TypeDefFile);
                if (excelName == options.TypeDefFile)
                {
                    
                    GOTypeDefineGenerator generator = new GOTypeDefineGenerator(excelName, excel, options.ExcludePrefix,header);
                    generator.SaveToFile(options.GOharpPath, cd);
                }
                else
                {
                    GODefineGenerator generator = new GODefineGenerator(excelName, excel, options.ExcludePrefix);
                    generator.SaveToFile(options.GOharpPath, cd);
                }
            }
        }
    }
}
