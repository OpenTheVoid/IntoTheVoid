// Decompiled with JetBrains decompiler
// Type: TPSData.QuestionRewardSht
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
public class QuestionRewardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int[] _QuestionRewardID;
  [SerializeField]
  private int[] _RewardAmount;

  public int ID => this._ID;

  public int[] QuestionRewardID => this._QuestionRewardID;

  public int[] RewardAmount => this._RewardAmount;

  public override void OnAfterSerialized()
  {
  }
}
