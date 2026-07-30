// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventTownPlayerUnitHUD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventTownPlayerUnitHUD : IGameEvent, IComponentGameEvent
{
  private readonly float _maxAlphaCount = GameConfigUtilities.CityPlayerNameDistanceFade[1];
  private readonly float _minAlphaCount = GameConfigUtilities.CityPlayerNameDistanceFade[0];
  private CharacterUnit m_PlayerUnit;
  private CharacterObject m_beObject;
  private EntityUnit m_LinkEntity;
  private EntityObject m_LinkEntityObj;
  private CommonEntityData commonData;
  private FollowObject _followObject;
  private TownPlayerUnitUGUI _townHudUI;
  private PlayerExpressionUGUI _playerExpression;
  private PlayerTitleUGUI _playerTitle;
  private bool _isPlayerUnit;
  private static readonly string uiPath = "UI/Prefab/Dialogue/PlayerName_Online_City";
  private CoroutineHandle _handle;
  private bool _isInit;
  private static Transform _interactiveUICanvas;
  private bool _animatorValid = true;
  private Transform headPoint;

  public override string GameEventTag => nameof (GameEventTownPlayerUnitHUD);

  private static Transform interactiveUICanvas
  {
    get
    {
      if ((bool) (UnityEngine.Object) GameEventTownPlayerUnitHUD._interactiveUICanvas)
        return GameEventTownPlayerUnitHUD._interactiveUICanvas;
      GameEventTownPlayerUnitHUD._interactiveUICanvas = Singleton<SkillUIManager>.GetInstance().GetPlayerCanvas();
      return GameEventTownPlayerUnitHUD._interactiveUICanvas;
    }
  }

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.m_PlayerUnit = baseUnit as CharacterUnit;
    if (this.m_PlayerUnit == null)
      return;
    this.m_beObject = this.m_PlayerUnit.beObject;
    if ((UnityEngine.Object) this.m_beObject == (UnityEngine.Object) null)
      return;
    this._isPlayerUnit = baseUnit is PlayerUnit;
    this.commonData = EntityExtension.ShowCommonEntity(GameEventTownPlayerUnitHUD.uiPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(GameEventTownPlayerUnitHUD.interactiveUICanvas);
      entity.CustomActive(true);
      this.SetFollow(entity.gameObject);
      this._townHudUI = entity.gameObject.SafeAddComponent<TownPlayerUnitUGUI>();
      this._townHudUI.Init(this.m_PlayerUnit);
      entity.transform.localScale = Vector3.one;
      this._playerExpression = new PlayerExpressionUGUI(entity.transform, this.m_PlayerUnit, this.m_beObject, new Action(this.SetHeightInfo));
      this._playerTitle = new PlayerTitleUGUI(entity.transform, this.m_PlayerUnit, this.m_beObject, true);
    }));
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateTownHudValid), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    this._playerExpression?.OnDestroy();
    this._playerExpression = (PlayerExpressionUGUI) null;
    this._playerTitle?.OnDestroy();
    this._playerTitle = (PlayerTitleUGUI) null;
    this.m_PlayerUnit = (CharacterUnit) null;
    this.m_LinkEntity = (EntityUnit) null;
    this.m_LinkEntityObj = (EntityObject) null;
    if (this._handle != new CoroutineHandle())
      Timing.KillCoroutines(this._handle);
    this._handle = new CoroutineHandle();
    if (this.commonData == null)
    {
      LogManager.LogError("commonData == null");
    }
    else
    {
      EntityExtension.HideEntityWithLoading(this.commonData.Id);
      this.commonData = (CommonEntityData) null;
    }
  }

  private void UpdateTownHudValid()
  {
    if (this.m_PlayerUnit == null || this.commonData == null || (UnityEngine.Object) this.commonData.BeObject == (UnityEngine.Object) null)
      return;
    if (!this._isInit)
    {
      this.SetFollow(this.commonData.BeObject.gameObject);
    }
    else
    {
      if ((bool) (UnityEngine.Object) this._townHudUI && this.m_beObject.Visible != this._townHudUI.gameObject.activeSelf)
        this._townHudUI.gameObject.CustomActive(this.m_beObject.Visible);
      this._playerExpression?.UpdateValid();
      this._playerTitle?.UpdateValid();
      if (!this._isPlayerUnit)
        return;
      int distanceValid = this.GetDistanceValid();
      float alpha = 0.0f;
      float scale = 1f;
      if ((double) distanceValid < (double) this._maxAlphaCount && this.m_beObject.Visible)
      {
        alpha = (double) distanceValid > (double) this._minAlphaCount ? (float) (((double) this._maxAlphaCount - (double) distanceValid) / ((double) this._maxAlphaCount - (double) this._minAlphaCount)) : 1f;
        float[] nameDistanceZoom = GameConfigUtilities.CityPlayerNameDistanceZoom;
        if ((double) distanceValid <= (double) nameDistanceZoom[0])
          scale = nameDistanceZoom[2];
        else if ((double) distanceValid >= (double) nameDistanceZoom[1])
        {
          scale = nameDistanceZoom[3];
        }
        else
        {
          float num = (float) (((double) nameDistanceZoom[1] - (double) distanceValid) / ((double) nameDistanceZoom[1] - (double) nameDistanceZoom[0]));
          scale = nameDistanceZoom[3] + num * (nameDistanceZoom[2] - nameDistanceZoom[3]);
        }
      }
      this.SetShowInfo(alpha, scale);
    }
  }

  private int GetDistanceValid()
  {
    return (UnityEngine.Object) this.m_PlayerUnit.beObject == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid() ? 0 : (int) Mathf.Abs(Vector3.Distance(this.m_PlayerUnit.beObject.transform.position, Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position));
  }

  private void SetFollow(GameObject townHud)
  {
    if (!(bool) (UnityEngine.Object) townHud || this.m_PlayerUnit == null || this.m_PlayerUnit.Invalid() || (UnityEngine.Object) this.m_beObject.ObjectConfig == (UnityEngine.Object) null)
      return;
    this._isInit = true;
    this._followObject = townHud.SafeAddComponent<FollowObject>();
    this._followObject.enabled = true;
    this._followObject.SetCamera(Singleton<UICameraManager>.instance.MainCamera);
    GameObject gameObject = this.m_beObject.gameObject;
    if (!this._isPlayerUnit)
    {
      this.headPoint = gameObject.transform.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head");
      if ((UnityEngine.Object) this.headPoint != (UnityEngine.Object) null)
        gameObject = this.headPoint.gameObject;
    }
    this._followObject.followObject = gameObject;
    this._followObject.offset = new Vector3(0.0f, this.GetHeight(), 0.0f);
    this._followObject.updateLookupReference = true;
  }

  private void SetHeightInfo()
  {
    this._followObject.offset = new Vector3(0.0f, this.GetHeight(), 0.0f);
  }

  private float GetHeight()
  {
    float playerNameHeight = this.m_PlayerUnit.frameSht.PlayerNameHeight;
    if (this._isPlayerUnit)
      return playerNameHeight;
    return !(bool) (UnityEngine.Object) this.headPoint ? playerNameHeight - 0.1f : 0.25f;
  }

  private void SetShowInfo(float alpha, float scale)
  {
    if ((UnityEngine.Object) this._townHudUI == (UnityEngine.Object) null)
      return;
    this._townHudUI.SetShowAlpha(alpha, scale);
  }
}
