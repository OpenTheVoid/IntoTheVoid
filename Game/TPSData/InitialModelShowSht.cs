// Decompiled with JetBrains decompiler
// Type: TPSData.InitialModelShowSht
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
public class InitialModelShowSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private float[] _CommonAxis;
  [SerializeField]
  private float[] _CommonRotation;
  [SerializeField]
  private float _CommonScale;
  [SerializeField]
  private int _LockVerticalRotation;
  [SerializeField]
  private float[] _VerticalRotationLimit;
  [SerializeField]
  private float _WeaponRackScale;
  [SerializeField]
  private int[] _WeaponRackGrid;
  [SerializeField]
  private float[] _WeaponRackAxis;
  [SerializeField]
  private float[] _WeaponRackRotation;
  [SerializeField]
  private float[] _MainSceneInteractionAxis;
  [SerializeField]
  private float[] _MainSceneInteractionRotation;
  [SerializeField]
  private float _MainSceneInteractionScale;
  [SerializeField]
  private float[] _CraftTargetOffset;
  [SerializeField]
  private float _CraftScale;
  [SerializeField]
  private float[] _CraftRotation;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public float[] CommonAxis => this._CommonAxis;

  public float[] CommonRotation => this._CommonRotation;

  public float CommonScale => this._CommonScale;

  public int LockVerticalRotation => this._LockVerticalRotation;

  public float[] VerticalRotationLimit => this._VerticalRotationLimit;

  public float WeaponRackScale => this._WeaponRackScale;

  public int[] WeaponRackGrid => this._WeaponRackGrid;

  public float[] WeaponRackAxis => this._WeaponRackAxis;

  public float[] WeaponRackRotation => this._WeaponRackRotation;

  public float[] MainSceneInteractionAxis => this._MainSceneInteractionAxis;

  public float[] MainSceneInteractionRotation => this._MainSceneInteractionRotation;

  public float MainSceneInteractionScale => this._MainSceneInteractionScale;

  public float[] CraftTargetOffset => this._CraftTargetOffset;

  public float CraftScale => this._CraftScale;

  public float[] CraftRotation => this._CraftRotation;

  public override void OnAfterSerialized()
  {
  }
}
