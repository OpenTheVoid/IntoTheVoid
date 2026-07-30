// Decompiled with JetBrains decompiler
// Type: PressedBtn
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class PressedBtn : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerClickHandler,
  IPointerEnterHandler,
  IPointerExitHandler
{
  private Button btn;
  private Transform myIcon;

  private void Start()
  {
    this.btn = this.GetComponent<Button>();
    if (this.transform.childCount <= 0)
      return;
    this.myIcon = this.transform.GetChild(0);
  }

  public void OnClick()
  {
    if (!((Object) this.myIcon != (Object) null))
      return;
    this.myIcon.localScale = Vector3.one;
  }

  public void OnPressed()
  {
    if (!((Object) this.myIcon != (Object) null))
      return;
    this.myIcon.localScale = Vector3.one * 1.2f;
  }

  public void OnPointerDown(PointerEventData eventData) => this.OnPressed();

  public void OnPointerClick(PointerEventData eventData)
  {
  }

  public void OnPointerEnter(PointerEventData eventData) => this.OnPressed();

  public void OnPointerExit(PointerEventData eventData) => this.OnClick();
}
