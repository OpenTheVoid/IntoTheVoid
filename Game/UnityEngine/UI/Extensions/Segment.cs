// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Segment
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Segmented Control/Segment")]
[RequireComponent(typeof (Selectable))]
public class Segment : 
  UIBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  ISubmitHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  ISelectHandler,
  IDeselectHandler
{
  internal int index;
  internal SegmentedControl segmentedControl;
  internal Sprite cutSprite;

  internal bool leftmost => this.index == 0;

  internal bool rightmost => this.index == this.segmentedControl.segments.Length - 1;

  public bool selected
  {
    get => (Object) this.segmentedControl.selectedSegment == (Object) this.button;
    set => this.SetSelected(value);
  }

  internal Selectable button => this.GetComponent<Selectable>();

  protected Segment()
  {
  }

  protected override void Start() => this.StartCoroutine(this.DelayedInit());

  private IEnumerator DelayedInit()
  {
    yield return (object) null;
    yield return (object) null;
    this.button.image.overrideSprite = this.cutSprite;
    if (this.selected)
      this.MaintainSelection();
  }

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.selected = true;
  }

  public virtual void OnPointerEnter(PointerEventData eventData) => this.MaintainSelection();

  public virtual void OnPointerExit(PointerEventData eventData) => this.MaintainSelection();

  public virtual void OnPointerDown(PointerEventData eventData) => this.MaintainSelection();

  public virtual void OnPointerUp(PointerEventData eventData) => this.MaintainSelection();

  public virtual void OnSelect(BaseEventData eventData) => this.MaintainSelection();

  public virtual void OnDeselect(BaseEventData eventData) => this.MaintainSelection();

  protected override void OnEnable()
  {
    base.OnEnable();
    if (!(bool) (Object) this.segmentedControl)
      return;
    this.MaintainSelection();
  }

  public virtual void OnSubmit(BaseEventData eventData) => this.selected = true;

  private void SetSelected(bool value)
  {
    if (value && this.button.IsActive() && this.button.IsInteractable())
    {
      if ((Object) this.segmentedControl.selectedSegment == (Object) this.button)
      {
        if (this.segmentedControl.allowSwitchingOff)
          this.Deselect();
        else
          this.MaintainSelection();
      }
      else
      {
        if ((bool) (Object) this.segmentedControl.selectedSegment)
        {
          Segment component = this.segmentedControl.selectedSegment.GetComponent<Segment>();
          this.segmentedControl.selectedSegment = (Selectable) null;
          if ((bool) (Object) component)
            component.TransitionButton();
        }
        this.segmentedControl.selectedSegment = this.button;
        this.TransitionButton();
        this.segmentedControl.onValueChanged.Invoke(this.index);
      }
    }
    else
    {
      if (!((Object) this.segmentedControl.selectedSegment == (Object) this.button))
        return;
      this.Deselect();
    }
  }

  private void Deselect()
  {
    this.segmentedControl.selectedSegment = (Selectable) null;
    this.TransitionButton();
    this.segmentedControl.onValueChanged.Invoke(-1);
  }

  private void MaintainSelection()
  {
    if ((Object) this.button != (Object) this.segmentedControl.selectedSegment)
      return;
    this.TransitionButton(true);
  }

  internal void TransitionButton() => this.TransitionButton(false);

  internal void TransitionButton(bool instant)
  {
    ColorBlock colors;
    Color color1;
    if (!this.selected)
    {
      color1 = this.button.colors.normalColor;
    }
    else
    {
      colors = this.button.colors;
      color1 = colors.pressedColor;
    }
    Color color2 = color1;
    Color color3;
    if (!this.selected)
    {
      colors = this.button.colors;
      color3 = colors.pressedColor;
    }
    else
    {
      colors = this.button.colors;
      color3 = colors.normalColor;
    }
    Color color4 = color3;
    Sprite sprite = this.selected ? this.button.spriteState.pressedSprite : this.cutSprite;
    string triggername = this.selected ? this.button.animationTriggers.pressedTrigger : this.button.animationTriggers.normalTrigger;
    switch (this.button.transition)
    {
      case Selectable.Transition.ColorTint:
        this.button.image.overrideSprite = this.cutSprite;
        Color color5 = color2;
        colors = this.button.colors;
        double colorMultiplier1 = (double) colors.colorMultiplier;
        this.StartColorTween(color5 * (float) colorMultiplier1, instant);
        Color color6 = color4;
        colors = this.button.colors;
        double colorMultiplier2 = (double) colors.colorMultiplier;
        this.ChangeTextColor(color6 * (float) colorMultiplier2);
        break;
      case Selectable.Transition.SpriteSwap:
        if ((Object) sprite != (Object) this.cutSprite)
          sprite = SegmentedControl.CutSprite(sprite, this.leftmost, this.rightmost);
        this.DoSpriteSwap(sprite);
        break;
      case Selectable.Transition.Animation:
        this.button.image.overrideSprite = this.cutSprite;
        this.TriggerAnimation(triggername);
        break;
    }
  }

  private void StartColorTween(Color targetColor, bool instant)
  {
    if ((Object) this.button.targetGraphic == (Object) null)
      return;
    this.button.targetGraphic.CrossFadeColor(targetColor, instant ? 0.0f : this.button.colors.fadeDuration, true, true);
  }

  private void ChangeTextColor(Color targetColor)
  {
    Text componentInChildren = this.GetComponentInChildren<Text>();
    if (!(bool) (Object) componentInChildren)
      return;
    componentInChildren.color = targetColor;
  }

  private void DoSpriteSwap(Sprite newSprite)
  {
    if ((Object) this.button.image == (Object) null)
      return;
    this.button.image.overrideSprite = newSprite;
  }

  private void TriggerAnimation(string triggername)
  {
    if ((Object) this.button.animator == (Object) null || !this.button.animator.isActiveAndEnabled || !this.button.animator.hasBoundPlayables || string.IsNullOrEmpty(triggername))
      return;
    this.button.animator.ResetTrigger(this.button.animationTriggers.normalTrigger);
    this.button.animator.ResetTrigger(this.button.animationTriggers.pressedTrigger);
    this.button.animator.ResetTrigger(this.button.animationTriggers.highlightedTrigger);
    this.button.animator.ResetTrigger(this.button.animationTriggers.disabledTrigger);
    this.button.animator.SetTrigger(triggername);
  }
}
