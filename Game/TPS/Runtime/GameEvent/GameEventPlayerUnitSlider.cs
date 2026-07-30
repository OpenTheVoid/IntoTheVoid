// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventPlayerUnitSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.UltimateCharacterController.Game;
using System;
using TMPro;
using TPS.Lua;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventPlayerUnitSlider : IGameEvent
{
  private CharacterUnit m_PlayerUnit;
  private CharacterObject m_beObject;
  private CommonEntityData _commonData;
  private FollowObject _followObject;
  private Transform canvas2D;
  private float[] scaleConfig;
  private CanvasGroup canvasGroup;
  private GameObject _gameObject;
  private PlayerExpressionUGUI _playerExpression;
  private PlayerTitleUGUI _playerTitle;
  private bool _isPlayerUnit;
  private float _lastScale;
  private float originalScale;
  private TMP_Text id;
  private Image bg;
  private readonly LayerMask checkLayer = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Neutral);
  private readonly LayerMask blockLayer = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform);
  private Transform headPoint;

  public override bool AllowMultiple => false;

  public override string GameEventTag => "GameEventPlayerUnitSliderHUD";

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.m_PlayerUnit = baseUnit as CharacterUnit;
    if (this.m_PlayerUnit == null)
      return;
    this.m_beObject = this.m_PlayerUnit.beObject;
    this._isPlayerUnit = baseUnit is PlayerUnit;
    this.canvas2D = Singleton<SkillUIManager>.GetInstance().GetPlayerCanvas();
    this.scaleConfig = GameConfigUtilities.PlayerNameDistanceZoom2D;
    this.LoadBar();
    this.RegisterEvent();
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.OnUpdate);
  }

  public override void UnInit()
  {
    this.UnRegisterEvent();
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.OnUpdate);
    this._playerExpression?.OnDestroy();
    this._playerExpression = (PlayerExpressionUGUI) null;
    this._playerTitle?.OnDestroy();
    this._playerTitle = (PlayerTitleUGUI) null;
    this.DestroyHpBar();
    this.m_PlayerUnit = (CharacterUnit) null;
    if (!(bool) (UnityEngine.Object) this.bg)
      return;
    this.bg.ReleaseImgSprite();
  }

  private void RegisterEvent()
  {
    GlobalEvent.AddEvent("TeamInfoChangeEvent", new EventHandle(this.OnTeamChangeNodeEvent));
  }

  private void UnRegisterEvent()
  {
    GlobalEvent.RemoveEvent("TeamInfoChangeEvent", new EventHandle(this.OnTeamChangeNodeEvent));
  }

  private void OnUpdate(float deltaTime)
  {
    CommonEntityObject beObject = this._commonData?.BeObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.canvasGroup == (UnityEngine.Object) null)
      return;
    if (this.m_beObject.Visible != this._gameObject.activeSelf)
      this._gameObject.CustomActive(this.m_beObject.Visible);
    this._playerExpression?.UpdateValid();
    this._playerTitle?.UpdateValid();
    if (!this._isPlayerUnit || !(beObject.Visible = this.InVision()))
      return;
    this.UpdateScale();
    if (!(bool) (UnityEngine.Object) this.canvasGroup)
      return;
    this.canvasGroup.alpha = this.UpdateOverLay() ? 0.4f : 1f;
  }

  private int GetResUI() => 61279106;

  private float GetBarHeight()
  {
    float playerNameHeight = this.m_PlayerUnit.frameSht.PlayerNameHeight;
    if (this._isPlayerUnit)
      return playerNameHeight;
    return !(bool) (UnityEngine.Object) this.headPoint ? playerNameHeight - 0.1f : 0.25f;
  }

  private void LoadBar()
  {
    this._commonData = EntityExtension.ShowCommonEntity(this.GetResUI(), (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.canvas2D);
      entity.Visible = true;
      this.SetFollow(entity.gameObject);
      this.originalScale = 1f;
      this._lastScale = 0.0f;
      this.UpdateScale();
      this.LoadBarFinished(entity.transform);
      this._playerExpression = new PlayerExpressionUGUI(entity.transform, this.m_PlayerUnit, this.m_PlayerUnit.beObject);
      this._playerTitle = new PlayerTitleUGUI(entity.transform, this.m_PlayerUnit, this.m_PlayerUnit.beObject, false);
    }));
  }

  private void LoadBarFinished(Transform bar)
  {
    Transform transform = bar.Find("Root");
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return;
    this._gameObject = bar.gameObject;
    this.canvasGroup = transform.gameObject.SafeAddComponent<CanvasGroup>();
    this.canvasGroup.alpha = 0.0f;
    if (!this._isPlayerUnit)
      return;
    TMP_Text component = transform.Find("Name/InteractiveObjectName")?.GetComponent<TMP_Text>();
    if ((bool) (UnityEngine.Object) component)
    {
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_PlayerUnit);
      if (itemDataByCharacter != null)
      {
        string friendNote = GameEntry.Lua.GetFriendNote(itemDataByCharacter.NetworkedId);
        component.text = friendNote == null ? (itemDataByCharacter.PlayerName.StringIsNull() ? "玩家名字不存在" : itemDataByCharacter.PlayerName) : friendNote;
      }
    }
    int teamMemberIndex = GameEntry.Lua.GetTeamMemberIndex(Singleton<RoomManagerDemo>.instance.GetPlayerIdByCharacterUnit(this.m_PlayerUnit));
    this.id = transform.Find("Icon/SequenceNumber/Number")?.GetComponent<TMP_Text>();
    if ((bool) (UnityEngine.Object) this.id)
      this.id.text = teamMemberIndex.ToString();
    this.bg = transform.Find("Icon/SequenceNumber/SequenceNumberBG")?.GetComponent<Image>();
    if (!(bool) (UnityEngine.Object) this.bg || teamMemberIndex > GameConfigUtilities.PlayerSequenceBG.Length || teamMemberIndex <= 0)
      return;
    this.bg.SetSprite(GameConfigUtilities.PlayerSequenceBG[teamMemberIndex - 1]);
  }

  private void DestroyHpBar()
  {
    if (this._commonData == null)
      return;
    EntityExtension.HideEntityWithLoading(this._commonData.Id);
    this._commonData = (CommonEntityData) null;
  }

  private void UpdateScale()
  {
    if ((UnityEngine.Object) this._commonData?.BeObject == (UnityEngine.Object) null)
      return;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (this.scaleConfig == null || this.scaleConfig.Length != 4)
      return;
    float num1 = this.scaleConfig[0];
    float num2 = this.scaleConfig[1];
    float num3 = this.scaleConfig[2];
    float num4 = this.scaleConfig[3];
    float num5 = Vector3.Distance(mainCamera.transform.position, this._commonData.BeObject.transform.position);
    float num6 = (double) num5 < (double) num2 ? ((double) num5 > (double) num1 ? (float) Math.Round((double) (num4 + (float) (((double) num2 - (double) num5) / (double) num2 * ((double) num3 - (double) num4))), 2) : num3) : num4;
    if ((double) Mathf.Abs(this._lastScale - num6) < 0.0099999997764825821)
      return;
    this._lastScale = num6 * this.originalScale;
    this._commonData.BeObject.transform.localScale = new Vector3(this._lastScale, this._lastScale, 1f);
  }

  private bool UpdateOverLay()
  {
    CharacterObject beObject = this.m_PlayerUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return false;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (UnityEngine.Object) mainCamera)
      return false;
    Vector3 position = mainCamera.transform.position;
    Vector3 direction = ((UnityEngine.Object) beObject.HurtBox != (UnityEngine.Object) null ? beObject.HurtBox.transform.position : beObject.transform.position) - position;
    float magnitude = direction.magnitude;
    RaycastHit hitInfo;
    return (double) magnitude != 0.0 && Physics.Raycast(position, direction, out hitInfo, magnitude, (int) this.checkLayer, QueryTriggerInteraction.Ignore) && (1 << hitInfo.collider.gameObject.layer & (int) this.blockLayer) > 0;
  }

  private bool InVision()
  {
    if ((UnityEngine.Object) this.m_PlayerUnit.beObject == (UnityEngine.Object) null)
      return false;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    return (bool) (UnityEngine.Object) mainCamera && Util.IsPossiblyVisible(mainCamera, this.m_PlayerUnit.beObject.transform.position, 1.3f);
  }

  private void SetFollow(GameObject bubble)
  {
    if (!(bool) (UnityEngine.Object) bubble)
      return;
    this._followObject = bubble.SafeAddComponent<FollowObject>();
    this._followObject.enabled = true;
    this._followObject.SetCamera(Singleton<UICameraManager>.instance.MainCamera);
    GameObject gameObject = this.m_PlayerUnit.beObject.gameObject;
    if (!this._isPlayerUnit)
    {
      this.headPoint = gameObject.transform.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head");
      if ((UnityEngine.Object) this.headPoint != (UnityEngine.Object) null)
        gameObject = this.headPoint.gameObject;
    }
    this._followObject.followObject = gameObject;
    this._followObject.offset = new Vector3(0.0f, this.GetBarHeight(), 0.0f);
  }

  private void OnTeamChangeNodeEvent(object[] param)
  {
    int teamMemberIndex = GameEntry.Lua.GetTeamMemberIndex(Singleton<RoomManagerDemo>.instance.GetPlayerIdByCharacterUnit(this.m_PlayerUnit));
    if ((bool) (UnityEngine.Object) this.id)
      this.id.text = teamMemberIndex.ToString();
    if (!(bool) (UnityEngine.Object) this.bg || teamMemberIndex > GameConfigUtilities.PlayerSequenceBG.Length || teamMemberIndex < 1)
      return;
    this.bg.SetSprite(GameConfigUtilities.PlayerSequenceBG[teamMemberIndex - 1]);
  }
}
