// Decompiled with JetBrains decompiler
// Type: SuperScrollView.ClickEventListener
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace SuperScrollView;

public class ClickEventListener : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IPointerUpHandler
{
  private Action<GameObject> mClickedHandler;
  private Action<GameObject> mDoubleClickedHandler;
  private Action<GameObject> mOnPointerDownHandler;
  private Action<GameObject> mOnPointerUpHandler;
  private bool mIsPressed;

  public static ClickEventListener Get(GameObject obj)
  {
    ClickEventListener clickEventListener = obj.GetComponent<ClickEventListener>();
    if ((UnityEngine.Object) clickEventListener == (UnityEngine.Object) null)
      clickEventListener = obj.AddComponent<ClickEventListener>();
    return clickEventListener;
  }

  public bool IsPressd => this.mIsPressed;

  public void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.clickCount == 2)
    {
      if (this.mDoubleClickedHandler == null)
        return;
      this.mDoubleClickedHandler(this.gameObject);
    }
    else
    {
      if (this.mClickedHandler == null)
        return;
      this.mClickedHandler(this.gameObject);
    }
  }

  public void SetClickEventHandler(Action<GameObject> handler) => this.mClickedHandler = handler;

  public void SetDoubleClickEventHandler(Action<GameObject> handler)
  {
    this.mDoubleClickedHandler = handler;
  }

  public void SetPointerDownHandler(Action<GameObject> handler)
  {
    this.mOnPointerDownHandler = handler;
  }

  public void SetPointerUpHandler(Action<GameObject> handler) => this.mOnPointerUpHandler = handler;

  public void OnPointerDown(PointerEventData eventData)
  {
    this.mIsPressed = true;
    if (this.mOnPointerDownHandler == null)
      return;
    this.mOnPointerDownHandler(this.gameObject);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    this.mIsPressed = false;
    if (this.mOnPointerUpHandler == null)
      return;
    this.mOnPointerUpHandler(this.gameObject);
  }
}
