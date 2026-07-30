// Decompiled with JetBrains decompiler
// Type: TPSData.HeadSht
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
public class HeadSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _AvatarName;
  [SerializeField]
  private CustomizeType _CustomizeType;
  [SerializeField]
  private int _ConditionObtain;
  [SerializeField]
  private AchieveCompleteType _CategoryType;
  [SerializeField]
  private int _QuestLinkID;
  [SerializeField]
  private ActionTag _LinkTag;
  [SerializeField]
  private int _TagValue;
  [SerializeField]
  private int _TagDesc;
  [SerializeField]
  private int _CharIcon;
  [SerializeField]
  private int _Default;
  [SerializeField]
  private int _AvatarUnlockAppear;
  [SerializeField]
  private int[] _MultiImageResource;
  [SerializeField]
  private int _AnimatorResource;
  [SerializeField]
  private int[] _SpecialEffectResource;
  [SerializeField]
  private int _IsShow;

  public int ID => this._ID;

  public string AvatarName => this._AvatarName;

  public CustomizeType CustomizeType => this._CustomizeType;

  public int ConditionObtain => this._ConditionObtain;

  public AchieveCompleteType CategoryType => this._CategoryType;

  public int QuestLinkID => this._QuestLinkID;

  public ActionTag LinkTag => this._LinkTag;

  public int TagValue => this._TagValue;

  public int TagDesc => this._TagDesc;

  public int CharIcon => this._CharIcon;

  public int Default => this._Default;

  public int AvatarUnlockAppear => this._AvatarUnlockAppear;

  public int[] MultiImageResource => this._MultiImageResource;

  public int AnimatorResource => this._AnimatorResource;

  public int[] SpecialEffectResource => this._SpecialEffectResource;

  public int IsShow => this._IsShow;

  public override void OnAfterSerialized()
  {
  }
}
