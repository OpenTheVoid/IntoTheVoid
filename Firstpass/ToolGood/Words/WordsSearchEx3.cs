// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.WordsSearchEx3
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.IO;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

public class WordsSearchEx3 : BaseSearchEx2
{
  protected int[] _guides2;
  protected int[] _guidesLength;

  protected internal override void Load(BinaryReader br)
  {
    base.Load(br);
    this._guides2 = new int[this._guides.Length];
    this._guidesLength = new int[this._guides.Length];
    for (int index = 0; index < this._guides2.Length; ++index)
    {
      this._guides2[index] = this._guides[index][0];
      this._guidesLength[index] = this._keywords[this._guides2[index]].Length;
    }
  }

  public override void SetKeywords(ICollection<string> keywords)
  {
    base.SetKeywords(keywords);
    this._guides2 = new int[this._guides.Length];
    this._guidesLength = new int[this._guides.Length];
    for (int index = 0; index < this._guides2.Length; ++index)
    {
      this._guides2[index] = this._guides[index][0];
      this._guidesLength[index] = this._keywords[this._guides2[index]].Length;
    }
  }

  public unsafe List<WordsSearchResult> FindAll(string text)
  {
    List<WordsSearchResult> all = new List<WordsSearchResult>();
    int length = text.Length;
    fixed (int* numPtr1 = &this._next[0])
      fixed (int* numPtr2 = &this._check[0])
        fixed (int* numPtr3 = &this._key[0])
          fixed (int* numPtr4 = &this._dict[0])
            fixed (char* chPtr = text)
            {
              int index1 = 0;
              for (int end = 0; end < length; ++end)
              {
                int num = numPtr4[(ushort) chPtr[end]];
                if (num == 0)
                {
                  index1 = 0;
                }
                else
                {
                  int index2 = numPtr1[index1] + num;
                  bool flag = numPtr3[index2] == num;
                  if (!flag && index1 != 0)
                  {
                    index1 = 0;
                    index2 = *numPtr1 + num;
                    flag = numPtr3[index2] == num;
                  }
                  if (flag)
                  {
                    int index3 = numPtr2[index2];
                    if (index3 > 0)
                    {
                      foreach (int index4 in this._guides[index3])
                      {
                        string keyword = this._keywords[index4];
                        WordsSearchResult wordsSearchResult = new WordsSearchResult(keyword, end + 1 - keyword.Length, end, index4);
                        all.Add(wordsSearchResult);
                      }
                    }
                    index1 = index2;
                  }
                }
              }
            }
    return all;
  }

  public unsafe WordsSearchResult FindFirst(string text)
  {
    int length = text.Length;
    fixed (int* numPtr1 = &this._next[0])
      fixed (int* numPtr2 = &this._check[0])
        fixed (int* numPtr3 = &this._key[0])
          fixed (int* numPtr4 = &this._dict[0])
            fixed (char* chPtr = text)
            {
              int index1 = 0;
              for (int end = 0; end < length; ++end)
              {
                int num = numPtr4[(ushort) chPtr[end]];
                if (num == 0)
                {
                  index1 = 0;
                }
                else
                {
                  int index2 = numPtr1[index1] + num;
                  if (numPtr3[index2] == num)
                  {
                    int index3 = numPtr2[index2];
                    if (index3 > 0)
                    {
                      string keyword = this._keywords[this._guides2[index3]];
                      return new WordsSearchResult(keyword, end + 1 - keyword.Length, end, this._guides2[index3]);
                    }
                    index1 = index2;
                  }
                  else
                  {
                    index1 = 0;
                    int index4 = numPtr1[index1] + num;
                    if (numPtr3[index4] == num)
                    {
                      int index5 = numPtr2[index4];
                      if (index5 > 0)
                      {
                        string keyword = this._keywords[this._guides2[index5]];
                        return new WordsSearchResult(keyword, end + 1 - keyword.Length, end, this._guides2[index5]);
                      }
                      index1 = index4;
                    }
                  }
                }
              }
            }
    return (WordsSearchResult) null;
  }

  public unsafe bool ContainsAny(string text)
  {
    int length = text.Length;
    fixed (int* numPtr1 = &this._next[0])
      fixed (int* numPtr2 = &this._check[0])
        fixed (int* numPtr3 = &this._key[0])
          fixed (int* numPtr4 = &this._dict[0])
            fixed (char* chPtr = text)
            {
              int index1 = 0;
              for (int index2 = 0; index2 < length; ++index2)
              {
                int num = numPtr4[(ushort) chPtr[index2]];
                if (num == 0)
                {
                  index1 = 0;
                }
                else
                {
                  int index3 = numPtr1[index1] + num;
                  if (numPtr3[index3] == num)
                  {
                    if (numPtr2[index3] > 0)
                      return true;
                    index1 = index3;
                  }
                  else
                  {
                    index1 = 0;
                    int index4 = numPtr1[index1] + num;
                    if (numPtr3[index4] == num)
                    {
                      if (numPtr2[index4] > 0)
                        return true;
                      index1 = index4;
                    }
                  }
                }
              }
            }
    return false;
  }

  public unsafe string Replace(string text, char replaceChar = '*')
  {
    StringBuilder stringBuilder = new StringBuilder(text);
    int length = text.Length;
    fixed (int* numPtr1 = &this._next[0])
      fixed (int* numPtr2 = &this._check[0])
        fixed (int* numPtr3 = &this._key[0])
          fixed (int* numPtr4 = &this._dict[0])
            fixed (int* numPtr5 = &this._guidesLength[0])
              fixed (char* chPtr = text)
              {
                int index1 = 0;
                for (int index2 = 0; index2 < length; ++index2)
                {
                  int num1 = numPtr4[(ushort) chPtr[index2]];
                  if (num1 == 0)
                  {
                    index1 = 0;
                  }
                  else
                  {
                    int index3 = numPtr1[index1] + num1;
                    bool flag = numPtr3[index3] == num1;
                    if (!flag && index1 != 0)
                    {
                      index1 = 0;
                      index3 = *numPtr1 + num1;
                      flag = numPtr3[index3] == num1;
                    }
                    if (flag)
                    {
                      int index4 = numPtr2[index3];
                      if (index4 > 0)
                      {
                        int num2 = numPtr5[index4];
                        for (int index5 = index2 + 1 - num2; index5 <= index2; ++index5)
                          stringBuilder[index5] = replaceChar;
                      }
                      index1 = index3;
                    }
                  }
                }
              }
    return stringBuilder.ToString();
  }
}
