// Decompiled with JetBrains decompiler
// Type: StringExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public static class StringExtension
{
  public static string ReadLine(this string rawString, ref int position)
  {
    if (position < 0)
      return (string) null;
    int length = rawString.Length;
    int index = position;
    while (index < length)
    {
      char ch = rawString[index];
      switch (ch)
      {
        case '\n':
        case '\r':
          if (index > position)
          {
            string str = rawString.Substring(position, index - position);
            position = index + 1;
            if (ch != '\r' || position >= length || rawString[position] != '\n')
              return str;
            ++position;
            return str;
          }
          ++index;
          ++position;
          continue;
        default:
          ++index;
          continue;
      }
    }
    if (index <= position)
      return (string) null;
    string str1 = rawString.Substring(position, index - position);
    position = index;
    return str1;
  }
}
