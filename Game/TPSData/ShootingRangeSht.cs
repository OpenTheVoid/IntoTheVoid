// Decompiled with JetBrains decompiler
// Type: TPSData.ShootingRangeSht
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
public class ShootingRangeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ActivityType _ActivityLevelType;
  [SerializeField]
  private int _LinkActivityLevel;
  [SerializeField]
  private int[] _NextLevel;
  [SerializeField]
  private int[] _ActivityScoreRequired;
  [SerializeField]
  private int[] _ActivityRewards;
  [SerializeField]
  private int _LinkActivityChapterID;

  public int ID => this._ID;

  public string Name => this._Name;

  public ActivityType ActivityLevelType => this._ActivityLevelType;

  public int LinkActivityLevel => this._LinkActivityLevel;

  public int[] NextLevel => this._NextLevel;

  public int[] ActivityScoreRequired => this._ActivityScoreRequired;

  public int[] ActivityRewards => this._ActivityRewards;

  public int LinkActivityChapterID => this._LinkActivityChapterID;

  public override void OnAfterSerialized()
  {
  }
}
