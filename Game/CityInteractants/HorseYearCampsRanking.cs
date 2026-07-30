// Decompiled with JetBrains decompiler
// Type: CityInteractants.HorseYearCampsRanking
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UnityEngine;

#nullable disable
namespace CityInteractants;

public class HorseYearCampsRanking : MonoBehaviour
{
  private GameObject go_CampItem1;
  private GameObject go_CampItem2;
  private GameObject go_CampItem3;
  private HorseYearCampItem item_Camp1;
  private HorseYearCampItem item_Camp2;
  private HorseYearCampItem item_Camp3;
  private List<MilestoneInfo> _milestoneInfos;
  private StageEventInfo _stageEventInfo;
  public static List<LandMarkSht> sandMarkShts;
  private GameObject go_Time;
  private TMP_Text text_Time;
  private Coroutine timerCampTime;
  private const int EventID = 60500054;
  private static readonly int[] HORSE_YEAR_STAGE_IDS = new int[3]
  {
    85180007,
    85180008,
    85180009
  };

  private void Awake()
  {
    this._milestoneInfos = new List<MilestoneInfo>();
    this.FindComponent();
    this.InitItems();
    if (HorseYearCampsRanking.sandMarkShts != null)
      return;
    HorseYearCampsRanking.sandMarkShts = Singleton<ExcelDataLoader>.instance.GetList<LandMarkSht>();
  }

  private void Start() => this.RefreshUI();

  private void Update()
  {
  }

  private void OnEnable()
  {
    GlobalEvent.AddEvent("MilestoneEventRefresh", new EventHandle(this.RefreshUI));
  }

  private void OnDisable()
  {
    GlobalEvent.RemoveEvent("MilestoneEventRefresh", new EventHandle(this.RefreshUI));
    this.StopCampTimeTimer();
  }

  private void FindComponent()
  {
    this.go_CampItem1 = this.transform.FindGameObject("DonateGroup/CampItem");
    this.go_CampItem2 = this.transform.FindGameObject("DonateGroup/CampItem (1)");
    this.go_CampItem3 = this.transform.FindGameObject("DonateGroup/CampItem (2)");
    this.go_Time = this.transform.FindGameObject("DonateGroup/Time");
    this.text_Time = this.transform.FindTMP_Text("DonateGroup/Time/Time");
  }

  private void InitItems()
  {
    if ((UnityEngine.Object) this.go_CampItem1 != (UnityEngine.Object) null)
      this.item_Camp1 = this.go_CampItem1.SafeAddComponent<HorseYearCampItem>();
    if ((UnityEngine.Object) this.go_CampItem2 != (UnityEngine.Object) null)
      this.item_Camp2 = this.go_CampItem2.SafeAddComponent<HorseYearCampItem>();
    if (!((UnityEngine.Object) this.go_CampItem3 != (UnityEngine.Object) null))
      return;
    this.item_Camp3 = this.go_CampItem3.SafeAddComponent<HorseYearCampItem>();
  }

  private void RefreshUI(object[] args) => this.RefreshUI();

  private void RefreshUI()
  {
    this._milestoneInfos.Clear();
    foreach (EventCampSht eventCampSht in Singleton<ExcelDataLoader>.instance.GetList<EventCampSht>())
    {
      MilestoneInfo milestoneInfo = GameEntry.Lua.GetMilestoneInfo(60500054, (int) eventCampSht.LandMarkType);
      milestoneInfo.sht = eventCampSht;
      this._milestoneInfos.Add(milestoneInfo);
    }
    this._milestoneInfos = this._milestoneInfos.OrderByDescending<MilestoneInfo, int>((Func<MilestoneInfo, int>) (x => x.Progress)).ToList<MilestoneInfo>();
    this.RefreshItems(this._milestoneInfos);
    this.UpdateCampTime();
  }

  public void RefreshItems(List<MilestoneInfo> sortedData)
  {
    bool isOver = this.GetCurrStageIndex() >= 2;
    this.RefreshItem(this.item_Camp1, 1, sortedData, isOver);
    this.RefreshItem(this.item_Camp2, 2, sortedData, isOver);
    this.RefreshItem(this.item_Camp3, 3, sortedData, isOver);
  }

  private int GetCurrStageIndex()
  {
    Dictionary<int, StageEventInfo> multiStageEventInfo = GameEntry.Lua.GetMultiStageEventInfo(60500054);
    if (multiStageEventInfo == null || multiStageEventInfo.Count == 0)
      return 0;
    StageEventInfo stageEventInfo1 = (StageEventInfo) null;
    for (int index = 0; index < HorseYearCampsRanking.HORSE_YEAR_STAGE_IDS.Length; ++index)
    {
      int key = HorseYearCampsRanking.HORSE_YEAR_STAGE_IDS[index];
      StageEventInfo stageEventInfo2;
      if (multiStageEventInfo.TryGetValue(key, out stageEventInfo2) && stageEventInfo2 != null && stageEventInfo2.IsOpening)
        stageEventInfo1 = stageEventInfo2;
    }
    if (stageEventInfo1 == null)
      return 0;
    for (int index = 0; index < HorseYearCampsRanking.HORSE_YEAR_STAGE_IDS.Length; ++index)
    {
      if (HorseYearCampsRanking.HORSE_YEAR_STAGE_IDS[index] == stageEventInfo1.StageID)
        return index + 1;
    }
    return 0;
  }

  private void RefreshItem(
    HorseYearCampItem item,
    int rankIndex,
    List<MilestoneInfo> sortedData,
    bool isOver)
  {
    if ((UnityEngine.Object) item == (UnityEngine.Object) null)
      return;
    if (sortedData == null || rankIndex > sortedData.Count)
    {
      item.gameObject.CustomActive(false);
    }
    else
    {
      MilestoneInfo milestoneInfo = sortedData[rankIndex - 1];
      item.gameObject.CustomActive(true);
      int valueByLandMarkType = this.GetTotalValueByLandMarkType(milestoneInfo.sht.LandMarkType);
      float num = 0.0f;
      if (valueByLandMarkType > 0)
        num = (float) milestoneInfo.Progress / (float) valueByLandMarkType;
      float score = Mathf.Floor((float) ((double) num * 100.0 * 1000.0 + 0.5)) / 1000f;
      item.Initial(rankIndex, milestoneInfo.sht.ShowName ?? string.Empty, score, new int?(milestoneInfo.sht.IconResID), milestoneInfo.isMyCamp, isOver);
    }
  }

  private int GetTotalValueByLandMarkType(LandMarkType type)
  {
    foreach (LandMarkSht sandMarkSht in HorseYearCampsRanking.sandMarkShts)
    {
      if (sandMarkSht.LandMarkType == type)
        return sandMarkSht.TotalValue;
    }
    return 0;
  }

  private StageEventInfo GetTotalValueByLandMarkType(int eventID, int id)
  {
    return CollectionExtensions.GetValueOrDefault<int, StageEventInfo>((IReadOnlyDictionary<int, StageEventInfo>) GameEntry.Lua.GetMultiStageEventInfo(eventID), id, (StageEventInfo) null);
  }

  private void UpdateCampTime()
  {
    if ((UnityEngine.Object) this.text_Time == (UnityEngine.Object) null || (UnityEngine.Object) this.text_Time.gameObject == (UnityEngine.Object) null)
      return;
    this.StopCampTimeTimer();
    this.timerCampTime = this.StartCoroutine(this.UpdateCampTimeCoroutine());
  }

  private void StopCampTimeTimer()
  {
    if (this.timerCampTime == null)
      return;
    this.StopCoroutine(this.timerCampTime);
    this.timerCampTime = (Coroutine) null;
  }

  private IEnumerator UpdateCampTimeCoroutine()
  {
    while (!((UnityEngine.Object) this.text_Time == (UnityEngine.Object) null))
    {
      if (this._stageEventInfo == null)
        this._stageEventInfo = this.GetTotalValueByLandMarkType(60500054, HorseYearCampsRanking.HORSE_YEAR_STAGE_IDS[0]);
      long num = 0;
      if (this._stageEventInfo != null)
        num = this._stageEventInfo.EndTime;
      long serverTime = DateUtility.GetServerTime();
      if (num > serverTime)
      {
        this.text_Time.text = this.FormatTimeOffset(num - serverTime);
        this.text_Time.gameObject.CustomActive(true);
        if ((UnityEngine.Object) this.go_Time != (UnityEngine.Object) null && (UnityEngine.Object) this.go_Time.gameObject != (UnityEngine.Object) null)
          this.go_Time.gameObject.CustomActive(true);
        yield return (object) new WaitForSeconds(1f);
      }
      else
      {
        this.text_Time.gameObject.CustomActive(false);
        if ((UnityEngine.Object) this.go_Time != (UnityEngine.Object) null && (UnityEngine.Object) this.go_Time.gameObject != (UnityEngine.Object) null)
          this.go_Time.gameObject.CustomActive(false);
        this.StopCampTimeTimer();
        break;
      }
    }
  }

  private string FormatTimeOffset(long seconds)
  {
    if (seconds <= 0L)
      return "";
    long num1 = seconds / 86400L;
    long num2 = seconds % 86400L / 3600L;
    long num3 = seconds % 3600L / 60L;
    string str1 = num1 > 0L ? $"{num1}天" : "";
    string str2 = num2 > 0L ? $"{num2}小时" : "";
    string str3 = num3 > 0L ? $"{num3}分钟" : "";
    return !string.IsNullOrEmpty(str1) ? str1 + str2 + str3 : str2 + str3;
  }
}
