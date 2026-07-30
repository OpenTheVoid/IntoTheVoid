// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ResizePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/RescalePanels/ResizePanel")]
public class ResizePanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
  public Vector2 minSize;
  public Vector2 maxSize;
  private RectTransform rectTransform;
  private Vector2 currentPointerPosition;
  private Vector2 previousPointerPosition;
  private float ratio;

  private void Awake()
  {
    this.rectTransform = this.transform.parent.GetComponent<RectTransform>();
    float width = this.rectTransform.rect.width;
    float height = this.rectTransform.rect.height;
    this.ratio = height / width;
    this.minSize = new Vector2(0.1f * width, 0.1f * height);
    this.maxSize = new Vector2(10f * width, 10f * height);
  }

  public void OnPointerDown(PointerEventData data)
  {
    this.rectTransform.SetAsLastSibling();
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform, data.position, data.pressEventCamera, out this.previousPointerPosition);
  }

  public void OnDrag(PointerEventData data)
  {
    if ((Object) this.rectTransform == (Object) null)
      return;
    Vector2 sizeDelta = this.rectTransform.sizeDelta;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform, data.position, data.pressEventCamera, out this.currentPointerPosition);
    Vector2 vector2_1 = this.currentPointerPosition - this.previousPointerPosition;
    Vector2 vector2_2 = sizeDelta + new Vector2(vector2_1.x, this.ratio * vector2_1.x);
    vector2_2 = new Vector2(Mathf.Clamp(vector2_2.x, this.minSize.x, this.maxSize.x), Mathf.Clamp(vector2_2.y, this.minSize.y, this.maxSize.y));
    this.rectTransform.sizeDelta = vector2_2;
    this.previousPointerPosition = this.currentPointerPosition;
  }
}
