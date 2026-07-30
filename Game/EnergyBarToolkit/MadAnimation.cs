// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadAnimation : MonoBehaviour
{
  public MadAnimation.Action onMouseEnter;
  public MadAnimation.Action onMouseExit;
  public MadAnimation.Action onTouchEnter;
  public MadAnimation.Action onTouchExit;
  public MadAnimation.Action onFocus;
  public MadAnimation.Action onFocusLost;
  private MadSprite sprite;
  private Vector3 origPosition;
  private Vector3 origRotation;
  private Vector3 origScale;
  private Color origTint;
  private bool hasOrigs;

  private void Start()
  {
    this.sprite = this.GetComponent<MadSprite>();
    if ((UnityEngine.Object) this.sprite != (UnityEngine.Object) null)
    {
      this.sprite.onMouseEnter += (MadSprite.Action) (s => this.AnimOnMouseEnter());
      this.sprite.onMouseExit += (MadSprite.Action) (s => this.AnimOnMouseExit());
      this.sprite.onTouchEnter += (MadSprite.Action) (s => this.AnimOnTouchEnter());
      this.sprite.onTouchExit += (MadSprite.Action) (s => this.AnimOnTouchExit());
      this.sprite.onFocus += (MadSprite.Action) (s => this.PlayOnFocus());
      this.sprite.onFocusLost += (MadSprite.Action) (s => this.PlayOnFocusLost());
    }
    else
      Debug.LogError((object) "This component must be attached with sprite!", (UnityEngine.Object) this);
  }

  private void AnimOnMouseEnter()
  {
    this.UpdateOrigs();
    this.PlayAction(this.onMouseEnter);
  }

  private void AnimOnMouseExit()
  {
    this.UpdateOrigs();
    this.PlayAction(this.onMouseExit);
  }

  private void AnimOnTouchEnter()
  {
    this.UpdateOrigs();
    this.PlayAction(this.onTouchEnter);
  }

  private void AnimOnTouchExit()
  {
    this.UpdateOrigs();
    this.PlayAction(this.onTouchExit);
  }

  private void PlayOnFocus()
  {
    this.UpdateOrigs();
    this.PlayAction(this.onFocus);
  }

  private void PlayOnFocusLost()
  {
    this.UpdateOrigs();
    this.PlayAction(this.onFocusLost);
  }

  private void UpdateOrigs()
  {
    if (this.hasOrigs)
      return;
    this.origPosition = this.transform.localPosition;
    this.origRotation = this.transform.localRotation.eulerAngles;
    this.origScale = this.transform.localScale;
    this.origTint = this.sprite.tint;
    this.hasOrigs = true;
  }

  private void PlayAction(MadAnimation.Action action)
  {
    if (!action.enabled)
      return;
    this.sprite.AnimMoveTo(this.origPosition + action.move, action.time, action.easeType);
    this.sprite.AnimRotateTo(this.origRotation + action.rotate, action.time, action.easeType);
    this.sprite.AnimScaleTo(Vector3.Scale(this.origScale, action.scale), action.time, action.easeType);
    if (action.tintEnabled)
    {
      if (action.tint.useBase)
        this.sprite.AnimColorTo(this.origTint, action.time, action.easeType);
      else
        this.sprite.AnimColorTo(action.tint.color, action.time, action.easeType);
    }
    if (!((UnityEngine.Object) action.playSound != (UnityEngine.Object) null))
      return;
    AudioSource.PlayClipAtPoint(action.playSound, Camera.main.transform.position, action.playSoundVolume);
  }

  [Serializable]
  public class Action
  {
    public bool enabled;
    public MadiTween.EaseType easeType = MadiTween.EaseType.easeOutElastic;
    public Vector3 move;
    public Vector3 rotate;
    public Vector3 scale = Vector3.one;
    public float time = 1f;
    public bool tintEnabled;
    public MadAnimation.Action.Tint tint = new MadAnimation.Action.Tint();
    public AudioClip playSound;
    public float playSoundVolume = 1f;

    [Serializable]
    public class Tint
    {
      public bool useBase;
      public Color color = Color.white;
    }
  }
}
