// Decompiled with JetBrains decompiler
// Type: RandomString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class RandomString : MonoBehaviour
{
  public List<string> subStringList;
  public char splitChar = ',';
  private Dictionary<string, string[]> subStringsData;

  private void Start()
  {
  }

  private void InitData()
  {
    if (this.subStringList == null)
      return;
    this.subStringsData = new Dictionary<string, string[]>();
    for (int index = 0; index < this.subStringList.Count; ++index)
    {
      if (this.subStringList[index] != null)
      {
        string[] strArray = ResourceManager.LoadText(this.subStringList[index]).Split(this.splitChar, StringSplitOptions.None);
        this.subStringsData.Add(this.subStringList[index], strArray);
      }
    }
  }

  public void Init(List<string> l_subStringList, char l_splitChar)
  {
    this.subStringList = l_subStringList;
    this.splitChar = l_splitChar;
    this.InitData();
  }

  public string GetRandomResult(string[] l_subStringList, string[] l_addChar)
  {
    if (this.subStringsData == null || this.subStringsData.Count < 1)
      return (string) null;
    string message = (string) null;
    for (int index = 0; index < l_subStringList.Length; ++index)
    {
      Debug.Log((object) ("l_subStringList==" + l_subStringList[index]));
      if (this.subStringsData.ContainsKey(l_subStringList[index]))
        message += this.GetSubString(this.subStringsData[l_subStringList[index]]);
      if (l_addChar != null && l_addChar.Length > index && l_addChar[index] != "NoValue")
        message += l_addChar[index];
    }
    Debug.LogWarning((object) message);
    return message;
  }

  private string GetSubString(string[] data)
  {
    int index = UnityEngine.Random.Range(0, data.Length);
    return data[index];
  }
}
