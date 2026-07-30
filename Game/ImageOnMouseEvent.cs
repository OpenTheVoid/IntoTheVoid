// Decompiled with JetBrains decompiler
// Type: ImageOnMouseEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class ImageOnMouseEvent : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  private InteractSkillButton script;

  private void Awake() => this.script = this.transform.GetComponentInParent<InteractSkillButton>();

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!(bool) (Object) this.script)
      return;
    this.script.MouseEnter();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!(bool) (Object) this.script)
      return;
    this.script.MouseExit();
  }
}
