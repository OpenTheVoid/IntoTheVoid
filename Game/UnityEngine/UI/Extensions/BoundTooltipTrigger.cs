// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.BoundTooltipTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Bound Tooltip/Bound Tooltip Trigger")]
public class BoundTooltipTrigger : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler
{
  [TextArea]
  public string text;
  public bool useMousePosition;
  public Vector3 offset;

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (this.useMousePosition)
      this.StartHover(new Vector3(eventData.position.x, eventData.position.y, 0.0f));
    else
      this.StartHover(this.transform.position + this.offset);
  }

  public void OnSelect(BaseEventData eventData) => this.StartHover(this.transform.position);

  public void OnPointerExit(PointerEventData eventData) => this.StopHover();

  public void OnDeselect(BaseEventData eventData) => this.StopHover();

  private void StartHover(Vector3 position)
  {
    BoundTooltipItem.Instance.ShowTooltip(this.text, position);
  }

  private void StopHover() => BoundTooltipItem.Instance.HideTooltip();
}
