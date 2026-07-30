// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractProductionReward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Decorate;
using MEC;
using Protos;
using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractProductionReward : IGameEvent, IComponentGameEvent
{
  private InteractiveUnit m_InteractiveUnit;
  private EntityUnit m_LinkEntity;
  private EntityObject m_LinkEntityObj;
  private CommonEntityData commonData;
  private FollowObject _followObject;
  private InteractiveProductionRewardUI _ProductionRewardUI;
  private static readonly string uiPath = "UI/Prefab/Dialogue/ProductionReward";
  private CoroutineHandle _handle;
  private int _frameCount;
  private DecorateManager _ins;
  private long _deviceUId;
  private int _resId;
  private static Canvas _interactiveUICanvas;
  private bool _animatorValid = true;

  public override string GameEventTag => nameof (GameEventInteractProductionReward);

  private static Canvas interactiveUICanvas
  {
    get
    {
      if ((bool) (UnityEngine.Object) GameEventInteractProductionReward._interactiveUICanvas)
        return GameEventInteractProductionReward._interactiveUICanvas;
      Canvas canvas1 = (Canvas) null;
      foreach (Canvas canvas2 in Resources.FindObjectsOfTypeAll<Canvas>())
      {
        if (canvas2.name == "InteractiveUICanvas")
        {
          canvas1 = canvas2;
          break;
        }
      }
      if (!(bool) (UnityEngine.Object) canvas1)
        return (Canvas) null;
      canvas1.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
      GameEventInteractProductionReward._interactiveUICanvas = canvas1;
      return GameEventInteractProductionReward._interactiveUICanvas;
    }
  }

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.m_InteractiveUnit = baseUnit as InteractiveUnit;
    if (this.m_InteractiveUnit == null || (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null)
      return;
    DecorateFurniture furniture = this.m_InteractiveUnit.beObject.transform.GetComponent<DecorateFurniture>();
    if ((UnityEngine.Object) furniture == (UnityEngine.Object) null)
      return;
    this._ins = Singleton<DecorateManager>.instance;
    ProductionDevice productionDevices = this._ins.GetProductionDevices(furniture.DeviceUId);
    if (productionDevices == null)
      return;
    this._deviceUId = furniture.DeviceUId;
    this._resId = productionDevices.ResId;
    this.commonData = EntityExtension.ShowCommonEntity(GameEventInteractProductionReward.uiPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(GameEventInteractProductionReward.interactiveUICanvas.transform);
      entity.CustomActive(true);
      this.SetFollow(entity.gameObject);
      this._ProductionRewardUI = entity.gameObject.SafeAddComponent<InteractiveProductionRewardUI>();
      this._ProductionRewardUI.Init(this.m_InteractiveUnit, furniture.DeviceUId, this._resId, furniture);
      entity.transform.localScale = Vector3.one;
    }));
    this._frameCount = 10;
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateProductionBuildValid), MEC.Segment.LateUpdate);
    GlobalEvent.AddEvent("RefreshProductionDevice", new EventHandle(this.RefreshProductionDevice));
  }

  public override void UnInit()
  {
    this.m_InteractiveUnit = (InteractiveUnit) null;
    GlobalEvent.RemoveEvent("RefreshProductionDevice", new EventHandle(this.RefreshProductionDevice));
    if (this.commonData == null)
      return;
    EntityExtension.HideEntityWithLoading(this.commonData.Id);
    this.commonData = (CommonEntityData) null;
    this.m_LinkEntity = (EntityUnit) null;
    this.m_LinkEntityObj = (EntityObject) null;
    Timing.KillCoroutines(this._handle);
  }

  private void RefreshProductionDevice(params object[] objs)
  {
    if (!(objs[0] is ProductionDevice productionDevice) || this._deviceUId == 0L || productionDevice.Id != this._deviceUId || productionDevice.ResId == this._resId)
      return;
    if (productionDevice.ResId == 0 || this._resId == 0)
      this._ins.RefreshEntity(this._deviceUId, this.m_InteractiveUnit);
    this._resId = productionDevice.ResId;
    this._ProductionRewardUI?.RefreshIcon(this._resId);
    this._frameCount = 10;
  }

  private void UpdateProductionBuildValid()
  {
    if (this._deviceUId == 0L)
      return;
    this.SetShowInfo(this.GetDistanceValid() < 6 && this._resId != 0);
    if (this._resId != 0 || !((UnityEngine.Object) this._ProductionRewardUI != (UnityEngine.Object) null))
      return;
    this._ProductionRewardUI.PlayRewardAudio(0);
  }

  private int GetDistanceValid()
  {
    return (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid() ? 0 : (int) Mathf.Abs(Vector3.Distance(this.m_InteractiveUnit.beObject.transform.position, Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position));
  }

  private void SetFollow(GameObject ProductionBuild)
  {
    if (!(bool) (UnityEngine.Object) ProductionBuild)
      return;
    this._followObject = ProductionBuild.SafeAddComponent<FollowObject>();
    this._followObject.enabled = true;
    this._followObject.SetCamera(Singleton<UICameraManager>.instance.MainCamera);
    this._followObject.followObject = this.m_InteractiveUnit.beObject.gameObject;
    this._followObject.offset = new Vector3(0.0f, 1.5f, 0.0f);
    this._followObject.updateLookupReference = true;
  }

  private void SetShowInfo(bool animatorEnable)
  {
    if (!((UnityEngine.Object) this._ProductionRewardUI == (UnityEngine.Object) null))
      this._ProductionRewardUI?.SetShowInfo(animatorEnable);
    if (!animatorEnable)
      return;
    if (this._frameCount == 0)
    {
      this._frameCount = 10;
      this._ProductionRewardUI?.RefreshTextCount();
    }
    --this._frameCount;
  }
}
