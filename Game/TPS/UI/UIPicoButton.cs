// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIPicoButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TPS.UI;

public class UIPicoButton : Button
{
  private Button tbn2;

  protected override void Awake()
  {
    base.Awake();
    this.onClick.AddListener((UnityAction) (() => this.DoStateTransition(Selectable.SelectionState.Highlighted, false)));
  }

  public override void OnPointerEnter(PointerEventData eventData)
  {
    base.OnPointerEnter(eventData);
    if (!this.interactable)
      return;
    this.DoStateTransition(Selectable.SelectionState.Highlighted, true);
  }

  public override void OnPointerExit(PointerEventData eventData)
  {
    base.OnPointerExit(eventData);
    if (!this.interactable)
      return;
    this.DoStateTransition(Selectable.SelectionState.Normal, true);
  }
}
