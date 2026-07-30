// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.IllegalWordsSearch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

[Obsolete("IllegalWordsSearch类太费精力了，头发稀疏了。我未来可能以敏感词过滤做为创业项目，所以这是最后的开源版本，不再免费补bug了，修复了2020-10-8日前所有bug。")]
public class IllegalWordsSearch : BaseSearchEx3
{
  private int[] _blacklist = new int[0];
  public bool UseSkipWordFilter = true;
  private const string _skipList = " \t\r\n~!@#$%^&*()_+-=【】、[]{}|;':\"，。、《》？αβγδεζηθικλμνξοπρστυφχψωΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ。，、；：？！…—·ˉ¨‘’“”々～‖∶＂＇｀｜〃〔〕〈〉《》「」『』．〖〗【】（）［］｛｝ⅠⅡⅢⅣⅤⅥⅦⅧⅨⅩⅪⅫ\u2488\u2489\u248A\u248B\u248C\u248D\u248E\u248F\u2490\u2491\u2492\u2493\u2494\u2495\u2496\u2497\u2498\u2499\u249A\u249B\u3220\u3221\u3222\u3223\u3224\u3225\u3226\u3227\u3228\u3229\u2460\u2461\u2462\u2463\u2464\u2465\u2466\u2467\u2468\u2469\u2474\u2475\u2476\u2477\u2478\u2479\u247A\u247B\u247C\u247D\u247E\u247F\u2480\u2481\u2482\u2483\u2484\u2485\u2486\u2487≈≡≠＝≤≥＜＞≮≯∷±＋－×÷／∫∮∝∞∧∨∑∏∪∩∈∵∴⊥∥∠⌒⊙≌∽√§№☆★○●◎◇◆□℃‰€■△▲※→←↑↓〓¤°＃＆＠＼︿＿￣―♂♀┌┍┎┐┑┒┓─┄┈├┝┞┟┠┡┢┣│┆┊┬┭┮┯┰┱┲┳┼┽┾┿╀╁╂╃└┕┖┗┘┙┚┛━┅┉┤┥┦┧┨┩┪┫┃┇┋┴┵┶┷┸┹┺┻╋╊╉╈╇╆╅╄";
  private bool[] _skipBitArray;
  public bool UseDuplicateWordFilter = true;
  public bool UseDBCcaseConverter = true;
  public bool UseIgnoreCase = true;

  public event SkipWordFilterHandler SkipWordFilter;

  public event CharTranslateHandler CharTranslate;

  public event StringMatchHandler StringMatch;

  public IllegalWordsSearch()
  {
    this._skipBitArray = new bool[65536 /*0x010000*/];
    for (int index = 0; index < " \t\r\n~!@#$%^&*()_+-=【】、[]{}|;':\"，。、《》？αβγδεζηθικλμνξοπρστυφχψωΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ。，、；：？！…—·ˉ¨‘’“”々～‖∶＂＇｀｜〃〔〕〈〉《》「」『』．〖〗【】（）［］｛｝ⅠⅡⅢⅣⅤⅥⅦⅧⅨⅩⅪⅫ\u2488\u2489\u248A\u248B\u248C\u248D\u248E\u248F\u2490\u2491\u2492\u2493\u2494\u2495\u2496\u2497\u2498\u2499\u249A\u249B\u3220\u3221\u3222\u3223\u3224\u3225\u3226\u3227\u3228\u3229\u2460\u2461\u2462\u2463\u2464\u2465\u2466\u2467\u2468\u2469\u2474\u2475\u2476\u2477\u2478\u2479\u247A\u247B\u247C\u247D\u247E\u247F\u2480\u2481\u2482\u2483\u2484\u2485\u2486\u2487≈≡≠＝≤≥＜＞≮≯∷±＋－×÷／∫∮∝∞∧∨∑∏∪∩∈∵∴⊥∥∠⌒⊙≌∽√§№☆★○●◎◇◆□℃‰€■△▲※→←↑↓〓¤°＃＆＠＼︿＿￣―♂♀┌┍┎┐┑┒┓─┄┈├┝┞┟┠┡┢┣│┆┊┬┭┮┯┰┱┲┳┼┽┾┿╀╁╂╃└┕┖┗┘┙┚┛━┅┉┤┥┦┧┨┩┪┫┃┇┋┴┵┶┷┸┹┺┻╋╊╉╈╇╆╅╄".Length; ++index)
      this._skipBitArray[(int) " \t\r\n~!@#$%^&*()_+-=【】、[]{}|;':\"，。、《》？αβγδεζηθικλμνξοπρστυφχψωΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ。，、；：？！…—·ˉ¨‘’“”々～‖∶＂＇｀｜〃〔〕〈〉《》「」『』．〖〗【】（）［］｛｝ⅠⅡⅢⅣⅤⅥⅦⅧⅨⅩⅪⅫ\u2488\u2489\u248A\u248B\u248C\u248D\u248E\u248F\u2490\u2491\u2492\u2493\u2494\u2495\u2496\u2497\u2498\u2499\u249A\u249B\u3220\u3221\u3222\u3223\u3224\u3225\u3226\u3227\u3228\u3229\u2460\u2461\u2462\u2463\u2464\u2465\u2466\u2467\u2468\u2469\u2474\u2475\u2476\u2477\u2478\u2479\u247A\u247B\u247C\u247D\u247E\u247F\u2480\u2481\u2482\u2483\u2484\u2485\u2486\u2487≈≡≠＝≤≥＜＞≮≯∷±＋－×÷／∫∮∝∞∧∨∑∏∪∩∈∵∴⊥∥∠⌒⊙≌∽√§№☆★○●◎◇◆□℃‰€■△▲※→←↑↓〓¤°＃＆＠＼︿＿￣―♂♀┌┍┎┐┑┒┓─┄┈├┝┞┟┠┡┢┣│┆┊┬┭┮┯┰┱┲┳┼┽┾┿╀╁╂╃└┕┖┗┘┙┚┛━┅┉┤┥┦┧┨┩┪┫┃┇┋┴┵┶┷┸┹┺┻╋╊╉╈╇╆╅╄"[index]] = true;
  }

  public void SetSkipWords(string skipList)
  {
    this._skipBitArray = new bool[65536 /*0x010000*/];
    if (skipList == null)
      return;
    for (int index = 0; index < skipList.Length; ++index)
      this._skipBitArray[(int) skipList[index]] = true;
  }

  public override void SetKeywords(ICollection<string> keywords)
  {
    if (this.CharTranslate != null)
    {
      string[] keywords1 = new string[keywords.Count];
      int num = 0;
      foreach (string keyword in (IEnumerable<string>) keywords)
      {
        StringBuilder stringBuilder = new StringBuilder();
        for (int index = 0; index < keyword.Length; ++index)
          stringBuilder.Append(this.CharTranslate(keyword[index], keyword, index));
        keywords1[num++] = stringBuilder.ToString();
      }
      base.SetKeywords((ICollection<string>) keywords1);
    }
    else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
    {
      string[] keywords2 = new string[keywords.Count];
      int num = 0;
      foreach (string keyword in (IEnumerable<string>) keywords)
      {
        StringBuilder stringBuilder = new StringBuilder();
        for (int index = 0; index < keyword.Length; ++index)
          stringBuilder.Append(this.ToSenseWord(keyword[index]));
        keywords2[num++] = stringBuilder.ToString();
      }
      base.SetKeywords((ICollection<string>) keywords2);
    }
    else
      base.SetKeywords(keywords);
  }

  protected internal override void Save(BinaryWriter bw)
  {
    base.Save(bw);
    bw.Write(this.UseSkipWordFilter);
    byte[] byteArr1 = this.BoolArrToByteArr(this._skipBitArray);
    bw.Write(byteArr1.Length);
    bw.Write(byteArr1);
    bw.Write(this.UseDuplicateWordFilter);
    byte[] byteArr2 = this.IntArrToByteArr(this._blacklist);
    bw.Write(byteArr2.Length);
    bw.Write(byteArr2);
    bw.Write(this.UseIgnoreCase);
  }

  private byte[] BoolArrToByteArr(bool[] intArr)
  {
    int length = intArr.Length;
    byte[] dst = new byte[length];
    Buffer.BlockCopy((Array) intArr, 0, (Array) dst, 0, length);
    return dst;
  }

  protected internal override void Load(BinaryReader br)
  {
    base.Load(br);
    this.UseSkipWordFilter = br.ReadBoolean();
    int count1 = br.ReadInt32();
    this._skipBitArray = this.ByteArrToBoolArr(br.ReadBytes(count1));
    this.UseDuplicateWordFilter = br.ReadBoolean();
    int count2 = br.ReadInt32();
    this._blacklist = this.ByteArrToIntArr(br.ReadBytes(count2));
    this.UseIgnoreCase = br.ReadBoolean();
  }

  private bool[] ByteArrToBoolArr(byte[] btArr)
  {
    bool[] dst = new bool[(int) Math.Ceiling((double) btArr.Length / 1.0)];
    Buffer.BlockCopy((Array) btArr, 0, (Array) dst, 0, btArr.Length);
    return dst;
  }

  [Obsolete("IllegalWordsSearch类太费精力了，头发稀疏了。我未来可能以敏感词过滤做为创业项目，所以这是最后的开源版本，不再免费补bug了，修复了2020-10-8日前所有bug。")]
  public List<IllegalWordsSearchResult> FindAll(string text)
  {
    List<IllegalWordsSearchResult> all = new List<IllegalWordsSearchResult>();
    int index1 = 0;
    ushort num = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char c = text[index2];
      if (this.UseSkipWordFilter)
      {
        if (this.SkipWordFilter != null)
        {
          if (this.SkipWordFilter(c, text, index2))
            continue;
        }
        else if (this._skipBitArray[(int) c])
          continue;
      }
      if (this.CharTranslate != null)
        c = this.CharTranslate(c, text, index2);
      else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
        c = this.ToSenseWord(c);
      ushort key = this._dict[(int) c];
      if (key == (ushort) 0)
      {
        num = (ushort) c;
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
          index3 = !this.UseDuplicateWordFilter || (int) num != (int) c ? this._first[(int) key] : index1;
        if (index3 != 0 && this._end[index3] < this._end[index3 + 1] && this.CheckNextChar(text, c, index2))
        {
          for (int index4 = this._end[index3]; index4 < this._end[index3 + 1]; ++index4)
          {
            int index5 = this._resultIndex[index4];
            IllegalWordsSearchResult getIllegalResult = this.GetGetIllegalResult(text, index2, index5);
            if (getIllegalResult != null)
              all.Add(getIllegalResult);
          }
        }
        index1 = index3;
        num = (ushort) c;
      }
    }
    return all;
  }

  [Obsolete("IllegalWordsSearch类太费精力了，头发稀疏了。我未来可能以敏感词过滤做为创业项目，所以这是最后的开源版本，不再免费补bug了，修复了2020-10-8日前所有bug。")]
  public IllegalWordsSearchResult FindFirst(string text)
  {
    int index1 = 0;
    ushort num = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char c = text[index2];
      if (this.UseSkipWordFilter)
      {
        if (this.SkipWordFilter != null)
        {
          if (this.SkipWordFilter(c, text, index2))
            continue;
        }
        else if (this._skipBitArray[(int) c])
          continue;
      }
      if (this.CharTranslate != null)
        c = this.CharTranslate(c, text, index2);
      else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
        c = this.ToSenseWord(c);
      ushort key = this._dict[(int) c];
      if (key == (ushort) 0)
      {
        num = (ushort) c;
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
          index3 = !this.UseDuplicateWordFilter || (int) num != (int) c ? this._first[(int) key] : index1;
        if (index3 != 0 && this._end[index3] < this._end[index3 + 1] && this.CheckNextChar(text, c, index2))
        {
          for (int index4 = this._end[index3]; index4 < this._end[index3 + 1]; ++index4)
          {
            int index5 = this._resultIndex[index4];
            IllegalWordsSearchResult getIllegalResult = this.GetGetIllegalResult(text, index2, index5);
            if (getIllegalResult != null)
              return getIllegalResult;
          }
        }
        index1 = index3;
        num = (ushort) c;
      }
    }
    return (IllegalWordsSearchResult) null;
  }

  [Obsolete("IllegalWordsSearch类太费精力了，头发稀疏了。我未来可能以敏感词过滤做为创业项目，所以这是最后的开源版本，不再免费补bug了，修复了2020-10-8日前所有bug。")]
  public bool ContainsAny(string text)
  {
    int index1 = 0;
    ushort num = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char c = text[index2];
      if (this.UseSkipWordFilter)
      {
        if (this.SkipWordFilter != null)
        {
          if (this.SkipWordFilter(c, text, index2))
            continue;
        }
        else if (this._skipBitArray[(int) c])
          continue;
      }
      if (this.CharTranslate != null)
        c = this.CharTranslate(c, text, index2);
      else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
        c = this.ToSenseWord(c);
      ushort key = this._dict[(int) c];
      if (key == (ushort) 0)
      {
        num = (ushort) c;
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
          index3 = !this.UseDuplicateWordFilter || (int) num != (int) c ? this._first[(int) key] : index1;
        if (index3 != 0 && this._end[index3] < this._end[index3 + 1] && this.CheckNextChar(text, c, index2))
        {
          for (int index4 = this._end[index3]; index4 < this._end[index3 + 1]; ++index4)
          {
            int index5 = this._resultIndex[index4];
            if (this.GetGetIllegalResult(text, index2, index5) != null)
              return true;
          }
        }
        index1 = index3;
        num = (ushort) c;
      }
    }
    return false;
  }

  [Obsolete("IllegalWordsSearch类太费精力了，头发稀疏了。我未来可能以敏感词过滤做为创业项目，所以这是最后的开源版本，不再免费补bug了，修复了2020-10-8日前所有bug。")]
  public string Replace(string text, char replaceChar = '*')
  {
    StringBuilder stringBuilder = new StringBuilder(text);
    int index1 = 0;
    ushort num = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char c = text[index2];
      if (this.UseSkipWordFilter)
      {
        if (this.SkipWordFilter != null)
        {
          if (this.SkipWordFilter(c, text, index2))
            continue;
        }
        else if (this._skipBitArray[(int) c])
          continue;
      }
      if (this.CharTranslate != null)
        c = this.CharTranslate(c, text, index2);
      else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
        c = this.ToSenseWord(c);
      ushort key = this._dict[(int) c];
      if (key == (ushort) 0)
      {
        num = (ushort) c;
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
          index3 = !this.UseDuplicateWordFilter || (int) num != (int) c ? this._first[(int) key] : index1;
        if (index3 != 0 && this._end[index3] < this._end[index3 + 1] && this.CheckNextChar(text, c, index2))
        {
          for (int index4 = this._end[index3]; index4 < this._end[index3 + 1]; ++index4)
          {
            int index5 = this._resultIndex[index4];
            IllegalWordsSearchResult getIllegalResult = this.GetGetIllegalResult(text, index2, index5);
            if (getIllegalResult != null)
            {
              for (int start = getIllegalResult.Start; start <= getIllegalResult.End; ++start)
                stringBuilder[start] = replaceChar;
              break;
            }
          }
        }
        index1 = index3;
        num = (ushort) c;
      }
    }
    return stringBuilder.ToString();
  }

  private bool CheckNextChar(string text, char c, int end)
  {
    if (!this.IsEnglishOrNumber(c) || end + 1 >= text.Length)
      return true;
    char c1 = text[end + 1];
    if (this.UseSkipWordFilter)
    {
      if (this.SkipWordFilter != null)
      {
        if (this.SkipWordFilter(c1, text, end + 1))
          return true;
      }
      else if (this._skipBitArray[(int) c1])
        return true;
    }
    if (this.CharTranslate != null)
      c1 = this.CharTranslate(c1, text, end + 1);
    else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
      c1 = this.ToSenseWord(c1);
    return !this.IsEnglishOrNumber(c1);
  }

  private IllegalWordsSearchResult GetGetIllegalResult(string text, int end, int index)
  {
    string keyword = this._keywords[index];
    int index1 = keyword.Length - 1;
    int start = end;
    for (int index2 = end; index2 >= 0; --index2)
    {
      char c = text[index2];
      if (this.UseSkipWordFilter)
      {
        if (this.SkipWordFilter != null)
        {
          if (this.SkipWordFilter(c, text, index2))
            continue;
        }
        else if (this._skipBitArray[(int) c])
          continue;
      }
      if (this.CharTranslate != null)
        c = this.CharTranslate(c, text, index2);
      else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
        c = this.ToSenseWord(c);
      if ((int) c == (int) keyword[index1])
      {
        --index1;
        if (index1 == -1)
        {
          start = index2;
          break;
        }
      }
    }
    for (int index3 = start; index3 >= 0; --index3)
    {
      char c = text[index3];
      if (this.CharTranslate != null)
        c = this.CharTranslate(c, text, index3);
      else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
        c = this.ToSenseWord(c);
      if ((int) c == (int) keyword[0])
        start = index3;
      else
        break;
    }
    return this.GetGetIllegalResult(text, keyword, start, end, index);
  }

  private IllegalWordsSearchResult GetGetIllegalResult(
    string text,
    string key,
    int start,
    int end,
    int index)
  {
    if (start > 0)
    {
      char c1 = text[start];
      if (this.CharTranslate != null)
        c1 = this.CharTranslate(c1, text, start);
      if (this.IsEnglishOrNumber(c1))
      {
        char c2 = text[start - 1];
        if (this.CharTranslate != null)
          c2 = this.CharTranslate(c2, text, start - 1);
        else if (this.UseDBCcaseConverter || this.UseIgnoreCase)
          c2 = this.ToSenseWord(c2);
        if (this.IsEnglishOrNumber(c2))
          return (IllegalWordsSearchResult) null;
      }
    }
    string keyword = text.Substring(start, end - start + 1);
    int type = this._blacklist.Length > index ? this._blacklist[index] : 0;
    if (this.StringMatch == null)
      return new IllegalWordsSearchResult(keyword, start, end, index, key, type);
    return this.StringMatch(text, start, end, keyword, index, key, this._blacklist[index]) ? new IllegalWordsSearchResult(keyword, start, end, index, key, type) : (IllegalWordsSearchResult) null;
  }

  private bool IsEnglishOrNumber(char c)
  {
    return c < '\u0080' && (c >= '0' && c <= '9' || c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z');
  }

  private char ToSenseWord(char c)
  {
    if (this.UseIgnoreCase && c >= 'A' && c <= 'Z')
      return (char) ((uint) c | 32U /*0x20*/);
    if (this.UseDBCcaseConverter)
    {
      if (c == '　')
        return ' ';
      if (c >= '\uFF00' && c < '｟')
      {
        int senseWord = (int) c - 65248;
        if (this.UseIgnoreCase && 65 <= senseWord && senseWord <= 90)
          senseWord |= 32 /*0x20*/;
        return (char) senseWord;
      }
    }
    return c;
  }

  public void SetBlacklist(int[] blacklist)
  {
    if (this._keywords == null)
      throw new NullReferenceException("请先使用SetKeywords方法设置关键字！");
    if (blacklist.Length != this._keywords.Length)
      throw new ArgumentException("请关键字与黑名单列表的长度要一样长！");
    this._blacklist = blacklist;
  }
}
