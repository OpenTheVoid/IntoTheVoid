// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchSteeringWheelSpriteAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

[RequireComponent(typeof (RectTransform))]
public class TouchSteeringWheelSpriteAnimator : TouchControlSpriteAnimatorBase, ISpriteAnimator
{
  public SpriteConfig spritePressed;
  public float rotationRange = 45f;
  public float rotationSmoothingTime = 0.1f;

  public TouchSteeringWheelSpriteAnimator()
    : base(typeof (TouchSteeringWheel))
  {
    this.rotationRange = 45f;
    this.rotationSmoothingTime = 0.05f;
    this.spritePressed = new SpriteConfig(true, false, 1.2f);
  }

  public void SetSprite(Sprite sprite)
  {
    this.spriteNeutral.sprite = sprite;
    this.spritePressed.sprite = sprite;
  }

  public void SetColor(Color color)
  {
    this.spriteNeutral.color = color;
    this.spritePressed.color = color;
  }

  public void SetStateSprite(
    TouchSteeringWheelSpriteAnimator.ControlState state,
    Sprite sprite)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetSprite(sprite);
    else
      stateSpriteConfig.sprite = sprite;
  }

  public void SetStateColor(
    TouchSteeringWheelSpriteAnimator.ControlState state,
    Color color)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetColor(color);
    else
      stateSpriteConfig.color = color;
  }

  public SpriteConfig GetStateSpriteConfig(
    TouchSteeringWheelSpriteAnimator.ControlState state)
  {
    if (state == TouchSteeringWheelSpriteAnimator.ControlState.Neutral)
      return this.spriteNeutral;
    return state == TouchSteeringWheelSpriteAnimator.ControlState.Pressed ? this.spritePressed : (SpriteConfig) null;
  }

  protected override void OnInitComponent()
  {
    base.OnInitComponent();
    if (!((Object) this.image.sprite != (Object) null) || !((Object) this.spriteNeutral.sprite == (Object) null) || !((Object) this.spritePressed.sprite == (Object) null))
      return;
    this.spriteNeutral.sprite = this.image.sprite;
    this.spritePressed.sprite = this.image.sprite;
  }

  protected override void OnUpdateAnimator(bool skipAnim)
  {
    if ((Object) this.sourceControl == (Object) null || (Object) this.image == (Object) null)
      return;
    TouchSteeringWheel sourceControl = (TouchSteeringWheel) this.sourceControl;
    SpriteConfig spriteConfig = (SpriteConfig) null;
    if (sourceControl.Pressed() && (spriteConfig == null || !spriteConfig.enabled))
      spriteConfig = this.spritePressed;
    if (spriteConfig == null || !spriteConfig.enabled)
      spriteConfig = this.spriteNeutral;
    if (!CFUtils.editorStopped && !this.IsIllegallyAttachedToSource())
      this.extraRotation = CFUtils.SmoothTowardsAngle(this.extraRotation, (float) -((double) sourceControl.GetValue() * (sourceControl.wheelMode == TouchSteeringWheel.WheelMode.Swipe ? (double) this.rotationRange : (double) sourceControl.maxTurnAngle)), this.rotationSmoothingTime, CFUtils.realDeltaTimeClamped, 1f / 1000f);
    else
      this.extraRotation = 0.0f;
    this.BeginSpriteAnim(spriteConfig, skipAnim);
    this.UpdateSpriteAnimation(skipAnim);
  }

  MonoBehaviour ISpriteAnimator.GetComponent() => (MonoBehaviour) this;

  void ISpriteAnimator.AddUsedSprites(ISpriteOptimizer optimizer)
  {
    optimizer.AddSprite(this.spriteNeutral.sprite);
    optimizer.AddSprite(this.spritePressed.sprite);
  }

  void ISpriteAnimator.OnSpriteOptimization(ISpriteOptimizer optimizer)
  {
    this.spriteNeutral.sprite = optimizer.GetOptimizedSprite(this.spriteNeutral.sprite);
    this.spritePressed.sprite = optimizer.GetOptimizedSprite(this.spritePressed.sprite);
  }

  public enum ControlState
  {
    Neutral,
    Pressed,
    All,
  }
}
