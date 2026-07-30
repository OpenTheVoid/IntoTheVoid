// Decompiled with JetBrains decompiler
// Type: InteractiveProductionRewardUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Decorate;
using Protos;
using System;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class InteractiveProductionRewardUI : MonoBehaviour
{
  private InteractiveUnit m_InteractiveUnit;
  private CanvasGroup _canvasGroup;
  private Image _imgIcon;
  private TextMeshProUGUI _textName;
  private TextMeshProUGUI _textCurCount;
  private TextMeshProUGUI _textMaxCount;
  private TextMeshProUGUI _textStatus;
  private long _deviceUId;
  private Image _imgProgress;
  private TextMeshProUGUI _textTime;
  private Color _color1;
  private Color _color2;
  private int _delayframe;
  private int _currentFrame;
  private float _speedAdd;
  private float _maxAdd;
  private DecorateFurniture _furniture;
  private int _currentCount;

  public void Init(
    InteractiveUnit mInteractiveUnit,
    long deviceUId,
    int resId,
    DecorateFurniture furniture)
  {
    this.m_InteractiveUnit = mInteractiveUnit;
    this._canvasGroup = this.transform.Find("root").GetComponent<CanvasGroup>();
    this._imgIcon = this.transform.Find("root/imgIcon").GetComponent<Image>();
    this._textName = this.transform.Find("root/ResourceName").GetComponent<TextMeshProUGUI>();
    this._textCurCount = this.transform.Find("root/ProductNumPart/Number1").GetComponent<TextMeshProUGUI>();
    this._textMaxCount = this.transform.Find("root/ProductNumPart/Number").GetComponent<TextMeshProUGUI>();
    this._textStatus = this.transform.Find("root/StatusText").GetComponent<TextMeshProUGUI>();
    this._imgProgress = this.transform.Find("root/BG (1)/BGCircle").GetComponent<Image>();
    this._textTime = this.transform.Find("root/TimeText").GetComponent<TextMeshProUGUI>();
    this._color1 = LuaCSharpBridgeUtil.TryParseHtmlString("#FF3900");
    this._color2 = LuaCSharpBridgeUtil.TryParseHtmlString("#FF9600");
    this._deviceUId = deviceUId;
    this._furniture = furniture;
    this._delayframe = UnityEngine.Random.Range(10, 21);
    this.SetShowInfo(false);
    this.RefreshIcon(resId);
  }

  public void OnDestroy()
  {
    Image imgIcon = this._imgIcon;
    if (imgIcon == null)
      return;
    imgIcon.ReleaseImgSprite();
  }

  private void OnClick()
  {
    Singleton<DecorateManager>.instance.SendProductionClaimReq(this._deviceUId);
  }

  public void SetShowInfo(bool isShow) => this._canvasGroup.alpha = isShow ? 1f : 0.0f;

  public void RefreshIcon(int resId)
  {
    if (resId == 0)
      return;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(Singleton<ExcelDataLoader>.instance.Get<ProductionSht>(resId).OriginalItemID);
    this._imgIcon.SetSprite(itemSht.Icon);
    this._textName.text = itemSht.ShowName;
    this.RefreshTextCount();
  }

  public void RefreshTextCount()
  {
    ProductionDevice productionDevices = Singleton<DecorateManager>.instance.GetProductionDevices(this._deviceUId);
    ProductionSht productionSht1 = Singleton<ExcelDataLoader>.instance.Get<ProductionSht>(productionDevices.DeviceId);
    ProductionSht productionSht2 = Singleton<ExcelDataLoader>.instance.Get<ProductionSht>(productionDevices.ResId);
    if (productionSht1 == null || productionSht2 == null)
      return;
    if (this._currentFrame == 0)
    {
      this._currentFrame = this._delayframe;
      this._speedAdd = GameEntry.Lua.GetNormalBuffVal((TechTreeBuffType) Enum.Parse(typeof (TechTreeBuffType), productionSht1.SubTag + "MakeEfficiency"));
      this._maxAdd = GameEntry.Lua.GetNormalBuffVal((TechTreeBuffType) Enum.Parse(typeof (TechTreeBuffType), productionSht1.SubTag + "StorageLimit"));
    }
    else
      --this._currentFrame;
    int num1 = Mathf.FloorToInt((float) productionSht1.LimitCountLv[productionDevices.Level - 1] + this._maxAdd);
    int num2 = num1 - Mathf.FloorToInt((float) (num1 % productionSht2.VolumeNum));
    float num3 = (float) (3600.0 * ((double) num2 / ((double) productionSht2.ProductivityLv * (double) productionSht2.VolumeNum * (1.0 + (double) this._speedAdd))));
    long num4 = DateUtility.GetServerTime() - productionDevices.CalStartTime;
    bool flag = (double) num4 >= (double) num3;
    if (flag)
    {
      this._imgProgress.fillAmount = 1f;
      this._textCurCount.color = this._color1;
      this._textCurCount.text = num2.ToString();
      this._textTime.text = "";
      this._textStatus.text = LanguageManager.GetText(43960019);
      this.PlayRewardAudio(num2);
    }
    else
    {
      double num5 = (double) Mathf.Min((float) ((double) productionSht2.ProductivityLv * (double) productionSht2.VolumeNum * (1.0 + (double) this._speedAdd) * ((double) num4 / 3600.0)), (float) num2);
      this._textCurCount.color = this._color2;
      int currentCount = Mathf.FloorToInt((float) (num5 - num5 % (double) productionSht2.VolumeNum));
      this._textCurCount.text = currentCount.ToString();
      this.PlayRewardAudio(currentCount);
      float num6 = (float) (3600.0 / ((double) productionSht2.ProductivityLv * (1.0 + (double) this._speedAdd)));
      this._imgProgress.fillAmount = (float) num4 % num6 / num6;
      double num7 = (double) num3 - (double) num4;
      int num8 = Mathf.FloorToInt((float) (num7 / 3600.0));
      int num9 = Mathf.FloorToInt((float) (num7 % 3600.0 / 60.0));
      int num10 = Mathf.FloorToInt((float) (num7 % 60.0));
      this._textTime.text = $"{(num8 < 10 ? "0" + num8.ToString() : num8.ToString())}:{(num9 < 10 ? "0" + num9.ToString() : num9.ToString())}:{(num10 < 10 ? "0" + num10.ToString() : num10.ToString())}";
      this._textStatus.text = LanguageManager.GetText(43960005);
    }
    if ((bool) (UnityEngine.Object) this._furniture)
      this._furniture.IsDeviceStop = flag;
    this._textMaxCount.text = num1.ToString();
  }

  public void PlayRewardAudio(int currentCount)
  {
    if (this._currentCount == currentCount)
      return;
    if (this._currentCount != 0 && currentCount == 0)
      Singleton<AudioManager>.GetInstance().PlayVoice(61255141);
    this._currentCount = currentCount;
  }
}
