// Decompiled with JetBrains decompiler
// Type: TPSData.InteractionLevelSht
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
public class InteractionLevelSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _InteractionID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private string _CustomerName;
  [SerializeField]
  private string _Camp;
  [SerializeField]
  private int _IsHitboxModifiedByCamp;
  [SerializeField]
  private ThreatType _ThreatType;
  [SerializeField]
  private int _MaxHp;
  [SerializeField]
  private int _HpReg;
  [SerializeField]
  private float _MoveSpd;
  [SerializeField]
  private int _Attack;
  [SerializeField]
  private int _Armor;
  [SerializeField]
  private float _MaxShd;
  [SerializeField]
  private float _ShdReg;
  [SerializeField]
  private float _ShdReInterval;
  [SerializeField]
  private float _HpDamageAttackFix;
  [SerializeField]
  private float _ShieldDamageAttackFix;
  [SerializeField]
  private float _HpDamageDefFix;
  [SerializeField]
  private float _ShieldDamageDefFix;
  [SerializeField]
  private float _DefFix;
  [SerializeField]
  private float _DmgIncrease;
  [SerializeField]
  private MaterialType _EnmMaterial;
  [SerializeField]
  private int _DmgRange;
  [SerializeField]
  private int _BeThreatedRange;
  [SerializeField]
  private bool _HasLevelFixHp;
  [SerializeField]
  private bool _HasLevelFixAttack;
  [SerializeField]
  private bool _HasLevelFixShd;
  [SerializeField]
  private bool _IsAutoAttackable;
  [SerializeField]
  private int[] _SkillPs;
  [SerializeField]
  private int[] _LinkEntity;
  [SerializeField]
  private bool _IsLinkEntityInjurious;
  [SerializeField]
  private bool _IsLoot;
  [SerializeField]
  private int[] _DropEntityAmount;
  [SerializeField]
  private float[] _DropEntityAmountRate;
  [SerializeField]
  private int[] _DropEntityPool;
  [SerializeField]
  private float[] _DropEntityPoolRate;
  [SerializeField]
  private int _DropItemPool;
  [SerializeField]
  private float[] _DropRate;
  [SerializeField]
  private int[] _DropAmount;
  [SerializeField]
  private float _InteractTime;
  [SerializeField]
  private int _InteractTextLanID;
  [SerializeField]
  private int _InteractIconResID;
  [SerializeField]
  private bool _HasNormalInteractiveName;
  [SerializeField]
  private int _NormalInteractiveName;
  [SerializeField]
  private int _NPCNameDesc;
  [SerializeField]
  private int _NormalInteractiveIcon;
  [SerializeField]
  private int _NPCAvatarResID;
  [SerializeField]
  private int _Projecting;
  [SerializeField]
  private int _IsRequiredBehaviour;
  [SerializeField]
  private int _BehaviorID;
  [SerializeField]
  private int _BHConfigID;
  [SerializeField]
  private int _LinkGuildRoom;
  [SerializeField]
  private bool _IsFlightEnabled;
  [SerializeField]
  private int _PushpinName;
  [SerializeField]
  private int _PushpinDescription;
  [SerializeField]
  private PushpinType _PushpinType;
  [SerializeField]
  private float _DotDuration;
  [SerializeField]
  private bool _ShowInLevelUI;
  [SerializeField]
  private int _LinkEvent;

  public int ID => this._ID;

  public int InteractionID => this._InteractionID;

  public string NAME => this._NAME;

  public string CustomerName => this._CustomerName;

  public string Camp => this._Camp;

  public int IsHitboxModifiedByCamp => this._IsHitboxModifiedByCamp;

  public ThreatType ThreatType => this._ThreatType;

  public int MaxHp => this._MaxHp;

  public int HpReg => this._HpReg;

  public float MoveSpd => this._MoveSpd;

  public int Attack => this._Attack;

  public int Armor => this._Armor;

  public float MaxShd => this._MaxShd;

  public float ShdReg => this._ShdReg;

  public float ShdReInterval => this._ShdReInterval;

  public float HpDamageAttackFix => this._HpDamageAttackFix;

  public float ShieldDamageAttackFix => this._ShieldDamageAttackFix;

  public float HpDamageDefFix => this._HpDamageDefFix;

  public float ShieldDamageDefFix => this._ShieldDamageDefFix;

  public float DefFix => this._DefFix;

  public float DmgIncrease => this._DmgIncrease;

  public MaterialType EnmMaterial => this._EnmMaterial;

  public int DmgRange => this._DmgRange;

  public int BeThreatedRange => this._BeThreatedRange;

  public bool HasLevelFixHp => this._HasLevelFixHp;

  public bool HasLevelFixAttack => this._HasLevelFixAttack;

  public bool HasLevelFixShd => this._HasLevelFixShd;

  public bool IsAutoAttackable => this._IsAutoAttackable;

  public int[] SkillPs => this._SkillPs;

  public int[] LinkEntity => this._LinkEntity;

  public bool IsLinkEntityInjurious => this._IsLinkEntityInjurious;

  public bool IsLoot => this._IsLoot;

  public int[] DropEntityAmount => this._DropEntityAmount;

  public float[] DropEntityAmountRate => this._DropEntityAmountRate;

  public int[] DropEntityPool => this._DropEntityPool;

  public float[] DropEntityPoolRate => this._DropEntityPoolRate;

  public int DropItemPool => this._DropItemPool;

  public float[] DropRate => this._DropRate;

  public int[] DropAmount => this._DropAmount;

  public float InteractTime => this._InteractTime;

  public string InteractTextLanID => LanguageManager.GetText(this._InteractTextLanID);

  public int InteractIconResID => this._InteractIconResID;

  public bool HasNormalInteractiveName => this._HasNormalInteractiveName;

  public string NormalInteractiveName => LanguageManager.GetText(this._NormalInteractiveName);

  public string NPCNameDesc => LanguageManager.GetSubName(this._NPCNameDesc);

  public int NormalInteractiveIcon => this._NormalInteractiveIcon;

  public int NPCAvatarResID => this._NPCAvatarResID;

  public int Projecting => this._Projecting;

  public int IsRequiredBehaviour => this._IsRequiredBehaviour;

  public int BehaviorID => this._BehaviorID;

  public int BHConfigID => this._BHConfigID;

  public int LinkGuildRoom => this._LinkGuildRoom;

  public bool IsFlightEnabled => this._IsFlightEnabled;

  public string PushpinName => LanguageManager.GetText(this._PushpinName);

  public string PushpinDescription => LanguageManager.GetText(this._PushpinDescription);

  public PushpinType PushpinType => this._PushpinType;

  public float DotDuration => this._DotDuration;

  public bool ShowInLevelUI => this._ShowInLevelUI;

  public int LinkEvent => this._LinkEvent;

  public string GetInteractTextLanIDLg(params string[] strs)
  {
    return LanguageManager.GetText(this._InteractTextLanID, strs);
  }

  public string GetNormalInteractiveNameLg(params string[] strs)
  {
    return LanguageManager.GetText(this._NormalInteractiveName, strs);
  }

  public string GetNPCNameDescLg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._NPCNameDesc, strs);
  }

  public string GetPushpinNameLg(params string[] strs)
  {
    return LanguageManager.GetText(this._PushpinName, strs);
  }

  public string GetPushpinDescriptionLg(params string[] strs)
  {
    return LanguageManager.GetText(this._PushpinDescription, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
