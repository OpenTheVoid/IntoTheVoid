// Decompiled with JetBrains decompiler
// Type: CityInteractants.SlotMachineRewardController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EnergyBarToolkit;
using MEC;
using System;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

#nullable disable
namespace CityInteractants;

public class SlotMachineRewardController : IInteractionStateAnimatorControllerBase
{
  private InteractiveUnit _unit;
  private Follower _follower;
  private CommonEntityData _windowEntity;
  private EnergyBarFollowObject _barFollow;
  private Image _processBar;
  private TextMeshProUGUI _currentTimes;
  private TextMeshProUGUI _maxTimes;
  private TextMeshProUGUI _optionalTimes;
  private TextMeshProUGUI _timeTip;
  private VideoPlayer _videoPlayer;
  private RawImage _rawImage;
  private RenderTexture _renderTexture;
  private CoroutineHandle _handle;
  private Transform _canvas;

  private Transform Canvas
  {
    get
    {
      if ((UnityEngine.Object) this._canvas != (UnityEngine.Object) null)
        return this._canvas;
      this._canvas = this._unit.beObject.transform.Find(nameof (Canvas));
      return this._canvas;
    }
  }

  public void Register(InteractiveUnit unit)
  {
    this._unit = unit;
    GlobalEvent.AddEvent("GambleInfoResponseEvent", new EventHandle(this.OnGambleGuaranteeRewardEvent));
    GlobalEvent.AddEvent("GamblePlayResponseEvent", new EventHandle(this.OnGambleGuaranteeRewardEvent));
    GlobalEvent.AddEvent("GambleGuaranteeRewardResponseEvent", new EventHandle(this.OnGambleGuaranteeRewardEvent));
    this.Set();
  }

  public void UnRegister(InteractiveUnit unit)
  {
    GlobalEvent.RemoveEvent("GambleInfoResponseEvent", new EventHandle(this.OnGambleGuaranteeRewardEvent));
    GlobalEvent.RemoveEvent("GamblePlayResponseEvent", new EventHandle(this.OnGambleGuaranteeRewardEvent));
    GlobalEvent.RemoveEvent("GambleGuaranteeRewardResponseEvent", new EventHandle(this.OnGambleGuaranteeRewardEvent));
    this.Release();
  }

  public void StateChangeEvent(object[] pars)
  {
  }

  private void Set() => this.Onset().Forget();

  private void OnGambleGuaranteeRewardEvent(params object[] args) => this.SetData();

  private async UniTaskVoid Onset() => await this.CreateModel();

  private async UniTaskVoid CreateModel()
  {
    bool loaded = false;
    this._windowEntity = EntityExtension.ShowCommonEntity(61289089, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      loaded = true;
      Transform canvas = this.Canvas;
      if ((bool) (UnityEngine.Object) canvas)
      {
        entity.transform.SetParent(canvas);
        entity.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        entity.transform.localScale = new Vector3(0.0015f, 0.0015f, 1f);
      }
      this._processBar = entity.transform.Find("Root/Process/BarFrame/ProcessArea/ProcessBar")?.GetComponent<Image>();
      this._currentTimes = entity.transform.Find("Root/Process/Block/CurrentProcess")?.GetComponent<TextMeshProUGUI>();
      this._maxTimes = entity.transform.Find("Root/Process/Block/MaxProcess")?.GetComponent<TextMeshProUGUI>();
      this._optionalTimes = entity.transform.Find("Root/Process/OptionalTicketCount/Count")?.GetComponent<TextMeshProUGUI>();
      this._timeTip = entity.transform.Find("Root/TimeTip")?.GetComponent<TextMeshProUGUI>();
      this._videoPlayer = entity.transform.GetComponent<VideoPlayer>();
      this._rawImage = entity.transform.Find("Root/ItemIcon_Mask/AVPro Video")?.GetComponent<RawImage>();
      Debug.Log((object) ("查看数据" + entity.transform.localRotation.ToString()));
    }));
    await UniTask.WaitUntil((Func<bool>) (() => loaded));
    this.SetData();
    this.SetRenderTexture();
  }

  private void SetRenderTexture()
  {
    this._renderTexture = LuaCSharpBridgeUtil.CreateRenderTexture(1280 /*0x0500*/, 720, false, false, "RenderTexture_SlotMachineRewardScreen");
    if ((bool) (UnityEngine.Object) this._videoPlayer)
      this._videoPlayer.targetTexture = this._renderTexture;
    if (!(bool) (UnityEngine.Object) this._rawImage)
      return;
    this._rawImage.texture = (Texture) this._renderTexture;
  }

  private void SetData()
  {
    int machinePlayedTimes = GameEntry.Lua.GetSlotMachinePlayedTimes();
    int num1 = machinePlayedTimes % 300;
    float num2 = (float) num1 / 300f;
    if ((UnityEngine.Object) this._processBar != (UnityEngine.Object) null)
      this._processBar.fillAmount = num2;
    if ((UnityEngine.Object) this._currentTimes != (UnityEngine.Object) null)
      this._currentTimes.text = num1.ToString();
    if ((UnityEngine.Object) this._maxTimes != (UnityEngine.Object) null)
      this._maxTimes.text = 300.ToString();
    if ((UnityEngine.Object) this._optionalTimes != (UnityEngine.Object) null)
      this._optionalTimes.text = $"{Mathf.Floor((float) machinePlayedTimes / 300f)}";
    this.SetTimingEvent();
  }

  private void SetTimingEvent()
  {
    this.ResetTimingEvent();
    if (!((UnityEngine.Object) this._timeTip != (UnityEngine.Object) null))
      return;
    long timestamp = GameEntry.Lua.GetSlotMachineRefreshTimeStamp();
    this._handle = Timing.CallPeriodicallyUpdate(60f, (System.Action) (() => this._timeTip.text = "奖池轮换倒计时 " + this.GetNextTimeInfo(timestamp)), true);
  }

  private string GetNextTimeInfo(long timestamp)
  {
    DateTime now = DateTime.Now;
    TimeSpan timeSpan = DateTimeOffset.FromUnixTimeSeconds(timestamp) - (DateTimeOffset) now;
    return timeSpan.Days != 0 ? $"{timeSpan.Days}天{timeSpan.Hours}小时{timeSpan.Minutes}分钟" : $"{timeSpan.Hours}小时{timeSpan.Minutes}分钟";
  }

  private void ResetTimingEvent() => Timing.KillCoroutines(this._handle);

  private void Release()
  {
    this.ResetTimingEvent();
    if (this._windowEntity != null && (bool) (UnityEngine.Object) this._windowEntity.BeObject)
      EntityExtension.HideCommonEntity((BaseObject) this._windowEntity.BeObject);
    if (!(bool) (UnityEngine.Object) this._renderTexture)
      return;
    LuaCSharpBridgeUtil.ReleaseRenderTexture(this._renderTexture);
    this._renderTexture = (RenderTexture) null;
  }
}
