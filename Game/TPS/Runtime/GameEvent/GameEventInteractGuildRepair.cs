// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractGuildRepair
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Game;
using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractGuildRepair : IGameEvent, IComponentGameEvent
{
  private InteractiveUnit m_InteractiveUnit;
  private EntityUnit m_LinkEntity;
  private EntityObject m_LinkEntityObj;
  private CommonEntityData commonData;
  private FollowObject _followObject;
  private InteractiveGuildRepairUI _GuildBuildUI;
  private int _guildRepairId;
  private GuildRepairType _type;
  private static readonly string uiPath = "UI/Prefab/Guild/GuildRepair";
  private CoroutineHandle _handle;
  private readonly int checkLayMask = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Neutral;
  private int _frameCount;
  private GuildSceneManager _ins;
  private static Canvas _interactiveUICanvas;
  private bool _animatorValid = true;

  public override string GameEventTag => nameof (GameEventInteractGuildRepair);

  private static Canvas interactiveUICanvas
  {
    get
    {
      if ((bool) (UnityEngine.Object) GameEventInteractGuildRepair._interactiveUICanvas)
        return GameEventInteractGuildRepair._interactiveUICanvas;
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
      GameEventInteractGuildRepair._interactiveUICanvas = canvas1;
      return GameEventInteractGuildRepair._interactiveUICanvas;
    }
  }

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.m_InteractiveUnit = baseUnit as InteractiveUnit;
    if (this.m_InteractiveUnit == null || (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null)
      return;
    this._guildRepairId = this.m_InteractiveUnit.InteractionLevelSht.LinkGuildRoom;
    this._ins = Singleton<GuildSceneManager>.instance;
    this._type = this._ins.GetGuildRepairType(this._guildRepairId);
    if (this._type == GuildRepairType.FullLevel)
      return;
    this.commonData = EntityExtension.ShowCommonEntity(GameEventInteractGuildRepair.uiPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(GameEventInteractGuildRepair.interactiveUICanvas.transform);
      entity.CustomActive(true);
      this.SetFollow(entity.gameObject);
      this._GuildBuildUI = entity.gameObject.SafeAddComponent<InteractiveGuildRepairUI>();
      this._GuildBuildUI.Init(this.m_InteractiveUnit, this._guildRepairId, this._type);
      entity.transform.localScale = Vector3.one;
    }));
    this._frameCount = 10;
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateGuildBuildValid), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    this.m_InteractiveUnit = (InteractiveUnit) null;
    if (this.commonData == null)
    {
      if (this._type == GuildRepairType.FullLevel)
        return;
      LogManager.LogError("commonData == null");
    }
    else
    {
      EntityExtension.HideEntityWithLoading(this.commonData.Id);
      this.commonData = (CommonEntityData) null;
      this.m_LinkEntity = (EntityUnit) null;
      this.m_LinkEntityObj = (EntityObject) null;
      Timing.KillCoroutines(this._handle);
    }
  }

  private void UpdateGuildBuildValid()
  {
    this.SetShowInfo(this.GetDistanceValid() < 6);
    if (this._frameCount == 0)
    {
      this._frameCount = 10;
      this.RefreshTypeInfo();
    }
    --this._frameCount;
  }

  private int GetDistanceValid()
  {
    return (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid() ? 0 : (int) Mathf.Abs(Vector3.Distance(this.m_InteractiveUnit.beObject.transform.position, Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position));
  }

  private void SetFollow(GameObject GuildBuild)
  {
    if (!(bool) (UnityEngine.Object) GuildBuild)
      return;
    this._followObject = GuildBuild.SafeAddComponent<FollowObject>();
    this._followObject.enabled = true;
    this._followObject.SetCamera(Singleton<UICameraManager>.instance.MainCamera);
    this._followObject.followObject = this.m_InteractiveUnit.beObject.gameObject;
    this._followObject.offset = new Vector3(0.0f, this.m_InteractiveUnit.InteractionSht.QuestBubbleHeight, 0.0f);
    this._followObject.updateLookupReference = true;
  }

  private void SetShowInfo(bool animatorEnable)
  {
    if ((UnityEngine.Object) this._GuildBuildUI == (UnityEngine.Object) null)
      return;
    this._GuildBuildUI.SetShowInfo(animatorEnable);
  }

  private void RefreshTypeInfo()
  {
    GuildRepairType guildRepairType = Singleton<GuildSceneManager>.instance.GetGuildRepairType(this._guildRepairId);
    if (this._type != guildRepairType)
    {
      if ((guildRepairType == GuildRepairType.FullLevel || guildRepairType == GuildRepairType.NotUpgraded) && !this._ins.HasRepairInfo(this._guildRepairId))
        this._ins.SetInteractionState();
      this._type = guildRepairType;
      this._GuildBuildUI?.ChangeStareType(this._type);
    }
    if (this._type == GuildRepairType.FullLevel)
      return;
    this._GuildBuildUI?.ChangeInfo(guildRepairType);
  }
}
