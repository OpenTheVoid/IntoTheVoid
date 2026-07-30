// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepCheatItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Quest;

public class StepCheatItem : MonoBehaviour
{
  private StepSht _shtData;
  private StepData _stepData;
  [SerializeField]
  private Text StepName;
  [SerializeField]
  private Text StateText;
  [SerializeField]
  private Button DetailButton;
  private Action<int> OpenDetail;
  private QuestCheatDetailPanel DetailUI;
  private readonly Dictionary<RewardStateType, string> StateDesDic = new Dictionary<RewardStateType, string>()
  {
    {
      RewardStateType.UnStart,
      "<color=#FF1F00>未开始</color>"
    },
    {
      RewardStateType.Unfinished,
      "<color=#FFF700>未完成</color>"
    },
    {
      RewardStateType.CanClaim,
      "<color=#00FF11>待领取</color>"
    },
    {
      RewardStateType.Finished,
      "<color=#00FF11>已完成</color>"
    },
    {
      RewardStateType.MrLocked,
      "<color=#000EFF>MrLocked</color>"
    }
  };

  private void Awake()
  {
  }

  private void Start() => this.DetailButton.onClick.AddListener(new UnityAction(this.RefreshUI));

  public void Init(StepData stepData, QuestCheatDetailPanel detailUI)
  {
    this._stepData = stepData;
    this._shtData = Singleton<ExcelDataLoader>.GetInstance().Get<StepSht>(stepData.ExcelID);
    this.DetailUI = detailUI;
    this.CustomActive(true);
    this.StepName.text = $"ID:{stepData.ExcelID} - {this._shtData?.ShowName}";
    string str;
    this.StateDesDic.TryGetValue(this._stepData.GetState(), out str);
    this.StateText.text = str;
  }

  private void RefreshUI() => this.OpenDetailPanel();

  private void OpenDetailPanel()
  {
    this.DetailUI.CustomActive(true);
    this.DetailUI.FinishEvent = new Action(this._stepData.ForceFinishStep);
    QuestCheatDetailEX.SetBaseShtInfo(this._shtData, this._stepData);
    this.DetailUI.InitStepUI();
  }
}
