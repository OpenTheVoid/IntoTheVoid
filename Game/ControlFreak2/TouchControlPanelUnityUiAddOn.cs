// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchControlPanelUnityUiAddOn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2;

[ExecuteInEditMode]
public class TouchControlPanelUnityUiAddOn : 
  Graphic,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler,
  IDragHandler
{
  private TouchControlPanel panel;
  private TouchControlPanel.SystemTouchEventData eventData;

  public bool IsConnectedToPanel() => (Object) this.panel != (Object) null;

  public TouchControlPanelUnityUiAddOn()
  {
    this.eventData = new TouchControlPanel.SystemTouchEventData();
  }

  private TouchControlPanel.SystemTouchEventData TranslateEvent(PointerEventData data)
  {
    this.eventData.id = data.pointerId;
    this.eventData.pos = data.position;
    this.eventData.isMouseEvent = data.pointerId < 0;
    this.eventData.cam = data.pressEventCamera;
    return this.eventData;
  }

  protected override void Awake()
  {
    base.Awake();
    this.panel = this.GetComponent<TouchControlPanel>();
  }

  protected override void OnEnable() => base.OnEnable();

  public override bool Raycast(Vector2 sp, Camera eventCamera)
  {
    return !((Object) this.panel == (Object) null) && this.panel.Raycast(sp, eventCamera);
  }

  void IPointerDownHandler.OnPointerDown(PointerEventData data)
  {
    if (!((Object) this.panel != (Object) null))
      return;
    this.panel.OnSystemTouchStart(this.TranslateEvent(data));
  }

  void IPointerUpHandler.OnPointerUp(PointerEventData data)
  {
    if (!((Object) this.panel != (Object) null))
      return;
    this.panel.OnSystemTouchEnd(this.TranslateEvent(data));
  }

  void IDragHandler.OnDrag(PointerEventData data)
  {
    if (!((Object) this.panel != (Object) null))
      return;
    this.panel.OnSystemTouchMove(this.TranslateEvent(data));
  }

  protected override void UpdateGeometry()
  {
    if (!((Object) this.canvasRenderer != (Object) null))
      return;
    this.canvasRenderer.Clear();
  }

  private void OnDrawGizmos() => this.DrawGizmos(false);

  private void OnDrawGizmosSelected() => this.DrawGizmos(true);

  private void DrawGizmos(bool selected)
  {
    RectTransform transform = this.transform as RectTransform;
    if ((Object) transform == (Object) null)
      return;
    Gizmos.color = selected ? Color.red : Color.white;
    Gizmos.matrix = transform.localToWorldMatrix;
    Rect rect = transform.rect;
    Vector3 center = (Vector3) rect.center;
    rect = transform.rect;
    Vector3 size = (Vector3) rect.size;
    Gizmos.DrawWireCube(center, size);
  }
}
