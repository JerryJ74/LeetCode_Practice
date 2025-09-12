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
}

