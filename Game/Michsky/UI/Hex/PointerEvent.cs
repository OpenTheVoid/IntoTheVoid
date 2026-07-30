// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.PointerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Michsky.UI.Hex;

public class PointerEvent : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler
{
  [Header("Settings")]
  public bool addEventTrigger = true;
  [Header("Events")]
  [SerializeField]
  private UnityEvent onClick = new UnityEvent();
  [SerializeField]
  private UnityEvent onEnter = new UnityEvent();
  [SerializeField]
  private UnityEvent onExit = new UnityEvent();

  private void Awake()
  {
    if (!this.addEventTrigger)
      return;
    this.gameObject.AddComponent<EventTrigger>();
  }

  public void OnPointerClick(PointerEventData eventData) => this.onClick.Invoke();

  public void OnPointerEnter(PointerEventData eventData) => this.onEnter.Invoke();

  public void OnPointerExit(PointerEventData eventData) => this.onExit.Invoke();
}
