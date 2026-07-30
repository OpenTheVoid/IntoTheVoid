// Decompiled with JetBrains decompiler
// Type: LongPressAcceptor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class LongPressAcceptor : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  public float LongPressTime = 2f;
  public bool repeatedCheck;
  public bool addSpeedCheck;
  public bool checkScrollView;
  public int scrollMinDistance = 10;
  private float m_Timer;
  private bool isPress;
  private bool isDispatch;
  private bool isLongPress;
  private Vector2 startPos = Vector2.zero;
  private Vector2 endPos = Vector2.zero;
  public InputUIEventLongPressCallBack OnLongPress;

  private void OnEnable() => this.ResetAcceptor();

  private void ResetAcceptor()
  {
    this.isPress = false;
    this.isDispatch = false;
    this.m_Timer = 0.0f;
    this.isLongPress = false;
  }

  public void SetLongPressEvent(InputUIEventLongPressCallBack action, bool isAdd)
  {
    if (action == null)
      return;
    if (isAdd)
      this.OnLongPress += action;
    else
      this.OnLongPress -= action;
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.startPos = eventData.position;
    this.isPress = true;
    if (this.OnLongPress == null)
      return;
    this.OnLongPress(InputUIEventType.PressDown);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (this.checkScrollView)
    {
      this.endPos = eventData.position;
      if ((double) Vector2.Distance(this.endPos, this.startPos) > (double) this.scrollMinDistance)
      {
        InputUIEventLongPressCallBack onLongPress = this.OnLongPress;
        if (onLongPress != null)
          onLongPress(InputUIEventType.EndDrag);
        this.ResetAcceptor();
        return;
      }
    }
    this.endPos = eventData.position;
    if (this.OnLongPress != null)
    {
      if (!this.isLongPress && this.isPress)
      {
        InputUIEventLongPressCallBack onLongPress = this.OnLongPress;
        if (onLongPress != null)
          onLongPress(InputUIEventType.Click);
      }
      else
      {
        InputUIEventLongPressCallBack onLongPress = this.OnLongPress;
        if (onLongPress != null)
          onLongPress(InputUIEventType.PressUp);
      }
    }
    this.ResetAcceptor();
  }

  private void Update()
  {
    if (!this.isPress || !this.repeatedCheck && this.isDispatch)
      return;
    this.m_Timer += Time.deltaTime;
    if (this.addSpeedCheck && this.repeatedCheck)
      this.m_Timer += (float) (((double) this.LongPressTime - (double) (this.LongPressTime - this.m_Timer)) * 0.40000000596046448);
    if ((double) this.m_Timer <= (double) this.LongPressTime)
      return;
    this.isDispatch = true;
    if (this.OnLongPress == null)
      return;
    this.m_Timer = 0.0f;
    this.isLongPress = true;
    this.OnLongPress(InputUIEventType.LongPress);
  }

  private void OnDestroy() => this.OnLongPress = (InputUIEventLongPressCallBack) null;
}
