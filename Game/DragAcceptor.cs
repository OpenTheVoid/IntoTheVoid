// Decompiled with JetBrains decompiler
// Type: DragAcceptor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class DragAcceptor : 
  MonoBehaviour,
  IDragHandler,
  IEventSystemHandler,
  IBeginDragHandler,
  IEndDragHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  IPointerClickHandler,
  IPointerEnterHandler,
  IPointerExitHandler
{
  private Button m_Button;
  private DragAcceptor.Direction m_DragDirection;
  [Header("滑动透传")]
  [SerializeField]
  private DragAcceptor.Direction m_TransmitType;
  [SerializeField]
  private GameObject m_DragParent;
  [SerializeField]
  private bool m_DoThisEvent;
  public InputUIEventDragCallBack m_OnBeginDrag;
  public InputUIEventDragCallBack m_OnDrag;
  public InputUIEventDragCallBack m_OnEndDrag;
  public InputUIEventMouseCallBack m_MouseDown;
  public InputUIEventMouseCallBack m_MouseUp;
  public InputUIEventMouseCallBack m_MouseEnter;
  public InputUIEventMouseCallBack m_MouseExist;
  public InputUIEventDragCallBack m_OnClick;
  [Header("控制")]
  public bool DragRefuseClick;
  private bool _isInDrag;

  private void Awake() => this.TryGetComponent<Button>(out this.m_Button);

  public void SetDragParent(GameObject parent) => this.m_DragParent = parent;

  public void OnBeginDrag(PointerEventData eventData)
  {
    if ((bool) (Object) this.m_Button)
      this.m_Button.interactable = false;
    this._isInDrag = true;
    if ((bool) (Object) this.m_DragParent)
    {
      if (this.m_TransmitType == DragAcceptor.Direction.AllAllow)
      {
        ExecuteEvents.Execute<IBeginDragHandler>(this.m_DragParent, (BaseEventData) eventData, ExecuteEvents.beginDragHandler);
      }
      else
      {
        this.m_DragDirection = (double) Mathf.Abs(eventData.delta.x) > (double) Mathf.Abs(eventData.delta.y) ? DragAcceptor.Direction.Horizontal : DragAcceptor.Direction.Vertical;
        if (this.m_DragDirection == this.m_TransmitType)
        {
          ExecuteEvents.Execute<IBeginDragHandler>(this.m_DragParent, (BaseEventData) eventData, ExecuteEvents.beginDragHandler);
          if (!this.m_DoThisEvent)
            return;
        }
      }
    }
    if (this.m_OnBeginDrag == null)
      return;
    this.m_OnBeginDrag(eventData);
  }

  public void OnDrag(PointerEventData eventData)
  {
    if ((bool) (Object) this.m_DragParent)
    {
      if (this.m_TransmitType == DragAcceptor.Direction.AllAllow)
        ExecuteEvents.Execute<IDragHandler>(this.m_DragParent, (BaseEventData) eventData, ExecuteEvents.dragHandler);
      else if (this.m_DragDirection == this.m_TransmitType)
      {
        ExecuteEvents.Execute<IDragHandler>(this.m_DragParent, (BaseEventData) eventData, ExecuteEvents.dragHandler);
        if (!this.m_DoThisEvent)
          return;
      }
    }
    if (this.m_OnDrag == null)
      return;
    this.m_OnDrag(eventData);
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    if ((bool) (Object) this.m_Button)
      this.m_Button.interactable = true;
    this._isInDrag = false;
    if ((bool) (Object) this.m_DragParent)
    {
      if (this.m_TransmitType == DragAcceptor.Direction.AllAllow)
        ExecuteEvents.Execute<IEndDragHandler>(this.m_DragParent, (BaseEventData) eventData, ExecuteEvents.endDragHandler);
      else if (this.m_DragDirection == this.m_TransmitType)
      {
        ExecuteEvents.Execute<IEndDragHandler>(this.m_DragParent, (BaseEventData) eventData, ExecuteEvents.endDragHandler);
        if (!this.m_DoThisEvent)
          return;
      }
    }
    InputUIEventDragCallBack onEndDrag = this.m_OnEndDrag;
    if (onEndDrag == null)
      return;
    onEndDrag(eventData);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    InputUIEventMouseCallBack mouseDown = this.m_MouseDown;
    if (mouseDown == null)
      return;
    mouseDown(eventData);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    InputUIEventMouseCallBack mouseUp = this.m_MouseUp;
    if (mouseUp == null)
      return;
    mouseUp(eventData);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (this.DragRefuseClick)
    {
      if (this._isInDrag)
        return;
      InputUIEventDragCallBack onClick = this.m_OnClick;
      if (onClick == null)
        return;
      onClick(eventData);
    }
    else
    {
      InputUIEventDragCallBack onClick = this.m_OnClick;
      if (onClick == null)
        return;
      onClick(eventData);
    }
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    InputUIEventMouseCallBack mouseEnter = this.m_MouseEnter;
    if (mouseEnter == null)
      return;
    mouseEnter(eventData);
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    InputUIEventMouseCallBack mouseExist = this.m_MouseExist;
    if (mouseExist == null)
      return;
    mouseExist(eventData);
  }

  private enum Direction
  {
    Horizontal,
    Vertical,
    AllAllow,
  }
}
