// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractBubble
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants.Dialogue;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using System;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractBubble : IGameEvent, IComponentGameEvent
{
  private InteractiveUnit m_InteractiveUnit;
  private EntityObject m_LinkEntityObj;
  private CommonEntityData _commonData;
  private FollowObject _followObject;
  private static readonly string _uiPath = "UI/Prefab/Dialogue/ChatBox";
  private bool _canInteract;
  private NpcDialogueManager.BubbleType _BubbleType;
  private bool _isOnTrigger;
  private bool isDialogue;
  private bool _animatorValid = true;
  private CoroutineHandle _handle;
  private readonly int checkLayer = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Neutral;
  private readonly int blockLayer = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform;
  private bool _isOverlay;
  private static Canvas _interactiveUICanvas;
  private bool oldBubbleShow;

  public InteractiveBubbleUI BubbleUI { get; private set; }

  public override string GameEventTag => nameof (GameEventInteractBubble);

  private bool _isDialogue
  {
    get => this.isDialogue;
    set
    {
      if (this.isDialogue == value)
        return;
      this.isDialogue = value;
      if (!((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null))
        return;
      this.BubbleUI.SetIconActive(!this.isDialogue);
    }
  }

  private bool isOverlay
  {
    get => this._isOverlay;
    set
    {
      if (this._isOverlay == value)
        return;
      this._isOverlay = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, InteractiveUnit>("WithWall", value, this.m_InteractiveUnit);
      if (!((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null))
        return;
      this.BubbleUI.SetOverlay(value);
    }
  }

  private static Canvas interactiveUICanvas
  {
    get
    {
      if ((bool) (UnityEngine.Object) GameEventInteractBubble._interactiveUICanvas)
        return GameEventInteractBubble._interactiveUICanvas;
      Canvas component = GameObject.Find("InteractiveUICanvas")?.GetComponent<Canvas>();
      if (!(bool) (UnityEngine.Object) component)
        return (Canvas) null;
      component.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
      GameEventInteractBubble._interactiveUICanvas = component;
      return GameEventInteractBubble._interactiveUICanvas;
    }
  }

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.m_InteractiveUnit = baseUnit as InteractiveUnit;
    if (this.m_InteractiveUnit == null || (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null)
      return;
    this._BubbleType = NpcDialogueManager.GetInteractiveBubbleType(this.m_InteractiveUnit.InteractionLevelSht).Item1;
    this.Register();
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.Update), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    this.UnRegister();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "ExitBubbleDialogue");
    this.m_InteractiveUnit = (InteractiveUnit) null;
    if (this._commonData != null)
    {
      EntityExtension.HideEntityWithLoading(this._commonData.Id);
      this._commonData = (CommonEntityData) null;
    }
    this.m_LinkEntityObj = (EntityObject) null;
    this._canInteract = false;
    this._isDialogue = false;
    this._followObject = (FollowObject) null;
    if ((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null)
    {
      this.BubbleUI.UnInit();
      this.BubbleUI = (InteractiveBubbleUI) null;
    }
    Timing.KillCoroutines(this._handle);
  }

  private void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) this.m_InteractiveUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    Opsive.Shared.Events.EventHandler.RegisterEvent<(NpcDialogueManager.BubbleType, int)>((object) this.m_InteractiveUnit, "InteractiveBubbleType", new Action<(NpcDialogueManager.BubbleType, int)>(this.RefreshBubbleType));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_InteractiveUnit, "EnterInteractiveBubble", new Action(this.CharacterEnterBigTrigger));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_InteractiveUnit, "ExitInteractiveBubble", new Action(this.CharacterExitBigTrigger));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.m_InteractiveUnit, "EnterBubbleDialogue", new Action<int>(this.EnterBubbleDialogue));
  }

  private void Wait(BeUnit beUnit)
  {
    EntityUnit linkEntity = this.m_InteractiveUnit.beObject.GetLinkEntity();
    if (linkEntity == null)
      return;
    this.m_LinkEntityObj = linkEntity.beObject;
    if ((UnityEngine.Object) this.m_LinkEntityObj == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnterSmallTrigger));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExitSmallTrigger));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.m_LinkEntityObj.gameObject, "OnEntityInteractEvent", new Action<int>(this.OnInteract));
  }

  private void UnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) this.m_InteractiveUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<(NpcDialogueManager.BubbleType, int)>((object) this.m_InteractiveUnit, "InteractiveBubbleType", new Action<(NpcDialogueManager.BubbleType, int)>(this.RefreshBubbleType));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_InteractiveUnit, "EnterInteractiveBubble", new Action(this.CharacterEnterBigTrigger));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_InteractiveUnit, "ExitInteractiveBubble", new Action(this.CharacterExitBigTrigger));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.m_InteractiveUnit, "EnterBubbleDialogue", new Action<int>(this.EnterBubbleDialogue));
    if (!(bool) (UnityEngine.Object) this.m_LinkEntityObj)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnterSmallTrigger));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExitSmallTrigger));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.m_LinkEntityObj.gameObject, "OnEntityInteractEvent", new Action<int>(this.OnInteract));
  }

  private void LoadBubble()
  {
    this._commonData = EntityExtension.ShowCommonEntity(GameEventInteractBubble._uiPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(GameEventInteractBubble.interactiveUICanvas.transform);
      entity.CustomActive(true);
      this.SetFollow(entity.gameObject);
      this.BubbleUI = entity.gameObject.SafeAddComponent<InteractiveBubbleUI>();
      this.BubbleUI.Init();
      entity.transform.localScale = Vector3.one;
      this.LoadBarFinished();
    }));
  }

  private void LoadBarFinished()
  {
    if (this.m_InteractiveUnit.InteractionLevelSht == null)
      return;
    if (this.m_InteractiveUnit.InteractionLevelSht.HasNormalInteractiveName)
      this.BubbleUI.SetName(this.m_InteractiveUnit.InteractionLevelSht.NormalInteractiveName);
    this.BubbleUI.SetIcon(NpcDialogueManager.GetInteractiveBubbleType(this.m_InteractiveUnit.InteractionLevelSht));
  }

  private void CharacterEnterBigTrigger()
  {
    this._isOnTrigger = true;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, InteractiveUnit>("InteractiveTriggerChange", true, this.m_InteractiveUnit);
  }

  private void CharacterExitBigTrigger()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, InteractiveUnit>("InteractiveTriggerChange", false, this.m_InteractiveUnit);
    this._isOnTrigger = false;
  }

  private void EnterBubbleDialogue(int fungusShtID)
  {
    if (this._canInteract || (UnityEngine.Object) this.BubbleUI == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "ExitBubbleDialogue");
    this._isDialogue = true;
    MonoSingleton<DialogueManager>.Instance.EnterNpcBubbleDialogue(Singleton<ExcelDataLoader>.instance.Get<FungusSht>(fungusShtID), new Action(this.EndBubbleDialogue), (object) this);
  }

  private void EndBubbleDialogue() => this._isDialogue = false;

  private void OnCharacterEnterSmallTrigger(CharacterObject characterObject)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "ExitBubbleDialogue");
    this._canInteract = true;
    if (!((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null))
      return;
    this.BubbleUI.PlayEnterAnimator();
  }

  private void OnCharacterExitSmallTrigger(CharacterObject characterObject)
  {
    this._canInteract = false;
    if (!((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null))
      return;
    this.BubbleUI.PlayExitAnimator();
  }

  private void OnInteract(int index)
  {
    if (!((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null))
      return;
    this.BubbleUI.OnInteract();
  }

  private void RefreshBubbleType((NpcDialogueManager.BubbleType, int) resTuple)
  {
    this._BubbleType = resTuple.Item1;
    if (!((UnityEngine.Object) this.BubbleUI != (UnityEngine.Object) null))
      return;
    this.BubbleUI.SetIcon(resTuple);
  }

  private void Update()
  {
    int distanceToCharacter = this.GetDistanceToCharacter();
    bool isShow = this.NeedShow((float) distanceToCharacter);
    if (this._commonData == null & isShow)
    {
      this.LoadBubble();
    }
    else
    {
      this.UpdateFollow(isShow);
      this.UpdateBubble(isShow);
      this.UpdateBubbleAnimator(this.NeedAnimatorEnable((float) distanceToCharacter));
      if (!isShow)
        return;
      this.isOverlay = this.UpdateOverLay();
    }
  }

  private bool NeedShow(float distance)
  {
    if (!this.InVision())
      return false;
    switch (this._BubbleType)
    {
      case NpcDialogueManager.BubbleType.Quest:
        return (double) distance <= 50.0;
      case NpcDialogueManager.BubbleType.Normal:
        return this._isOnTrigger || this._isDialogue;
      default:
        return this._isOnTrigger || this._isDialogue;
    }
  }

  private bool NeedAnimatorEnable(float distance)
  {
    if (this._BubbleType == NpcDialogueManager.BubbleType.Quest)
      return (double) distance < 56.0;
    return (double) distance < 6.0;
  }

  private void UpdateFollow(bool isShow)
  {
    if ((UnityEngine.Object) this._followObject == (UnityEngine.Object) null || !this._followObject.enabled != isShow)
      return;
    this._followObject.enabled = isShow;
    if (isShow)
      return;
    this._followObject.SetUIActive(false);
  }

  private void UpdateBubble(bool isShow)
  {
    if (this.oldBubbleShow == isShow || (UnityEngine.Object) this.BubbleUI == (UnityEngine.Object) null)
      return;
    this.oldBubbleShow = isShow;
    this.BubbleUI.SetOutRangeActive(!isShow);
  }

  private void UpdateBubbleAnimator(bool isAnimatorEnable)
  {
    if (this._animatorValid == isAnimatorEnable || (UnityEngine.Object) this.BubbleUI == (UnityEngine.Object) null)
      return;
    this._animatorValid = isAnimatorEnable;
    this.BubbleUI.SetAnimatorEnable(this._animatorValid);
  }

  private bool UpdateOverLay()
  {
    InteractiveObject beObject = this.m_InteractiveUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return false;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (UnityEngine.Object) mainCamera)
      return false;
    Vector3 position = mainCamera.transform.position;
    Vector3 direction = ((UnityEngine.Object) beObject.HurtBox != (UnityEngine.Object) null ? beObject.HurtBox.transform.position : beObject.transform.position) - position;
    float magnitude = direction.magnitude;
    RaycastHit hitInfo;
    return (double) magnitude != 0.0 && Physics.Raycast(position, direction, out hitInfo, magnitude, this.checkLayer, QueryTriggerInteraction.Ignore) && (1 << hitInfo.collider.gameObject.layer & this.blockLayer) != 0;
  }

  private bool InVision()
  {
    if ((UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null)
      return false;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    return (bool) (UnityEngine.Object) mainCamera && Util.IsPossiblyVisible(mainCamera, this.m_InteractiveUnit.beObject.transform.position, 1.3f);
  }

  private int GetDistanceToCharacter()
  {
    return (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid() ? 0 : (int) Mathf.Abs(Vector3.Distance(this.m_InteractiveUnit.beObject.transform.position, Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position));
  }

  private void SetFollow(GameObject bubble)
  {
    if (!(bool) (UnityEngine.Object) bubble)
      return;
    this._followObject = bubble.SafeAddComponent<FollowObject>();
    this._followObject.enabled = true;
    this._followObject.SetCamera(Singleton<UICameraManager>.instance.MainCamera);
    this._followObject.followObject = this.m_InteractiveUnit.beObject.gameObject;
    this._followObject.offset = new Vector3(0.0f, this.m_InteractiveUnit.InteractionSht.QuestBubbleHeight, 0.0f);
    this._followObject.updateLookupReference = true;
  }

  public static void SetCanvasUIActive(bool active)
  {
    if (!((UnityEngine.Object) GameEventInteractBubble.interactiveUICanvas != (UnityEngine.Object) null))
      return;
    GameEventInteractBubble.interactiveUICanvas.gameObject.UICustomActive(active);
  }

  public static void SetCanvasActive(bool b)
  {
    if (!((UnityEngine.Object) GameEventInteractBubble.interactiveUICanvas != (UnityEngine.Object) null))
      return;
    GameEventInteractBubble.interactiveUICanvas.gameObject.CustomActive(b);
  }
}
