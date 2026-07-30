// Decompiled with JetBrains decompiler
// Type: TPSData.EnemySht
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
public class EnemySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int[] _AttachPoints;
  [SerializeField]
  private int[] _Skills;
  [SerializeField]
  private float[] _SkillCD;
  [SerializeField]
  private string[] _AASkeleton;
  [SerializeField]
  private float _HpUIHigh;
  [SerializeField]
  private float _HpUILong;
  [SerializeField]
  private int _MiniMapIcon;
  [SerializeField]
  private int _BaseThreat;
  [SerializeField]
  private int _Threat;
  [SerializeField]
  private int _Fly;
  [SerializeField]
  private int _Volume;
  [SerializeField]
  private int _LogDefault;
  [SerializeField]
  private int _Sequence;
  [SerializeField]
  private MaterialType _EnmMaterial;
  [SerializeField]
  private CampEnmType _CampEnmType;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _WeaknessBG;
  [SerializeField]
  private int _LinkEnemyLevelID;
  [SerializeField]
  private int _LinkCityID;
  [SerializeField]
  private CampType _CampType;
  [SerializeField]
  private ElementFlag _Element;
  [SerializeField]
  private PointType _HitSkeleton;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Prefab => this._Prefab;

  public int[] AttachPoints => this._AttachPoints;

  public int[] Skills => this._Skills;

  public float[] SkillCD => this._SkillCD;

  public string[] AASkeleton => this._AASkeleton;

  public float HpUIHigh => this._HpUIHigh;

  public float HpUILong => this._HpUILong;

  public int MiniMapIcon => this._MiniMapIcon;

  public int BaseThreat => this._BaseThreat;

  public int Threat => this._Threat;

  public int Fly => this._Fly;

  public int Volume => this._Volume;

  public int LogDefault => this._LogDefault;

  public int Sequence => this._Sequence;

  public MaterialType EnmMaterial => this._EnmMaterial;

  public CampEnmType CampEnmType => this._CampEnmType;

  public int LinkItemID => this._LinkItemID;

  public int WeaknessBG => this._WeaknessBG;

  public int LinkEnemyLevelID => this._LinkEnemyLevelID;

  public int LinkCityID => this._LinkCityID;

  public CampType CampType => this._CampType;

  public ElementFlag Element => this._Element;

  public PointType HitSkeleton => this._HitSkeleton;

  public override void OnAfterSerialized()
  {
  }
}
