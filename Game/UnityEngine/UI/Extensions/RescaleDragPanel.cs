// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.RescaleDragPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/RescalePanels/RescaleDragPanel")]
public class RescaleDragPanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
  private Vector2 pointerOffset;
  private RectTransform canvasRectTransform;
  private RectTransform panelRectTransform;
  private Transform goTransform;

  private void Awake()
  {
    Canvas componentInParent = this.GetComponentInParent<Canvas>();
    if (!((Object) componentInParent != (Object) null))
      return;
    this.canvasRectTransform = componentInParent.transform as RectTransform;
    this.panelRectTransform = this.transform.parent as RectTransform;
    this.goTransform = this.transform.parent;
  }

  public void OnPointerDown(PointerEventData data)
  {
    this.panelRectTransform.SetAsLastSibling();
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.panelRectTransform, data.position, data.pressEventCamera, out this.pointerOffset);
  }

  public void OnDrag(PointerEventData data)
  {
    Vector2 localPoint;
    if ((Object) this.panelRectTransform == (Object) null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(this.canvasRectTransform, this.ClampToWindow(data), data.pressEventCamera, out localPoint))
      return;
    this.panelRectTransform.localPosition = (Vector3) (localPoint - new Vector2(this.pointerOffset.x * this.goTransform.localScale.x, this.pointerOffset.y * this.goTransform.localScale.y));
  }

  private Vector2 ClampToWindow(PointerEventData data)
  {
    Vector2 position = data.position;
    Vector3[] fourCornersArray = new Vector3[4];
    this.canvasRectTransform.GetWorldCorners(fourCornersArray);
    return new Vector2(Mathf.Clamp(position.x, fourCornersArray[0].x, fourCornersArray[2].x), Mathf.Clamp(position.y, fourCornersArray[0].y, fourCornersArray[2].y));
  }
}
