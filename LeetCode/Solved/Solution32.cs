namespace LeetCode.Solved;

public class Solution32
{
    [Test]
    public static void TestCase1()
    {
        var input = "(()";
        Assert.Equal(2, LongestValidParentheses(input));
    }

    [Test]
    public static void TestCase2()
    {
        var input = ")()())";
        Assert.Equal(4, LongestValidParentheses(input));
    }

    [Test]
    public static void TestCase3()
    {
        var input = "";
        Assert.Equal(0, LongestValidParentheses(input));
    }

    [Test]
    public static void TestCase4()
    {
        var input = "()(()";
        Assert.Equal(2, LongestValidParentheses(input));
    }

    [Test]
    public static void TestCase5()
    {
        var input = "()(())";
        Assert.Equal(6, LongestValidParentheses(input));
    }

    [Test]
    public static void TestCase6()
    {
        var input = "(()(((()";
        Assert.Equal(2, LongestValidParentheses(input));
    }

    public static int LongestValidParentheses(string s)
    {
        var stack = new Stack<int>();
        var max = 0;
        var last = -1;

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
            {
                stack.Push(i);
            }
            else
            {
                if (stack.Count == 0)
                {
                    last = i;
                }
                else
                {
                    stack.Pop();
                    if (stack.Count == 0)
                    {
                        max = Math.Max(max, i - last);
                    }
                    else
                    {
                        max = Math.Max(max, i - stack.Peek());
                    }
                }
            }
        }

        return max;
    }
}
