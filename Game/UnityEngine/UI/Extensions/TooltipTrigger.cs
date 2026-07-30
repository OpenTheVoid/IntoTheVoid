// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.TooltipTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("UI/Extensions/Tooltip/Tooltip Trigger")]
public class TooltipTrigger : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler
{
  [TextArea]
  public string text;
  [Tooltip("Defines where the tooltip will be placed and how that placement will occur. Transform position will always be used if this element wasn't selected via mouse")]
  public TooltipTrigger.TooltipPositioningType tooltipPositioningType;
  private bool isChildOfOverlayCanvas;
  private bool hovered;
  public Vector3 offset;

  private void Start()
  {
    Canvas componentInParent = this.GetComponentInParent<Canvas>();
    if (!(bool) (Object) componentInParent || componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
      return;
    this.isChildOfOverlayCanvas = true;
  }

  public bool WorldToScreenIsRequired
  {
    get
    {
      if (this.isChildOfOverlayCanvas && ToolTip.Instance.guiMode == RenderMode.ScreenSpaceCamera)
        return true;
      return !this.isChildOfOverlayCanvas && ToolTip.Instance.guiMode == RenderMode.ScreenSpaceOverlay;
    }
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    switch (this.tooltipPositioningType)
    {
      case TooltipTrigger.TooltipPositioningType.mousePosition:
        this.StartHover(UIExtensionsInputManager.MousePosition + this.offset, true);
        break;
      case TooltipTrigger.TooltipPositioningType.mousePositionAndFollow:
        this.StartHover(UIExtensionsInputManager.MousePosition + this.offset, true);
        this.hovered = true;
        this.StartCoroutine(this.HoveredMouseFollowingLoop());
        break;
      case TooltipTrigger.TooltipPositioningType.transformPosition:
        this.StartHover((this.WorldToScreenIsRequired ? ToolTip.Instance.GuiCamera.WorldToScreenPoint(this.transform.position) : this.transform.position) + this.offset, true);
        break;
    }
  }

  private IEnumerator HoveredMouseFollowingLoop()
  {
    while (this.hovered)
    {
      this.StartHover(UIExtensionsInputManager.MousePosition + this.offset);
      yield return (object) null;
    }
  }

  public void OnSelect(BaseEventData eventData)
  {
    this.StartHover((this.WorldToScreenIsRequired ? ToolTip.Instance.GuiCamera.WorldToScreenPoint(this.transform.position) : this.transform.position) + this.offset, true);
  }

  public void OnPointerExit(PointerEventData eventData) => this.StopHover();

  public void OnDeselect(BaseEventData eventData) => this.StopHover();

  private void StartHover(Vector3 position, bool shouldCanvasUpdate = false)
  {
    ToolTip.Instance.SetTooltip(this.text, position, shouldCanvasUpdate);
  }

  private void StopHover()
  {
    this.hovered = false;
    ToolTip.Instance.HideTooltip();
  }

  public enum TooltipPositioningType
  {
    mousePosition,
    mousePositionAndFollow,
    transformPosition,
  }
}
