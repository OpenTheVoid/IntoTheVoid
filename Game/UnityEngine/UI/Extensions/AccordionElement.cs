// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.AccordionElement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.UI.Extensions.Tweens;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform), typeof (LayoutElement))]
[AddComponentMenu("UI/Extensions/Accordion/Accordion Element")]
public class AccordionElement : Toggle
{
  [SerializeField]
  private float m_MinHeight = 18f;
  [SerializeField]
  private float m_MinWidth = 40f;
  private Accordion m_Accordion;
  private RectTransform m_RectTransform;
  private LayoutElement m_LayoutElement;
  [NonSerialized]
  private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

  public float MinHeight => this.m_MinHeight;

  public float MinWidth => this.m_MinWidth;

  protected AccordionElement()
  {
    if (this.m_FloatTweenRunner == null)
      this.m_FloatTweenRunner = new TweenRunner<FloatTween>();
    this.m_FloatTweenRunner.Init((MonoBehaviour) this);
  }

  protected override void Awake()
  {
    base.Awake();
    this.transition = Selectable.Transition.None;
    this.toggleTransition = Toggle.ToggleTransition.None;
    this.m_Accordion = this.gameObject.GetComponentInParent<Accordion>();
    this.m_RectTransform = this.transform as RectTransform;
    this.m_LayoutElement = this.gameObject.GetComponent<LayoutElement>();
    this.onValueChanged.AddListener(new UnityAction<bool>(this.OnValueChanged));
  }

  public void OnValueChanged(bool state)
  {
    if ((UnityEngine.Object) this.m_LayoutElement == (UnityEngine.Object) null)
      return;
    switch ((UnityEngine.Object) this.m_Accordion != (UnityEngine.Object) null ? this.m_Accordion.transition : Accordion.Transition.Instant)
    {
      case Accordion.Transition.Instant:
        if (state)
        {
          if (this.m_Accordion.ExpandVerticval)
          {
            this.m_LayoutElement.preferredHeight = -1f;
            break;
          }
          this.m_LayoutElement.preferredWidth = -1f;
          break;
        }
        if (this.m_Accordion.ExpandVerticval)
        {
          this.m_LayoutElement.preferredHeight = this.m_MinHeight;
          break;
        }
        this.m_LayoutElement.preferredWidth = this.m_MinWidth;
        break;
      case Accordion.Transition.Tween:
        if (state)
        {
          if (this.m_Accordion.ExpandVerticval)
          {
            this.StartTween(this.m_MinHeight, this.GetExpandedHeight());
            break;
          }
          this.StartTween(this.m_MinWidth, this.GetExpandedWidth());
          break;
        }
        if (this.m_Accordion.ExpandVerticval)
        {
          this.StartTween(this.m_RectTransform.rect.height, this.m_MinHeight);
          break;
        }
        this.StartTween(this.m_RectTransform.rect.width, this.m_MinWidth);
        break;
    }
  }

  protected float GetExpandedHeight()
  {
    if ((UnityEngine.Object) this.m_LayoutElement == (UnityEngine.Object) null)
      return this.m_MinHeight;
    float preferredHeight1 = this.m_LayoutElement.preferredHeight;
    this.m_LayoutElement.preferredHeight = -1f;
    double preferredHeight2 = (double) LayoutUtility.GetPreferredHeight(this.m_RectTransform);
    this.m_LayoutElement.preferredHeight = preferredHeight1;
    return (float) preferredHeight2;
  }

  protected float GetExpandedWidth()
  {
    if ((UnityEngine.Object) this.m_LayoutElement == (UnityEngine.Object) null)
      return this.m_MinWidth;
    float preferredWidth1 = this.m_LayoutElement.preferredWidth;
    this.m_LayoutElement.preferredWidth = -1f;
    double preferredWidth2 = (double) LayoutUtility.GetPreferredWidth(this.m_RectTransform);
    this.m_LayoutElement.preferredWidth = preferredWidth1;
    return (float) preferredWidth2;
  }

  protected void StartTween(float startFloat, float targetFloat)
  {
    float num = (UnityEngine.Object) this.m_Accordion != (UnityEngine.Object) null ? this.m_Accordion.transitionDuration : 0.3f;
    FloatTween info = new FloatTween()
    {
      duration = num,
      startFloat = startFloat,
      targetFloat = targetFloat
    };
    if (this.m_Accordion.ExpandVerticval)
      info.AddOnChangedCallback(new UnityAction<float>(this.SetHeight));
    else
      info.AddOnChangedCallback(new UnityAction<float>(this.SetWidth));
    info.ignoreTimeScale = true;
    this.m_FloatTweenRunner.StartTween(info);
  }

  protected void SetHeight(float height)
  {
    if ((UnityEngine.Object) this.m_LayoutElement == (UnityEngine.Object) null)
      return;
    this.m_LayoutElement.preferredHeight = height;
  }

  protected void SetWidth(float width)
  {
    if ((UnityEngine.Object) this.m_LayoutElement == (UnityEngine.Object) null)
      return;
    this.m_LayoutElement.preferredWidth = width;
  }
}
