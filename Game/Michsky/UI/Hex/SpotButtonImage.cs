// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SpotButtonImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Animator))]
[RequireComponent(typeof (Image))]
[RequireComponent(typeof (AspectRatioFitter))]
public class SpotButtonImage : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private ButtonManager buttonManager;
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private Image image;
  [SerializeField]
  private AspectRatioFitter aspectRatioFitter;
  [Header("Settings")]
  [SerializeField]
  private float verticalRatio = 1f / 1000f;
  [SerializeField]
  private float horizontalRatio = 1.7777f;

  private void Start()
  {
    if ((Object) this.buttonManager == (Object) null)
      return;
    if ((Object) this.animator == (Object) null)
      this.animator = this.GetComponent<Animator>();
    if ((Object) this.image == (Object) null)
      this.image = this.GetComponent<Image>();
    if ((Object) this.aspectRatioFitter == (Object) null)
      this.aspectRatioFitter = this.GetComponent<AspectRatioFitter>();
    this.buttonManager.onHover.AddListener((UnityAction) (() => this.DoIn()));
    this.buttonManager.onLeave.AddListener((UnityAction) (() => this.DoOut()));
    this.buttonManager.onSelect.AddListener((UnityAction) (() => this.DoIn()));
    this.buttonManager.onDeselect.AddListener((UnityAction) (() => this.DoOut()));
    this.animator.enabled = false;
    if (!((Object) this.image.sprite != (Object) null))
      return;
    Texture texture = (Texture) this.image.sprite.texture;
    if (texture.width >= texture.height)
      this.aspectRatioFitter.aspectRatio = this.horizontalRatio;
    else
      this.aspectRatioFitter.aspectRatio = this.verticalRatio;
  }

  public void DoIn()
  {
    this.animator.enabled = true;
    this.animator.CrossFade("In", 0.15f);
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
  }

  public void DoOut()
  {
    this.animator.enabled = true;
    this.animator.CrossFade("Out", 0.15f);
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSecondsRealtime(ReachInternalTools.GetAnimatorClipLength(this.animator, "SpotImage_Out"));
    this.animator.enabled = false;
  }
}
