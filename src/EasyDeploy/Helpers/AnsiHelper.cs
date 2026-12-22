using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace EasyDeploy.Helpers
{
    /// <summary>
    /// ANSI 转义序列相关帮助类
    /// https://en.wikipedia.org/wiki/ANSI_escape_code
    /// </summary>
    public static class AnsiHelper
    {
        /// <summary>
        /// 匹配 Ansi 头
        /// </summary>
        public static char AnsiStart = '\u001b';

        /// <summary>
        /// 匹配 Ansi 正则
        /// </summary>
        public static string AnsiRegex = @"\u001b\[(.*?)m";

        /// <summary>
        /// 去除字符串中的 ANSI 序列
        /// </summary>
        /// <param name="text">包含 Ansi 的文本</param>
        /// <returns></returns>
        public static string RemoveAnsi(string text)
        {
            return Regex.Replace(text, AnsiRegex, string.Empty);
        }

        /// <summary>
        /// 获取通过正则 Ansi 拆分的数据集
        /// </summary>
        /// <param name="text">包含 Ansi 的文本</param>
        /// <returns></returns>
        public static List<string> GetAnsiSplit(string text)
        {
            List<string> listAnsiSplit = new List<string>();
            // 获取匹配 Ansi 数据
            var vMatches = Regex.Matches(text, AnsiRegex);
            // 遍历拆分数据
            if (vMatches.Count == 0)
            {
                // 无颜色数据
                listAnsiSplit.Add(text);
            }
            else
            {
                // 解析颜色数据
                int iSubscript = 0;
                for (int i = 0; i < vMatches.Count; i++)
                {
                    // 如果大于起始位置，先把起始数据赋值（不完整的 Ansi 序列按普通文本处理）
                    if (vMatches[i].Index > iSubscript)
                    {
                        listAnsiSplit.Add(text.Substring(iSubscript, vMatches[i].Index - iSubscript));
                        iSubscript = vMatches[i].Index;
                    }
                    // 添加 Ansi 数据
                    listAnsiSplit.Add(vMatches[i].Value);
                    iSubscript += vMatches[i].Value.Length;
                }
                // 添加其他数据
                if (iSubscript < text.Length)
                {
                    listAnsiSplit.Add(text.Substring(iSubscript));
                }
            }
            return listAnsiSplit;
        }
    }
}
