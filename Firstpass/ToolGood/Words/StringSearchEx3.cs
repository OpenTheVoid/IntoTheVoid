// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.StringSearchEx3
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.IO;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

public class StringSearchEx3 : BaseSearchEx2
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

  public unsafe List<string> FindAll(string text)
  {
    int length = text.Length;
    List<string> all = new List<string>();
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
                  bool flag = numPtr3[index3] == num;
                  if (!flag && index1 != 0)
                  {
                    index1 = 0;
                    index3 = *numPtr1 + num;
                    flag = numPtr3[index3] == num;
                  }
                  if (flag)
                  {
                    int index4 = numPtr2[index3];
                    if (index4 > 0)
                    {
                      foreach (int index5 in this._guides[index4])
                        all.Add(this._keywords[index5]);
                    }
                    index1 = index3;
                  }
                }
              }
            }
    return all;
  }

  public unsafe string FindFirst(string text)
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
                    int index4 = numPtr2[index3];
                    if (index4 > 0)
                      return this._keywords[this._guides2[index4]];
                    index1 = index3;
                  }
                  else
                  {
                    index1 = 0;
                    int index5 = numPtr1[index1] + num;
                    if (numPtr3[index5] == num)
                    {
                      int index6 = numPtr2[index5];
                      if (index6 > 0)
                        return this._keywords[this._guides2[index6]];
                      index1 = index5;
                    }
                  }
                }
              }
            }
    return (string) null;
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
