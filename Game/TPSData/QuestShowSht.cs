// Decompiled with JetBrains decompiler
// Type: TPSData.QuestShowSht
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
public class QuestShowSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Tips;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ProcessType _ProcessType;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private float[] _Rate;
  [SerializeField]
  private int[] _ShowReward;
  [SerializeField]
  private int[] _ShowRewardAmount;
  [SerializeField]
  private float[] _ShowRate;
  [SerializeField]
  private int _MusicFlow;
  [SerializeField]
  private int[] _BestShowReward;
  [SerializeField]
  private int[] _BestShowRewardAmount;
  [SerializeField]
  private int[] _BestShowReward_MustDrop;
  [SerializeField]
  private int[] _BestShowRewardCount_MustDrop;
  [SerializeField]
  private int[] _BestShowReward_OneDrop;
  [SerializeField]
  private int[] _BestShowRewardCount_OneDrop;
  [SerializeField]
  private int[] _BestShowReward_RandomDrop;
  [SerializeField]
  private int[] _BestShowRewardCount_RandomDrop;

  public int ID => this._ID;

  public string Tips => this._Tips;

  public string Name => this._Name;

  public ProcessType ProcessType => this._ProcessType;

  public int[] Reward => this._Reward;

  public int[] Amount => this._Amount;

  public float[] Rate => this._Rate;

  public int[] ShowReward => this._ShowReward;

  public int[] ShowRewardAmount => this._ShowRewardAmount;

  public float[] ShowRate => this._ShowRate;

  public int MusicFlow => this._MusicFlow;

  public int[] BestShowReward => this._BestShowReward;

  public int[] BestShowRewardAmount => this._BestShowRewardAmount;

  public int[] BestShowReward_MustDrop => this._BestShowReward_MustDrop;

  public int[] BestShowRewardCount_MustDrop => this._BestShowRewardCount_MustDrop;

  public int[] BestShowReward_OneDrop => this._BestShowReward_OneDrop;

  public int[] BestShowRewardCount_OneDrop => this._BestShowRewardCount_OneDrop;

  public int[] BestShowReward_RandomDrop => this._BestShowReward_RandomDrop;

  public int[] BestShowRewardCount_RandomDrop => this._BestShowRewardCount_RandomDrop;

  public override void OnAfterSerialized()
  {
  }
}
