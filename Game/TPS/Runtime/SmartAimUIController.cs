// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SmartAimUIController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SmartAimUIController
{
  private GameObject smartAim;
  private Transform smartScale;
  private RectTransform smartMark;
  private Animator smartMarkAnim;
  private RectTransform canvasRect;
  private Vector3 smartAimArea;
  private bool oldActive;
  private GameObject curSmartTarget;
  private static readonly int smartOnHash = Animator.StringToHash("SmartOn");
  private static readonly int smartHitHash = Animator.StringToHash("SmartHit");
  private BeUnit oldAimFocusUITarget;
  private BeUnit oldOutOfRangeUnit;

  private Camera mainCamera => Singleton<CameraManager>.instance.MainCamera;

  private SelfUnit Character => Singleton<CharacterManager>.GetInstance().Character;

  public Vector3 SmartAimArea => this.smartAimArea;

  public void Init()
  {
    Transform transform = Singleton<SkillUIManager>.instance.GetCanvasRoot().Find("PlayerCanvas/AimFocus/SmartAimAssist");
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return;
    this.smartAim = transform.gameObject;
    this.smartScale = transform.Find("Scale");
    this.smartMark = transform.Find("Mark")?.GetComponent<RectTransform>();
    if ((bool) (UnityEngine.Object) this.smartMark)
    {
      this.smartMarkAnim = this.smartMark.GetComponent<Animator>();
      this.canvasRect = this.smartMark.GetComponentInParent<Canvas>()?.GetComponent<RectTransform>();
    }
    if ((UnityEngine.Object) this.smartScale == (UnityEngine.Object) null)
    {
      LogManager.LogError("PlayerCanvas/AimFocus/SmartAimAssist下的总父集 Scale 丢失");
    }
    else
    {
      RectTransform component = this.smartScale.Find("AreaImage")?.GetComponent<RectTransform>();
      if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      {
        LogManager.LogError("PlayerCanvas/AimFocus/SmartAimAssist/Scale下的 智能辅助瞄准 UI的 AreaImage 丢失");
      }
      else
      {
        this.smartAimArea = (Vector3) component.rect.size;
        this.RegisterEvent();
      }
    }
  }

  public void UnInit() => this.UnregisterEvent();

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>("CharAfterRefreshIK", new Action<CharacterObject>(this.UpdateSmartAimPosition));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(this.SmartAimBeHit));
  }

  private void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>("CharAfterRefreshIK", new Action<CharacterObject>(this.UpdateSmartAimPosition));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(this.SmartAimBeHit));
  }

  private void RefreshSmartAimScale(float scale)
  {
    if ((UnityEngine.Object) this.smartScale == (UnityEngine.Object) null || this.smartScale.localScale == scale * Vector3.one)
      return;
    this.smartScale.localScale = scale * Vector3.one;
  }

  public void RefreshSmartAimActive(bool active)
  {
    if (this.oldActive == active)
      return;
    this.oldActive = active;
    this.smartAim.UICustomActive(active);
  }

  private void UpdateSmartAimPosition(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.curSmartTarget == (UnityEngine.Object) null || (UnityEngine.Object) this.smartMark == (UnityEngine.Object) null || (UnityEngine.Object) this.canvasRect == (UnityEngine.Object) null)
      return;
    Vector2 screenPoint = (Vector2) this.mainCamera.WorldToScreenPoint(this.curSmartTarget.transform.position);
    screenPoint.x *= this.canvasRect.rect.width / (float) this.mainCamera.pixelWidth;
    screenPoint.y *= this.canvasRect.rect.height / (float) this.mainCamera.pixelHeight;
    this.smartMark.anchoredPosition = screenPoint - this.canvasRect.sizeDelta / 2f;
  }

  public void Update(
    BeUnit aimUnit,
    GameObject smartAimTarget,
    BeUnit outOfRangeUnit,
    float aaRange)
  {
    this.FindTargetForAimFocusUI(aimUnit, smartAimTarget, outOfRangeUnit);
    if ((bool) (UnityEngine.Object) this.smartMark)
      this.smartMark.gameObject.UICustomActive((UnityEngine.Object) smartAimTarget != (UnityEngine.Object) null);
    this.RefreshSmartAimScale(aaRange);
  }

  private void FindTargetForAimFocusUI(
    BeUnit aimUnit,
    GameObject smartAimTarget,
    BeUnit outOfRangeUnit)
  {
    BeUnit beUnit1 = aimUnit;
    if ((UnityEngine.Object) smartAimTarget != (UnityEngine.Object) null)
    {
      BeUnit beUnit2 = smartAimTarget.TryGetBeUnit();
      if (beUnit2 != null)
        beUnit1 = beUnit2;
    }
    if ((this.oldAimFocusUITarget != beUnit1 ? 1 : (this.oldOutOfRangeUnit != outOfRangeUnit ? 1 : 0)) == 0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, BeUnit>("UIOnAimFocus", beUnit1, outOfRangeUnit);
    this.oldAimFocusUITarget = beUnit1;
    this.oldOutOfRangeUnit = outOfRangeUnit;
  }

  public void UpdateSmartTarget(GameObject target)
  {
    if ((UnityEngine.Object) this.curSmartTarget == (UnityEngine.Object) target)
      return;
    this.curSmartTarget = target;
    this.SmartMarkAnimation();
  }

  private void SmartMarkAnimation()
  {
    if (!(bool) (UnityEngine.Object) this.smartMarkAnim)
      return;
    this.smartMarkAnim.CrossFade(SmartAimUIController.smartOnHash, 0.0f, -1, 0.0f);
  }

  private void SmartAimBeHit(DamageProcessInfo damageProcessInfo)
  {
    if ((UnityEngine.Object) this.smartMarkAnim == (UnityEngine.Object) null || damageProcessInfo == null)
      return;
    BeUnit attacker = damageProcessInfo.Attacker;
    BeUnit receiver = damageProcessInfo.Receiver;
    if (attacker == null || receiver == null || attacker != this.Character || receiver != this.curSmartTarget.TryGetBeUnit())
      return;
    this.smartMarkAnim.CrossFade(SmartAimUIController.smartHitHash, 0.0f, -1, 0.0f);
  }
}
