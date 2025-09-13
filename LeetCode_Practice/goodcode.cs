using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode_Practice;

public class GoodCode
{
    //bool bLogedIn = false;
    bool bIncludeSpecialChar = false;
    bool bLongerThanEight = false;
    bool bHasAlphabet = false;
    bool bHasNumber = false;
    bool bIsBirthday = false;
    bool bSameAsLogin = false;
    bool bTooSimple = false;

    public bool ValidPassword_BAD()
    {
        if (!bIncludeSpecialChar)
        {
            if (!bLongerThanEight)
            {
                if (!bHasAlphabet)
                {
                    if (!bHasNumber)
                    {
                        if (!bSameAsLogin)
                        {
                            if (!bTooSimple)
                            {
                                return true;
                            }
                        }
                    }    
                }
            }
        }
        return false;
    }


    public bool ValidPassword_GOOD()
    {
        if (!bIncludeSpecialChar)
            return false;

        if (!bLongerThanEight)
            return false;

        if (!bHasAlphabet)
            return false;

        if (!bHasNumber)
            return false;

        if (!bSameAsLogin)
            return false;

        if (!bTooSimple)
            return false;

        return true;
    }


    public bool IsLongPressedName(string name, string typed)
    {
        int i = 0, j = 0;

        while (j < typed.Length)
        {
            // if same char for same position move forward
            if (i < name.Length && name[i] == typed[j])
            {
                i++;
                j++;
            }
            // if long pressed -> only same j = j - 1 , move j(typed) only
            else if (j > 0 && typed[j] == typed[j - 1])
            {
                j++;
            }
            else
            {
                return false;
            }
        }

        return i == name.Length;
    }

    // 9/11/2025 - change a letter 6 to 9 to change max int
    public int Maximum69Number(int num)
    {
        //int nMax = 0;
        int nMaxSixPos = -1;
        int nMinNinePos = -1;

        string sNum = num.ToString();

        for (int i = 0; i < sNum.Length; i++)
        {
            if (sNum[i] == '6')
            {
                nMaxSixPos = i;
                break;
            }
        }

        if (nMaxSixPos == -1)
            return num;
        char[] arrNum = sNum.ToCharArray();
        arrNum[nMaxSixPos] = '9';
        int nResult = 0;
        int.TryParse(new string(arrNum), out nResult);

        return nResult;
    }

    // q 1331. 9/11/2025
    public int[] ArrayRankTransform(int[] arr)
    {
        int[] arrRank = (int[])arr.Clone();

        Array.Sort(arrRank);
        arrRank = arrRank.Distinct().ToArray();

        List<int> list = new List<int>();

        foreach (int n in arr)
        {
            int nIdx = Array.IndexOf(arrRank, n);
            list.Add(nIdx + 1);
        }

        return list.ToArray();
    }
    /*
    [37,12,28,9,100,56,80,5,12]
    [5,9,12,12,28,37,56,80,100]
    1  2  3  3  4  5  6  7  8
    Output
    [6,3,5,2,9,7,8,1,3]
    Expected
    [5,3,4,2,8,6,7,1,3]
    */

    // 9/12/2025 - 118 pascal's triangle
    public IList<IList<int>> Generate(int numRows)
    {
        List<IList<int>> list = new List<IList<int>>();

        if (numRows == 0)
            return list;

        list.Add(new List<int> { 1 });

        for (int i = 1; i < numRows; i++)
        {
            List<int> listadd = new List<int>();
            listadd.Add(1);
            for (int j = 1; j < list.Count; j++)
            {
                var prev = (List<int>)list[i - 1];
                listadd.Add(prev[j - 1] + prev[j]);
            }
            listadd.Add(1);
            list.Add(listadd);
        }

        return list;
    }


    // 9/12/2025 - can place floweres
    public bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        int nPlanted = 0;

        for (int i = 0; i < flowerbed.Length; i++)
        {
            if (flowerbed[i] == 0) // when empty place check left and right empty 
            {
                bool left = (i == 0) || (flowerbed[i - 1] == 0); // check left empty
                bool right = (i == flowerbed.Length - 1) || (flowerbed[i + 1] == 0); // check right empty

                if (left && right)
                {
                    nPlanted++;
                    flowerbed[i] = 1;
                    if (nPlanted == n)
                        return true;
                }
            }
        }

        return nPlanted >= n;
    }
}

