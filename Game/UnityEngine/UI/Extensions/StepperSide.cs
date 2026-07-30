// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.StepperSide
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Selectable))]
public class StepperSide : 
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
  internal Sprite cutSprite;

  private Selectable button => this.GetComponent<Selectable>();

  private Stepper stepper => this.GetComponentInParent<Stepper>();

  private bool leftmost => (Object) this.button == (Object) this.stepper.sides[0];

  protected StepperSide()
  {
  }

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.Press();
    this.AdjustSprite(false);
  }

  public virtual void OnSubmit(BaseEventData eventData)
  {
    this.Press();
    this.AdjustSprite(true);
  }

  public virtual void OnPointerEnter(PointerEventData eventData) => this.AdjustSprite(false);

  public virtual void OnPointerExit(PointerEventData eventData) => this.AdjustSprite(true);

  public virtual void OnPointerDown(PointerEventData eventData) => this.AdjustSprite(false);

  public virtual void OnPointerUp(PointerEventData eventData) => this.AdjustSprite(false);

  public virtual void OnSelect(BaseEventData eventData) => this.AdjustSprite(false);

  public virtual void OnDeselect(BaseEventData eventData) => this.AdjustSprite(true);

  private void Press()
  {
    if (!this.button.IsActive() || !this.button.IsInteractable())
      return;
    if (this.leftmost)
      this.stepper.StepDown();
    else
      this.stepper.StepUp();
  }

  private void AdjustSprite(bool restore)
  {
    Image image = this.button.image;
    if (!(bool) (Object) image || (Object) image.overrideSprite == (Object) this.cutSprite)
      return;
    if (restore)
      image.overrideSprite = this.cutSprite;
    else
      image.overrideSprite = Stepper.CutSprite(image.overrideSprite, this.leftmost);
  }
}
