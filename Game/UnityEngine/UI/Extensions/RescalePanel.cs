// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.RescalePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/RescalePanels/RescalePanel")]
public class RescalePanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
  public Vector2 minSize;
  public Vector2 maxSize;
  private RectTransform rectTransform;
  private Transform goTransform;
  private Vector2 currentPointerPosition;
  private Vector2 previousPointerPosition;
  private RectTransform thisRectTransform;
  private Vector2 sizeDelta;

  private void Awake()
  {
    this.rectTransform = this.transform.parent.GetComponent<RectTransform>();
    this.goTransform = this.transform.parent;
    this.thisRectTransform = this.GetComponent<RectTransform>();
    this.sizeDelta = this.thisRectTransform.sizeDelta;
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
    Vector3 localScale = this.goTransform.localScale;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform, data.position, data.pressEventCamera, out this.currentPointerPosition);
    Vector2 vector2 = this.currentPointerPosition - this.previousPointerPosition;
    Vector3 vector3 = localScale + new Vector3((float) (-(double) vector2.y * (1.0 / 1000.0)), (float) (-(double) vector2.y * (1.0 / 1000.0)), 0.0f);
    vector3 = new Vector3(Mathf.Clamp(vector3.x, this.minSize.x, this.maxSize.x), Mathf.Clamp(vector3.y, this.minSize.y, this.maxSize.y), 1f);
    this.goTransform.localScale = vector3;
    this.previousPointerPosition = this.currentPointerPosition;
    float num = this.sizeDelta.x / this.goTransform.localScale.x;
    this.thisRectTransform.sizeDelta = new Vector2(num, num);
  }
}
