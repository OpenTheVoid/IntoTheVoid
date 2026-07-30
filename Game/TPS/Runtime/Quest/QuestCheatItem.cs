// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestCheatItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestCheatItem : MonoBehaviour
{
  private QuestData _questData;
  private List<StepData> _stepDatas;
  private List<StepCheatItem> StepItemList = new List<StepCheatItem>();
  private Func<GameObject, StepCheatItem> _GetStepItem;
  private QuestCheatDetailPanel DetailUI;
  private Button UnfoldButton;
  protected Text QuestName;
  protected GameObject StepView;
  private GameObject StepGroup;

  public QuestSht _shtData { get; protected set; }

  public int ID => this._questData.ExcelID;

  private void Awake()
  {
    this.StepView = this.transform.Find("StepView").gameObject;
    this.UnfoldButton = this.transform.Find("UnfoldButton").GetComponent<Button>();
    this.QuestName = this.transform.Find("UnfoldButton/Text").GetComponent<Text>();
    this.StepGroup = this.transform.Find("StepView/Viewport/Content").gameObject;
  }

  private void Start() => this.UnfoldButton.onClick.AddListener(new UnityAction(this.RefreshUI));

  public void Init(
    QuestData data,
    Func<GameObject, StepCheatItem> GetStepItem,
    QuestCheatDetailPanel detailUI)
  {
    this._questData = data;
    this._GetStepItem = GetStepItem;
    this._shtData = Singleton<ExcelDataLoader>.GetInstance().Get<QuestSht>(this._questData.ExcelID);
    this.DetailUI = detailUI;
    this.StepView.CustomActive(false);
    this.QuestName.text = $"ID:{this._questData.ExcelID} - {this._shtData.ShowName}";
  }

  protected virtual void RefreshUI()
  {
    this.StepView.CustomActive(!this.StepView.activeSelf);
    this.OpenDetailPanel(this.StepView.activeSelf);
    if (!this.StepView.activeSelf)
      return;
    this.RefreshStepView();
  }

  public void RefreshStepView()
  {
    this._stepDatas = this._questData.InitStepArray;
    if (this._stepDatas == null)
      return;
    for (int index = 0; index < this._stepDatas.Count; ++index)
    {
      if (this.StepItemList.Count <= index)
        this.StepItemList.Add(this._GetStepItem(this.StepGroup));
      this.StepItemList[index].CustomActive(true);
      this.StepItemList[index].Init(this._stepDatas[index], this.DetailUI);
    }
    if (this.StepItemList.Count <= this._stepDatas.Count)
      return;
    for (int count = this._stepDatas.Count; count < this.StepItemList.Count; ++count)
      this.StepItemList[count].CustomActive(false);
  }

  private void OpenDetailPanel(bool bShow = true)
  {
    this.DetailUI.CustomActive(bShow);
    if (!bShow)
      return;
    this.DetailUI.FinishEvent = new Action(this._questData.ForceFinishQuest);
    QuestCheatDetailEX.SetBaseShtInfo(this._shtData, this._questData, true);
    this.DetailUI.InitQuestUI();
  }
}
