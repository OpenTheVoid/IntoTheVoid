// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadFontData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadFontData
{
  public Dictionary<char, MadFontData.Char> charTable = new Dictionary<char, MadFontData.Char>();
  public Dictionary<char, Dictionary<char, MadFontData.Kerning>> kerningTable = new Dictionary<char, Dictionary<char, MadFontData.Kerning>>();
  public string infoFace;
  public int infoSize;
  public bool infoBold;
  public bool infoItalic;
  public string infoCharset;
  public bool infoUnicode;
  public int infoStretchH;
  public bool infoSmooth;
  public bool infoAA;
  public int[] infoPadding;
  public int[] infoSpacing;
  public int commonLineHeight;
  public int commonBase;
  public int commonScaleW;
  public int commonScaleH;
  public int commonPages;
  public bool commonPacked;
  public int pageId;
  public string pageFile;
  public int charsCount;
  public int kerningCount;
  private string lineType;
  private Dictionary<string, string> lineMap = new Dictionary<string, string>();

  private MadFontData()
  {
  }

  public static MadFontData Parse(string text, Texture2D texture)
  {
    MadFontData madFontData = new MadFontData();
    if (text.StartsWith("1"))
      madFontData.DoParseLegacy(text, texture);
    else
      madFontData.DoParse(text);
    return madFontData;
  }

  private void DoParse(string text)
  {
    foreach (string line in text.Split('\n', StringSplitOptions.None))
    {
      if (!string.IsNullOrEmpty(line))
      {
        this.UseLine(line);
        switch (this.lineType)
        {
          case "char":
            this.ParseChar();
            continue;
          case "chars":
            this.ParseChars();
            continue;
          case "common":
            this.ParseCommon();
            continue;
          case "info":
            this.ParseInfo();
            continue;
          case "kerning":
            this.ParseKerning();
            continue;
          case "kernings":
            this.ParseKernings();
            continue;
          case "page":
            this.ParsePage();
            continue;
          default:
            throw new MadDebug.AssertException("Unknown line type: " + this.lineType);
        }
      }
    }
  }

  private void UseLine(string line)
  {
    this.lineMap.Clear();
    bool flag1 = false;
    bool flag2 = false;
    int startIndex = 0;
    line = line.TrimEnd();
    for (int index = 0; index < line.Length; ++index)
    {
      switch (line[index])
      {
        case ' ':
          if (!flag2)
          {
            string pair = line.Substring(startIndex, index - startIndex);
            if (!flag1)
            {
              this.lineType = pair;
              flag1 = true;
            }
            else
              this.ReadPair(pair);
            startIndex = index + 1;
            break;
          }
          break;
        case '"':
          flag2 = !flag2;
          break;
      }
    }
    this.ReadPair(line.Substring(startIndex));
  }

  private void ReadPair(string pair)
  {
    if (string.IsNullOrEmpty(pair))
      return;
    int length = pair.IndexOf("=");
    MadDebug.Assert(length != -1, "Delimiter not found");
    this.lineMap[pair.Substring(0, length)] = pair.Substring(length + 1);
  }

  private void ParseInfo()
  {
    this.infoFace = this.GetString("face");
    this.infoSize = this.GetInt("size");
    this.infoBold = this.GetBool("bold");
    this.infoItalic = this.GetBool("italic");
    this.infoCharset = this.GetString("charset");
    this.infoUnicode = this.GetBool("unicode");
    this.infoStretchH = this.GetInt("stretchH");
    this.infoSmooth = this.GetBool("smooth");
    this.infoAA = this.GetBool("aa");
    this.infoPadding = this.GetIntArray("padding");
    this.infoSpacing = this.GetIntArray("spacing");
  }

  private void ParseCommon()
  {
    this.commonLineHeight = this.GetInt("lineHeight");
    this.commonBase = this.GetInt("base");
    this.commonScaleW = this.GetInt("scaleW");
    this.commonScaleH = this.GetInt("scaleH");
    this.commonPages = this.GetInt("pages");
    this.commonPacked = this.GetBool("packed");
  }

  private void ParsePage()
  {
    this.pageId = this.GetInt("id");
    this.pageFile = this.GetString("file");
  }

  private void ParseChars() => this.charsCount = this.GetInt("count");

  private void ParseChar()
  {
    MadFontData.Char @char = new MadFontData.Char();
    @char.c = (char) this.GetInt("id");
    @char.x = this.GetInt("x");
    @char.y = this.GetInt("y");
    @char.width = this.GetInt("width");
    @char.height = this.GetInt("height");
    @char.xOffset = this.GetInt("xoffset");
    @char.yOffset = this.GetInt("yoffset");
    @char.xAdvance = this.GetInt("xadvance");
    @char.page = this.GetInt("page");
    @char.chnl = this.GetInt("chnl");
    this.charTable.Add(@char.c, @char);
  }

  private void ParseKernings() => this.kerningCount = this.GetInt("count");

  private void ParseKerning()
  {
    MadFontData.Kerning kerning = new MadFontData.Kerning();
    kerning.first = (char) this.GetInt("first");
    kerning.second = (char) this.GetInt("second");
    kerning.amount = this.GetInt("amount");
    Dictionary<char, MadFontData.Kerning> dictionary;
    if (this.kerningTable.ContainsKey(kerning.first))
    {
      dictionary = this.kerningTable[kerning.first];
    }
    else
    {
      dictionary = new Dictionary<char, MadFontData.Kerning>();
      this.kerningTable[kerning.first] = dictionary;
    }
    dictionary.Add(kerning.second, kerning);
  }

  private string GetString(string key)
  {
    string str = this.GetValue(key);
    MadDebug.Assert(str != null, $"Key {key} not found");
    MadDebug.Assert(str[0] == '"' && str[str.Length - 1] == '"', $"Key {key} not a string");
    return str.Substring(1, str.Length - 2);
  }

  private bool GetBool(string key) => this.GetInt(key) > 0;

  private int GetInt(string key)
  {
    string s = this.GetValue(key);
    MadDebug.Assert(s != null, $"Key {key} not found");
    int result;
    MadDebug.Assert(int.TryParse(s, out result), $"Key {key}not a int");
    return result;
  }

  private int[] GetIntArray(string key)
  {
    string str = this.GetValue(key);
    MadDebug.Assert(str != null, $"Key {key} not found");
    string[] strArray = str.Split(',', StringSplitOptions.None);
    int[] intArray = new int[strArray.Length];
    for (int index = 0; index < strArray.Length; ++index)
      intArray[index] = int.Parse(strArray[index]);
    return intArray;
  }

  private string GetValue(string key)
  {
    return this.lineMap.ContainsKey(key) ? this.lineMap[key] : (string) null;
  }

  private void DoParseLegacy(string data, Texture2D texture)
  {
    this.charTable.Clear();
    int width = texture.width;
    int height = texture.height;
    this.commonScaleW = width;
    this.commonScaleH = height;
    string[] strArray1 = data.Split(new char[1]{ '\n' }, StringSplitOptions.RemoveEmptyEntries);
    for (int index = 1; index < strArray1.Length; ++index)
    {
      string str = strArray1[index];
      if (!string.IsNullOrEmpty(str))
      {
        string[] strArray2 = str.Split(' ', StringSplitOptions.None);
        char key = strArray2[0][0];
        float num1 = float.Parse(strArray2[1], (IFormatProvider) CultureInfo.InvariantCulture);
        float num2 = float.Parse(strArray2[2], (IFormatProvider) CultureInfo.InvariantCulture);
        float num3 = float.Parse(strArray2[3], (IFormatProvider) CultureInfo.InvariantCulture);
        float num4 = float.Parse(strArray2[4], (IFormatProvider) CultureInfo.InvariantCulture);
        MadFontData.Char @char = new MadFontData.Char();
        @char.c = key;
        @char.x = (int) ((double) num1 * (double) width);
        @char.y = (int) ((double) num2 * (double) height);
        @char.width = (int) ((double) num3 * (double) width);
        @char.height = (int) ((double) num4 * (double) height);
        @char.xAdvance = (int) ((double) num3 * (double) width + 3.0);
        if (!this.charTable.ContainsKey(key))
          this.charTable.Add(key, @char);
        this.infoSize = @char.height;
      }
    }
  }

  public class Char
  {
    public char c;
    public int x;
    public int y;
    public int width;
    public int height;
    public int xOffset;
    public int yOffset;
    public int xAdvance;
    public int page;
    public int chnl;
  }

  public class Kerning
  {
    public char first;
    public char second;
    public int amount;
  }
}
