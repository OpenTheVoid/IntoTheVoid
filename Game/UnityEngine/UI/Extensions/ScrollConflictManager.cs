// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollConflictManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("UI/Extensions/Scrollrect Conflict Manager")]
public class ScrollConflictManager : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  [Tooltip("The parent ScrollRect control hosting this ScrollSnap")]
  public ScrollRect ParentScrollRect;
  [Tooltip("The parent ScrollSnap control hosting this Scroll Snap.\nIf left empty, it will use the ScrollSnap of the ParentScrollRect")]
  private ScrollSnapBase ParentScrollSnap;
  private ScrollRect _myScrollRect;
  private IBeginDragHandler[] _beginDragHandlers;
  private IEndDragHandler[] _endDragHandlers;
  private IDragHandler[] _dragHandlers;
  private bool scrollOther;
  private bool scrollOtherHorizontally;

  private void Awake()
  {
    if (!(bool) (Object) this.ParentScrollRect)
      return;
    this.InitialiseConflictManager();
  }

  private void InitialiseConflictManager()
  {
    this._myScrollRect = this.GetComponent<ScrollRect>();
    this.scrollOtherHorizontally = this._myScrollRect.vertical;
    if (this.scrollOtherHorizontally)
    {
      if (this._myScrollRect.horizontal)
        Debug.LogError((object) "You have added the SecondScrollRect to a scroll view that already has both directions selected");
      if (!this.ParentScrollRect.horizontal)
        Debug.LogError((object) "The other scroll rect does not support scrolling horizontally");
    }
    else if (!this.ParentScrollRect.vertical)
      Debug.LogError((object) "The other scroll rect does not support scrolling vertically");
    if (!(bool) (Object) this.ParentScrollRect || (bool) (Object) this.ParentScrollSnap)
      return;
    this.ParentScrollSnap = this.ParentScrollRect.GetComponent<ScrollSnapBase>();
  }

  private void Start()
  {
    if (!(bool) (Object) this.ParentScrollRect)
      return;
    this.AssignScrollRectHandlers();
  }

  private void AssignScrollRectHandlers()
  {
    this._beginDragHandlers = this.ParentScrollRect.GetComponents<IBeginDragHandler>();
    this._dragHandlers = this.ParentScrollRect.GetComponents<IDragHandler>();
    this._endDragHandlers = this.ParentScrollRect.GetComponents<IEndDragHandler>();
  }

  public void SetParentScrollRect(ScrollRect parentScrollRect)
  {
    this.ParentScrollRect = parentScrollRect;
    this.InitialiseConflictManager();
    this.AssignScrollRectHandlers();
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    float num1 = Mathf.Abs(eventData.position.x - eventData.pressPosition.x);
    float num2 = Mathf.Abs(eventData.position.y - eventData.pressPosition.y);
    if (this.scrollOtherHorizontally)
    {
      if ((double) num1 <= (double) num2)
        return;
      this.scrollOther = true;
      this._myScrollRect.enabled = false;
      int index = 0;
      for (int length = this._beginDragHandlers.Length; index < length; ++index)
      {
        this._beginDragHandlers[index].OnBeginDrag(eventData);
        if ((bool) (Object) this.ParentScrollSnap)
          this.ParentScrollSnap.OnBeginDrag(eventData);
      }
    }
    else
    {
      if ((double) num2 <= (double) num1)
        return;
      this.scrollOther = true;
      this._myScrollRect.enabled = false;
      int index = 0;
      for (int length = this._beginDragHandlers.Length; index < length; ++index)
      {
        this._beginDragHandlers[index].OnBeginDrag(eventData);
        if ((bool) (Object) this.ParentScrollSnap)
          this.ParentScrollSnap.OnBeginDrag(eventData);
      }
    }
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    if (!this.scrollOther)
      return;
    this._myScrollRect.enabled = true;
    this.scrollOther = false;
    int index = 0;
    for (int length = this._endDragHandlers.Length; index < length; ++index)
    {
      this._endDragHandlers[index].OnEndDrag(eventData);
      if ((bool) (Object) this.ParentScrollSnap)
        this.ParentScrollSnap.OnEndDrag(eventData);
    }
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this.scrollOther)
      return;
    int index = 0;
    for (int length = this._endDragHandlers.Length; index < length; ++index)
    {
      this._dragHandlers[index].OnDrag(eventData);
      if ((bool) (Object) this.ParentScrollSnap)
        this.ParentScrollSnap.OnDrag(eventData);
    }
  }
}
