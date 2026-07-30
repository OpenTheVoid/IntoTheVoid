// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.BaseSearchEx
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

public abstract class BaseSearchEx
{
  protected ushort[] _dict;
  protected int[] _first;
  protected IntDictionary[] _nextIndex;
  protected int[] _end;
  protected int[] _resultIndex;
  protected int[] _keywordLengths;

  public virtual void SetKeywords(ICollection<string> keywords)
  {
    this._keywordLengths = new int[keywords.Count];
    int num = 0;
    foreach (string keyword in (IEnumerable<string>) keywords)
      this._keywordLengths[num++] = keyword.Length;
    this.SetKeywords2((ICollection<string>) keywords.ToArray<string>());
  }

  private void SetKeywords2(ICollection<string> _keywords)
  {
    TrieNode trieNode1 = new TrieNode();
    Dictionary<int, List<TrieNode>> dictionary = new Dictionary<int, List<TrieNode>>();
    int num = 0;
    foreach (string keyword in (IEnumerable<string>) _keywords)
    {
      TrieNode trieNode2 = trieNode1;
      for (int index = 0; index < keyword.Length; ++index)
      {
        trieNode2 = trieNode2.Add(keyword[index]);
        if (trieNode2.Layer == 0)
        {
          trieNode2.Layer = index + 1;
          List<TrieNode> trieNodeList;
          if (!dictionary.TryGetValue(trieNode2.Layer, out trieNodeList))
          {
            trieNodeList = new List<TrieNode>();
            dictionary[trieNode2.Layer] = trieNodeList;
          }
          trieNodeList.Add(trieNode2);
        }
      }
      trieNode2.SetResults(num++);
    }
    List<TrieNode> trieNodeList1 = new List<TrieNode>();
    trieNodeList1.Add(trieNode1);
    foreach (KeyValuePair<int, List<TrieNode>> keyValuePair in dictionary)
    {
      foreach (TrieNode trieNode3 in keyValuePair.Value)
        trieNodeList1.Add(trieNode3);
    }
    for (int index = 1; index < trieNodeList1.Count; ++index)
    {
      TrieNode trieNode4 = trieNodeList1[index];
      trieNode4.Index = index;
      TrieNode failure = trieNode4.Parent.Failure;
      char key = trieNode4.Char;
      while (failure != null && (failure.m_values == null || !failure.m_values.ContainsKey(key)))
        failure = failure.Failure;
      if (failure == null)
      {
        trieNode4.Failure = trieNode1;
      }
      else
      {
        trieNode4.Failure = failure.m_values[key];
        if (trieNode4.Failure.Results != null)
        {
          foreach (int result in trieNode4.Failure.Results)
            trieNode4.SetResults(result);
        }
      }
    }
    trieNode1.Failure = trieNode1;
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 1; index < trieNodeList1.Count; ++index)
      stringBuilder.Append(trieNodeList1[index].Char);
    this.CreateDict(stringBuilder.ToString());
    int[] numArray = new int[65536 /*0x010000*/];
    if (trieNodeList1[0].m_values != null)
    {
      foreach (KeyValuePair<char, TrieNode> keyValuePair in trieNodeList1[0].m_values)
      {
        char index = (char) this._dict[(int) keyValuePair.Key];
        numArray[(int) index] = keyValuePair.Value.Index;
      }
    }
    this._first = numArray;
    List<int> intList1 = new List<int>();
    List<bool> boolList = new List<bool>();
    IntDictionary[] intDictionaryArray = new IntDictionary[trieNodeList1.Count];
    for (int index1 = trieNodeList1.Count - 1; index1 >= 0; --index1)
    {
      Dictionary<ushort, int> dict = new Dictionary<ushort, int>();
      List<int> intList2 = new List<int>();
      TrieNode trieNode5 = trieNodeList1[index1];
      if (trieNode5.m_values != null)
      {
        foreach (KeyValuePair<char, TrieNode> keyValuePair in trieNode5.m_values)
        {
          char key = (char) this._dict[(int) keyValuePair.Key];
          int index2 = keyValuePair.Value.Index;
          dict[(ushort) key] = index2;
        }
      }
      if (trieNode5.Results != null)
      {
        foreach (int result in trieNode5.Results)
        {
          if (!intList2.Contains(result))
            intList2.Add(result);
        }
      }
      for (TrieNode failure = trieNode5.Failure; failure != trieNode1; failure = failure.Failure)
      {
        if (failure.m_values != null)
        {
          foreach (KeyValuePair<char, TrieNode> keyValuePair in failure.m_values)
          {
            char key = (char) this._dict[(int) keyValuePair.Key];
            int index3 = keyValuePair.Value.Index;
            if (!dict.ContainsKey((ushort) key))
              dict[(ushort) key] = index3;
          }
        }
        if (failure.Results != null)
        {
          foreach (int result in failure.Results)
          {
            if (!intList2.Contains(result))
              intList2.Add(result);
          }
        }
      }
      intDictionaryArray[index1] = new IntDictionary(dict);
      if (intList2.Count > 0)
      {
        for (int index4 = intList2.Count - 1; index4 >= 0; --index4)
        {
          intList1.Add(intList2[index4]);
          boolList.Add(false);
        }
        boolList[boolList.Count - 1] = true;
      }
      else
      {
        intList1.Add(-1);
        boolList.Add(true);
      }
      trieNodeList1[index1].Dispose();
      trieNodeList1.RemoveAt(index1);
    }
    trieNodeList1.Clear();
    this._nextIndex = intDictionaryArray;
    List<int> intList3 = new List<int>();
    List<int> intList4 = new List<int>();
    for (int index = boolList.Count - 1; index >= 0; --index)
    {
      if (boolList[index])
        intList4.Add(intList3.Count);
      if (intList1[index] > -1)
        intList3.Add(intList1[index]);
    }
    intList4.Add(intList3.Count);
    this._resultIndex = intList3.ToArray();
    this._end = intList4.ToArray();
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
    byte[] byteArr1 = this.IntArrToByteArr(this._keywordLengths);
    bw.Write(byteArr1.Length);
    bw.Write(byteArr1);
    byte[] byteArr2 = this.IntArrToByteArr(this._dict);
    bw.Write(byteArr2.Length);
    bw.Write(byteArr2);
    byte[] byteArr3 = this.IntArrToByteArr(this._first);
    bw.Write(byteArr3.Length);
    bw.Write(byteArr3);
    byte[] byteArr4 = this.IntArrToByteArr(this._end);
    bw.Write(byteArr4.Length);
    bw.Write(byteArr4);
    byte[] byteArr5 = this.IntArrToByteArr(this._resultIndex);
    bw.Write(byteArr5.Length);
    bw.Write(byteArr5);
    bw.Write(this._nextIndex.Length);
    foreach (IntDictionary intDictionary in this._nextIndex)
    {
      ushort[] keys = intDictionary.Keys;
      int[] values = intDictionary.Values;
      byte[] byteArr6 = this.IntArrToByteArr(keys);
      bw.Write(byteArr6.Length);
      bw.Write(byteArr6);
      byte[] byteArr7 = this.IntArrToByteArr(values);
      bw.Write(byteArr7.Length);
      bw.Write(byteArr7);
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
    int count1 = br.ReadInt32();
    this._keywordLengths = this.ByteArrToIntArr(br.ReadBytes(count1));
    int count2 = br.ReadInt32();
    this._dict = this.ByteArrToUshortArr(br.ReadBytes(count2));
    int count3 = br.ReadInt32();
    this._first = this.ByteArrToIntArr(br.ReadBytes(count3));
    int count4 = br.ReadInt32();
    this._end = this.ByteArrToIntArr(br.ReadBytes(count4));
    int count5 = br.ReadInt32();
    this._resultIndex = this.ByteArrToIntArr(br.ReadBytes(count5));
    int length = br.ReadInt32();
    this._nextIndex = new IntDictionary[length];
    for (int index = 0; index < length; ++index)
    {
      int count6 = br.ReadInt32();
      ushort[] ushortArr = this.ByteArrToUshortArr(br.ReadBytes(count6));
      int count7 = br.ReadInt32();
      int[] intArr = this.ByteArrToIntArr(br.ReadBytes(count7));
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
