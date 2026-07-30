// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.BaseMatchEx
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

#nullable disable
namespace ToolGood.Words.internals;

public abstract class BaseMatchEx : BaseMatch
{
  protected ushort[] _dict;
  protected int[] _firstIndex;
  protected IntDictionary[] _nextIndex;
  protected int[] _wildcard;
  protected int[] _end;
  protected int[] _resultIndex;

  protected override void SetKeywords2(List<string> keywords)
  {
    List<TrieNode> trieNodeList = this.BuildFirstLayerTrieNode(keywords);
    TrieNode trieNode1 = trieNodeList[0];
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 1; index < trieNodeList.Count; ++index)
      stringBuilder.Append(trieNodeList[index].Char);
    this.CreateDict(stringBuilder.ToString());
    List<TrieNode3Ex> trieNode3ExList = new List<TrieNode3Ex>();
    for (int index = 0; index < trieNodeList.Count; ++index)
      trieNode3ExList.Add(new TrieNode3Ex()
      {
        Index = index
      });
    for (int index1 = trieNode3ExList.Count - 1; index1 >= 0; --index1)
    {
      TrieNode trieNode2 = trieNodeList[index1];
      TrieNode3Ex trieNode3Ex = trieNode3ExList[index1];
      if (trieNode2.m_values != null)
      {
        foreach (KeyValuePair<char, TrieNode> keyValuePair in trieNode2.m_values)
        {
          ushort c = this._dict[(int) keyValuePair.Key];
          int index2 = keyValuePair.Value.Index;
          if (c == (ushort) 0)
          {
            trieNode3Ex.HasWildcard = true;
            trieNode3Ex.WildcardNode = trieNode3ExList[index2];
          }
          else
            trieNode3Ex.Add((char) c, trieNode3ExList[index2]);
        }
      }
      if (trieNode2.Results != null)
      {
        foreach (int result in trieNode2.Results)
        {
          if (trieNode2.IsWildcard)
          {
            if (keywords[result].Length > trieNode2.WildcardLayer)
              trieNode3Ex.SetResults(result);
          }
          else
            trieNode3Ex.SetResults(result);
        }
      }
      for (TrieNode failure = trieNode2.Failure; failure != trieNode1 && (!trieNode2.IsWildcard || failure.Layer > trieNode2.WildcardLayer); failure = failure.Failure)
      {
        if (failure.m_values != null)
        {
          foreach (KeyValuePair<char, TrieNode> keyValuePair in failure.m_values)
          {
            ushort c = this._dict[(int) keyValuePair.Key];
            int index3 = keyValuePair.Value.Index;
            if (c == (ushort) 0)
            {
              trieNode3Ex.HasWildcard = true;
              if (trieNode3Ex.WildcardNode == null)
                trieNode3Ex.WildcardNode = trieNode3ExList[index3];
            }
            else if (!trieNode3Ex.HasKey((char) c))
              trieNode3Ex.Add((char) c, trieNode3ExList[index3]);
          }
        }
        if (failure.Results != null)
        {
          foreach (int result in failure.Results)
          {
            if (trieNode2.IsWildcard)
            {
              if (keywords[result].Length > trieNode2.WildcardLayer)
                trieNode3Ex.SetResults(result);
            }
            else
              trieNode3Ex.SetResults(result);
          }
        }
      }
      trieNodeList[index1].Dispose();
    }
    trieNodeList.Clear();
    List<int> intList1 = new List<int>();
    List<Dictionary<ushort, int>> dictionaryList = new List<Dictionary<ushort, int>>();
    List<int> intList2 = new List<int>() { 0 };
    List<int> intList3 = new List<int>();
    for (int index = 0; index < trieNode3ExList.Count; ++index)
    {
      Dictionary<ushort, int> dictionary = new Dictionary<ushort, int>();
      TrieNode3Ex trieNode3Ex = trieNode3ExList[index];
      if (trieNode3Ex.HasWildcard)
        intList1.Add(trieNode3Ex.WildcardNode.Index);
      else
        intList1.Add(0);
      if (index > 0 && trieNode3Ex.m_values != null)
      {
        foreach (KeyValuePair<char, TrieNode3Ex> keyValuePair in trieNode3Ex.m_values)
          dictionary[(ushort) keyValuePair.Key] = keyValuePair.Value.Index;
      }
      if (trieNode3Ex.Results != null)
      {
        foreach (int result in trieNode3Ex.Results)
          intList3.Add(result);
      }
      intList2.Add(intList3.Count);
      dictionaryList.Add(dictionary);
    }
    int[] numArray = new int[65536 /*0x010000*/];
    if (trieNode3ExList[0].m_values != null)
    {
      foreach (KeyValuePair<char, TrieNode3Ex> keyValuePair in trieNode3ExList[0].m_values)
        numArray[(int) keyValuePair.Key] = keyValuePair.Value.Index;
    }
    this._firstIndex = numArray;
    this._nextIndex = new IntDictionary[dictionaryList.Count];
    for (int index = 0; index < dictionaryList.Count; ++index)
    {
      IntDictionary intDictionary = new IntDictionary(dictionaryList[index]);
      this._nextIndex[index] = intDictionary;
    }
    this._wildcard = intList1.ToArray();
    this._end = intList2.ToArray();
    this._resultIndex = intList3.ToArray();
    trieNode3ExList.Clear();
  }

  private int CreateDict(string keywords)
  {
    Dictionary<char, int> source = new Dictionary<char, int>();
    foreach (char keyword in keywords)
    {
      if (source.ContainsKey(keyword))
        ++source[keyword];
      else
        source[keyword] = 1;
    }
    List<char> list = source.OrderByDescending<KeyValuePair<char, int>, int>((Func<KeyValuePair<char, int>, int>) (q => q.Value)).Select<KeyValuePair<char, int>, char>((Func<KeyValuePair<char, int>, char>) (q => q.Key)).ToList<char>();
    List<char> charList = new List<char>();
    bool flag = false;
    foreach (char ch in list)
    {
      if (flag)
        charList.Add(ch);
      else
        charList.Insert(0, ch);
      flag = !flag;
    }
    this._dict = new ushort[65536 /*0x010000*/];
    for (int index = 0; index < charList.Count; ++index)
      this._dict[(int) charList[index]] = (ushort) (index + 1);
    return source.Count;
  }

  public void Save(string filePath)
  {
    FileStream output = File.Open(filePath, FileMode.Create);
    BinaryWriter bw = new BinaryWriter((Stream) output);
    this.Save(bw);
    bw.Close();
    output.Close();
  }

  public void Save(Stream stream)
  {
    BinaryWriter bw = new BinaryWriter(stream);
    this.Save(bw);
    bw.Close();
  }

  protected internal virtual void Save(BinaryWriter bw)
  {
    bw.Write(this._matchKeywords.Length);
    foreach (string matchKeyword in this._matchKeywords)
      bw.Write(matchKeyword);
    byte[] byteArr1 = this.IntArrToByteArr(this._keywordLength);
    bw.Write(byteArr1.Length);
    bw.Write(byteArr1);
    byte[] byteArr2 = this.IntArrToByteArr(this._keywordIndex);
    bw.Write(byteArr2.Length);
    bw.Write(byteArr2);
    byte[] byteArr3 = this.IntArrToByteArr(this._dict);
    bw.Write(byteArr3.Length);
    bw.Write(byteArr3);
    byte[] byteArr4 = this.IntArrToByteArr(this._firstIndex);
    bw.Write(byteArr4.Length);
    bw.Write(byteArr4);
    byte[] byteArr5 = this.IntArrToByteArr(this._wildcard);
    bw.Write(byteArr5.Length);
    bw.Write(byteArr5);
    byte[] byteArr6 = this.IntArrToByteArr(this._end);
    bw.Write(byteArr6.Length);
    bw.Write(byteArr6);
    byte[] byteArr7 = this.IntArrToByteArr(this._resultIndex);
    bw.Write(byteArr7.Length);
    bw.Write(byteArr7);
    bw.Write(this._nextIndex.Length);
    foreach (IntDictionary intDictionary in this._nextIndex)
    {
      ushort[] keys = intDictionary.Keys;
      int[] values = intDictionary.Values;
      byte[] byteArr8 = this.IntArrToByteArr(keys);
      bw.Write(byteArr8.Length);
      bw.Write(byteArr8);
      byte[] byteArr9 = this.IntArrToByteArr(values);
      bw.Write(byteArr9.Length);
      bw.Write(byteArr9);
    }
  }

  protected byte[] IntArrToByteArr(int[] intArr)
  {
    int count = 4 * intArr.Length;
    byte[] dst = new byte[count];
    Buffer.BlockCopy((Array) intArr, 0, (Array) dst, 0, count);
    return dst;
  }

  protected byte[] IntArrToByteArr(ushort[] intArr)
  {
    int count = 2 * intArr.Length;
    byte[] dst = new byte[count];
    Buffer.BlockCopy((Array) intArr, 0, (Array) dst, 0, count);
    return dst;
  }

  public void Load(string filePath)
  {
    FileStream input = File.OpenRead(filePath);
    BinaryReader br = new BinaryReader((Stream) input);
    this.Load(br);
    br.Close();
    input.Close();
  }

  public void Load(Stream stream)
  {
    BinaryReader br = new BinaryReader(stream);
    this.Load(br);
    br.Close();
  }

  protected internal virtual void Load(BinaryReader br)
  {
    int length1 = br.ReadInt32();
    this._matchKeywords = new string[length1];
    for (int index = 0; index < length1; ++index)
      this._matchKeywords[index] = br.ReadString();
    int count1 = br.ReadInt32();
    this._keywordLength = this.ByteArrToIntArr(br.ReadBytes(count1));
    int count2 = br.ReadInt32();
    this._keywordIndex = this.ByteArrToIntArr(br.ReadBytes(count2));
    int count3 = br.ReadInt32();
    this._dict = this.ByteArrToUshortArr(br.ReadBytes(count3));
    int count4 = br.ReadInt32();
    this._firstIndex = this.ByteArrToIntArr(br.ReadBytes(count4));
    int count5 = br.ReadInt32();
    this._wildcard = this.ByteArrToIntArr(br.ReadBytes(count5));
    int count6 = br.ReadInt32();
    this._end = this.ByteArrToIntArr(br.ReadBytes(count6));
    int count7 = br.ReadInt32();
    this._resultIndex = this.ByteArrToIntArr(br.ReadBytes(count7));
    int length2 = br.ReadInt32();
    this._nextIndex = new IntDictionary[length2];
    for (int index = 0; index < length2; ++index)
    {
      int count8 = br.ReadInt32();
      ushort[] ushortArr = this.ByteArrToUshortArr(br.ReadBytes(count8));
      int count9 = br.ReadInt32();
      int[] intArr = this.ByteArrToIntArr(br.ReadBytes(count9));
      IntDictionary intDictionary = new IntDictionary(ushortArr, intArr);
      this._nextIndex[index] = intDictionary;
    }
  }

  protected int[] ByteArrToIntArr(byte[] btArr)
  {
    int[] dst = new int[(int) Math.Ceiling((double) btArr.Length / 4.0)];
    Buffer.BlockCopy((Array) btArr, 0, (Array) dst, 0, btArr.Length);
    return dst;
  }

  protected ushort[] ByteArrToUshortArr(byte[] btArr)
  {
    ushort[] dst = new ushort[(int) Math.Ceiling((double) btArr.Length / 2.0)];
    Buffer.BlockCopy((Array) btArr, 0, (Array) dst, 0, btArr.Length);
    return dst;
  }
}
