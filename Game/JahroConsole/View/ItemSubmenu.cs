// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ItemSubmenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace JahroConsole.View;

internal class ItemSubmenu : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
  public RectTransform ViewArea;
  private JahroScrollItem _item;

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!((Object) eventData.pointerPressRaycast.gameObject == (Object) this.gameObject))
      return;
    this.Close();
  }

  public void Open(JahroScrollItem item)
  {
    this._item = item;
    this.UpdatePosition();
    this.gameObject.CustomActive(true);
  }

  public void Close() => this.gameObject.CustomActive(false);

  public bool IsOpen() => this.gameObject.activeSelf;

  public void OnCopyClick()
  {
    this._item?.OnCopyButtonClick();
    this.Close();
  }

  public void OnShareClick()
  {
    this._item?.OnShareButtonClick();
    this.Close();
  }

  public void UpdatePosition()
  {
    RectTransform component1 = this.transform.parent.GetComponent<RectTransform>();
    RectTransform component2 = this._item.GetComponent<RectTransform>();
    Vector3[] vector3Array = new Vector3[4];
    Vector3[] fourCornersArray = vector3Array;
    component2.GetWorldCorners(fourCornersArray);
    this.ViewArea.position = vector3Array[3];
    if ((double) this.ViewArea.anchoredPosition.y + (double) component1.rect.height / 2.0 - 130.0 >= (double) component1.rect.yMin)
      return;
    this.ViewArea.position = vector3Array[2] + Vector3.up * 110f;
  }
}
