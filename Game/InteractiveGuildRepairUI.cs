// Decompiled with JetBrains decompiler
// Type: InteractiveGuildRepairUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Text.RegularExpressions;
using TMPro;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class InteractiveGuildRepairUI : MonoBehaviour
{
  private InteractiveUnit m_InteractiveUnit;
  private CanvasGroup _canvasGroup;
  private CanvasGroup _groupRepair;
  private CanvasGroup _groupRepairing;
  private CanvasGroup _groupCanUpdate;
  private CanvasGroup _groupUpdating;
  private CanvasGroup _groupMaxLevel;
  private CanvasGroup[] _canvasGroupArr;
  private TextMeshProUGUI _textRepairName;
  private TextMeshProUGUI _textRepairingName;
  private TextMeshProUGUI _textCanUpdateName;
  private TextMeshProUGUI _textUpdatingName;
  private TextMeshProUGUI _textRepairingProgress;
  private TextMeshProUGUI _textRepairingTime;
  private TextMeshProUGUI _textUpdatingProgress;
  private TextMeshProUGUI _textUpdatingTime;
  private RectTransform _rectRepairBar;
  private RectTransform _rectUpdatingBar;
  private Vector2 _size;
  private int _guildRepairId;
  private GuildRoomSht _guildRepairSht;

  public void Init(InteractiveUnit mInteractiveUnit, int guildRepairId, GuildRepairType type)
  {
    this.m_InteractiveUnit = mInteractiveUnit;
    this._canvasGroup = this.transform.Find("Root").GetComponent<CanvasGroup>();
    this._groupRepair = this.transform.Find("Root/BG/Repair").GetComponent<CanvasGroup>();
    this._groupRepairing = this.transform.Find("Root/BG/Repairing").GetComponent<CanvasGroup>();
    this._groupCanUpdate = this.transform.Find("Root/BG/CanUpdate").GetComponent<CanvasGroup>();
    this._groupUpdating = this.transform.Find("Root/BG/Updating").GetComponent<CanvasGroup>();
    this._groupMaxLevel = this.transform.Find("Root/BG/MaxLevel").GetComponent<CanvasGroup>();
    this._canvasGroupArr = new CanvasGroup[5]
    {
      this._groupRepair,
      this._groupRepairing,
      this._groupMaxLevel,
      this._groupCanUpdate,
      this._groupUpdating
    };
    this._textRepairName = this.transform.Find("Root/BG/Repair/TopBG/ObjectState").GetComponent<TextMeshProUGUI>();
    this._textRepairingName = this.transform.Find("Root/BG/Repairing/TopBG/ObjectState").GetComponent<TextMeshProUGUI>();
    this._textCanUpdateName = this.transform.Find("Root/BG/CanUpdate/TopBG/ObjectState").GetComponent<TextMeshProUGUI>();
    this._textUpdatingName = this.transform.Find("Root/BG/Updating/TopBG/ObjectState").GetComponent<TextMeshProUGUI>();
    this._textRepairingProgress = this.transform.Find("Root/BG/Repairing/Group1/UpdateProgress").GetComponent<TextMeshProUGUI>();
    this._textRepairingTime = this.transform.Find("Root/BG/Repairing/Group2/UpdateProgress").GetComponent<TextMeshProUGUI>();
    this._textUpdatingProgress = this.transform.Find("Root/BG/Updating/Group1/UpdateProgress").GetComponent<TextMeshProUGUI>();
    this._textUpdatingTime = this.transform.Find("Root/BG/Updating/Group2/UpdateProgress").GetComponent<TextMeshProUGUI>();
    this._size = this.transform.Find("Root/BG/Repairing/Group2/Bar").GetComponent<RectTransform>().sizeDelta;
    this._rectRepairBar = this.transform.Find("Root/BG/Repairing/Group2/Bar/CurrentBar").GetComponent<RectTransform>();
    this._rectUpdatingBar = this.transform.Find("Root/BG/Updating/Group2/Bar/CurrentBar").GetComponent<RectTransform>();
    this._guildRepairId = guildRepairId;
    this._guildRepairSht = Singleton<ExcelDataLoader>.instance.Get<GuildRoomSht>(this._guildRepairId);
    this.ChangeStareType(type);
    this.ChangeInfo(type);
  }

  public void OnDestroy()
  {
  }

  public void SetShowInfo(bool isShow) => this._canvasGroup.alpha = isShow ? 1f : 0.0f;

  public void ChangeStareType(GuildRepairType type)
  {
    int num = (int) type;
    int index = 0;
    for (int length = this._canvasGroupArr.Length; index < length; ++index)
      this._canvasGroupArr[index].alpha = num == index ? 1f : 0.0f;
    this._textRepairName.text = this._textRepairingName.text = this._textCanUpdateName.text = this._textUpdatingName.text = $"[ {this._guildRepairSht.Name} ]";
  }

  public void ChangeInfo(GuildRepairType type)
  {
    if (type != GuildRepairType.BeUnderRepair && type != GuildRepairType.BeUpgraded)
      return;
    float[] rateInfo = Singleton<GuildSceneManager>.instance.GetRepairRate(this._guildRepairId);
    string text = LanguageManager.GetText(43850111);
    this._textRepairingProgress.text = this._textUpdatingProgress.text = rateInfo[0].ToString() + "%";
    this._textRepairingTime.text = this._textUpdatingTime.text = Regex.Replace(text, "\\{(\\d+)\\}", (MatchEvaluator) (match => rateInfo[1].ToString() ?? ""));
    RectTransform rectRepairBar = this._rectRepairBar;
    RectTransform rectUpdatingBar = this._rectUpdatingBar;
    Vector2 vector2_1 = new Vector2(rateInfo[0] * 0.01f * this._size.x, this._size.y);
    Vector2 vector2_2 = vector2_1;
    rectUpdatingBar.sizeDelta = vector2_2;
    Vector2 vector2_3 = vector2_1;
    rectRepairBar.sizeDelta = vector2_3;
  }
}
