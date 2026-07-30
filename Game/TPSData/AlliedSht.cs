// Decompiled with JetBrains decompiler
// Type: TPSData.AlliedSht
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
public class AlliedSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private CampType _AlliedType;
  [SerializeField]
  private CampType _CampType;
  [SerializeField]
  private int _Volume;
  [SerializeField]
  private float[] _DmgResistFix;
  [SerializeField]
  private float _ProjectileSpd;
  [SerializeField]
  private int[] _AttachPoints;
  [SerializeField]
  private AfkTowerType _AfkTowerType;
  [SerializeField]
  private AfkTowerGroupType _AfkTowerGroupType;
  [SerializeField]
  private PointType _HitSkeleton;
  [SerializeField]
  private int _FollowTarget;
  [SerializeField]
  private int[] _Skills;
  [SerializeField]
  private int[] _ShowSkills;
  [SerializeField]
  private float[] _SkillCD;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _ShowModel;
  [SerializeField]
  private int _ThreatSwitch;
  [SerializeField]
  private float _BaseThreat;
  [SerializeField]
  private float _Size;
  [SerializeField]
  private float _HpUIHigh;
  [SerializeField]
  private float _HpUILong;
  [SerializeField]
  private TPSData.ModType[] _ModType;
  [SerializeField]
  private int _UnlockMR;
  [SerializeField]
  private int _Craft;
  [SerializeField]
  private int _CraftQuest;
  [SerializeField]
  private int _ShopItemID;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _MiniMapIcon;
  [SerializeField]
  private int _ShowController;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Story;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public CampType AlliedType => this._AlliedType;

  public CampType CampType => this._CampType;

  public int Volume => this._Volume;

  public float[] DmgResistFix => this._DmgResistFix;

  public float ProjectileSpd => this._ProjectileSpd;

  public int[] AttachPoints => this._AttachPoints;

  public AfkTowerType AfkTowerType => this._AfkTowerType;

  public AfkTowerGroupType AfkTowerGroupType => this._AfkTowerGroupType;

  public PointType HitSkeleton => this._HitSkeleton;

  public int FollowTarget => this._FollowTarget;

  public int[] Skills => this._Skills;

  public int[] ShowSkills => this._ShowSkills;

  public float[] SkillCD => this._SkillCD;

  public int Prefab => this._Prefab;

  public int ShowModel => this._ShowModel;

  public int ThreatSwitch => this._ThreatSwitch;

  public float BaseThreat => this._BaseThreat;

  public float Size => this._Size;

  public float HpUIHigh => this._HpUIHigh;

  public float HpUILong => this._HpUILong;

  public TPSData.ModType[] ModType => this._ModType;

  public int UnlockMR => this._UnlockMR;

  public int Craft => this._Craft;

  public int CraftQuest => this._CraftQuest;

  public int ShopItemID => this._ShopItemID;

  public int Icon => this._Icon;

  public int MiniMapIcon => this._MiniMapIcon;

  public int ShowController => this._ShowController;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string Story => LanguageManager.GetSubText(this._Story);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetStoryLg(params string[] strs) => LanguageManager.GetSubText(this._Story, strs);

  public override void OnAfterSerialized()
  {
  }
}
