// Decompiled with JetBrains decompiler
// Type: TPSData.EventRoadSRankSht
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class EventRoadSRankSht : EERowData
{
  [SerializeField]
  private int _Rank;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private int _Describe;

  public int Rank => this._Rank;

  public int[] Reward => this._Reward;

  public int[] Amount => this._Amount;

  public string Describe => LanguageManager.GetName(this._Describe);

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
