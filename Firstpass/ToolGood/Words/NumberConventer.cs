// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.NumberConventer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace ToolGood.Words;

internal static class NumberConventer
{
  public static Decimal ChnToArab(string ChnNum)
  {
    Decimal num = 0M;
    string str = ChnNum;
    bool flag = false;
    if (ChnNum.IndexOf("负") != -1)
    {
      flag = true;
      str = str.Replace("负", string.Empty);
    }
    string[] strArray1 = str.Replace("点", ".").Replace("分", "").Replace("角", "").Replace("元", ".").Replace("拾", "十").Replace("佰", "百").Replace("仟", "千").Replace("萬", "万").Replace("億", "亿").Split('.', StringSplitOptions.None);
    if (strArray1.Length > 1)
      num = NumberConventer.GetArabDotPart(strArray1[1]);
    string[] strArray2 = strArray1[0].Split(new char[1]
    {
      '亿'
    }, StringSplitOptions.RemoveEmptyEntries);
    if (strArray2.Length == 3)
      num += NumberConventer.HandlePart(strArray2[0]) * 10000000000000000M + NumberConventer.HandlePart(strArray2[1]) * 100000000M + NumberConventer.HandlePart(strArray2[2]);
    else if (strArray2.Length == 2)
      num += NumberConventer.HandlePart(strArray2[0]) * 100000000M + NumberConventer.HandlePart(strArray2[1]);
    else if (strArray2.Length == 1)
      num += NumberConventer.HandlePart(strArray2[0]);
    return flag ? -num : num;
  }

  private static Decimal HandlePart(string num)
  {
    Decimal num1 = 0M;
    string[] strArray = num.Split(new char[1]{ '万' }, StringSplitOptions.RemoveEmptyEntries);
    for (int index = 0; index < strArray.Length; ++index)
      num1 += Convert.ToDecimal(NumberConventer.GetArabThousandPart(strArray[strArray.Length - index - 1])) * Convert.ToDecimal(Math.Pow(10000.0, Convert.ToDouble(index)));
    return num1;
  }

  private static Decimal GetArabDotPart(string dotpart)
  {
    string str = "0.";
    for (int index = 0; index < dotpart.Length; ++index)
      str += NumberConventer.switchNum(dotpart[index].ToString()).ToString();
    return Convert.ToDecimal(str);
  }

  private static int GetArabThousandPart(string number)
  {
    string str = number;
    if (str == "零")
      return 0;
    if (str != string.Empty && str[0].ToString() == "十")
      str = "一" + str;
    string n = str.Replace("零", string.Empty);
    int arabThousandPart = 0;
    int length1 = n.IndexOf("千");
    if (length1 != -1)
    {
      arabThousandPart += NumberConventer.switchNum(n.Substring(0, length1)) * 1000;
      n = n.Remove(0, length1 + 1);
    }
    int length2 = n.IndexOf("百");
    if (length2 != -1)
    {
      arabThousandPart += NumberConventer.switchNum(n.Substring(0, length2)) * 100;
      n = n.Remove(0, length2 + 1);
    }
    int length3 = n.IndexOf("十");
    if (length3 != -1)
    {
      arabThousandPart += NumberConventer.switchNum(n.Substring(0, length3)) * 10;
      n = n.Remove(0, length3 + 1);
    }
    if (n != string.Empty)
      arabThousandPart += NumberConventer.switchNum(n);
    return arabThousandPart;
  }

  private static int switchNum(string n)
  {
    switch (n)
    {
      case "一":
        return 1;
      case "七":
        return 7;
      case "三":
        return 3;
      case "两":
        return 2;
      case "九":
        return 9;
      case "二":
        return 2;
      case "五":
        return 5;
      case "伍":
        return 5;
      case "八":
        return 8;
      case "六":
        return 6;
      case "叁":
        return 3;
      case "四":
        return 4;
      case "壹":
        return 1;
      case "捌":
        return 8;
      case "柒":
        return 7;
      case "玖":
        return 9;
      case "肆":
        return 4;
      case "贰":
        return 2;
      case "陆":
        return 6;
      case "零":
        return 0;
      default:
        return -1;
    }
  }
}
