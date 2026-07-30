// Decompiled with JetBrains decompiler
// Type: ControlFreak2.SuperTouchZoneSpriteAnimator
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
public class SuperTouchZoneSpriteAnimator : TouchControlSpriteAnimatorBase, ISpriteAnimator
{
  public SpriteConfig spriteRawPress;
  public SpriteConfig spriteNormalPress;
  public SpriteConfig spriteLongPress;
  public SpriteConfig spriteTap;
  public SpriteConfig spriteDoubleTap;
  public SpriteConfig spriteLongTap;
  public SpriteConfig spriteNormalScrollU;
  public SpriteConfig spriteNormalScrollR;
  public SpriteConfig spriteNormalScrollD;
  public SpriteConfig spriteNormalScrollL;
  public SpriteConfig spriteLongScrollU;
  public SpriteConfig spriteLongScrollR;
  public SpriteConfig spriteLongScrollD;
  public SpriteConfig spriteLongScrollL;
  public const SuperTouchZoneSpriteAnimator.ControlState ControlStateFirst = SuperTouchZoneSpriteAnimator.ControlState.Neutral;
  public const SuperTouchZoneSpriteAnimator.ControlState ControlStateCount = SuperTouchZoneSpriteAnimator.ControlState.All;

  public SuperTouchZoneSpriteAnimator()
    : base(typeof (SuperTouchZone))
  {
    this.spriteRawPress = new SpriteConfig(true, false, 1.2f);
    this.spriteNormalPress = new SpriteConfig(false, false, 1.2f);
    this.spriteLongPress = new SpriteConfig(false, false, 1.2f);
    this.spriteTap = new SpriteConfig(false, true, 1.2f);
    this.spriteDoubleTap = new SpriteConfig(false, true, 1.2f);
    this.spriteLongTap = new SpriteConfig(false, true, 1.2f);
    this.spriteNormalScrollU = new SpriteConfig(false, true, 1.2f);
    this.spriteNormalScrollR = new SpriteConfig(false, true, 1.2f);
    this.spriteNormalScrollD = new SpriteConfig(false, true, 1.2f);
    this.spriteNormalScrollL = new SpriteConfig(false, true, 1.2f);
    this.spriteLongScrollU = new SpriteConfig(false, true, 1.2f);
    this.spriteLongScrollR = new SpriteConfig(false, true, 1.2f);
    this.spriteLongScrollD = new SpriteConfig(false, true, 1.2f);
    this.spriteLongScrollL = new SpriteConfig(false, true, 1.2f);
  }

  public void SetSprite(Sprite sprite)
  {
    for (SuperTouchZoneSpriteAnimator.ControlState state = SuperTouchZoneSpriteAnimator.ControlState.Neutral; state < SuperTouchZoneSpriteAnimator.ControlState.All; ++state)
      this.GetStateSpriteConfig(state).sprite = sprite;
  }

  public void SetColor(Color color)
  {
    for (SuperTouchZoneSpriteAnimator.ControlState state = SuperTouchZoneSpriteAnimator.ControlState.Neutral; state < SuperTouchZoneSpriteAnimator.ControlState.All; ++state)
      this.GetStateSpriteConfig(state).color = color;
  }

  public void SetStateSprite(SuperTouchZoneSpriteAnimator.ControlState state, Sprite sprite)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetSprite(sprite);
    else
      stateSpriteConfig.sprite = sprite;
  }

  public void SetStateColor(SuperTouchZoneSpriteAnimator.ControlState state, Color color)
  {
    SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
    if (stateSpriteConfig == null)
      this.SetColor(color);
    else
      stateSpriteConfig.color = color;
  }

  public SpriteConfig GetStateSpriteConfig(SuperTouchZoneSpriteAnimator.ControlState state)
  {
    switch (state)
    {
      case SuperTouchZoneSpriteAnimator.ControlState.Neutral:
        return this.spriteNeutral;
      case SuperTouchZoneSpriteAnimator.ControlState.RawPress:
        return this.spriteRawPress;
      case SuperTouchZoneSpriteAnimator.ControlState.NormalPress:
        return this.spriteNormalPress;
      case SuperTouchZoneSpriteAnimator.ControlState.LongPress:
        return this.spriteLongPress;
      case SuperTouchZoneSpriteAnimator.ControlState.Tap:
        return this.spriteTap;
      case SuperTouchZoneSpriteAnimator.ControlState.DoubleTap:
        return this.spriteDoubleTap;
      case SuperTouchZoneSpriteAnimator.ControlState.LongTap:
        return this.spriteLongTap;
      case SuperTouchZoneSpriteAnimator.ControlState.NormalScrollU:
        return this.spriteNormalScrollU;
      case SuperTouchZoneSpriteAnimator.ControlState.NormalScrollR:
        return this.spriteNormalScrollR;
      case SuperTouchZoneSpriteAnimator.ControlState.NormalScrollD:
        return this.spriteNormalScrollD;
      case SuperTouchZoneSpriteAnimator.ControlState.NormalScrollL:
        return this.spriteNormalScrollL;
      case SuperTouchZoneSpriteAnimator.ControlState.LongScrollU:
        return this.spriteLongScrollU;
      case SuperTouchZoneSpriteAnimator.ControlState.LongScrollR:
        return this.spriteLongScrollR;
      case SuperTouchZoneSpriteAnimator.ControlState.LongScrollD:
        return this.spriteLongScrollD;
      case SuperTouchZoneSpriteAnimator.ControlState.LongScrollL:
        return this.spriteLongScrollL;
      default:
        return (SpriteConfig) null;
    }
  }

  protected override void OnInitComponent() => base.OnInitComponent();

  protected override void OnUpdateAnimator(bool skipAnim)
  {
    SuperTouchZone sourceControl = (SuperTouchZone) this.sourceControl;
    if ((Object) sourceControl == (Object) null || (Object) this.image == (Object) null)
      return;
    Vector2 scrollDelta = sourceControl.GetScrollDelta(1);
    SpriteConfig spriteConfig = (SpriteConfig) null;
    if ((sourceControl.JustTapped(1, 2) || sourceControl.JustTapped(2, 2) || sourceControl.JustTapped(3, 2)) && (spriteConfig == null || !spriteConfig.enabled))
      spriteConfig = this.spriteDoubleTap;
    if ((sourceControl.JustTapped(1, 1) || sourceControl.JustTapped(2, 1) || sourceControl.JustTapped(3, 1)) && (spriteConfig == null || !spriteConfig.enabled))
      spriteConfig = this.spriteTap;
    if ((sourceControl.JustLongTapped(1) || sourceControl.JustLongTapped(2) || sourceControl.JustLongTapped(3)) && (spriteConfig == null || !spriteConfig.enabled))
      spriteConfig = this.spriteLongTap;
    if ((sourceControl.PressedLong(1) || sourceControl.PressedLong(2) || sourceControl.PressedLong(3)) && (spriteConfig == null || !spriteConfig.enabled))
    {
      if ((double) scrollDelta.x > 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteLongScrollR;
      if ((double) scrollDelta.x < 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteLongScrollL;
      if ((double) scrollDelta.y > 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteLongScrollU;
      if ((double) scrollDelta.y < 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteLongScrollD;
      if (spriteConfig == null || !spriteConfig.enabled)
        spriteConfig = this.spriteLongPress;
    }
    else if ((sourceControl.PressedNormal(1) || sourceControl.PressedNormal(2) || sourceControl.PressedNormal(3)) && (spriteConfig == null || !spriteConfig.enabled))
    {
      if ((double) scrollDelta.x > 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteNormalScrollR;
      if ((double) scrollDelta.x < 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteNormalScrollL;
      if ((double) scrollDelta.y > 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteNormalScrollU;
      if ((double) scrollDelta.y < 0.0 && (spriteConfig == null || !spriteConfig.enabled))
        spriteConfig = this.spriteNormalScrollD;
      if (spriteConfig == null || !spriteConfig.enabled)
        spriteConfig = this.spriteNormalPress;
    }
    if ((sourceControl.PressedRaw(1) || sourceControl.PressedRaw(2) || sourceControl.PressedRaw(3)) && (spriteConfig == null || !spriteConfig.enabled))
      spriteConfig = this.spriteRawPress;
    if (spriteConfig == null || !spriteConfig.enabled)
      spriteConfig = this.spriteNeutral;
    this.BeginSpriteAnim(spriteConfig, skipAnim);
    this.UpdateSpriteAnimation(skipAnim);
  }

  MonoBehaviour ISpriteAnimator.GetComponent() => (MonoBehaviour) this;

  void ISpriteAnimator.AddUsedSprites(ISpriteOptimizer optimizer)
  {
    for (SuperTouchZoneSpriteAnimator.ControlState state = SuperTouchZoneSpriteAnimator.ControlState.Neutral; state < SuperTouchZoneSpriteAnimator.ControlState.All; ++state)
      optimizer.AddSprite(this.GetStateSpriteConfig(state).sprite);
  }

  void ISpriteAnimator.OnSpriteOptimization(ISpriteOptimizer optimizer)
  {
    for (SuperTouchZoneSpriteAnimator.ControlState state = SuperTouchZoneSpriteAnimator.ControlState.Neutral; state < SuperTouchZoneSpriteAnimator.ControlState.All; ++state)
    {
      SpriteConfig stateSpriteConfig = this.GetStateSpriteConfig(state);
      stateSpriteConfig.sprite = optimizer.GetOptimizedSprite(stateSpriteConfig.sprite);
    }
  }

  public enum ControlState
  {
    Neutral,
    RawPress,
    NormalPress,
    LongPress,
    Tap,
    DoubleTap,
    LongTap,
    NormalScrollU,
    NormalScrollR,
    NormalScrollD,
    NormalScrollL,
    LongScrollU,
    LongScrollR,
    LongScrollD,
    LongScrollL,
    All,
  }
}
