// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.UITextDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class UITextDamage : MonoBehaviour
{
  private static string AnimationClipName = "ui_damage";
  [Header("The Text ui of the item")]
  public TextMeshProUGUI label;
  private RectTransform _rectTransform;
  public Image icon;
  private ITextDamageAnimator _animator;
  [Header("动画设置")]
  [SerializeField]
  private UITextDamage.AnimatorType animatorType;
  private bool _show;

  public event Action<UITextDamage> eventOnEnd;

  public TextMeshProUGUI UsedLabel => this.label;

  public Canvas Canvas { get; set; }

  public float Offset { get; set; }

  public Camera Cam { get; set; }

  public Vector3 worldPos { get; private set; }

  public RectTransform RectTransform => this._rectTransform;

  private void Start() => this.InitializeComponents();

  private void InitializeComponents()
  {
    if ((UnityEngine.Object) this._rectTransform == (UnityEngine.Object) null)
      this._rectTransform = this.transform as RectTransform;
    if (this._animator != null)
      return;
    this.CreateAnimator();
  }

  private void CreateAnimator()
  {
    switch (this.animatorType)
    {
      case UITextDamage.AnimatorType.Animator:
        this._animator = (ITextDamageAnimator) this.gameObject.SafeAddComponent<AnimatorTextDamageAnimator>();
        break;
      case UITextDamage.AnimatorType.Playable:
        this._animator = (ITextDamageAnimator) this.gameObject.SafeAddComponent<PlayableTextDamageAnimator>();
        break;
    }
    this._animator?.Initialize(this.transform);
  }

  public void Show(string text, Vector3 worldPos, float size = 1f)
  {
    this.worldPos = worldPos;
    this.transform.localScale = Vector3.one * size;
    if ((UnityEngine.Object) this.UsedLabel != (UnityEngine.Object) null && this.UsedLabel.text != text)
      this.UsedLabel.text = text;
    this.Offset = 0.0f;
    this.InitializeComponents();
    this.CustomActive(true);
    this._animator?.PlayAnimation(new Action(this.OnAnimationComplete));
    this.transform.SetAsLastSibling();
    this.UpdatePosition();
  }

  public void CustomActive(bool show)
  {
    if (this._show == show)
      return;
    this._show = show;
    if (this._show)
    {
      this.gameObject.SetActive(true);
      this.gameObject.UICustomActive(show);
    }
    else
      this.gameObject.UICustomActive(show);
  }

  private void OnAnimationComplete() => this.End();

  private void LateUpdate()
  {
  }

  public void End()
  {
    Action<UITextDamage> eventOnEnd = this.eventOnEnd;
    if (eventOnEnd != null)
      eventOnEnd(this);
    this.CustomActive(false);
  }

  private void UpdatePosition()
  {
    if (!(bool) (UnityEngine.Object) this._rectTransform)
      return;
    Vector3 worldPos = this.worldPos;
    if (!(bool) (UnityEngine.Object) this.Cam)
      this._rectTransform.anchoredPosition3D = this.Canvas.transform.InverseTransformPoint(worldPos) + Vector3.up * this.Offset;
    else if (!Util.IsPossiblyVisible(this.Cam, worldPos))
    {
      this.gameObject.UICustomActive(false);
    }
    else
    {
      this.gameObject.UICustomActive(true);
      this._rectTransform.anchoredPosition = UltimateTextDamageManager.GetInstance().GetOptimizedUIPosition(this.transform.parent as RectTransform, this.Offset, worldPos, this.Canvas.renderMode == RenderMode.ScreenSpaceOverlay ? (Camera) null : this.Canvas.worldCamera);
    }
  }

  private void OnDestroy() => this._animator?.Cleanup();

  public enum AnimatorType
  {
    Animator,
    Playable,
  }
}
