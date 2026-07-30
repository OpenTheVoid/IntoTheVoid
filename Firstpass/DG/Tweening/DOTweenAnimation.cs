// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenAnimation
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace DG.Tweening;

[AddComponentMenu("DOTween/DOTween Animation")]
public class DOTweenAnimation : ABSAnimationComponent
{
  public bool targetIsSelf = true;
  public GameObject targetGO;
  public bool tweenTargetIsTargetGO = true;
  public float delay;
  public float duration = 1f;
  public Ease easeType = Ease.OutQuad;
  public AnimationCurve easeCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public LoopType loopType;
  public int loops = 1;
  public string id = "";
  public bool isRelative;
  public bool isFrom;
  public bool isIndependentUpdate;
  public bool autoKill = true;
  public bool isActive = true;
  public bool isValid;
  public Component target;
  public DOTweenAnimation.AnimationType animationType;
  public DOTweenAnimation.TargetType targetType;
  public DOTweenAnimation.TargetType forcedTargetType;
  public bool autoPlay = true;
  public bool useTargetAsV3;
  public float endValueFloat;
  public Vector3 endValueV3;
  public Vector2 endValueV2;
  public Color endValueColor = new Color(1f, 1f, 1f, 1f);
  public string endValueString = "";
  public Rect endValueRect = new Rect(0.0f, 0.0f, 0.0f, 0.0f);
  public Transform endValueTransform;
  public bool optionalBool0;
  public float optionalFloat0;
  public int optionalInt0;
  public RotateMode optionalRotationMode;
  public ScrambleMode optionalScrambleMode;
  public string optionalString;
  private bool _tweenCreated;
  private int _playCount = -1;

  public static event Action<DOTweenAnimation> OnReset;

  private static void Dispatch_OnReset(DOTweenAnimation anim)
  {
    if (DOTweenAnimation.OnReset == null)
      return;
    DOTweenAnimation.OnReset(anim);
  }

  protected virtual void Awake()
  {
    if (!this.isActive || !this.isValid || this.animationType == DOTweenAnimation.AnimationType.Move && this.useTargetAsV3)
      return;
    this.CreateTween();
    this._tweenCreated = true;
  }

  protected virtual void Start()
  {
    if (this._tweenCreated || !this.isActive || !this.isValid)
      return;
    this.CreateTween();
    this._tweenCreated = true;
  }

  private void Reset() => DOTweenAnimation.Dispatch_OnReset(this);

  private void OnDestroy()
  {
    if (this.tween != null && TweenExtensions.IsActive(this.tween))
      TweenExtensions.Kill(this.tween);
    this.tween = (Tween) null;
  }

  public void CreateTween()
  {
    GameObject tweenGo = this.GetTweenGO();
    if ((UnityEngine.Object) this.target == (UnityEngine.Object) null || (UnityEngine.Object) tweenGo == (UnityEngine.Object) null)
    {
      if (this.targetIsSelf && (UnityEngine.Object) this.target == (UnityEngine.Object) null)
        Debug.LogWarning((object) $"{((Component) this).gameObject.name} :: This DOTweenAnimation's target is NULL, because the animation was created with a DOTween Pro version older than 0.9.255. To fix this, exit Play mode then simply select this object, and it will update automatically", (UnityEngine.Object) ((Component) this).gameObject);
      else
        Debug.LogWarning((object) $"{((Component) this).gameObject.name} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", (UnityEngine.Object) ((Component) this).gameObject);
    }
    else
    {
      if (this.forcedTargetType != DOTweenAnimation.TargetType.Unset)
        this.targetType = this.forcedTargetType;
      if (this.targetType == DOTweenAnimation.TargetType.Unset)
        this.targetType = DOTweenAnimation.TypeToDOTargetType(this.target.GetType());
      switch (this.animationType)
      {
        case DOTweenAnimation.AnimationType.Move:
          if (this.useTargetAsV3)
          {
            this.isRelative = false;
            if ((UnityEngine.Object) this.endValueTransform == (UnityEngine.Object) null)
            {
              Debug.LogWarning((object) $"{((Component) this).gameObject.name} :: This tween's TO target is NULL, a Vector3 of (0,0,0) will be used instead", (UnityEngine.Object) ((Component) this).gameObject);
              this.endValueV3 = Vector3.zero;
            }
            else if (this.targetType == DOTweenAnimation.TargetType.RectTransform)
            {
              RectTransform endValueTransform = this.endValueTransform as RectTransform;
              if ((UnityEngine.Object) endValueTransform == (UnityEngine.Object) null)
              {
                Debug.LogWarning((object) $"{((Component) this).gameObject.name} :: This tween's TO target should be a RectTransform, a Vector3 of (0,0,0) will be used instead", (UnityEngine.Object) ((Component) this).gameObject);
                this.endValueV3 = Vector3.zero;
              }
              else
              {
                RectTransform target = this.target as RectTransform;
                if ((UnityEngine.Object) target == (UnityEngine.Object) null)
                  Debug.LogWarning((object) $"{((Component) this).gameObject.name} :: This tween's target and TO target are not of the same type. Please reassign the values", (UnityEngine.Object) ((Component) this).gameObject);
                else
                  this.endValueV3 = (Vector3) DOTweenModuleUI.Utils.SwitchToRectTransform(endValueTransform, target);
              }
            }
            else
              this.endValueV3 = this.endValueTransform.position;
          }
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.RectTransform:
              this.tween = (Tween) ((RectTransform) this.target).DOAnchorPos3D(this.endValueV3, this.duration, this.optionalBool0);
              break;
            case DOTweenAnimation.TargetType.Rigidbody:
              this.tween = (Tween) ((Rigidbody) this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
              break;
            case DOTweenAnimation.TargetType.Rigidbody2D:
              this.tween = (Tween) ((Rigidbody2D) this.target).DOMove((Vector2) this.endValueV3, this.duration, this.optionalBool0);
              break;
            case DOTweenAnimation.TargetType.Transform:
              this.tween = (Tween) ShortcutExtensions.DOMove((Transform) this.target, this.endValueV3, this.duration, this.optionalBool0);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.LocalMove:
          this.tween = (Tween) ShortcutExtensions.DOLocalMove(tweenGo.transform, this.endValueV3, this.duration, this.optionalBool0);
          break;
        case DOTweenAnimation.AnimationType.Rotate:
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.Rigidbody:
              this.tween = (Tween) ((Rigidbody) this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
              break;
            case DOTweenAnimation.TargetType.Rigidbody2D:
              this.tween = (Tween) ((Rigidbody2D) this.target).DORotate(this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.Transform:
              this.tween = (Tween) ShortcutExtensions.DORotate((Transform) this.target, this.endValueV3, this.duration, this.optionalRotationMode);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.LocalRotate:
          this.tween = (Tween) ShortcutExtensions.DOLocalRotate(tweenGo.transform, this.endValueV3, this.duration, this.optionalRotationMode);
          break;
        case DOTweenAnimation.AnimationType.Scale:
          int targetType = (int) this.targetType;
          this.tween = (Tween) ShortcutExtensions.DOScale(tweenGo.transform, this.optionalBool0 ? new Vector3(this.endValueFloat, this.endValueFloat, this.endValueFloat) : this.endValueV3, this.duration);
          break;
        case DOTweenAnimation.AnimationType.Color:
          this.isRelative = false;
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.Image:
              this.tween = (Tween) ((Graphic) this.target).DOColor(this.endValueColor, this.duration);
              break;
            case DOTweenAnimation.TargetType.Light:
              this.tween = (Tween) ShortcutExtensions.DOColor((Light) this.target, this.endValueColor, this.duration);
              break;
            case DOTweenAnimation.TargetType.Renderer:
              this.tween = (Tween) ShortcutExtensions.DOColor(((Renderer) this.target).material, this.endValueColor, this.duration);
              break;
            case DOTweenAnimation.TargetType.SpriteRenderer:
              this.tween = (Tween) ((SpriteRenderer) this.target).DOColor(this.endValueColor, this.duration);
              break;
            case DOTweenAnimation.TargetType.Text:
              this.tween = (Tween) DOTweenModuleUI.DOColor((Text) this.target, this.endValueColor, this.duration);
              break;
            case DOTweenAnimation.TargetType.TextMeshPro:
              this.tween = (Tween) ShortcutExtensionsTMPText.DOColor((TMP_Text) this.target, this.endValueColor, this.duration);
              break;
            case DOTweenAnimation.TargetType.TextMeshProUGUI:
              this.tween = (Tween) ShortcutExtensionsTMPText.DOColor((TMP_Text) this.target, this.endValueColor, this.duration);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.Fade:
          this.isRelative = false;
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.CanvasGroup:
              this.tween = (Tween) ((CanvasGroup) this.target).DOFade(this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.Image:
              this.tween = (Tween) ((Graphic) this.target).DOFade(this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.Light:
              this.tween = (Tween) ShortcutExtensions.DOIntensity((Light) this.target, this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.Renderer:
              this.tween = (Tween) ShortcutExtensions.DOFade(((Renderer) this.target).material, this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.SpriteRenderer:
              this.tween = (Tween) ((SpriteRenderer) this.target).DOFade(this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.Text:
              this.tween = (Tween) DOTweenModuleUI.DOFade((Text) this.target, this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.Transform:
              this.tween = this.SetTransformFade();
              break;
            case DOTweenAnimation.TargetType.TextMeshPro:
              this.tween = (Tween) ShortcutExtensionsTMPText.DOFade((TMP_Text) this.target, this.endValueFloat, this.duration);
              break;
            case DOTweenAnimation.TargetType.TextMeshProUGUI:
              this.tween = (Tween) ShortcutExtensionsTMPText.DOFade((TMP_Text) this.target, this.endValueFloat, this.duration);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.Text:
          if (this.targetType == DOTweenAnimation.TargetType.Text)
            this.tween = (Tween) ((Text) this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.TextMeshPro:
              this.tween = (Tween) ((TMP_Text) this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
              break;
            case DOTweenAnimation.TargetType.TextMeshProUGUI:
              this.tween = (Tween) ((TMP_Text) this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.PunchPosition:
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.RectTransform:
              this.tween = (Tween) ((RectTransform) this.target).DOPunchAnchorPos((Vector2) this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
              break;
            case DOTweenAnimation.TargetType.Transform:
              this.tween = (Tween) ShortcutExtensions.DOPunchPosition((Transform) this.target, this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.PunchRotation:
          this.tween = (Tween) ShortcutExtensions.DOPunchRotation(tweenGo.transform, this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
          break;
        case DOTweenAnimation.AnimationType.PunchScale:
          this.tween = (Tween) ShortcutExtensions.DOPunchScale(tweenGo.transform, this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
          break;
        case DOTweenAnimation.AnimationType.ShakePosition:
          switch (this.targetType)
          {
            case DOTweenAnimation.TargetType.RectTransform:
              this.tween = (Tween) ((RectTransform) this.target).DOShakeAnchorPos(this.duration, (Vector2) this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
              break;
            case DOTweenAnimation.TargetType.Transform:
              this.tween = (Tween) ShortcutExtensions.DOShakePosition((Transform) this.target, this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
              break;
          }
          break;
        case DOTweenAnimation.AnimationType.ShakeRotation:
          this.tween = (Tween) ShortcutExtensions.DOShakeRotation(tweenGo.transform, this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0);
          break;
        case DOTweenAnimation.AnimationType.ShakeScale:
          this.tween = (Tween) ShortcutExtensions.DOShakeScale(tweenGo.transform, this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0);
          break;
        case DOTweenAnimation.AnimationType.CameraAspect:
          this.tween = (Tween) ShortcutExtensions.DOAspect((Camera) this.target, this.endValueFloat, this.duration);
          break;
        case DOTweenAnimation.AnimationType.CameraBackgroundColor:
          this.tween = (Tween) ShortcutExtensions.DOColor((Camera) this.target, this.endValueColor, this.duration);
          break;
        case DOTweenAnimation.AnimationType.CameraFieldOfView:
          this.tween = (Tween) ShortcutExtensions.DOFieldOfView((Camera) this.target, this.endValueFloat, this.duration);
          break;
        case DOTweenAnimation.AnimationType.CameraOrthoSize:
          this.tween = (Tween) ShortcutExtensions.DOOrthoSize((Camera) this.target, this.endValueFloat, this.duration);
          break;
        case DOTweenAnimation.AnimationType.CameraPixelRect:
          this.tween = (Tween) ShortcutExtensions.DOPixelRect((Camera) this.target, this.endValueRect, this.duration);
          break;
        case DOTweenAnimation.AnimationType.CameraRect:
          this.tween = (Tween) ShortcutExtensions.DORect((Camera) this.target, this.endValueRect, this.duration);
          break;
        case DOTweenAnimation.AnimationType.UIWidthHeight:
          this.tween = (Tween) ((RectTransform) this.target).DOSizeDelta(this.optionalBool0 ? new Vector2(this.endValueFloat, this.endValueFloat) : this.endValueV2, this.duration);
          break;
      }
      if (this.tween == null)
        return;
      if (this.isFrom)
        TweenSettingsExtensions.From<Tweener>((Tweener) this.tween, this.isRelative);
      else
        TweenSettingsExtensions.SetRelative<Tween>(this.tween, this.isRelative);
      TweenSettingsExtensions.OnKill<Tween>(TweenSettingsExtensions.SetAutoKill<Tween>(TweenSettingsExtensions.SetLoops<Tween>(TweenSettingsExtensions.SetDelay<Tween>(TweenSettingsExtensions.SetTarget<Tween>(this.tween, this.targetIsSelf || !this.tweenTargetIsTargetGO ? (object) ((Component) this).gameObject : (object) this.targetGO), this.delay), this.loops, this.loopType), this.autoKill), (TweenCallback) (() => this.tween = (Tween) null));
      if (this.isSpeedBased)
        TweenSettingsExtensions.SetSpeedBased<Tween>(this.tween);
      if (this.easeType == Ease.INTERNAL_Custom)
        TweenSettingsExtensions.SetEase<Tween>(this.tween, this.easeCurve);
      else
        TweenSettingsExtensions.SetEase<Tween>(this.tween, this.easeType);
      if (!string.IsNullOrEmpty(this.id))
        TweenSettingsExtensions.SetId<Tween>(this.tween, this.id);
      TweenSettingsExtensions.SetUpdate<Tween>(this.tween, this.isIndependentUpdate);
      if (this.hasOnStart)
      {
        if (this.onStart != null)
          TweenSettingsExtensions.OnStart<Tween>(this.tween, new TweenCallback(this.onStart.Invoke));
      }
      else
        this.onStart = (UnityEvent) null;
      if (this.hasOnPlay)
      {
        if (this.onPlay != null)
          TweenSettingsExtensions.OnPlay<Tween>(this.tween, new TweenCallback(this.onPlay.Invoke));
      }
      else
        this.onPlay = (UnityEvent) null;
      if (this.hasOnUpdate)
      {
        if (this.onUpdate != null)
          TweenSettingsExtensions.OnUpdate<Tween>(this.tween, new TweenCallback(this.onUpdate.Invoke));
      }
      else
        this.onUpdate = (UnityEvent) null;
      if (this.hasOnStepComplete)
      {
        if (this.onStepComplete != null)
          TweenSettingsExtensions.OnStepComplete<Tween>(this.tween, new TweenCallback(this.onStepComplete.Invoke));
      }
      else
        this.onStepComplete = (UnityEvent) null;
      if (this.hasOnComplete)
      {
        if (this.onComplete != null)
          TweenSettingsExtensions.OnComplete<Tween>(this.tween, new TweenCallback(this.onComplete.Invoke));
      }
      else
        this.onComplete = (UnityEvent) null;
      if (this.hasOnRewind)
      {
        if (this.onRewind != null)
          TweenSettingsExtensions.OnRewind<Tween>(this.tween, new TweenCallback(this.onRewind.Invoke));
      }
      else
        this.onRewind = (UnityEvent) null;
      if (this.autoPlay)
        TweenExtensions.Play<Tween>(this.tween);
      else
        TweenExtensions.Pause<Tween>(this.tween);
      if (!this.hasOnTweenCreated || this.onTweenCreated == null)
        return;
      this.onTweenCreated.Invoke();
    }
  }

  public override void DOPlay() => DOTween.Play((object) ((Component) this).gameObject);

  public override void DOPlayBackwards()
  {
    DOTween.PlayBackwards((object) ((Component) this).gameObject);
  }

  public override void DOPlayForward()
  {
    DOTween.PlayForward((object) ((Component) this).gameObject);
  }

  public override void DOPause() => DOTween.Pause((object) ((Component) this).gameObject);

  public override void DOTogglePause()
  {
    DOTween.TogglePause((object) ((Component) this).gameObject);
  }

  public override void DORewind()
  {
    this._playCount = -1;
    DOTweenAnimation[] components = ((Component) this).gameObject.GetComponents<DOTweenAnimation>();
    for (int index = components.Length - 1; index > -1; --index)
    {
      Tween tween = components[index].tween;
      if (tween != null && TweenExtensions.IsInitialized(tween))
        TweenExtensions.Rewind(components[index].tween);
    }
  }

  public override void DORestart() => DORestart(false);

  public override void DORestart(bool fromHere)
  {
    this._playCount = -1;
    if (this.tween == null)
    {
      if (Debugger.logPriority <= 1)
        return;
      Debugger.LogNullTween(this.tween);
    }
    else
    {
      if (fromHere && this.isRelative)
        this.ReEvaluateRelativeTween();
      DOTween.Restart((object) ((Component) this).gameObject);
    }
  }

  public override void DOComplete() => DOTween.Complete((object) ((Component) this).gameObject);

  public override void DOKill()
  {
    DOTween.Kill((object) ((Component) this).gameObject);
    this.tween = (Tween) null;
  }

  public bool GetTweenExist() => this.tween != null;

  public void DOPlayById(string id)
  {
    DOTween.Play((object) ((Component) this).gameObject, (object) id);
  }

  public void DOPlayAllById(string id) => DOTween.Play((object) id);

  public void DOPauseAllById(string id) => DOTween.Pause((object) id);

  public void DOPlayBackwardsById(string id)
  {
    DOTween.PlayBackwards((object) ((Component) this).gameObject, (object) id);
  }

  public void DOPlayBackwardsAllById(string id) => DOTween.PlayBackwards((object) id);

  public void DOPlayForwardById(string id)
  {
    DOTween.PlayForward((object) ((Component) this).gameObject, (object) id);
  }

  public void DOPlayForwardAllById(string id) => DOTween.PlayForward((object) id);

  public void DOPlayNext()
  {
    DOTweenAnimation[] components = ((Component) this).GetComponents<DOTweenAnimation>();
    while (this._playCount < components.Length - 1)
    {
      ++this._playCount;
      DOTweenAnimation doTweenAnimation = components[this._playCount];
      if ((UnityEngine.Object) doTweenAnimation != (UnityEngine.Object) null && doTweenAnimation.tween != null && !TweenExtensions.IsPlaying(doTweenAnimation.tween) && !TweenExtensions.IsComplete(doTweenAnimation.tween))
      {
        TweenExtensions.Play<Tween>(doTweenAnimation.tween);
        break;
      }
    }
  }

  public void DORewindAndPlayNext()
  {
    this._playCount = -1;
    DOTween.Rewind((object) ((Component) this).gameObject);
    this.DOPlayNext();
  }

  public void DORewindAllById(string id)
  {
    this._playCount = -1;
    DOTween.Rewind((object) id);
  }

  public void DORestartById(string id)
  {
    this._playCount = -1;
    DOTween.Restart((object) ((Component) this).gameObject, (object) id);
  }

  public void DORestartAllById(string id)
  {
    this._playCount = -1;
    DOTween.Restart((object) id);
  }

  public List<Tween> GetTweens()
  {
    List<Tween> tweens = new List<Tween>();
    foreach (DOTweenAnimation component in ((Component) this).GetComponents<DOTweenAnimation>())
      tweens.Add(component.tween);
    return tweens;
  }

  public static DOTweenAnimation.TargetType TypeToDOTargetType(System.Type t)
  {
    string str = t.ToString();
    int num = str.LastIndexOf(".");
    if (num != -1)
      str = str.Substring(num + 1);
    if (str.IndexOf("Renderer") != -1 && str != "SpriteRenderer")
      str = "Renderer";
    if (str == "RawImage")
      str = "Image";
    return (DOTweenAnimation.TargetType) Enum.Parse(typeof (DOTweenAnimation.TargetType), str);
  }

  public Tween CreateEditorPreview()
  {
    if (Application.isPlaying)
      return (Tween) null;
    this.CreateTween();
    return this.tween;
  }

  protected virtual Tween SetTransformFade() => (Tween) null;

  private GameObject GetTweenGO()
  {
    return !this.targetIsSelf ? this.targetGO : ((Component) this).gameObject;
  }

  private void ReEvaluateRelativeTween()
  {
    GameObject tweenGo = this.GetTweenGO();
    if ((UnityEngine.Object) tweenGo == (UnityEngine.Object) null)
      Debug.LogWarning((object) $"{((Component) this).gameObject.name} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", (UnityEngine.Object) ((Component) this).gameObject);
    else if (this.animationType == DOTweenAnimation.AnimationType.Move)
    {
      ((Tweener) this.tween).ChangeEndValue((object) (tweenGo.transform.position + this.endValueV3), true);
    }
    else
    {
      if (this.animationType != DOTweenAnimation.AnimationType.LocalMove)
        return;
      ((Tweener) this.tween).ChangeEndValue((object) (tweenGo.transform.localPosition + this.endValueV3), true);
    }
  }

  public enum AnimationType
  {
    None,
    Move,
    LocalMove,
    Rotate,
    LocalRotate,
    Scale,
    Color,
    Fade,
    Text,
    PunchPosition,
    PunchRotation,
    PunchScale,
    ShakePosition,
    ShakeRotation,
    ShakeScale,
    CameraAspect,
    CameraBackgroundColor,
    CameraFieldOfView,
    CameraOrthoSize,
    CameraPixelRect,
    CameraRect,
    UIWidthHeight,
  }

  public enum TargetType
  {
    Unset,
    Camera,
    CanvasGroup,
    Image,
    Light,
    RectTransform,
    Renderer,
    SpriteRenderer,
    Rigidbody,
    Rigidbody2D,
    Text,
    Transform,
    tk2dBaseSprite,
    tk2dTextMesh,
    TextMeshPro,
    TextMeshProUGUI,
  }
}
