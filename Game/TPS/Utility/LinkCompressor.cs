// Decompiled with JetBrains decompiler
// Type: TPS.Utility.LinkCompressor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#nullable disable
namespace TPS.Utility;

public static class LinkCompressor
{
  private const string COMPRESSED_PREFIX = "#LC#";
  private const string COMPRESSED_SUFFIX = "#";
  private static readonly byte XOR_KEY = 90;
  private const string BASE_CHARS = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

  public static string CompressLink(string originalText)
  {
    if (string.IsNullOrEmpty(originalText))
      return originalText;
    try
    {
      byte[] bytes = Encoding.UTF8.GetBytes(originalText);
      for (int index = 0; index < bytes.Length; ++index)
        bytes[index] ^= LinkCompressor.XOR_KEY;
      return $"#LC#{LinkCompressor.EncodeBase(LinkCompressor.BrotliCompress(bytes))}#";
    }
    catch (Exception ex)
    {
      return originalText;
    }
  }

  public static string DecompressLink(string compressedText)
  {
    if (string.IsNullOrEmpty(compressedText) || !compressedText.StartsWith("#LC#"))
      return compressedText;
    if (!compressedText.EndsWith("#"))
      return compressedText;
    try
    {
      byte[] bytes = LinkCompressor.BrotliDecompress(LinkCompressor.DecodeBase(compressedText.Substring("#LC#".Length, compressedText.Length - "#LC#".Length - "#".Length)));
      for (int index = 0; index < bytes.Length; ++index)
        bytes[index] ^= LinkCompressor.XOR_KEY;
      string str1 = Encoding.UTF8.GetString(bytes);
      if (str1.Length > 0)
      {
        string str2 = str1;
        if (str2[str2.Length - 1] != '>')
          str1 += ">";
      }
      return str1;
    }
    catch (Exception ex)
    {
      return compressedText;
    }
  }

  public static string DecompressAllLinks(string text)
  {
    if (string.IsNullOrEmpty(text))
      return text;
    StringBuilder stringBuilder = new StringBuilder();
    int startIndex = 0;
    foreach (System.Text.RegularExpressions.Match match in new Regex("#LC#[0-9A-Za-z]+#", RegexOptions.IgnoreCase).Matches(text))
    {
      stringBuilder.Append(text.Substring(startIndex, match.Index - startIndex));
      string str = LinkCompressor.DecompressLink(match.Value);
      stringBuilder.Append(str);
      startIndex = match.Index + match.Length;
    }
    stringBuilder.Append(text.Substring(startIndex));
    return stringBuilder.ToString();
  }

  private static string EncodeBase(byte[] bytes)
  {
    if (bytes.Length == 0)
      return string.Empty;
    StringBuilder stringBuilder = new StringBuilder();
    System.Numerics.BigInteger dividend = new System.Numerics.BigInteger(((IEnumerable<byte>) bytes).Concat<byte>((IEnumerable<byte>) new byte[1]
    {
      (byte) 1
    }).ToArray<byte>());
    while (dividend > 0L)
    {
      System.Numerics.BigInteger remainder;
      dividend = System.Numerics.BigInteger.DivRem(dividend, (System.Numerics.BigInteger) 62, out remainder);
      stringBuilder.Insert(0, "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"[(int) remainder]);
    }
    return stringBuilder.ToString();
  }

  private static byte[] DecodeBase(string encoded)
  {
    if (string.IsNullOrEmpty(encoded))
      return Array.Empty<byte>();
    System.Numerics.BigInteger bigInteger = System.Numerics.BigInteger.Zero;
    foreach (char ch in encoded)
    {
      int num = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".IndexOf(ch);
      if (num == -1)
        throw new ArgumentException($"Invalid Base62 character: {ch}");
      bigInteger = bigInteger * (System.Numerics.BigInteger) 62 + (System.Numerics.BigInteger) num;
    }
    byte[] byteArray = bigInteger.ToByteArray();
    return byteArray.Length != 0 && byteArray[byteArray.Length - 1] == (byte) 1 ? ((IEnumerable<byte>) byteArray).Take<byte>(byteArray.Length - 1).ToArray<byte>() : ((IEnumerable<byte>) byteArray).ToArray<byte>();
  }

  private static byte[] BrotliCompress(byte[] input)
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      using (BrotliStream brotliStream = new BrotliStream((Stream) memoryStream, (CompressionLevel) 0))
      {
        ((Stream) brotliStream).Write(input, 0, input.Length);
        ((Stream) brotliStream).Close();
        return memoryStream.ToArray();
      }
    }
  }

  private static byte[] BrotliDecompress(byte[] input)
  {
    using (MemoryStream memoryStream = new MemoryStream(input))
    {
      using (BrotliStream brotliStream = new BrotliStream((Stream) memoryStream, CompressionMode.Decompress))
      {
        using (MemoryStream destination = new MemoryStream())
        {
          ((Stream) brotliStream).CopyTo((Stream) destination);
          return destination.ToArray();
        }
      }
    }
  }

  private static byte[] CompressBytesOptimal(byte[] input)
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      using (GZipStream gzipStream = new GZipStream((Stream) memoryStream, (CompressionLevel) 0))
        gzipStream.Write(input, 0, input.Length);
      return memoryStream.ToArray();
    }
  }

  private static byte[] DecompressBytes(byte[] input)
  {
    using (MemoryStream memoryStream = new MemoryStream(input))
    {
      using (GZipStream gzipStream = new GZipStream((Stream) memoryStream, CompressionMode.Decompress))
      {
        using (MemoryStream destination = new MemoryStream())
        {
          gzipStream.CopyTo((Stream) destination);
          return destination.ToArray();
        }
      }
    }
  }

  public static string[] AnalyzeText(string text)
  {
    if (string.IsNullOrEmpty(text))
      return new string[1]{ text ?? "" };
    string[] strArray = Regex.Split(text, "#LC#[^#]+#");
    MatchCollection matchCollection = Regex.Matches(text, "#LC#[^#]+#");
    List<string> stringList = new List<string>();
    for (int i = 0; i < strArray.Length; ++i)
    {
      if (!string.IsNullOrEmpty(strArray[i]))
        stringList.Add(strArray[i]);
      if (i < matchCollection.Count)
        stringList.Add(matchCollection[i].Value);
    }
    return stringList.ToArray();
  }
}
