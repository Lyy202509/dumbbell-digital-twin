using System;
using System.Collections.Generic;
using System.IO;

namespace Week2_Practice
{
    class Program
    {
        // 第4条：ParseFrame(string s)
        // 按逗号拆分，用 double.TryParse 转换，格式不对返回 false 并提示
        static bool ParseFrame(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                Console.WriteLine("提示：空行，跳过");
                return false;
            }

            string[] parts = s.Split(',');
            if (parts.Length != 3)
            {
                Console.WriteLine("提示：逗号数量不对，跳过：" + s);
                return false;
            }

            // 题目点名：double.TryParse
            double gear;
            double weight;
            double count;

            if (!double.TryParse(parts[0].Trim(), out gear))
            {
                Console.WriteLine("提示：档位不是数字，跳过：" + s);
                return false;
            }
            if (!double.TryParse(parts[1].Trim(), out weight))
            {
                Console.WriteLine("提示：力值不是数字，跳过：" + s);
                return false;
            }
            if (!double.TryParse(parts[2].Trim(), out count))
            {
                Console.WriteLine("提示：次数不是数字，跳过：" + s);
                return false;
            }

            // 超范围、负数检查
            if (gear < 1 || gear > 15)
            {
                Console.WriteLine("提示：档位超范围(1-15)，跳过：" + s);
                return false;
            }
            if (weight < 0 || count < 0)
            {
                Console.WriteLine("提示：力值或次数是负数，跳过：" + s);
                return false;
            }

            return true;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // 后面原来的代码
        // 第2条：List<Dumbbell> 存数据
        List<Dumbbell> dumbbellList = new List<Dumbbell>();

            // 第2条：Dictionary<int,int> 统计每档使用次数
            Dictionary<int, int> gearUseCount = new Dictionary<int, int>();

            // 第3条：File.ReadAllLines 逐行处理
            string[] allLines = File.ReadAllLines("data.csv");

            foreach (string line in allLines)
            {
                // 跳过表头
                if (line.StartsWith("档位"))
                    continue;

                if (ParseFrame(line))
                {
                    string[] p = line.Split(',');
                    int gear = (int)double.Parse(p[0].Trim());
                    double weight = double.Parse(p[1].Trim());
                    int count = (int)double.Parse(p[2].Trim());

                    // 存进 List
                    Dumbbell d = new Dumbbell();
                    d.gear = gear;
                    d.weight = weight;
                    d.count = count;
                    dumbbellList.Add(d);

                    // 更新字典
                    if (gearUseCount.ContainsKey(gear))
                    {
                        gearUseCount[gear] += count;
                    }
                    else
                    {
                        gearUseCount[gear] = count;
                    }
                }
            }

            Console.WriteLine("读取成功，List 里共 " + dumbbellList.Count + " 条");
            Console.WriteLine("每档使用次数：");
            foreach (var item in gearUseCount)
            {
                Console.WriteLine("档位 " + item.Key + "：" + item.Value + " 次");
            }

            // 补“写 CSV”，达成读写
            List<string> writeLines = new List<string>();
            writeLines.Add("档位,力值,次数");
            foreach (Dumbbell d in dumbbellList)
            {
                writeLines.Add(d.gear + "," + d.weight + "," + d.count);
            }
            File.WriteAllLines("output.csv", writeLines);
            Console.WriteLine("已写出 output.csv");

            // 第5条：5 种错误输入，不抛异常
            Console.WriteLine("\n开始 5 种错误测试：");
            string[] wrongInputs =
            {
                "1,5",        // 少逗号
                "a,7.5,2",    // 字母
                "",           // 空行
                "20,30,1",    // 超范围
                "-3,10,2"     // 负数
            };

            foreach (string input in wrongInputs)
            {
                ParseFrame(input);
            }

            Console.WriteLine("全部测试结束，没有崩溃");
        }
    }
}