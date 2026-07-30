// Decompiled with JetBrains decompiler
// Type: DoubleClickAcceptor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class DoubleClickAcceptor : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
  public float ClickIntervalTime = 2f;
  private float m_Timer;
  private bool isPress;
  private bool isDispatch;
  private bool isDoubleClick;
  public InputUIEventDoubleClickCallBack OnDoubleClick;

  private void OnEnable() => this.ResetAcceptor();

  private void ResetAcceptor()
  {
    this.m_Timer = 0.0f;
    this.isPress = false;
    this.isDispatch = false;
    this.isDoubleClick = false;
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if ((double) Time.time - (double) this.m_Timer <= (double) this.ClickIntervalTime)
    {
      InputUIEventDoubleClickCallBack onDoubleClick = this.OnDoubleClick;
      if (onDoubleClick != null)
        onDoubleClick(InputUIEventType.DoubleClick);
    }
    else
    {
      InputUIEventDoubleClickCallBack onDoubleClick = this.OnDoubleClick;
      if (onDoubleClick != null)
        onDoubleClick(InputUIEventType.Click);
    }
    this.m_Timer = Time.time;
  }

  public void SetDoubleClickEvent(InputUIEventDoubleClickCallBack action, bool isAdd)
  {
    if (action == null)
      return;
    if (isAdd)
      this.OnDoubleClick += action;
    else
      this.OnDoubleClick -= action;
  }
}
