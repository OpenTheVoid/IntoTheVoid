// Decompiled with JetBrains decompiler
// Type: StringNumberExtractor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Text.RegularExpressions;

#nullable disable
public static class StringNumberExtractor
{
  public static int ExtractTrailingNumber(string input)
  {
    if (string.IsNullOrEmpty(input))
      return -1;
    Match match = Regex.Match(input, "(\\d+)$");
    int result;
    return match.Success && int.TryParse(match.Value, out result) ? result : -1;
  }

  public static int ExtractNumberAfterPrefix(string input, string prefix)
  {
    int result;
    return string.IsNullOrEmpty(input) || string.IsNullOrEmpty(prefix) || !input.StartsWith(prefix) || !int.TryParse(input.Substring(prefix.Length), out result) ? -1 : result;
  }

  public static int[] ExtractAllNumbers(string input)
  {
    if (string.IsNullOrEmpty(input))
      return new int[0];
    MatchCollection matchCollection = Regex.Matches(input, "\\d+");
    int[] allNumbers = new int[matchCollection.Count];
    for (int i = 0; i < matchCollection.Count; ++i)
    {
      int result;
      if (int.TryParse(matchCollection[i].Value, out result))
        allNumbers[i] = result;
    }
    return allNumbers;
  }
}
