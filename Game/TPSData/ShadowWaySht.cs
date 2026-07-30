// Decompiled with JetBrains decompiler
// Type: TPSData.ShadowWaySht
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
public class ShadowWaySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ShadowEffect _ShadowEffect;
  [SerializeField]
  private string[] _EffectPrefab;
  [SerializeField]
  private int _TutorialVideo;
  [SerializeField]
  private int _Ink;
  [SerializeField]
  private float _ScrollMoveValue;
  [SerializeField]
  private GetShadowWayType _GetShadowWayType;
  [SerializeField]
  private string[] _GetDynamicBtn;

  public int ID => this._ID;

  public string Name => this._Name;

  public ShadowEffect ShadowEffect => this._ShadowEffect;

  public string[] EffectPrefab => this._EffectPrefab;

  public int TutorialVideo => this._TutorialVideo;

  public int Ink => this._Ink;

  public float ScrollMoveValue => this._ScrollMoveValue;

  public GetShadowWayType GetShadowWayType => this._GetShadowWayType;

  public string[] GetDynamicBtn => this._GetDynamicBtn;

  public override void OnAfterSerialized()
  {
  }
}
