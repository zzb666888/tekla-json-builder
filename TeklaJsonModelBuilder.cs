using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web.Script.Serialization;
using Tekla.Structures;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace TeklaToolkit
{
    /// <summary>
    /// 通用 Tekla Structures JSON 驱动三维建模脚手架 (兼容 Tekla 19.1 / 2024)
    /// JSON 格式示例 (model_data.json):
    /// {
    ///   "clearExisting": false,
    ///   "members": [
    ///     {"type": "COLUMN", "name": "钢柱", "profile": "HW250*250*9*14", "material": "Q355B", "prefix": "GZ", "x1": 0, "y1": 0, "z1": 0, "x2": 0, "y2": 0, "z2": 4500},
    ///     {"type": "BEAM",   "name": "钢梁", "profile": "HN400*200*8*13", "material": "Q355B", "prefix": "GL", "x1": 0, "y1": 0, "z1": 4500, "x2": 6000, "y2": 0, "z2": 4500}
    ///   ]
    /// }
    /// </summary>
    internal class JsonModelBuilder
    {
        private static readonly string[] CandidatePluginDirs = new[]
        {
            Environment.GetEnvironmentVariable("TEKLA_BIN_DIR") ?? "",
            @"C:\TeklaStructures\2024.0\bin",
            @"C:\Program Files\Tekla Structures\19.1\nt\bin\plugins"
        };

        [STAThread]
        private static int Main(string[] args)
        {
            string resolvedDir = "";
            foreach (string d in CandidatePluginDirs)
            {
                if (!string.IsNullOrEmpty(d) && File.Exists(Path.Combine(d, "Tekla.Structures.Model.dll")))
                {
                    resolvedDir = d;
                    break;
                }
            }

            AppDomain.CurrentDomain.AssemblyResolve += (sender, eventArgs) =>
            {
                string simpleName = new AssemblyName(eventArgs.Name).Name;
                if (!string.IsNullOrEmpty(resolvedDir))
                {
                    string candidate = Path.Combine(resolvedDir, simpleName + ".dll");
                    if (File.Exists(candidate))
                        return System.Reflection.Assembly.LoadFrom(candidate);
                }
                return null;
            };

            string jsonPath = args.Length > 0 ? args[0] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model_data.json");
            return BuildFromJson(jsonPath);
        }

        private static double ToDouble(Dictionary<string, object> d, string key, double defVal = 0.0)
        {
            if (!d.ContainsKey(key) || d[key] == null) return defVal;
            return Convert.ToDouble(d[key]);
        }

        private static string ToStr(Dictionary<string, object> d, string key, string defVal = "")
        {
            if (!d.ContainsKey(key) || d[key] == null) return defVal;
            return Convert.ToString(d[key]);
        }

        private static int BuildFromJson(string jsonPath)
        {
            if (!File.Exists(jsonPath))
            {
                Console.WriteLine("[错误] 未找到 JSON 模型定义文件: " + jsonPath);
                return 1;
            }

            Model model = new Model();
            if (!model.GetConnectionStatus())
            {
                Console.WriteLine("[错误] 未能连接到运行中的 Tekla Structures，请先打开空白或目标模型。");
                return 1;
            }

            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            var root = serializer.Deserialize<Dictionary<string, object>>(
                File.ReadAllText(jsonPath, System.Text.Encoding.UTF8));

            var members = (ArrayList)root["members"];
            int ok = 0, fail = 0;

            foreach (Dictionary<string, object> m in members)
            {
                string kind = ToStr(m, "type", "BEAM").ToUpperInvariant();
                var beam = new Beam
                {
                    Name = ToStr(m, "name", kind == "COLUMN" ? "钢柱" : "钢梁"),
                    StartPoint = new Point(ToDouble(m, "x1"), ToDouble(m, "y1"), ToDouble(m, "z1")),
                    EndPoint = new Point(ToDouble(m, "x2"), ToDouble(m, "y2"), ToDouble(m, "z2"))
                };
                beam.Profile.ProfileString = ToStr(m, "profile", "HN300*150*6.5*9");
                beam.Material.MaterialString = ToStr(m, "material", "Q355B");
                beam.Class = ToStr(m, "class", kind == "COLUMN" ? "2" : "3");
                string prefix = ToStr(m, "prefix", kind == "COLUMN" ? "GZ" : "GL");
                beam.AssemblyNumber.Prefix = prefix;
                beam.PartNumber.Prefix = "P";

                if (kind == "COLUMN")
                {
                    beam.Position.Plane = Position.PlaneEnum.MIDDLE;
                    beam.Position.Depth = Position.DepthEnum.MIDDLE;
                }
                else
                {
                    beam.Position.Plane = Position.PlaneEnum.MIDDLE;
                    beam.Position.Depth = Position.DepthEnum.BEHIND;
                }

                if (beam.Insert()) ok++;
                else fail++;
            }

            model.CommitChanges();
            Console.WriteLine(string.Format("Tekla JSON 建模完成 => 成功插入: {0} 根 | 失败: {1} 根", ok, fail));
            return fail == 0 ? 0 : 2;
        }
    }
}
