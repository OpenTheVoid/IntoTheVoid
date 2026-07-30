// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchButtonSpriteAnimator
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
public class TouchButtonSpriteAnimator : TouchControlSpriteAnimatorBase, ISpriteAnimator
{
  public SpriteConfig spritePressed;
  public SpriteConfig spriteToggled;
  public SpriteConfig spriteToggledAndPressed;
  private bool dirty;
  private bool _lastPressed;
  private bool _lastToggled;
  private SpriteConfig _lastUsedSprite;

  public TouchButtonSpriteAnimator()
    : base(typeof (TouchButton))
  {
    this.spritePressed = new SpriteConfig(true, false, 1.2f);
    this.spriteToggled = new SpriteConfig(false, false, 1.1f);
    this.spriteToggledAndPressed = new SpriteConfig(false, false, 1.3f);
    this.spritePressed.scale = 1.25f;
    this.spriteToggled.scale = 1.1f;
    this.spriteToggledAndPressed.scale = 1.3f;
  }

  public void SetSprite(Sprite sprite)
  {
    this.dirty = this._lastUsedSprite == null || (Object) this._lastUsedSprite.sprite != (Object) sprite;
    if (!this.dirty)
      return;
    this.spriteNeutral.sprite = sprite;
    this.spritePressed.sprite = sprite;
    this.spriteToggled.sprite = sprite;
    this.spriteToggledAndPressed.sprite = sprite;
    this.OnUpdateAnimator(false);
  }

  public void SetColor(Color color)
  {
    this.dirty = this._lastUsedSprite == null || this._lastUsedSprite.color != color;
    if (!this.dirty)
      return;
    this.spriteNeutral.color = color;
    this.spritePressed.color = color;
    this.spriteToggled.color = color;
    this.spriteToggledAndPressed.color = color;
  }

  public void SetAlpha(float alpha)
  {
    this.dirty = this._lastUsedSprite == null || (double) this._lastUsedSprite.color.a != (double) alpha;
    if (!this.dirty)
      return;
    this.spriteNeutral.color.a = alpha;
    this.spritePressed.color.a = alpha;
    this.spriteToggled.color.a = alpha;
    this.spriteToggledAndPressed.color.a = alpha;
    this.OnUpdateAnimator(false);
  }

  public void SetStateSprite(TouchButtonSpriteAnimator.ControlState state, Sprite sprite)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
    {
      this.SetSprite(sprite);
    }
    else
    {
      this.dirty = (Object) stateSpriteConfig.sprite != (Object) sprite;
      stateSpriteConfig.sprite = sprite;
    }
    if (!this.dirty)
      return;
    this.OnUpdateAnimator(false);
  }

  public void SetStateColor(TouchButtonSpriteAnimator.ControlState state, Color color)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetColor(color);
    else
      stateSpriteConfig.color = color;
    if (!this.dirty)
      return;
    this.OnUpdateAnimator(false);
  }

  public SpriteConfig GetStateSpriteConfig(TouchButtonSpriteAnimator.ControlState state)
  {
    switch (state)
    {
      case TouchButtonSpriteAnimator.ControlState.Neutral:
        return this.spriteNeutral;
      case TouchButtonSpriteAnimator.ControlState.Pressed:
        return this.spritePressed;
      case TouchButtonSpriteAnimator.ControlState.Toggled:
        return this.spriteToggled;
      case TouchButtonSpriteAnimator.ControlState.ToggledAndPressed:
        return this.spriteToggledAndPressed;
      default:
        return (SpriteConfig) null;
    }
  }

  protected override void OnInitComponent() => base.OnInitComponent();

  protected override void OnUpdateAnimator(bool skipAnim)
  {
    TouchButton sourceControl = (TouchButton) this.sourceControl;
    if ((Object) sourceControl == (Object) null || (Object) this.image == (Object) null)
      return;
    this.UpdateSprite(sourceControl, skipAnim);
    this.BeginSpriteAnim(this._lastUsedSprite ?? this.spriteNeutral, false);
    this.UpdateSpriteAnimation(skipAnim);
  }

  private void UpdateSprite(TouchButton button, bool skipAnim)
  {
    bool flag1 = button.Pressed();
    bool flag2 = button.Toggled();
    if (!this.dirty && !skipAnim && this._lastUsedSprite != null && flag1 == this._lastPressed && flag2 == this._lastToggled)
      return;
    this.dirty = false;
    this._lastPressed = flag1;
    this._lastToggled = flag2;
    this._lastUsedSprite = !(flag1 & flag2) || !this.spriteToggledAndPressed.enabled ? (!flag2 || !this.spriteToggled.enabled ? (!flag1 || !this.spritePressed.enabled ? this.spriteNeutral : this.spritePressed) : this.spriteToggled) : this.spriteToggledAndPressed;
  }

  MonoBehaviour ISpriteAnimator.GetComponent() => (MonoBehaviour) this;

  void ISpriteAnimator.AddUsedSprites(ISpriteOptimizer optimizer)
  {
    optimizer.AddSprite(this.spriteNeutral.sprite);
    optimizer.AddSprite(this.spritePressed.sprite);
    optimizer.AddSprite(this.spriteToggled.sprite);
    optimizer.AddSprite(this.spriteToggledAndPressed.sprite);
  }

  void ISpriteAnimator.OnSpriteOptimization(ISpriteOptimizer optimizer)
  {
    this.spriteNeutral.sprite = optimizer.GetOptimizedSprite(this.spriteNeutral.sprite);
    this.spritePressed.sprite = optimizer.GetOptimizedSprite(this.spritePressed.sprite);
    this.spriteToggled.sprite = optimizer.GetOptimizedSprite(this.spriteToggled.sprite);
    this.spriteToggledAndPressed.sprite = optimizer.GetOptimizedSprite(this.spriteToggledAndPressed.sprite);
  }

  public enum ControlState
  {
    Neutral,
    Pressed,
    Toggled,
    ToggledAndPressed,
    All,
  }
}
