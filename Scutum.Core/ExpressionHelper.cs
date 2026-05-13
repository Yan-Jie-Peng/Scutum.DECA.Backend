using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using NCalc;

namespace Scutum.Core
{
    /// <summary>
    /// 表达式计算帮助类
    /// </summary>
    public class ExpressionHelper
    {
        /// <summary>
        /// String类型表达式
        /// </summary>
        public string Expression { get; set; }

        public ExpressionHelper()
        {
        }

        public ExpressionHelper(string expression)
        {
            Expression = expression;
        }

        /// <summary>
        /// 判断字符串是否为数值
        /// </summary>
        public bool IsNumberExp(string str)
        {
            if (string.IsNullOrEmpty(str))
                return false;

            var ascii = new ASCIIEncoding();
            byte[] bytestr = ascii.GetBytes(str);

            for (int i = 0; i < bytestr.Length; i++)
            {
                byte c = bytestr[i];
                // 数字(48-57)或小数点(46)
                if ((c >= 48 && c <= 57) || c == 46)
                {
                    continue;
                }
                // 负号(45)且不是第一个字符
                if (c == 45 && bytestr.Length > 1)
                {
                    continue;
                }
                return false;
            }
            return true;
        }

        /// <summary>
        /// 基本二目运算
        /// </summary>
        public double Calculate(double n1, double n2, string op)
        {
            return op switch
            {
                "+" => n1 + n2,
                "-" => n1 - n2,
                "*" => n1 * n2,
                "/" => n1 / n2,
                _ => 0
            };
        }

        /// <summary>
        /// 将String类型表达式转为由操作数和运算符组成的List
        /// </summary>
        public List<string> ToExpressionList(string expStr)
        {
            var result = new List<string>();
            var currentElement = new StringBuilder();

            for (int i = 0; i < expStr.Length; i++)
            {
                char currentChar = expStr[i];
                string charStr = currentChar.ToString();

                // 如果该字符为数字、小数点或者负号(非运算符的减号)
                bool isNegativeSign = currentChar == '-' && (i == 0 || expStr[i - 1] == '(');
                if (char.IsDigit(currentChar) || currentChar == '.' || isNegativeSign)
                {
                    currentElement.Append(currentChar);
                }
                else // 为运算符
                {
                    // 将操作数添加到列表
                    if (currentElement.Length > 0)
                    {
                        result.Add(currentElement.ToString());
                        currentElement.Clear();
                    }
                    // 将运算符添加到列表
                    result.Add(charStr);
                }
            }

            // 如果还有操作数未添加，则执行添加操作
            if (currentElement.Length > 0)
            {
                result.Add(currentElement.ToString());
            }

            return result;
        }

        /// <summary>
        /// 返回运算符的优先级
        /// </summary>
        private int GetOperatorPriority(string op)
        {
            return op switch
            {
                "+" => 1,
                "-" => 2,
                "*" => 3,
                "/" => 4,
                _ => 0
            };
        }

        /// <summary>
        /// 判断是否需要弹出栈顶运算符
        /// </summary>
        private bool ShouldPop(string op, Stack<string> operators)
        {
            if (operators.Count == 0)
                return false;

            string top = operators.Peek();
            if (top == "(" || GetOperatorPriority(op) > GetOperatorPriority(top))
                return false;

            return true;
        }

        /// <summary>
        /// 将中缀表达式转为后缀表达式（逆波兰表达式）
        /// </summary>
        public List<string> ToPostfixExpression(List<string> infixExp)
        {
            var result = new List<string>();
            var operators = new Stack<string>();

            foreach (string token in infixExp)
            {
                // 若为数字则直接添加到结果
                if (IsNumberExp(token))
                {
                    result.Add(token);
                }
                else
                {
                    switch (token)
                    {
                        // 为运算符
                        case "+":
                        case "-":
                        case "*":
                        case "/":
                            while (ShouldPop(token, operators))
                            {
                                result.Add(operators.Pop());
                            }
                            operators.Push(token);
                            break;

                        // 为开括号
                        case "(":
                            operators.Push(token);
                            break;

                        // 为闭括号
                        case ")":
                            while (operators.Count > 0)
                            {
                                string op = operators.Pop();
                                if (op == "(")
                                    break;
                                result.Add(op);
                            }
                            break;
                    }
                }
            }

            // 弹出所有剩余的运算符
            while (operators.Count > 0)
            {
                result.Add(operators.Pop());
            }

            return result;
        }

        /// <summary>
        /// 计算后缀表达式的值
        /// </summary>
        public double EvaluatePostfix(List<string> postfixExp)
        {
            var stack = new Stack<double>();

            foreach (string token in postfixExp)
            {
                if (IsNumberExp(token))
                {
                    stack.Push(Convert.ToDouble(token));
                }
                else
                {
                    double num2 = stack.Pop();
                    double num1 = stack.Pop();
                    double result = Calculate(num1, num2, token);
                    stack.Push(result);
                }
            }

            return stack.Count > 0 ? stack.Pop() : 0;
        }

        /// <summary>
        /// 返回本类的表达式值
        /// </summary>
        public double ExpValue()
        {
            var infixList = ToExpressionList(Expression);
            var postfixList = ToPostfixExpression(infixList);
            return EvaluatePostfix(postfixList);
        }

        /// <summary>
        /// 计算表达式的值
        /// </summary>
        public double ExpValue(string expression)
        {
            var infixList = ToExpressionList(expression);
            var postfixList = ToPostfixExpression(infixList);
            return EvaluatePostfix(postfixList);
        }

        /// <summary>
        /// 使用 NCalc 计算表达式
        /// </summary>
        public string ExpresssionCalculate(string expression)
        {
            // 预处理表达式，确保字符串值有引号
            string processedExpression = PreprocessExpression(expression);

            var ncalcExpression = new Expression(processedExpression);
            var res = ncalcExpression.Evaluate();
            string resultStr = res.ToString();

            if (IsDecimal(resultStr) && resultStr.Contains('.'))
            {
                int decimalPlaces = resultStr.Length - resultStr.IndexOf('.') - 1;
                if (decimalPlaces > 2)
                {
                    return Math.Round(Convert.ToDecimal(resultStr), 2).ToString();
                }
            }

            return resultStr;
        }

        /// <summary>
        /// 预处理表达式，为字符串值添加引号
        /// </summary>
        private string PreprocessExpression(string expression)
        {
            if (string.IsNullOrEmpty(expression))
                return expression;

            // 正则匹配未加引号的字符串值
            // 匹配规则：字母开头，包含字母、数字、下划线
            string pattern = @"\b[a-zA-Z_][a-zA-Z0-9_]*\b(?![('""])";

            return Regex.Replace(expression, pattern, match =>
            {
                string value = match.Value;

                // 排除保留字和数字
                if (IsReservedWord(value) || double.TryParse(value, out _))
                    return value;

                // 为字符串值添加单引号
                return $"'{value}'";
            });
        }

        /// <summary>
        /// 判断是否为保留字
        /// </summary>
        private bool IsReservedWord(string word)
        {
            string[] reservedWords = {
                "true",
                "false",
                "if",
                "else",
                "and",
                "or",
                "not",
                "sin",
                "cos",
                "tan",
                "sqrt",
                "abs",
                "pow",
                "log"
            };

            return Array.Exists(reservedWords, w =>
                string.Equals(w, word, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 判断字符串是否为小数
        /// </summary>
        private bool IsDecimal(string value)
        {
            return double.TryParse(value,
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.CurrentCulture,
                out _);
        }

        #region 向后兼容的旧方法（已标记过时）

        /// <summary>
        /// 将String类型表达式转为由操作数和运算符组成的List
        /// </summary>
        [Obsolete("请使用 ToExpressionList 方法")]
        public List<string> Toexp_arraylist(string exp_str) => ToExpressionList(exp_str);

        /// <summary>
        /// 将中缀表达式转为后缀表达式
        /// </summary>
        [Obsolete("请使用 ToPostfixExpression 方法")]
        public List<string> Toexpback_arraylist(List<string> exp) => ToPostfixExpression(exp);

        /// <summary>
        /// 计算后缀表达式的值
        /// </summary>
        [Obsolete("请使用 EvaluatePostfix 方法")]
        public double ExpValue(List<string> expback) => EvaluatePostfix(expback);

        /// <summary>
        /// 基本二目运算
        /// </summary>
        [Obsolete("请使用 Calculate 方法")]
        public double account(double n1, double n2, string num_op) => Calculate(n1, n2, num_op);

        /// <summary>
        /// 表达式字符串（向后兼容）
        /// </summary>
        [Obsolete("请使用 Expression 属性")]
        public string Expresstion
        {
            get => Expression;
            set => Expression = value;
        }

        #endregion
    }
}
