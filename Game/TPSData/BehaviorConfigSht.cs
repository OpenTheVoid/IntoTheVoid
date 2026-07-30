// Decompiled with JetBrains decompiler
// Type: TPSData.BehaviorConfigSht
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
public class BehaviorConfigSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _BehaviorTemp;
  [SerializeField]
  private float _PortalRange;
  [SerializeField]
  private float _PortalSpeed;
  [SerializeField]
  private int _NoTokenBehavior;
  [SerializeField]
  private float _NoTokenMinDis;
  [SerializeField]
  private float _NoTokenMaxDis;
  [SerializeField]
  private int _AimFlyBehavior;
  [SerializeField]
  private float _LinkJumpHeight;
  [SerializeField]
  private float _LinkJumpGravity;

  public int ID => this._ID;

  public string Name => this._Name;

  public int BehaviorTemp => this._BehaviorTemp;

  public float PortalRange => this._PortalRange;

  public float PortalSpeed => this._PortalSpeed;

  public int NoTokenBehavior => this._NoTokenBehavior;

  public float NoTokenMinDis => this._NoTokenMinDis;

  public float NoTokenMaxDis => this._NoTokenMaxDis;

  public int AimFlyBehavior => this._AimFlyBehavior;

  public float LinkJumpHeight => this._LinkJumpHeight;

  public float LinkJumpGravity => this._LinkJumpGravity;

  public override void OnAfterSerialized()
  {
  }
}
