// Decompiled with JetBrains decompiler
// Type: TPSData.InteractionSht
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
public class InteractionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private InteractorType _InteractorType;
  [SerializeField]
  private CampType _CampType;
  [SerializeField]
  private int _Threat;
  [SerializeField]
  private int _BaseThreat;
  [SerializeField]
  private int _ThreatSwitch;
  [SerializeField]
  private bool _HpUI;
  [SerializeField]
  private int _HpUIPrefab;
  [SerializeField]
  private float _HpUIHigh;
  [SerializeField]
  private float _HpUILong;
  [SerializeField]
  private int[] _AttachPoints;
  [SerializeField]
  private int[] _AAPoint;
  [SerializeField]
  private ElementFlag _Element;
  [SerializeField]
  private float _ProjectileSpd;
  [SerializeField]
  private float _Seek;
  [SerializeField]
  private int[] _Skills;
  [SerializeField]
  private float[] _SkillRange;
  [SerializeField]
  private float[] _SkillCD;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _ShowModel;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Story;
  [SerializeField]
  private bool _HasQuestName;
  [SerializeField]
  private bool _HasQuestBubble;
  [SerializeField]
  private float _QuestBubbleHeight;
  [SerializeField]
  private float _TrackUIOffset;
  [SerializeField]
  private float _AnimatorInitialTime;
  [SerializeField]
  private bool _HasAudioBank;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public InteractorType InteractorType => this._InteractorType;

  public CampType CampType => this._CampType;

  public int Threat => this._Threat;

  public int BaseThreat => this._BaseThreat;

  public int ThreatSwitch => this._ThreatSwitch;

  public bool HpUI => this._HpUI;

  public int HpUIPrefab => this._HpUIPrefab;

  public float HpUIHigh => this._HpUIHigh;

  public float HpUILong => this._HpUILong;

  public int[] AttachPoints => this._AttachPoints;

  public int[] AAPoint => this._AAPoint;

  public ElementFlag Element => this._Element;

  public float ProjectileSpd => this._ProjectileSpd;

  public float Seek => this._Seek;

  public int[] Skills => this._Skills;

  public float[] SkillRange => this._SkillRange;

  public float[] SkillCD => this._SkillCD;

  public int Prefab => this._Prefab;

  public int ShowModel => this._ShowModel;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string Story => LanguageManager.GetSubText(this._Story);

  public bool HasQuestName => this._HasQuestName;

  public bool HasQuestBubble => this._HasQuestBubble;

  public float QuestBubbleHeight => this._QuestBubbleHeight;

  public float TrackUIOffset => this._TrackUIOffset;

  public float AnimatorInitialTime => this._AnimatorInitialTime;

  public bool HasAudioBank => this._HasAudioBank;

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
