using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public class LogicalStringComparer : IComparer
    {
        public virtual int Compare(object x, object y)
        {
            return LogicalStringComparer.DoCompare(x.ToString(), y.ToString());
        }


        public static int DoCompare(string s1, string s2)
        {
            int num = LogicalStringComparer.DoCompare(s1, s2, true);
            int result;
            if (num != 0)
            {
                result = num;
            }
            else
            {
                result = LogicalStringComparer.DoCompare(s1, s2, false);
            }
            return result;
        }


        public static int DoCompare(string s1, string s2, bool ignoreCase)
        {
            int num = 0;
            int num2 = 0;
            string text2;
            int num3;
            for (; ; )
            {
                string text = LogicalStringComparer.ReadNextChunk(s1, ref num);
                text2 = LogicalStringComparer.ReadNextChunk(s2, ref num2);
                if (text == null)
                {
                    break;
                }
                if (text2 == null)
                {
                    goto Block_3;
                }
                num3 = LogicalStringComparer.CompareChunk(text, text2, ignoreCase);
                if (num3 != 0)
                {
                    goto Block_4;
                }
            }
            return (text2 == null) ? string.Compare(s1, s2, ignoreCase) : -1;
        Block_3:
            return 1;
        Block_4:
            return num3;
        }


        private static bool IsDigit(char c)
        {
            return '0' <= c && c <= '9';
        }


        private static string ReadNextChunk(string s, ref int i)
        {
            string result;
            if (s == null || i >= s.Length)
            {
                result = null;
            }
            else
            {
                int num = i;
                bool flag = LogicalStringComparer.IsDigit(s[i++]);
                while (i < s.Length && LogicalStringComparer.IsDigit(s[i]) == flag)
                {
                    i++;
                }
                result = s.Substring(num, i - num);
            }
            return result;
        }

        private static int CompareChunk(string c1, string c2, bool ignoreCase)
        {
            int result;
            if (LogicalStringComparer.IsDigit(c1[0]))
            {
                if (!LogicalStringComparer.IsDigit(c2[0]))
                {
                    result = -1;
                }
                else
                {
                    string text = LogicalStringComparer.StripLeadingZeros(c1);
                    string text2 = LogicalStringComparer.StripLeadingZeros(c2);
                    int num = text.Length - text2.Length;
                    if (num != 0)
                    {
                        result = num;
                    }
                    else
                    {
                        result = string.CompareOrdinal(text, text2);
                    }
                }
            }
            else if (LogicalStringComparer.IsDigit(c2[0]))
            {
                result = 1;
            }
            else
            {
                result = string.Compare(c1, c2, ignoreCase);
            }
            return result;
        }

        private static string StripLeadingZeros(string s)
        {
            string result;
            if (s[0] != '0')
            {
                result = s;
            }
            else
            {
                for (int i = 1; i < s.Length; i++)
                {
                    if (s[i] != '0')
                    {
                        return s.Substring(i);
                    }
                }
                result = "";
            }
            return result;
        }
    }
}
