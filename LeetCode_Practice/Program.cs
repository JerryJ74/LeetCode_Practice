// See https://aka.ms/new-console-template for more information

using LeetCode_Practice;
using System.Data;
using System.Text;

GoodCode code = new GoodCode();

//Console.WriteLine(code.IsLongPressedName("alex", "aaleex"));
//Console.WriteLine(code.ArrayRankTransform([40, 10, 20, 30]));
//Console.WriteLine(code.AddDigits(38));
//Console.WriteLine(code.CountSegments(", , , ,        a, eaefa"));
//Console.WriteLine(code.FindDisappearedNumbers([4, 3, 2, 7, 8, 2, 3, 1]));
//Console.WriteLine(code.TitleToNumber("ZY"));



//Console.WriteLine(code.sockMerchant(9, new List<int> { 10, 20, 20, 10, 10, 30, 50, 10, 20 }));
Console.WriteLine(code.countingValleys(8, "UDDDUDUU"));

Console.WriteLine(code.beautifulDays(819945, 946749, 8946432));



bool IsPalindrome(int x)
{
    string sValue = x.ToString();
    int nHalf = sValue.Length / 2;
    for (int i = 0; i < nHalf; i++)
    {
        if (sValue[i] != sValue[sValue.Length - i - 1])
            return false;
    }

    return true;
}

bool HasTrailingZeros(int[] nums)
{
    foreach (int num in nums)
    {
        string sBin = Convert.ToString(num, 2).Trim();
        if (sBin[sBin.Length - 1] == '0')
            return true;
    }

    return false;
}


string CountAndSay(int n)
{
    if (n <= 0) return "";
    string s = "1";                 // countAndSay(1)

    for (int step = 1; step < n; step++)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < s.Length;)
        {
            char c = s[i];
            int j = i;
            while (j < s.Length && s[j] == c) 
                j++;  // 같은 숫자 묶기
            
            int run = j - i;
            sb.Append(run);                          // 개수
            sb.Append(c);                            // 숫자
            i = j;                                   // 다음 묶음으로
        }
        s = sb.ToString();
    }
    return s;
}



bool IsValidSudoku(char[][] board)
{

    List<HashSet<char>> rows = new List<HashSet<char>>();
    List<HashSet<char>> cols = new List<HashSet<char>>();
    List<HashSet<char>> blocks = new List<HashSet<char>>();

    for (int i = 0; i < 9; i++)
    {
        rows.Add(new HashSet<char>());
        cols.Add(new HashSet<char>());
        blocks.Add(new HashSet<char>());
    }

    for (int c = 0; c < 9; c++)
    {
        for (int r = 0; r < 9; r++)
        {
            char ch = board[r][c];

            if (!cols[c].Add(ch)) return false;
            if (!rows[r].Add(ch)) return false;
            int block = (r / 3) * 3 + (c / 3);
            if (!blocks[block].Add(ch)) return false;

        }
    }

    return true;
}

IList<string> LetterCombinations(string digits)
{
    Dictionary<char, List<char>> dict = new Dictionary<char, List<char>>();
    HashSet<string> result = new HashSet<string>();

    dict.Add('2', new List<char>() { 'a', 'b', 'c' });
    dict.Add('3', new List<char>() { 'd', 'e', 'f' });
    dict.Add('4', new List<char>() { 'g', 'h', 'i' });
    dict.Add('5', new List<char>() { 'j', 'k', 'l' });
    dict.Add('6', new List<char>() { 'm', 'n', 'o' });
    dict.Add('7', new List<char>() { 'p', 'q', 'r' });
    dict.Add('8', new List<char>() { 't', 'u', 'v' });
    dict.Add('9', new List<char>() { 'w', 'x', 'y', 'z' });

    char[] path = new char[digits.Length];

    void backTrack(int i)
    {
        if (i == digits.Length)
        {
            result.Add(new string(path));
            return;
        }
        foreach (var ch in dict[digits[i]])
        {
            path[i] = ch;
            backTrack(i + 1);
        }
    }

    if (digits.Length > 0)
        backTrack(0);

    return result.ToList();
}


int MaxProfit(int[] prices)
{
    int minPrice = int.MaxValue;
    int maxProfit = 0;

    foreach (int price in prices)
    {
        if (price < minPrice)
        {
            minPrice = price;               // 새로운 최소 매입가 갱신
        }
        else
        {
            maxProfit = Math.Max(maxProfit, price - minPrice);
        }
    }
    return maxProfit;
 }


int MaxSubArray(int[] nums)
{
    if (nums.Length == 1)
        return nums[0];

    int nMax = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        for (int j = i + 1; j < nums.Length; j++)
        {
            if (nMax < GetSumInRange(nums, i, j))
            {
                nMax = GetSumInRange(nums, i, j);
            }
        }
    }

    return nMax;
}

int GetSumInRange(int[] nums, int nStart, int nEnd)
{
    int nSum = 0;
    for (int i = nStart; i <= nEnd; i++)
    {
        nSum += nums[i];
    }
    return nSum;
}


int MyAtoi(string s)
{
    s = s.Trim();
    int n = s.Length;

    if (n <= 0)
        return 0;

    int sign = 1;
    
    int pos = 0;

    if (s[pos] == '+')
        pos++;
    else if (s[pos] == '-')
    {
        sign = -1;
        pos++;
    }

    string sRet = "";
    while ((pos < n) && Char.IsDigit(s[pos]))
    {
        sRet += s[pos].ToString();
        pos++;
    }

    Int64 result = 0;
    if (!Int64.TryParse(sRet, out result))
    {
        if (sign == 1)
            return Int32.MaxValue;
        else if (sign == -1)
            return Int32.MinValue;
    }


    if ((sign == 1) && (result > Int32.MaxValue)) return Int32.MaxValue;
    if ((sign == -1) && (result*-1 < Int32.MinValue)) return Int32.MinValue;

    return (int)(sign * result);

}


int LengthOfLongestSubstring(string s)
{
    // 중복 검사용 집합
    HashSet<char> seen = new HashSet<char>();

    int left = 0;         // 윈도우의 시작 인덱스
    int maxLength = 0;    // 최장 길이 저장

    // 오른쪽 포인터를 이동하면서 문자열 탐색
    for (int moving = 0; moving < s.Length; moving++)
    {
        char current = s[moving];

        // 현재 문자가 이미 윈도우 안에 있으면 → 중복 제거
        while (seen.Contains(current))
        {
            seen.Remove(s[left]); // 왼쪽 문자 제거
            left++;               // 왼쪽 포인터 오른쪽으로 이동
        }

        // 중복이 없으므로 현재 문자 추가
        seen.Add(current);

        // 윈도우 길이 갱신
        int windowLength = moving - left + 1;
        maxLength = Math.Max(maxLength, windowLength);
    }
    return maxLength;
}


IList<string> FindRepeatedDnaSequences(string s)
{
    HashSet<string> _hash = new HashSet<string>();
    HashSet<string> _dup = new HashSet<string>();

    if (s.Length < 10)
        return new List<string>();

    for (int i = 0; i < s.Length - 10; i++)
    {
        string sub = s.Substring(i, 10);
        if (!_hash.Add(sub))
            _dup.Add(sub);
    }
    if (_hash.Count == 1)
        return _hash.ToList();


    return _dup.ToList();
}


int FindLength(int[] nums1, int[] nums2)
{
    int n = nums1.Length;
    int m = nums2.Length;

    // DataTable 생성
    DataTable dt = new DataTable();

    // 열 추가 (0 ~ m)
    for (int j = 0; j <= m; j++)
        dt.Columns.Add(j.ToString(), typeof(int));

    // 행 추가 (0 ~ n)
    for (int i = 0; i <= n; i++)
    {
        DataRow row = dt.NewRow();
        for (int j = 0; j <= m; j++)
            row[j] = 0;   // 초기화
        dt.Rows.Add(row);
    }

    int result = 0;

    for (int i = 1; i <= n; i++)
    {
        for (int j = 1; j <= m; j++)
        {
            if (nums1[i - 1] == nums2[j - 1])
            {
                int prev = (int)dt.Rows[i - 1][j - 1];
                dt.Rows[i][j] = prev + 1;
                result = Math.Max(result, (int)dt.Rows[i][j]);
            }
        }
    }

    return result;
    return result;
}

bool CheckBrackets(string sBrackets)
{
    char[] opens = new char[3] { '[', '(', '{' };
    char[] closes = new char[3] { ']', ')', '}' };

    Stack<char> st = new Stack<char>(); 

    foreach(char c in sBrackets)
    {
        if (opens.Contains(c))
        {
            st.Push(c);
        }
        else
        {
            if (st.Count == 0)
                return false;

            char poped = st.Pop();
            if (c == GetClose(poped))
            {
                continue;
            }
            else
                return false;
        }

        char GetClose(char c)
        {
            switch(c)
            {
                case '(': return ')';
                case '[': return ']';
                case '{': return '}';
            }
            return ' ';
        }

        if (st.Count == 0)
            return true;
        else
            return false;
    }

    return false;
}



int[] PlusOne(int[] digits)
{
    string s = "";
    int n = 0;
    foreach (int val in digits)
    {
        s += val.ToString();
    }

    int.TryParse(s, out n);
    //n = Convert.ToInt32(s);
    n++;

    char[] arrChar = n.ToString().ToCharArray();

    int[] result = new int[arrChar.Length];

    for (int i = 0; i < arrChar.Length; i++) //(char c in arrChar)
    {
        result[i] = Convert.ToInt32(arrChar[i].ToString());
    }

    return result;
}


bool IsPalindrome2(string s)
{

    string sPal = new string(s.Where(c => char.IsLetterOrDigit(c)).ToArray()).ToLower().Replace(" ", "");
    Console.WriteLine(sPal);

    if (sPal.Trim().Length == 0)
        return true;

    int left = 0;
    int right = sPal.Length - 1;
    while (left < right)
    {
        if (sPal[left] != sPal[right])
            return false;

        left++;
        right--;
    }

    return true;
}




bool ContainsNearbyDuplicate(int[] nums, int k)
{
    // get max distance of duplicated array
    // return true if k is bigger than max distance


    //1. find duplicated numbers
    HashSet<int> hash = new HashSet<int>();
    //List<int> duplicated = new List<int>();
    Dictionary<int, int> dict = new Dictionary<int, int>();
    int nCurrentPosition = 0;
    foreach (int num in nums)
    {
        if (!hash.Add(num))
        {
            if (dict.ContainsKey(num))
                dict[num] = Array.IndexOf(nums, num);
            else
                dict.Add(num, nCurrentPosition);
        }
        nCurrentPosition++;
    }

    int nMaxDistance = 0;
    //2. find max distance of the duplicated
    foreach (var v in dict)
    {
        int nStart = Array.IndexOf(nums, v.Key);
        nMaxDistance = Math.Max(nMaxDistance, v.Value - nStart);
    }

     return (k <= nMaxDistance);
}

int[] NumberOfLines(int[] widths, string s)
{
    int nLine = 0;
    int nSum = 0;

    for (int i = 0; i < s.Length; i++)
    {
        int idxWidth = s[i] - 'a';
        if (nSum + widths[idxWidth] > 100)
        {
            nLine++;
            nSum = widths[idxWidth];
        }
        else
        {
            nSum += widths[idxWidth];
        }
    }

    if ( (nSum > 100) && (nSum != 100))
        nLine++;


    return new int[] { nLine, nSum };
}



bool IsSubsequence(string s, string t)
{
    char cRequired = s[0];
    int nMatched = 0;

    foreach (char c in t)
    {
        if (c == cRequired)
        {
            nMatched++;
            if (s.Length == nMatched)
                return true;
            cRequired = s[nMatched];
        }
    }

    return false;
}

// return common char in list<string> - 1002. Find Common Char - 9/10/2025
IList<string> CommonChars(string[] words)
{
    List<string> list = new List<string>();

    string[] sorted_words = words.OrderByDescending(s => s.Length).ToArray();

    foreach (char c in sorted_words[0])
    {
        bool bAllContain = true;
        for (int i = 0; i < words.Length; i++)
        {
            if (!words[i].Contains(c))
                bAllContain = false;
            else
            {
                words[i] = replaceOnlyFirst(words[i], c);
            }
        }

        if (bAllContain)
            list.Add(c.ToString());
    }

    return list;

    string replaceOnlyFirst(string s, char a)
    {
        int idx = s.IndexOf(a);
        if (idx >= 0)
            return s.Substring(0, idx) + s.Substring(idx + 1);
        else
            return s;
    }
}



// string swapped_a = swap(a)
// return swapped_a == goal
bool BuddyStrings(string s, string goal)
{
    if (s.Length != goal.Length)
        return false;

    // if duplicated letter return true else false;
    if (s == goal)
    {
        HashSet<char> hash = new HashSet<char>();
        foreach (char c in s)
        {
            if (!hash.Add(c))
                return true;
        }

        if (hash.Count == s.Length)
            return false;
    }

    // collect diff char position to list
    List<int> diffs = new List<int>();
    for (int i = 0; i < s.Length; i++)
    {
        if (s[i] != goal[i])
        {
            diffs.Add(i);
            if (diffs.Count > 2) // if the diff position bigger that 2 return false;
                return false;
        }
    }

    // if diff count == 2 and two char is same with diff position return true
    return diffs.Count == 2 &&
        s[diffs[0]] == goal[diffs[1]] &&
        s[diffs[1]] == goal[diffs[0]];
}

