// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.TouchControlSpriteAnimatorBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2.Internal;

[ExecuteInEditMode]
public abstract class TouchControlSpriteAnimatorBase : TouchControlAnimatorBase
{
  protected RectTransform rectTr;
  protected Image image;
  protected CanvasGroup canvasGroup;
  public Vector3 initialTransl;
  public Vector3 initialScale;
  protected Quaternion initialRotation;
  public SpriteConfig spriteNeutral;
  [NonSerialized]
  private SpriteConfig curSprite;
  [NonSerialized]
  private SpriteConfig nextSprite;
  private float spriteAnimElapsed;
  protected Vector2 animOffsetStart;
  protected Vector2 animOffsetCur;
  protected Vector2 animScaleStart;
  protected Vector2 animScaleCur;
  protected float animRotationStart;
  protected float animRotationCur;
  protected Color animColorStart;
  protected Color animColorCur;
  protected Vector2 extraOffset;
  protected Vector2 extraScale;
  protected float extraRotation;

  public TouchControlSpriteAnimatorBase(System.Type sourceType)
    : base(sourceType)
  {
    this.spriteNeutral = new SpriteConfig();
    this.spriteNeutral.color = new Color(1f, 1f, 1f, 0.33f);
  }

  protected override void OnInitComponent()
  {
    base.OnInitComponent();
    this.rectTr = this.GetComponent<RectTransform>();
    if ((UnityEngine.Object) this.image == (UnityEngine.Object) null)
    {
      this.image = this.GetComponent<Image>();
      if ((UnityEngine.Object) this.image == (UnityEngine.Object) null)
        this.image = this.gameObject.AddComponent<Image>();
    }
    if ((UnityEngine.Object) this.image != (UnityEngine.Object) null)
      this.image.raycastTarget = false;
    this.canvasGroup = this.gameObject.GetComponent<CanvasGroup>();
    Transform transform = this.transform;
    this.initialTransl = transform.localPosition;
    this.initialScale = transform.localScale;
    this.initialRotation = transform.localRotation;
    this.animOffsetCur = this.animOffsetStart = this.extraOffset = Vector2.zero;
    this.animScaleCur = this.animScaleStart = this.extraScale = Vector2.one;
    this.animRotationCur = this.animRotationStart = this.extraRotation = 0.0f;
    this.animColorStart = this.animColorCur = Color.white;
    this.BeginSpriteAnim(this.spriteNeutral, true, true);
  }

  protected override void OnDisableComponent()
  {
    if (!CFUtils.editorStopped)
    {
      this.transform.localPosition = this.initialTransl;
      this.transform.localScale = this.initialScale;
      this.transform.localRotation = this.initialRotation;
    }
    base.OnDisableComponent();
  }

  protected void BeginSpriteAnim(SpriteConfig spriteConfig, bool skipAnim, bool forceStart = false)
  {
    if (this.curSprite == spriteConfig && !spriteConfig.oneShotState && !skipAnim)
      return;
    if (this.curSprite != null && this.curSprite.oneShotState && !skipAnim && !forceStart)
    {
      this.nextSprite = spriteConfig;
    }
    else
    {
      this.curSprite = spriteConfig;
      this.spriteAnimElapsed = 0.0f;
      this.animColorStart = skipAnim ? (this.animColorCur = spriteConfig.color) : this.animColorCur;
      if (CFUtils.editorStopped)
        return;
      if (!skipAnim)
      {
        this.animOffsetStart = this.animOffsetCur;
        this.animScaleStart = this.animScaleCur;
        this.animRotationStart = this.animRotationCur;
        if (this.curSprite.resetScale)
          this.animScaleStart = Vector2.one;
        if (this.curSprite.resetOffset)
          this.animOffsetStart = Vector2.zero;
        if (!this.curSprite.resetRotation)
          return;
        this.animRotationStart = 0.0f;
      }
      else
      {
        this.animOffsetStart = this.animOffsetCur = spriteConfig.offset;
        this.animScaleStart = this.animScaleCur = Vector2.one * spriteConfig.scale;
        this.animRotationStart = this.animRotationCur = spriteConfig.rotation;
        this.ApplySpriteAnimation();
      }
    }
  }

  protected void UpdateSpriteAnimation(bool skipAnim)
  {
    this.spriteAnimElapsed += CFUtils.realDeltaTimeClamped;
    if (this.curSprite.oneShotState && (double) this.spriteAnimElapsed >= (double) this.curSprite.duration)
      this.BeginSpriteAnim(this.nextSprite != null ? this.nextSprite : this.spriteNeutral, skipAnim, true);
    this.animColorCur = Color.Lerp(this.animColorStart, this.curSprite.color, this.GetAnimLerpFactor(skipAnim ? 0.0f : this.curSprite.colorTransitionFactor * this.curSprite.baseTransitionTime));
    this.animColorCur = CFUtils.ScaleColorAlpha(this.animColorCur, this.sourceControl.GetAlpha());
    if (!CFUtils.editorStopped && !this.IsIllegallyAttachedToSource())
    {
      this.animOffsetCur = Vector2.Lerp(this.animOffsetStart, this.curSprite.offset, this.GetAnimLerpFactor(skipAnim ? 0.0f : this.curSprite.offsetTransitionFactor * this.curSprite.baseTransitionTime));
      this.animScaleCur = Vector2.Lerp(this.animScaleStart, Vector2.one * this.curSprite.scale, this.GetAnimLerpFactor(skipAnim ? 0.0f : this.curSprite.scaleTransitionFactor * this.curSprite.baseTransitionTime));
      this.animRotationCur = Mathf.LerpAngle(this.animRotationStart, this.curSprite.rotation, this.GetAnimLerpFactor(skipAnim ? 0.0f : this.curSprite.rotationTransitionFactor * this.curSprite.baseTransitionTime));
    }
    this.ApplySpriteAnimation();
  }

  public void ResetInitialPos() => this.initialTransl = this.transform.localPosition;

  public void ApplySpriteAnimation()
  {
    if ((double) this.animColorCur.a > 9.9999997473787516E-06 != this.image.enabled)
      this.image.enabled = !this.image.enabled;
    Color animColorCur = this.animColorCur;
    if ((UnityEngine.Object) this.canvasGroup != (UnityEngine.Object) null)
    {
      this.canvasGroup.alpha = this.animColorCur.a;
      animColorCur.a = 1f;
    }
    this.image.color = animColorCur;
    this.image.sprite = (UnityEngine.Object) this.curSprite.sprite == (UnityEngine.Object) null ? this.spriteNeutral.sprite : this.curSprite.sprite;
    if (CFUtils.editorStopped || this.IsIllegallyAttachedToSource())
      return;
    this.transform.SetLocalPositionAndRotation(this.initialTransl + (Vector3) Vector2.Scale(this.sourceControl.GetLocalRect().size * 0.5f, this.animOffsetCur + this.extraOffset), Quaternion.Euler(new Vector3(0.0f, 0.0f, -this.animRotationCur + this.extraRotation)) * this.initialRotation);
    this.transform.localScale = Vector3.Scale(this.initialScale, (Vector3) Vector2.Scale(this.animScaleCur, this.extraScale));
  }

  private float GetAnimLerpFactor(float duration)
  {
    return (double) this.spriteAnimElapsed > (double) duration || (double) duration < 9.9999997473787516E-06 ? 1f : this.spriteAnimElapsed / duration;
  }
}
