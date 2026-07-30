// Decompiled with JetBrains decompiler
// Type: TPSData.CharacterUISht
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
public class CharacterUISht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ShowInk;
  [SerializeField]
  private int _ShowChar;
  [SerializeField]
  private int _ShowRole;
  [SerializeField]
  private string _ShowRoleClipName;
  [SerializeField]
  private int _ShowAction;
  [SerializeField]
  private int _ShowTeam;
  [SerializeField]
  private string _TeamAni_1;
  [SerializeField]
  private string _TeamAni_2;
  [SerializeField]
  private string _TeamAni_3;
  [SerializeField]
  private string _TeamAni_4;
  [SerializeField]
  private int _ShowModel;
  [SerializeField]
  private int _RoleCam;
  [SerializeField]
  private int[] _RoleStats;
  [SerializeField]
  private int[] _RoleWeapon;
  [SerializeField]
  private int[] _RoleFrame;
  [SerializeField]
  private string _RoleFX_Point;
  [SerializeField]
  private int _RoleFX;
  [SerializeField]
  private float[] _EndingPose_OffsetPos;
  [SerializeField]
  private int[] _StartAnim;
  [SerializeField]
  private int[] _FX_Timeline;
  [SerializeField]
  private int[] _FX_Team;
  [SerializeField]
  private int[] _Pos_A1;
  [SerializeField]
  private int[] _Pos_A4;
  [SerializeField]
  private int[] _Pos_R;
  [SerializeField]
  private int[] _Pos_Jump;
  [SerializeField]
  private int[] _Pos_T1;
  [SerializeField]
  private int[] _Pos_T2;
  [SerializeField]
  private int[] _Pos_QTE1;
  [SerializeField]
  private int[] _Pos_QTE2;
  [SerializeField]
  private int[] _Pos_QTE3;
  [SerializeField]
  private int[] _Pos_QTE4;
  [SerializeField]
  private int[] _Pos_QTE5;
  [SerializeField]
  private int[] _Pos_QTE6;
  [SerializeField]
  private int[] _Pos_QTE7;
  [SerializeField]
  private int[] _Pos_QTE8;
  [SerializeField]
  private int[] _Ammo_Pos;
  [SerializeField]
  private int _AmmoPrefab;
  [SerializeField]
  private int _Width;
  [SerializeField]
  private int _Height;
  [SerializeField]
  private int _ObjectPox_X;
  [SerializeField]
  private int _ObjectPox_Y;
  [SerializeField]
  private int _ObjectPox_Z;
  [SerializeField]
  private float _TargetOffset_X;
  [SerializeField]
  private float _TargetOffset_Y;
  [SerializeField]
  private float _TargetScale;
  [SerializeField]
  private int _CameraFov;
  [SerializeField]
  private float _CameraDistance;
  [SerializeField]
  private float _World_Pos_X;
  [SerializeField]
  private float _World_Pos_Y;
  [SerializeField]
  private float _World_Pos_Z;
  [SerializeField]
  private float _World_Rot_X;
  [SerializeField]
  private float _World_Rot_Y;
  [SerializeField]
  private float _World_Rot_Z;
  [SerializeField]
  private float _World_Sca_X;
  [SerializeField]
  private float _World_Sca_Y;
  [SerializeField]
  private float _World_Sca_Z;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ShowInk => this._ShowInk;

  public int ShowChar => this._ShowChar;

  public int ShowRole => this._ShowRole;

  public string ShowRoleClipName => this._ShowRoleClipName;

  public int ShowAction => this._ShowAction;

  public int ShowTeam => this._ShowTeam;

  public string TeamAni_1 => this._TeamAni_1;

  public string TeamAni_2 => this._TeamAni_2;

  public string TeamAni_3 => this._TeamAni_3;

  public string TeamAni_4 => this._TeamAni_4;

  public int ShowModel => this._ShowModel;

  public int RoleCam => this._RoleCam;

  public int[] RoleStats => this._RoleStats;

  public int[] RoleWeapon => this._RoleWeapon;

  public int[] RoleFrame => this._RoleFrame;

  public string RoleFX_Point => this._RoleFX_Point;

  public int RoleFX => this._RoleFX;

  public float[] EndingPose_OffsetPos => this._EndingPose_OffsetPos;

  public int[] StartAnim => this._StartAnim;

  public int[] FX_Timeline => this._FX_Timeline;

  public int[] FX_Team => this._FX_Team;

  public int[] Pos_A1 => this._Pos_A1;

  public int[] Pos_A4 => this._Pos_A4;

  public int[] Pos_R => this._Pos_R;

  public int[] Pos_Jump => this._Pos_Jump;

  public int[] Pos_T1 => this._Pos_T1;

  public int[] Pos_T2 => this._Pos_T2;

  public int[] Pos_QTE1 => this._Pos_QTE1;

  public int[] Pos_QTE2 => this._Pos_QTE2;

  public int[] Pos_QTE3 => this._Pos_QTE3;

  public int[] Pos_QTE4 => this._Pos_QTE4;

  public int[] Pos_QTE5 => this._Pos_QTE5;

  public int[] Pos_QTE6 => this._Pos_QTE6;

  public int[] Pos_QTE7 => this._Pos_QTE7;

  public int[] Pos_QTE8 => this._Pos_QTE8;

  public int[] Ammo_Pos => this._Ammo_Pos;

  public int AmmoPrefab => this._AmmoPrefab;

  public int Width => this._Width;

  public int Height => this._Height;

  public int ObjectPox_X => this._ObjectPox_X;

  public int ObjectPox_Y => this._ObjectPox_Y;

  public int ObjectPox_Z => this._ObjectPox_Z;

  public float TargetOffset_X => this._TargetOffset_X;

  public float TargetOffset_Y => this._TargetOffset_Y;

  public float TargetScale => this._TargetScale;

  public int CameraFov => this._CameraFov;

  public float CameraDistance => this._CameraDistance;

  public float World_Pos_X => this._World_Pos_X;

  public float World_Pos_Y => this._World_Pos_Y;

  public float World_Pos_Z => this._World_Pos_Z;

  public float World_Rot_X => this._World_Rot_X;

  public float World_Rot_Y => this._World_Rot_Y;

  public float World_Rot_Z => this._World_Rot_Z;

  public float World_Sca_X => this._World_Sca_X;

  public float World_Sca_Y => this._World_Sca_Y;

  public float World_Sca_Z => this._World_Sca_Z;

  public override void OnAfterSerialized() => this.OptimizeStringFields();
}
