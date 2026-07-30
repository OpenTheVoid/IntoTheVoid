// Decompiled with JetBrains decompiler
// Type: EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace EliTools.IllegalWordsDetection.Scripts;

public static class IllegalWordsDetection
{
  private static HashSet<string> illegalWordSet = new HashSet<string>();
  private static byte[] charPos_InAllIllegalWords = new byte[(int) ushort.MaxValue];
  private static byte[] lengths_StartWithKey = new byte[(int) ushort.MaxValue];
  private static byte[] maxLength_StartWithKey = new byte[(int) ushort.MaxValue];
  private static BitArray isHasIllegalWord_EndWithKey = new BitArray((int) ushort.MaxValue);
  private static BitArray toSkipBitArray = new BitArray((int) ushort.MaxValue);
  private static readonly string toSkipList = " \t\r\n`~!@#$%^&*()_+-=[]\\;',./{}|:\"<>?·~！@#￥%……&*（）——+-=【】、；’，。、{}|：”《》？αβγδεζηθικλμνξοπρστυφχψωΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ。，、；：？！…—·ˉ¨‘’“”々～‖∶＂＇｀｜〃〔〕〈〉《》「」『』．〖〗【】（）［］｛｝ⅠⅡⅢⅣⅤⅥⅦⅧⅨⅩⅪⅫ≈≡≠＝≤≥＜＞≮≯∷±＋－×÷／∫∮∝∞∧∨∑∏∪∩∈∵∴⊥∥∠⌒⊙≌∽√§№☆★○●◎◇◆□℃‰€■△▲※→←↑↓〓¤°＃＆＠＼︿＿￣―♂♀┌┍┎┐┑┒┓─┄┈├┝┞┟┠┡┢┣│┆┊┬┭┮┯┰┱┲┳┼┽┾┿╀╁╂╃└┕┖┗┘┙┚┛━┅┉┤┥┦┧┨┩┪┫┃┇┋┴┵┶┷┸┹┺┻╋╊╉╈╇╆╅╄";

  public static void Init(string[] illegalWords)
  {
    if (illegalWords == null || illegalWords.Length == 0)
      return;
    foreach (char toSkip in EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.toSkipList)
      EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.toSkipBitArray[(int) toSkip] = true;
    foreach (string illegalWord in illegalWords)
    {
      string skip = EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.RemoveSymbolsToSkip(illegalWord.Trim());
      if (!string.IsNullOrEmpty(skip))
      {
        string lower = skip.ToLower();
        int length = lower.Length;
        for (int index = 0; index < length; ++index)
        {
          if (index < 7)
            EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.charPos_InAllIllegalWords[(int) lower[index]] |= (byte) (1 << index);
          else
            EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.charPos_InAllIllegalWords[(int) lower[index]] |= (byte) 128 /*0x80*/;
        }
        int num1 = Math.Min(8, length);
        int num2 = Math.Min((int) byte.MaxValue, length);
        char index1 = lower[0];
        char index2 = lower[length - 1];
        EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.lengths_StartWithKey[(int) index1] |= (byte) (1 << num1 - 1);
        if ((int) EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.maxLength_StartWithKey[(int) index1] < num2)
          EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.maxLength_StartWithKey[(int) index1] = (byte) num2;
        EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.isHasIllegalWord_EndWithKey[(int) index2] = true;
        if (!EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.illegalWordSet.Contains(lower))
          EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.illegalWordSet.Add(lower);
      }
    }
  }

  public static bool IsExistIllegalWords(string text)
  {
    text = EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.RemoveSymbolsToSkip(text);
    if (string.IsNullOrEmpty(text))
      return false;
    text = text.ToLower();
    int charOfIllegalWords;
    for (int curCharIndex = 0; curCharIndex < text.Length; curCharIndex = charOfIllegalWords + 1)
    {
      charOfIllegalWords = EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.FindFirstChar_IsFirstCharOfIllegalWords(text, curCharIndex);
      if (charOfIllegalWords >= text.Length)
        return false;
      if (EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.HasIllegalWord_LengthIs1_StartWithKey(text[charOfIllegalWords]) || EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.HasIllegalWord_StartWithCurPos(text, charOfIllegalWords))
        return true;
    }
    return false;
  }

  public static string Filter(string text, char mask = '*')
  {
    List<KeyValuePair<int, char>> removedDic;
    text = EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.RemoveSymbolsToSkip(text, out removedDic);
    StringBuilder textSb = new StringBuilder(text);
    foreach (KeyValuePair<int, int> detectIllegalWord in EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.DetectIllegalWords(text))
    {
      for (int key = detectIllegalWord.Key; key < detectIllegalWord.Key + detectIllegalWord.Value; ++key)
        textSb[key] = mask;
    }
    return EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.AddRemovedSymbol(textSb, removedDic).ToString();
  }

  private static Dictionary<int, int> DetectIllegalWords(string text_RemovedSymbolToSkip)
  {
    string str = text_RemovedSymbolToSkip;
    Dictionary<int, int> dictionary = new Dictionary<int, int>();
    if (string.IsNullOrEmpty(str))
      return dictionary;
    string lower = str.ToLower();
    int charOfIllegalWords;
    for (int curCharIndex = 0; curCharIndex < lower.Length; curCharIndex = charOfIllegalWords + 1)
    {
      charOfIllegalWords = EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.FindFirstChar_IsFirstCharOfIllegalWords(lower, curCharIndex);
      if (charOfIllegalWords >= lower.Length)
        return dictionary;
      if (EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.HasIllegalWord_LengthIs1_StartWithKey(lower[charOfIllegalWords]))
      {
        dictionary.Add(charOfIllegalWords, 1);
      }
      else
      {
        int endIndex;
        if (EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.HasIllegalWord_StartWithCurPos(lower, charOfIllegalWords, out endIndex))
          dictionary.Add(charOfIllegalWords, endIndex - charOfIllegalWords + 1);
      }
    }
    return dictionary;
  }

  private static int FindFirstChar_IsFirstCharOfIllegalWords(string text, int curCharIndex)
  {
    while (curCharIndex < text.Length && !EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.IsFirstCharOfIllegalWords(text[curCharIndex]))
      ++curCharIndex;
    return curCharIndex;
  }

  private static bool HasIllegalWord_StartWithCurPos(string text, int curCharIndex)
  {
    return EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.HasIllegalWord_StartWithCurPos(text, curCharIndex, out int _);
  }

  private static bool HasIllegalWord_StartWithCurPos(
    string text,
    int curCharIndex,
    out int endIndex)
  {
    endIndex = 0;
    for (int nth = 1; nth < text.Length - curCharIndex; ++nth)
    {
      int num = (int) EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.maxLength_StartWithKey[(int) text[curCharIndex]];
      if (nth >= num && num < (int) byte.MaxValue || !EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.IsNthCharOfIllegalWords(text[curCharIndex + nth], nth))
        return false;
      if (EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.IsEndCharOfIllegalWords(text[curCharIndex + nth]) && EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.illegalWordSet.Contains(text.Substring(curCharIndex, nth + 1)))
      {
        endIndex = curCharIndex + nth;
        return true;
      }
    }
    return false;
  }

  private static bool IsFirstCharOfIllegalWords(char @char)
  {
    return EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.maxLength_StartWithKey[(int) @char] > (byte) 0;
  }

  private static bool HasIllegalWord_LengthIs1_StartWithKey(char @char)
  {
    return ((int) EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.lengths_StartWithKey[(int) @char] & 1) == 1;
  }

  private static bool IsNthCharOfIllegalWords(char @char, int nth)
  {
    int inAllIllegalWord = (int) EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.charPos_InAllIllegalWords[(int) @char];
    byte num1 = (byte) (1 << nth);
    int num2 = (int) num1;
    return (inAllIllegalWord & num2) == (int) num1;
  }

  private static bool IsEndCharOfIllegalWords(char @char)
  {
    return EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.isHasIllegalWord_EndWithKey[(int) @char];
  }

  private static string RemoveSymbolsToSkip(string text)
  {
    return EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.RemoveSymbolsToSkip(text, out List<KeyValuePair<int, char>> _);
  }

  private static string RemoveSymbolsToSkip(
    string text,
    out List<KeyValuePair<int, char>> removedDic)
  {
    removedDic = new List<KeyValuePair<int, char>>();
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = text.Length - 1; index >= 0; --index)
    {
      if (!EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.toSkipBitArray[(int) text[index]])
        stringBuilder.Insert(0, text[index]);
      else
        removedDic.Add(new KeyValuePair<int, char>(index, text[index]));
    }
    return stringBuilder.ToString();
  }

  private static StringBuilder AddRemovedSymbol(
    StringBuilder textSb,
    List<KeyValuePair<int, char>> removedDic)
  {
    for (int index = removedDic.Count - 1; index >= 0; --index)
    {
      StringBuilder stringBuilder = textSb;
      KeyValuePair<int, char> keyValuePair = removedDic[index];
      int key = keyValuePair.Key;
      keyValuePair = removedDic[index];
      int num = (int) keyValuePair.Value;
      stringBuilder.Insert(key, (char) num);
    }
    return textSb;
  }
}
