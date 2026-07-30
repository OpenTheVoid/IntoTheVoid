// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Net.IPAddress
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Globalization;

#nullable disable
namespace Org.BouncyCastle.Utilities.Net;

public class IPAddress
{
  public static bool IsValid(string address)
  {
    return IPAddress.IsValidIPv4(address) || IPAddress.IsValidIPv6(address);
  }

  public static bool IsValidWithNetMask(string address)
  {
    return IPAddress.IsValidIPv4WithNetmask(address) || IPAddress.IsValidIPv6WithNetmask(address);
  }

  public static bool IsValidIPv4(string address)
  {
    try
    {
      return IPAddress.unsafeIsValidIPv4(address);
    }
    catch (FormatException ex)
    {
    }
    catch (OverflowException ex)
    {
    }
    return false;
  }

  private static bool unsafeIsValidIPv4(string address)
  {
    if (address.Length == 0)
      return false;
    int num1 = 0;
    string str = address + ".";
    int startIndex = 0;
    int num2;
    while (startIndex < str.Length && (num2 = str.IndexOf('.', startIndex)) > startIndex)
    {
      if (num1 == 4)
        return false;
      int num3 = int.Parse(str.Substring(startIndex, num2 - startIndex));
      if (num3 < 0 || num3 > (int) byte.MaxValue)
        return false;
      startIndex = num2 + 1;
      ++num1;
    }
    return num1 == 4;
  }

  public static bool IsValidIPv4WithNetmask(string address)
  {
    int length = address.IndexOf('/');
    string str = address.Substring(length + 1);
    if (length <= 0 || !IPAddress.IsValidIPv4(address.Substring(0, length)))
      return false;
    return IPAddress.IsValidIPv4(str) || IPAddress.IsMaskValue(str, 32 /*0x20*/);
  }

  public static bool IsValidIPv6WithNetmask(string address)
  {
    int length = address.IndexOf('/');
    string str = address.Substring(length + 1);
    if (length <= 0 || !IPAddress.IsValidIPv6(address.Substring(0, length)))
      return false;
    return IPAddress.IsValidIPv6(str) || IPAddress.IsMaskValue(str, 128 /*0x80*/);
  }

  private static bool IsMaskValue(string component, int size)
  {
    int num = int.Parse(component);
    try
    {
      return num >= 0 && num <= size;
    }
    catch (FormatException ex)
    {
    }
    catch (OverflowException ex)
    {
    }
    return false;
  }

  public static bool IsValidIPv6(string address)
  {
    try
    {
      return IPAddress.unsafeIsValidIPv6(address);
    }
    catch (FormatException ex)
    {
    }
    catch (OverflowException ex)
    {
    }
    return false;
  }

  private static bool unsafeIsValidIPv6(string address)
  {
    if (address.Length == 0)
      return false;
    int num1 = 0;
    string str = address + ":";
    bool flag = false;
    int startIndex = 0;
    int num2;
    while (startIndex < str.Length && (num2 = str.IndexOf(':', startIndex)) >= startIndex)
    {
      if (num1 == 8)
        return false;
      if (startIndex != num2)
      {
        string address1 = str.Substring(startIndex, num2 - startIndex);
        if (num2 == str.Length - 1 && address1.IndexOf('.') > 0)
        {
          if (!IPAddress.IsValidIPv4(address1))
            return false;
          ++num1;
        }
        else
        {
          int num3 = int.Parse(str.Substring(startIndex, num2 - startIndex), NumberStyles.AllowHexSpecifier);
          if (num3 < 0 || num3 > (int) ushort.MaxValue)
            return false;
        }
      }
      else
      {
        if (((num2 == 1 ? 0 : (num2 != str.Length - 1 ? 1 : 0)) & (flag ? 1 : 0)) != 0)
          return false;
        flag = true;
      }
      startIndex = num2 + 1;
      ++num1;
    }
    return num1 == 8 | flag;
  }
}
