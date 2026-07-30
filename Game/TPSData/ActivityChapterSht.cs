// Decompiled with JetBrains decompiler
// Type: TPSData.ActivityChapterSht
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
public class ActivityChapterSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ActivityType _ActivityType;
  [SerializeField]
  private int[] _ActivityLevels;
  [SerializeField]
  private int[] _ActivityLevelConstraint;
  [SerializeField]
  private int[] _ActivityProcessCondition;
  [SerializeField]
  private int[] _ActivityProcessRewards;
  [SerializeField]
  private int[] _DefaultUnlockActivityLevels;

  public int ID => this._ID;

  public string Name => this._Name;

  public ActivityType ActivityType => this._ActivityType;

  public int[] ActivityLevels => this._ActivityLevels;

  public int[] ActivityLevelConstraint => this._ActivityLevelConstraint;

  public int[] ActivityProcessCondition => this._ActivityProcessCondition;

  public int[] ActivityProcessRewards => this._ActivityProcessRewards;

  public int[] DefaultUnlockActivityLevels => this._DefaultUnlockActivityLevels;

  public override void OnAfterSerialized()
  {
  }
}
