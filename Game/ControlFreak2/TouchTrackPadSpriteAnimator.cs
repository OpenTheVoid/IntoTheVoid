// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchTrackPadSpriteAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2;

[RequireComponent(typeof (RectTransform))]
[RequireComponent(typeof (Image))]
[ExecuteInEditMode]
public class TouchTrackPadSpriteAnimator : TouchControlSpriteAnimatorBase, ISpriteAnimator
{
  public SpriteConfig spritePressed;

  public TouchTrackPadSpriteAnimator()
    : base(typeof (TouchTrackPad))
  {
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

  public void SetStateSprite(TouchTrackPadSpriteAnimator.ControlState state, Sprite sprite)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetSprite(sprite);
    else
      stateSpriteConfig.sprite = sprite;
  }

  public void SetStateColor(TouchTrackPadSpriteAnimator.ControlState state, Color color)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetColor(color);
    else
      stateSpriteConfig.color = color;
  }

  public SpriteConfig GetStateSpriteConfig(TouchTrackPadSpriteAnimator.ControlState state)
  {
    if (state == TouchTrackPadSpriteAnimator.ControlState.Neutral)
      return this.spriteNeutral;
    return state == TouchTrackPadSpriteAnimator.ControlState.Pressed ? this.spritePressed : (SpriteConfig) null;
  }

  protected override void OnInitComponent() => base.OnInitComponent();

  protected override void OnUpdateAnimator(bool skipAnim)
  {
    TouchTrackPad sourceControl = (TouchTrackPad) this.sourceControl;
    if ((Object) sourceControl == (Object) null || (Object) this.image == (Object) null)
      return;
    SpriteConfig spriteConfig = (SpriteConfig) null;
    if (sourceControl.Pressed() && (spriteConfig == null || !spriteConfig.enabled))
      spriteConfig = this.spritePressed;
    if (spriteConfig == null || !spriteConfig.enabled)
      spriteConfig = this.spriteNeutral;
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
