// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.BaseSearchEx2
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

public abstract class BaseSearchEx2
{
  protected string[] _keywords;
  protected int[][] _guides;
  protected int[] _key;
  protected int[] _next;
  protected int[] _check;
  protected int[] _dict;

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
    bw.Write(this._keywords.Length);
    foreach (string keyword in this._keywords)
      bw.Write(keyword);
    List<int> intList = new List<int>();
    intList.Add(this._guides.Length);
    foreach (int[] guide in this._guides)
    {
      intList.Add(guide.Length);
      foreach (int num in guide)
        intList.Add(num);
    }
    byte[] byteArr1 = this.IntArrToByteArr(intList.ToArray());
    bw.Write(byteArr1.Length);
    bw.Write(byteArr1);
    byte[] byteArr2 = this.IntArrToByteArr(this._key);
    bw.Write(byteArr2.Length);
    bw.Write(byteArr2);
    byte[] byteArr3 = this.IntArrToByteArr(this._next);
    bw.Write(byteArr3.Length);
    bw.Write(byteArr3);
    byte[] byteArr4 = this.IntArrToByteArr(this._check);
    bw.Write(byteArr4.Length);
    bw.Write(byteArr4);
    byte[] byteArr5 = this.IntArrToByteArr(this._dict);
    bw.Write(byteArr5.Length);
    bw.Write(byteArr5);
  }

  protected byte[] CharArrToByteArr(char[] intArr)
  {
    int count = 2 * intArr.Length;
    byte[] dst = new byte[count];
    Buffer.BlockCopy((Array) intArr, 0, (Array) dst, 0, count);
    return dst;
  }

  protected byte[] IntArrToByteArr(int[] intArr)
  {
    int count = 4 * intArr.Length;
    byte[] dst = new byte[count];
    Buffer.BlockCopy((Array) intArr, 0, (Array) dst, 0, count);
    return dst;
  }

  protected byte[] BoolArrToByteArr(bool[] intArr)
  {
    int length = intArr.Length;
    byte[] dst = new byte[length];
    Buffer.BlockCopy((Array) intArr, 0, (Array) dst, 0, length);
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
    this._keywords = new string[length1];
    for (int index = 0; index < length1; ++index)
      this._keywords[index] = br.ReadString();
    int count1 = br.ReadInt32();
    using (MemoryStream input = new MemoryStream(br.ReadBytes(count1)))
    {
      BinaryReader binaryReader = new BinaryReader((Stream) input);
      int length2 = binaryReader.ReadInt32();
      this._guides = new int[length2][];
      for (int index1 = 0; index1 < length2; ++index1)
      {
        int length3 = binaryReader.ReadInt32();
        this._guides[index1] = new int[length3];
        for (int index2 = 0; index2 < length3; ++index2)
          this._guides[index1][index2] = binaryReader.ReadInt32();
      }
    }
    int count2 = br.ReadInt32();
    this._key = this.ByteArrToIntArr(br.ReadBytes(count2));
    int count3 = br.ReadInt32();
    this._next = this.ByteArrToIntArr(br.ReadBytes(count3));
    int count4 = br.ReadInt32();
    this._check = this.ByteArrToIntArr(br.ReadBytes(count4));
    int count5 = br.ReadInt32();
    this._dict = this.ByteArrToIntArr(br.ReadBytes(count5));
  }

  protected char[] ByteArrToCharArr(byte[] btArr)
  {
    char[] dst = new char[(int) Math.Ceiling((double) btArr.Length / 2.0)];
    Buffer.BlockCopy((Array) btArr, 0, (Array) dst, 0, btArr.Length);
    return dst;
  }

  protected int[] ByteArrToIntArr(byte[] btArr)
  {
    int[] dst = new int[(int) Math.Ceiling((double) btArr.Length / 4.0)];
    Buffer.BlockCopy((Array) btArr, 0, (Array) dst, 0, btArr.Length);
    return dst;
  }

  protected bool[] ByteArrToBoolArr(byte[] btArr)
  {
    bool[] dst = new bool[(int) Math.Ceiling((double) btArr.Length / 1.0)];
    Buffer.BlockCopy((Array) btArr, 0, (Array) dst, 0, btArr.Length);
    return dst;
  }

  public virtual void SetKeywords(ICollection<string> keywords)
  {
    this._keywords = keywords.ToArray<string>();
    this.SetKeywords();
  }

  private void SetKeywords()
  {
    TrieNode trieNode1 = new TrieNode();
    Dictionary<int, List<TrieNode>> dictionary = new Dictionary<int, List<TrieNode>>();
    for (int index1 = 0; index1 < this._keywords.Length; ++index1)
    {
      string keyword = this._keywords[index1];
      TrieNode trieNode2 = trieNode1;
      for (int index2 = 0; index2 < keyword.Length; ++index2)
      {
        trieNode2 = trieNode2.Add(keyword[index2]);
        if (trieNode2.Layer == 0)
        {
          trieNode2.Layer = index2 + 1;
          List<TrieNode> trieNodeList;
          if (!dictionary.TryGetValue(trieNode2.Layer, out trieNodeList))
          {
            trieNodeList = new List<TrieNode>();
            dictionary[trieNode2.Layer] = trieNodeList;
          }
          trieNodeList.Add(trieNode2);
        }
      }
      trieNode2.SetResults(index1);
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
    int dict = this.CreateDict(stringBuilder.ToString());
    List<TrieNodeEx> nodes = new List<TrieNodeEx>();
    for (int index = 0; index < trieNodeList1.Count; ++index)
      nodes.Add(new TrieNodeEx() { Index = index });
    for (int index3 = nodes.Count - 1; index3 >= 0; --index3)
    {
      TrieNode trieNode5 = trieNodeList1[index3];
      TrieNodeEx trieNodeEx = nodes[index3];
      trieNodeEx.Char = this._dict[(int) trieNode5.Char];
      if (trieNode5.m_values != null)
      {
        foreach (KeyValuePair<char, TrieNode> keyValuePair in trieNode5.m_values)
        {
          int c = this._dict[(int) keyValuePair.Key];
          int index4 = keyValuePair.Value.Index;
          trieNodeEx.Add(c, nodes[index4]);
        }
      }
      if (trieNode5.Results != null)
      {
        foreach (int result in trieNode5.Results)
          trieNodeEx.SetResults(result);
      }
      for (TrieNode failure = trieNode5.Failure; failure != trieNode1; failure = failure.Failure)
      {
        if (failure.m_values != null)
        {
          foreach (KeyValuePair<char, TrieNode> keyValuePair in failure.m_values)
          {
            int c = this._dict[(int) keyValuePair.Key];
            int index5 = keyValuePair.Value.Index;
            if (!trieNodeEx.HasKey(c))
              trieNodeEx.Add(c, nodes[index5]);
          }
        }
        if (failure.Results != null)
        {
          foreach (int result in failure.Results)
            trieNodeEx.SetResults(result);
        }
      }
      trieNodeList1[index3].Dispose();
    }
    trieNodeList1.Clear();
    this.build(nodes, dict);
  }

  private void build(List<TrieNodeEx> nodes, int length)
  {
    int[] has = new int[16777215 /*0xFFFFFF*/];
    bool[] seats = new bool[16777215 /*0xFFFFFF*/];
    bool[] seats2 = new bool[16777215 /*0xFFFFFF*/];
    int start = 1;
    int oneStart = 1;
    for (int index = 0; index < nodes.Count; ++index)
      nodes[index].Rank(ref oneStart, ref start, seats, seats2, has);
    int index1 = has.Length - 1;
    while (has[index1] == 0)
      --index1;
    length = index1 + length + 1;
    this._key = new int[length];
    this._next = new int[length];
    this._check = new int[length];
    List<int[]> numArrayList = new List<int[]>();
    numArrayList.Add(new int[1]);
    for (int index2 = 0; index2 < length; ++index2)
    {
      TrieNodeEx node = nodes[has[index2]];
      if (node != null)
      {
        this._key[index2] = node.Char;
        this._next[index2] = node.Next;
        if (node.End)
        {
          this._check[index2] = numArrayList.Count;
          numArrayList.Add(node.Results.ToArray());
        }
      }
    }
    this._guides = numArrayList.ToArray();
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
    this._dict = new int[65536 /*0x010000*/];
    for (int index = 0; index < charList.Count; ++index)
      this._dict[(int) charList[index]] = index + 1;
    return source.Count;
  }
}
