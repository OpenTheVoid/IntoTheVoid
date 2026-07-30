// Decompiled with JetBrains decompiler
// Type: StringUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

#nullable disable
public class StringUtility
{
  private static readonly Dictionary<int, string> concatCacheDict = new Dictionary<int, string>(17);
  private static readonly Dictionary<string, Dictionary<char, string[]>> splitCacheDict = new Dictionary<string, Dictionary<char, string[]>>(17);

  public static string ChangeString2TmpSpriteName(string oriStr, bool isIndex = true)
  {
    if (string.IsNullOrEmpty(oriStr))
      return string.Empty;
    return isIndex ? $"<sprite index={oriStr}>" : $"<sprite name=\"{oriStr}\">";
  }

  public static unsafe void UnsafeStringCopy(string strA, string strB)
  {
    fixed (char* src = strA)
      fixed (char* dest = strB)
        StringUtility.Memcopy((byte*) dest, (byte*) src, 6);
  }

  public static string UnsafeStringMultConcat(params string[] strs)
  {
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strs))
      return "";
    if (strs.Length == 1)
      return strs[0];
    string strA = strs[0];
    for (int index = 1; index < strs.Length; ++index)
      strA = StringUtility.UnsafeStringConcat(strA, strs[index]);
    return strA;
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void UnsafeObjNameConcat(GameObject obj, string strA, string strB)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    string str = StringUtility.UnsafeStringConcat(strA, strB);
    obj.name = str;
  }

  public static unsafe string UnsafeStringConcat(string strA, string strB, bool rmvFromCache = false)
  {
    if (string.IsNullOrEmpty(strA))
      return strB;
    if (string.IsNullOrEmpty(strB))
      return strA;
    int length1 = strA.Length;
    int length2 = strB.Length;
    int key = length1 + length2;
    string str1 = (string) null;
    if (!StringUtility.concatCacheDict.TryGetValue(key, out str1))
    {
      string str2 = strA + strB;
      if (!rmvFromCache)
        StringUtility.concatCacheDict.Add(key, str2);
      return str2;
    }
    if (rmvFromCache)
      StringUtility.concatCacheDict.Remove(key);
    fixed (char* src1 = strA)
      fixed (char* src2 = strB)
      {
        string str3 = str1;
        char* dest = (char*) &str3;
        if ((IntPtr) dest != IntPtr.Zero)
          dest += RuntimeHelpers.OffsetToStringData;
        int len = length1 * 2;
        StringUtility.Memcopy((byte*) dest, (byte*) src1, len);
        StringUtility.Memcopy((byte*) ((IntPtr) dest + len), (byte*) src2, length2 * 2);
        str3 = (string) null;
      }
    return str1;
  }

  public static void PutConcatStrToCache(string str)
  {
    if (string.IsNullOrEmpty(str))
      return;
    int length = str.Length;
    if (StringUtility.concatCacheDict.ContainsKey(length))
      return;
    StringUtility.concatCacheDict[length] = str;
  }

  public static unsafe void Memcopy(byte* dest, byte* src, int len)
  {
    while (--len >= 0)
      dest[len] = src[len];
  }

  public static bool GetSplits(string des, char separator, out string[] splits)
  {
    splits = (string[]) null;
    if (string.IsNullOrEmpty(des))
      return false;
    Dictionary<char, string[]> dictionary;
    if (!StringUtility.splitCacheDict.TryGetValue(des, out dictionary))
    {
      dictionary = new Dictionary<char, string[]>();
      StringUtility.splitCacheDict[des] = dictionary;
    }
    string[] strArray;
    if (!dictionary.TryGetValue(separator, out strArray))
    {
      strArray = des.Split(separator, StringSplitOptions.None);
      dictionary[separator] = strArray;
    }
    splits = strArray;
    return true;
  }

  public static void ClearCacheString()
  {
    StringUtility.concatCacheDict?.Clear();
    StringUtility.splitCacheDict?.Clear();
  }
}
