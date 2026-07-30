// Decompiled with JetBrains decompiler
// Type: TPSData.FungusSht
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
public class FungusSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private DialogueType _DialogueType;
  [SerializeField]
  private int _DialoguePrefab;
  [SerializeField]
  private int _Ink;
  [SerializeField]
  private string _KnotName;
  [SerializeField]
  private TPSData.DialogueEvent[] _DialogueEvent;
  [SerializeField]
  private int[] _StageBG;
  [SerializeField]
  private int _LineDub;
  [SerializeField]
  private int _RandomNum;
  [SerializeField]
  private int[] _BGM;
  [SerializeField]
  private int _SkipBlock;
  [SerializeField]
  private int _Summary;
  [SerializeField]
  private int _StartCutScene;
  [SerializeField]
  private int _ShowScreenshot;
  [SerializeField]
  private int _StartTween;
  [SerializeField]
  private int _ChoiceIconIndex;
  [SerializeField]
  private int _ChoiceTitle;
  [SerializeField]
  private int _LinkTimeline;
  [SerializeField]
  private int _Priority;
  [SerializeField]
  private int _CloseMainCam;
  [SerializeField]
  private int _NpcBubbleType;
  [SerializeField]
  private DialogueAnimType _DialogueAnimType;

  public int ID => this._ID;

  public string Name => this._Name;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int Icon => this._Icon;

  public DialogueType DialogueType => this._DialogueType;

  public int DialoguePrefab => this._DialoguePrefab;

  public int Ink => this._Ink;

  public string KnotName => this._KnotName;

  public TPSData.DialogueEvent[] DialogueEvent => this._DialogueEvent;

  public int[] StageBG => this._StageBG;

  public int LineDub => this._LineDub;

  public int RandomNum => this._RandomNum;

  public int[] BGM => this._BGM;

  public int SkipBlock => this._SkipBlock;

  public int Summary => this._Summary;

  public int StartCutScene => this._StartCutScene;

  public int ShowScreenshot => this._ShowScreenshot;

  public int StartTween => this._StartTween;

  public int ChoiceIconIndex => this._ChoiceIconIndex;

  public int ChoiceTitle => this._ChoiceTitle;

  public int LinkTimeline => this._LinkTimeline;

  public int Priority => this._Priority;

  public int CloseMainCam => this._CloseMainCam;

  public int NpcBubbleType => this._NpcBubbleType;

  public DialogueAnimType DialogueAnimType => this._DialogueAnimType;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
