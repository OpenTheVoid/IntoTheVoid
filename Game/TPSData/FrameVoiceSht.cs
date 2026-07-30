// Decompiled with JetBrains decompiler
// Type: TPSData.FrameVoiceSht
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
public class FrameVoiceSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _ShowName;
  [SerializeField]
  private int _VoiceResource;
  [SerializeField]
  private int _VoiceIndex;
  [SerializeField]
  private bool _FrameSuitIndex;
  [SerializeField]
  private int[] _FrameID;
  [SerializeField]
  private VoicePlayType _VoicePlayType;

  public int ID => this._ID;

  public string Name => this._Name;

  public string ShowName => this._ShowName;

  public int VoiceResource => this._VoiceResource;

  public int VoiceIndex => this._VoiceIndex;

  public bool FrameSuitIndex => this._FrameSuitIndex;

  public int[] FrameID => this._FrameID;

  public VoicePlayType VoicePlayType => this._VoicePlayType;

  public override void OnAfterSerialized()
  {
  }
}
