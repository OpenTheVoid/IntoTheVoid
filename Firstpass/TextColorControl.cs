// Decompiled with JetBrains decompiler
// Type: TextColorControl
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Text))]
public class TextColorControl : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  public Color normalColor;
  public Color highlightColor;

  public void Start() => this.normalColor = this.GetComponent<Text>().color;

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.GetComponent<Text>().color = this.highlightColor;
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this.GetComponent<Text>().color = this.normalColor;
  }
}
