// Decompiled with JetBrains decompiler
// Type: TPSData.StepSht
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
public class StepSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _StartCondition;
  [SerializeField]
  private int _FinishCondition;
  [SerializeField]
  private int[] _StepMonitor;
  [SerializeField]
  private int[] _StepAction;
  [SerializeField]
  private int[] _StartEvent;
  [SerializeField]
  private int[] _AfterStartEvent;
  [SerializeField]
  private int[] _EndEvent;
  [SerializeField]
  private int[] _Goto;
  [SerializeField]
  private int _Show;
  [SerializeField]
  private ItemInteractive _GoWindow;
  [SerializeField]
  private int _LinkUnitID;
  [SerializeField]
  private int _LinkNodeID;
  [SerializeField]
  private int _LinkLevelID;
  [SerializeField]
  private int _LinkEventID;
  [SerializeField]
  private ProgressType _ProgressType;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private string _TutorialCondition;
  [SerializeField]
  private int _TriggerOnce;
  [SerializeField]
  private int _NeedServer;
  [SerializeField]
  private int[] _ServerStartEvent;
  [SerializeField]
  private int[] _ServerEndEvent;

  public int ID => this._ID;

  public string Name => this._Name;

  public int StartCondition => this._StartCondition;

  public int FinishCondition => this._FinishCondition;

  public int[] StepMonitor => this._StepMonitor;

  public int[] StepAction => this._StepAction;

  public int[] StartEvent => this._StartEvent;

  public int[] AfterStartEvent => this._AfterStartEvent;

  public int[] EndEvent => this._EndEvent;

  public int[] Goto => this._Goto;

  public int Show => this._Show;

  public ItemInteractive GoWindow => this._GoWindow;

  public int LinkUnitID => this._LinkUnitID;

  public int LinkNodeID => this._LinkNodeID;

  public int LinkLevelID => this._LinkLevelID;

  public int LinkEventID => this._LinkEventID;

  public ProgressType ProgressType => this._ProgressType;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string TutorialCondition => this._TutorialCondition;

  public int TriggerOnce => this._TriggerOnce;

  public int NeedServer => this._NeedServer;

  public int[] ServerStartEvent => this._ServerStartEvent;

  public int[] ServerEndEvent => this._ServerEndEvent;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
