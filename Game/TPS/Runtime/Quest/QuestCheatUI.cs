// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestCheatUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestCheatUI : MonoBehaviour
{
  private List<QuestCheatItem> QuestProgressItemList = new List<QuestCheatItem>();
  private List<QuestFinishCheatItem> QuestDoneItemList = new List<QuestFinishCheatItem>();
  private List<TagCheatItem> QuestTagItemList = new List<TagCheatItem>();
  private List<QuestCheatItem> QuestInGameProgressItemList = new List<QuestCheatItem>();
  [SerializeField]
  private GameObject CheatPanel;
  [SerializeField]
  private QuestCheatDetailPanel DetailUI;
  [SerializeField]
  private DragAcceptor CheatAcceptor;
  [SerializeField]
  private Button ClosePanelBtn;
  [Space]
  [SerializeField]
  private Button QuestProgressBtn;
  [SerializeField]
  private Button QuestInGameProgressBtn;
  [SerializeField]
  private TMP_InputField questInputFiled;
  [SerializeField]
  private TMP_InputField questInGameInputFiled;
  [SerializeField]
  private Button QuestDoneBtn;
  [SerializeField]
  private Button TagButton;
  [SerializeField]
  private TMP_InputField tagInputFiled;
  [Space]
  [SerializeField]
  private GameObject QuestProgressGroup;
  [SerializeField]
  private GameObject QuestDoneGroup;
  [SerializeField]
  private GameObject QuestInGameProgressGroup;
  [SerializeField]
  private GameObject TagGroup;
  [Space]
  [Space]
  [SerializeField]
  private GameObject questCheatItemObj;
  [SerializeField]
  private GameObject stepCheatItemObj;
  [SerializeField]
  private GameObject tagItemObj;

  public void Init()
  {
    this.CheatAcceptor.gameObject.CustomActive(true);
    this.CheatPanel.gameObject.CustomActive(false);
    CursorManager.SetCursor(false, CursorFlag.QuestDetailUI);
  }

  private void Awake() => UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);

  private void Start()
  {
    this.QuestProgressBtn.onClick.AddListener(new UnityAction(this.UnfoldProgressQuestList));
    this.QuestInGameProgressBtn.onClick.AddListener(new UnityAction(this.UnfoldInGameProgressQuestList));
    this.QuestDoneBtn.onClick.AddListener(new UnityAction(this.UnfoldDoneQuestList));
    this.TagButton.onClick.AddListener(new UnityAction(this.UnfoldQuestTagList));
    this.questInputFiled.onValueChanged.AddListener(new UnityAction<string>(this.InputQuestSearch));
    this.questInGameInputFiled.onValueChanged.AddListener(new UnityAction<string>(this.InputQuestSearch2));
    this.tagInputFiled.onValueChanged.AddListener(new UnityAction<string>(this.InputTagSearch));
    this.ClosePanelBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.CheatPanel.CustomActive(false);
      CursorManager.SetCursor(false, CursorFlag.QuestDetailUI);
    }));
    this.CheatAcceptor.m_OnDrag = new InputUIEventDragCallBack(this.DragCheatButton);
    this.CheatAcceptor.m_OnClick = new InputUIEventDragCallBack(this.ClickCheatButton);
    this.questCheatItemObj.CustomActive(false);
    this.stepCheatItemObj.CustomActive(false);
  }

  private void UnfoldProgressQuestList()
  {
    this.QuestProgressGroup.CustomActive(!this.QuestProgressGroup.activeSelf);
    this.DetailUI.CustomActive(false);
    this.RefreshProgressView();
  }

  private void UnfoldDoneQuestList()
  {
    this.QuestDoneGroup.CustomActive(!this.QuestDoneGroup.activeSelf);
    this.DetailUI.CustomActive(false);
    this.RefreshDoneView();
  }

  private void UnfoldInGameProgressQuestList()
  {
    this.QuestInGameProgressGroup.CustomActive(!this.QuestInGameProgressGroup.activeSelf);
    this.DetailUI.CustomActive(false);
    this.RefreshInGameProgressView();
  }

  private void UnfoldQuestTagList()
  {
    this.TagGroup.CustomActive(!this.TagGroup.activeSelf);
    this.RefreshTagView();
  }

  public void RefreshUI()
  {
    this.DetailUI.CustomActive(false);
    if (!this.CheatPanel.activeSelf)
      return;
    this.RefreshProgressView();
    this.RefreshDoneView();
    this.RefreshInGameProgressView();
  }

  private void RefreshProgressView()
  {
    if (!this.QuestProgressGroup.activeSelf)
      return;
    List<QuestData> progressQuestList = Singleton<QuestManager>.instance.GetProgressQuestList();
    for (int index = 0; index < progressQuestList.Count; ++index)
    {
      if (this.QuestProgressItemList.Count <= index)
        this.QuestProgressItemList.Add(this.GetQuestItem(this.QuestProgressGroup).SafeAddComponent<QuestCheatItem>());
      this.QuestProgressItemList[index].CustomActive(true);
      this.QuestProgressItemList[index].Init(progressQuestList[index], new Func<GameObject, StepCheatItem>(this.GetStepItem), this.DetailUI);
    }
    if (this.QuestProgressItemList.Count <= progressQuestList.Count)
      return;
    for (int index = this.QuestProgressItemList.Count - 1; index >= progressQuestList.Count; --index)
    {
      QuestCheatItem questProgressItem = this.QuestProgressItemList[index];
      this.QuestProgressItemList.Remove(questProgressItem);
      UnityEngine.Object.Destroy((UnityEngine.Object) questProgressItem.gameObject);
    }
  }

  private void RefreshInGameProgressView()
  {
    if (!this.QuestInGameProgressGroup.activeSelf)
      return;
    List<QuestData> allQuest = Singleton<QuestManager>.instance.AllQuest;
    for (int index = 0; index < allQuest.Count; ++index)
    {
      if (this.QuestInGameProgressItemList.Count <= index)
        this.QuestInGameProgressItemList.Add(this.GetQuestItem(this.QuestInGameProgressGroup).SafeAddComponent<QuestCheatItem>());
      this.QuestInGameProgressItemList[index].CustomActive(true);
      this.QuestInGameProgressItemList[index].Init(allQuest[index], new Func<GameObject, StepCheatItem>(this.GetStepItem), this.DetailUI);
    }
    if (this.QuestInGameProgressItemList.Count <= allQuest.Count)
      return;
    for (int index = this.QuestInGameProgressItemList.Count - 1; index >= allQuest.Count; --index)
    {
      QuestCheatItem gameProgressItem = this.QuestInGameProgressItemList[index];
      this.QuestInGameProgressItemList.Remove(gameProgressItem);
      UnityEngine.Object.Destroy((UnityEngine.Object) gameProgressItem.gameObject);
    }
  }

  private void RefreshDoneView()
  {
    if (!this.QuestDoneGroup.activeSelf)
      return;
    List<int> doneQuestList = Singleton<QuestManager>.instance.GetDoneQuestList();
    for (int index = 0; index < doneQuestList.Count; ++index)
    {
      if (this.QuestDoneItemList.Count <= index)
        this.QuestDoneItemList.Add(this.GetQuestItem(this.QuestDoneGroup).SafeAddComponent<QuestFinishCheatItem>());
      this.QuestDoneItemList[index].CustomActive(true);
      this.QuestDoneItemList[index].Init(doneQuestList[index]);
    }
    if (this.QuestDoneItemList.Count <= doneQuestList.Count)
      return;
    for (int count = doneQuestList.Count; count < this.QuestDoneItemList.Count; ++count)
      this.QuestDoneItemList[count].CustomActive(false);
  }

  private void RefreshTagView()
  {
    if (!this.TagGroup.activeSelf)
      return;
    IOrderedEnumerable<KeyValuePair<string, int>> orderedEnumerable = Singleton<QuestManager>.instance.GetAllTags().OrderBy<KeyValuePair<string, int>, string>((Func<KeyValuePair<string, int>, string>) (kvp => kvp.Key));
    int num = 0;
    foreach (KeyValuePair<string, int> tagPair in (IEnumerable<KeyValuePair<string, int>>) orderedEnumerable)
    {
      ++num;
      if (this.QuestTagItemList.Count < num)
        this.QuestTagItemList.Add(this.GetTagItem(this.TagGroup));
      this.QuestTagItemList[num - 1].CustomActive(true);
      this.QuestTagItemList[num - 1].Init(tagPair);
    }
    if (this.QuestTagItemList.Count <= num)
      return;
    for (int index = this.QuestTagItemList.Count - 1; index >= num; --index)
    {
      TagCheatItem questTagItem = this.QuestTagItemList[index];
      this.QuestTagItemList.Remove(questTagItem);
      UnityEngine.Object.Destroy((UnityEngine.Object) questTagItem.gameObject);
    }
  }

  public void RefreshStepUI(int questID)
  {
    if (this.QuestProgressGroup.activeSelf)
    {
      this.DetailUI.CustomActive(false);
      for (int index = 0; index < this.QuestProgressItemList.Count; ++index)
      {
        if (this.QuestProgressItemList[index].ID == questID)
        {
          this.QuestProgressItemList[index].RefreshStepView();
          break;
        }
      }
    }
    if (!this.QuestInGameProgressGroup.activeSelf)
      return;
    this.DetailUI.CustomActive(false);
    for (int index = 0; index < this.QuestInGameProgressItemList.Count; ++index)
    {
      if (this.QuestInGameProgressItemList[index].ID == questID)
      {
        this.QuestInGameProgressItemList[index].RefreshStepView();
        break;
      }
    }
  }

  private void InputQuestSearch(string content)
  {
    for (int index = 0; index < this.QuestProgressItemList.Count; ++index)
    {
      QuestCheatItem questProgressItem = this.QuestProgressItemList[index];
      bool bActive = string.IsNullOrEmpty(content) || questProgressItem._shtData.Name.Contains(content) || questProgressItem._shtData.ShowName.Contains(content) || questProgressItem._shtData.ID.ToString().Contains(content);
      questProgressItem.gameObject.CustomActive(bActive);
    }
  }

  private void InputQuestSearch2(string content)
  {
    for (int index = 0; index < this.QuestInGameProgressItemList.Count; ++index)
    {
      QuestCheatItem gameProgressItem = this.QuestInGameProgressItemList[index];
      bool bActive = string.IsNullOrEmpty(content) || gameProgressItem._shtData.Name.Contains(content) || gameProgressItem._shtData.ShowName.Contains(content) || gameProgressItem._shtData.ID.ToString().Contains(content);
      gameProgressItem.gameObject.CustomActive(bActive);
    }
  }

  private void InputTagSearch(string content)
  {
    QuestTagSht questTagSht = (QuestTagSht) null;
    int result;
    if (int.TryParse(content, out result) && result > 30000000)
      questTagSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(result);
    for (int index = 0; index < this.QuestTagItemList.Count; ++index)
    {
      TagCheatItem questTagItem = this.QuestTagItemList[index];
      bool bActive = string.IsNullOrEmpty(content) || questTagItem.GetTagName().ToLower().Contains(content.ToLower()) || questTagSht != null && questTagSht.QuestTag.Contains(questTagItem.GetTagName());
      questTagItem.gameObject.CustomActive(bActive);
    }
  }

  private GameObject GetQuestItem(GameObject parent)
  {
    GameObject questItem = UnityEngine.Object.Instantiate<GameObject>(this.questCheatItemObj);
    questItem.transform.SetParent(parent.transform);
    questItem.transform.localPosition = Vector3.zero;
    questItem.transform.localRotation = Quaternion.identity;
    questItem.transform.localScale = Vector3.one;
    return questItem;
  }

  private StepCheatItem GetStepItem(GameObject parent)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.stepCheatItemObj);
    gameObject.transform.SetParent(parent.transform);
    gameObject.transform.localPosition = Vector3.zero;
    gameObject.transform.localRotation = Quaternion.identity;
    gameObject.transform.localScale = Vector3.one;
    return gameObject.SafeAddComponent<StepCheatItem>();
  }

  private TagCheatItem GetTagItem(GameObject parent)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.tagItemObj);
    gameObject.transform.SetParent(parent.transform);
    gameObject.transform.localPosition = Vector3.zero;
    gameObject.transform.localRotation = Quaternion.identity;
    gameObject.transform.localScale = Vector3.one;
    return gameObject.SafeAddComponent<TagCheatItem>();
  }

  private void DragCheatButton(PointerEventData data)
  {
    this.CheatAcceptor.transform.position = (Vector3) data.position;
  }

  private void ClickCheatButton(PointerEventData data)
  {
    this.CheatPanel.gameObject.CustomActive(true);
    CursorManager.SetCursor(true, CursorFlag.QuestDetailUI);
    this.QuestProgressGroup.CustomActive(false);
    this.QuestInGameProgressGroup.CustomActive(false);
    this.TagGroup.CustomActive(false);
  }
}
