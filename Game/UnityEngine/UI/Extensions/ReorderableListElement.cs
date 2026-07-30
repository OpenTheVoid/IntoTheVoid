// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ReorderableListElement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform), typeof (LayoutElement))]
public class ReorderableListElement : 
  MonoBehaviour,
  IDragHandler,
  IEventSystemHandler,
  IBeginDragHandler,
  IEndDragHandler
{
  [Tooltip("Can this element be dragged?")]
  [SerializeField]
  private bool IsGrabbable = true;
  [Tooltip("Can this element be transfered to another list")]
  [SerializeField]
  private bool _isTransferable = true;
  [Tooltip("Can this element be dropped in space?")]
  [SerializeField]
  private bool isDroppableInSpace;
  private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();
  private ReorderableList _currentReorderableListRaycasted;
  private int _fromIndex;
  private RectTransform _draggingObject;
  private LayoutElement _draggingObjectLE;
  private Vector2 _draggingObjectOriginalSize;
  private RectTransform _fakeElement;
  private LayoutElement _fakeElementLE;
  private int _displacedFromIndex;
  private RectTransform _displacedObject;
  private LayoutElement _displacedObjectLE;
  private Vector2 _displacedObjectOriginalSize;
  private ReorderableList _displacedObjectOriginList;
  private bool _isDragging;
  private RectTransform _rect;
  private ReorderableList _reorderableList;
  private CanvasGroup _canvasGroup;
  internal bool isValid;

  public bool IsTransferable
  {
    get => this._isTransferable;
    set
    {
      this._canvasGroup = this.gameObject.GetOrAddComponent<CanvasGroup>();
      this._canvasGroup.blocksRaycasts = value;
      this._isTransferable = value;
    }
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    if (!(bool) (UnityEngine.Object) this._canvasGroup)
      this._canvasGroup = this.gameObject.GetOrAddComponent<CanvasGroup>();
    this._canvasGroup.blocksRaycasts = false;
    this.isValid = true;
    if ((UnityEngine.Object) this._reorderableList == (UnityEngine.Object) null)
      return;
    if (!this._reorderableList.IsDraggable || !this.IsGrabbable)
    {
      this._draggingObject = (RectTransform) null;
    }
    else
    {
      ReorderableList.ReorderableListEventStruct reorderableListEventStruct1;
      if (!this._reorderableList.CloneDraggedObject)
      {
        this._draggingObject = this._rect;
        this._fromIndex = this._rect.GetSiblingIndex();
        this._displacedFromIndex = -1;
        if (this._reorderableList.OnElementRemoved != null)
        {
          ReorderableList.ReorderableListHandler onElementRemoved = this._reorderableList.OnElementRemoved;
          reorderableListEventStruct1 = new ReorderableList.ReorderableListEventStruct();
          reorderableListEventStruct1.DroppedObject = this._draggingObject.gameObject;
          reorderableListEventStruct1.IsAClone = this._reorderableList.CloneDraggedObject;
          reorderableListEventStruct1.SourceObject = this._reorderableList.CloneDraggedObject ? this.gameObject : this._draggingObject.gameObject;
          reorderableListEventStruct1.FromList = this._reorderableList;
          reorderableListEventStruct1.FromIndex = this._fromIndex;
          ReorderableList.ReorderableListEventStruct reorderableListEventStruct2 = reorderableListEventStruct1;
          onElementRemoved.Invoke(reorderableListEventStruct2);
        }
        if (!this.isValid)
        {
          this._draggingObject = (RectTransform) null;
          return;
        }
      }
      else
        this._draggingObject = UnityEngine.Object.Instantiate<GameObject>(this.gameObject).GetComponent<RectTransform>();
      this._draggingObjectOriginalSize = this.gameObject.GetComponent<RectTransform>().rect.size;
      this._draggingObjectLE = this._draggingObject.GetComponent<LayoutElement>();
      this._draggingObject.SetParent((Transform) this._reorderableList.DraggableArea, true);
      this._draggingObject.SetAsLastSibling();
      this._reorderableList.Refresh();
      this._fakeElement = new GameObject("Fake").AddComponent<RectTransform>();
      this._fakeElementLE = this._fakeElement.gameObject.AddComponent<LayoutElement>();
      this.RefreshSizes();
      if (this._reorderableList.OnElementGrabbed != null)
      {
        ReorderableList.ReorderableListHandler onElementGrabbed = this._reorderableList.OnElementGrabbed;
        reorderableListEventStruct1 = new ReorderableList.ReorderableListEventStruct();
        reorderableListEventStruct1.DroppedObject = this._draggingObject.gameObject;
        reorderableListEventStruct1.IsAClone = this._reorderableList.CloneDraggedObject;
        reorderableListEventStruct1.SourceObject = this._reorderableList.CloneDraggedObject ? this.gameObject : this._draggingObject.gameObject;
        reorderableListEventStruct1.FromList = this._reorderableList;
        reorderableListEventStruct1.FromIndex = this._fromIndex;
        ReorderableList.ReorderableListEventStruct reorderableListEventStruct3 = reorderableListEventStruct1;
        onElementGrabbed.Invoke(reorderableListEventStruct3);
        if (!this.isValid)
        {
          this.CancelDrag();
          return;
        }
      }
      this._isDragging = true;
    }
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this._isDragging)
      return;
    if (!this.isValid)
    {
      this.CancelDrag();
    }
    else
    {
      Canvas componentInParent = this._draggingObject.GetComponentInParent<Canvas>();
      Vector3 worldPoint;
      RectTransformUtility.ScreenPointToWorldPointInRectangle(componentInParent.GetComponent<RectTransform>(), eventData.position, componentInParent.renderMode != RenderMode.ScreenSpaceOverlay ? componentInParent.worldCamera : (Camera) null, out worldPoint);
      this._draggingObject.position = worldPoint;
      ReorderableList reorderableListRaycasted = this._currentReorderableListRaycasted;
      EventSystem.current.RaycastAll(eventData, this._raycastResults);
      for (int index = 0; index < this._raycastResults.Count; ++index)
      {
        this._currentReorderableListRaycasted = this._raycastResults[index].gameObject.GetComponent<ReorderableList>();
        if ((UnityEngine.Object) this._currentReorderableListRaycasted != (UnityEngine.Object) null)
          break;
      }
      if ((UnityEngine.Object) this._currentReorderableListRaycasted == (UnityEngine.Object) null || !this._currentReorderableListRaycasted.IsDropable || ((UnityEngine.Object) this._fakeElement.parent == (UnityEngine.Object) this._currentReorderableListRaycasted.Content ? this._currentReorderableListRaycasted.Content.childCount - 1 : this._currentReorderableListRaycasted.Content.childCount) >= this._currentReorderableListRaycasted.maxItems && !this._currentReorderableListRaycasted.IsDisplacable || this._currentReorderableListRaycasted.maxItems <= 0)
      {
        this.RefreshSizes();
        this._fakeElement.transform.SetParent((Transform) this._reorderableList.DraggableArea, false);
        if (!((UnityEngine.Object) this._displacedObject != (UnityEngine.Object) null))
          return;
        this.revertDisplacedElement();
      }
      else
      {
        if (this._currentReorderableListRaycasted.Content.childCount < this._currentReorderableListRaycasted.maxItems && (UnityEngine.Object) this._fakeElement.parent != (UnityEngine.Object) this._currentReorderableListRaycasted.Content)
          this._fakeElement.SetParent((Transform) this._currentReorderableListRaycasted.Content, false);
        float num1 = float.PositiveInfinity;
        int num2 = 0;
        float num3 = 0.0f;
        for (int index = 0; index < this._currentReorderableListRaycasted.Content.childCount; ++index)
        {
          RectTransform component = this._currentReorderableListRaycasted.Content.GetChild(index).GetComponent<RectTransform>();
          if (this._currentReorderableListRaycasted.ContentLayout is VerticalLayoutGroup)
            num3 = Mathf.Abs(component.position.y - worldPoint.y);
          else if (this._currentReorderableListRaycasted.ContentLayout is HorizontalLayoutGroup)
            num3 = Mathf.Abs(component.position.x - worldPoint.x);
          else if (this._currentReorderableListRaycasted.ContentLayout is GridLayoutGroup)
            num3 = Mathf.Abs(component.position.x - worldPoint.x) + Mathf.Abs(component.position.y - worldPoint.y);
          if ((double) num3 < (double) num1)
          {
            num1 = num3;
            num2 = index;
          }
        }
        if (((UnityEngine.Object) this._currentReorderableListRaycasted != (UnityEngine.Object) reorderableListRaycasted || num2 != this._displacedFromIndex) && this._currentReorderableListRaycasted.Content.childCount == this._currentReorderableListRaycasted.maxItems)
        {
          Transform child = this._currentReorderableListRaycasted.Content.GetChild(num2);
          if ((UnityEngine.Object) this._displacedObject != (UnityEngine.Object) null)
          {
            this.revertDisplacedElement();
            if (this._currentReorderableListRaycasted.Content.childCount > this._currentReorderableListRaycasted.maxItems)
              this.displaceElement(num2, child);
          }
          else if ((UnityEngine.Object) this._fakeElement.parent != (UnityEngine.Object) this._currentReorderableListRaycasted.Content)
          {
            this._fakeElement.SetParent((Transform) this._currentReorderableListRaycasted.Content, false);
            this.displaceElement(num2, child);
          }
        }
        this.RefreshSizes();
        this._fakeElement.SetSiblingIndex(num2);
        this._fakeElement.gameObject.SetActive(true);
      }
    }
  }

  private void displaceElement(int targetIndex, Transform displaced)
  {
    this._displacedFromIndex = targetIndex;
    this._displacedObjectOriginList = this._currentReorderableListRaycasted;
    this._displacedObject = displaced.GetComponent<RectTransform>();
    this._displacedObjectLE = this._displacedObject.GetComponent<LayoutElement>();
    this._displacedObjectOriginalSize = this._displacedObject.rect.size;
    ReorderableList.ReorderableListEventStruct reorderableListEventStruct = new ReorderableList.ReorderableListEventStruct()
    {
      DroppedObject = this._displacedObject.gameObject,
      FromList = this._currentReorderableListRaycasted,
      FromIndex = targetIndex
    };
    int num = (UnityEngine.Object) this._fakeElement.parent == (UnityEngine.Object) this._reorderableList.Content ? this._reorderableList.Content.childCount - 1 : this._reorderableList.Content.childCount;
    if (this._reorderableList.IsDropable && num < this._reorderableList.maxItems && this._displacedObject.GetComponent<ReorderableListElement>().IsTransferable)
    {
      this._displacedObjectLE.preferredWidth = this._draggingObjectOriginalSize.x;
      this._displacedObjectLE.preferredHeight = this._draggingObjectOriginalSize.y;
      this._displacedObject.SetParent((Transform) this._reorderableList.Content, false);
      this._displacedObject.rotation = this._reorderableList.transform.rotation;
      this._displacedObject.SetSiblingIndex(this._fromIndex);
      this._reorderableList.Refresh();
      this._currentReorderableListRaycasted.Refresh();
      reorderableListEventStruct.ToList = this._reorderableList;
      reorderableListEventStruct.ToIndex = this._fromIndex;
      this._reorderableList.OnElementDisplacedTo.Invoke(reorderableListEventStruct);
      this._reorderableList.OnElementAdded.Invoke(reorderableListEventStruct);
    }
    else if (this._displacedObject.GetComponent<ReorderableListElement>().isDroppableInSpace)
    {
      this._displacedObject.SetParent((Transform) this._currentReorderableListRaycasted.DraggableArea, true);
      this._currentReorderableListRaycasted.Refresh();
      RectTransform displacedObject = this._displacedObject;
      displacedObject.position = displacedObject.position + new Vector3(this._draggingObjectOriginalSize.x / 2f, this._draggingObjectOriginalSize.y / 2f, 0.0f);
    }
    else
    {
      this._displacedObject.SetParent((Transform) null, true);
      this._displacedObjectOriginList.Refresh();
      this._displacedObject.gameObject.SetActive(false);
    }
    this._displacedObjectOriginList.OnElementDisplacedFrom.Invoke(reorderableListEventStruct);
    this._reorderableList.OnElementRemoved.Invoke(reorderableListEventStruct);
  }

  private void revertDisplacedElement()
  {
    ReorderableList.ReorderableListEventStruct reorderableListEventStruct = new ReorderableList.ReorderableListEventStruct()
    {
      DroppedObject = this._displacedObject.gameObject,
      FromList = this._displacedObjectOriginList,
      FromIndex = this._displacedFromIndex
    };
    if ((UnityEngine.Object) this._displacedObject.parent != (UnityEngine.Object) null)
    {
      reorderableListEventStruct.ToList = this._reorderableList;
      reorderableListEventStruct.ToIndex = this._fromIndex;
    }
    this._displacedObjectLE.preferredWidth = this._displacedObjectOriginalSize.x;
    this._displacedObjectLE.preferredHeight = this._displacedObjectOriginalSize.y;
    this._displacedObject.SetParent((Transform) this._displacedObjectOriginList.Content, false);
    this._displacedObject.rotation = this._displacedObjectOriginList.transform.rotation;
    this._displacedObject.SetSiblingIndex(this._displacedFromIndex);
    this._displacedObject.gameObject.SetActive(true);
    this._reorderableList.Refresh();
    this._displacedObjectOriginList.Refresh();
    if ((UnityEngine.Object) reorderableListEventStruct.ToList != (UnityEngine.Object) null)
    {
      this._reorderableList.OnElementDisplacedToReturned.Invoke(reorderableListEventStruct);
      this._reorderableList.OnElementRemoved.Invoke(reorderableListEventStruct);
    }
    this._displacedObjectOriginList.OnElementDisplacedFromReturned.Invoke(reorderableListEventStruct);
    this._displacedObjectOriginList.OnElementAdded.Invoke(reorderableListEventStruct);
    this._displacedFromIndex = -1;
    this._displacedObjectOriginList = (ReorderableList) null;
    this._displacedObject = (RectTransform) null;
    this._displacedObjectLE = (LayoutElement) null;
  }

  public void finishDisplacingElement()
  {
    if ((UnityEngine.Object) this._displacedObject.parent == (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this._displacedObject.gameObject);
    this._displacedFromIndex = -1;
    this._displacedObjectOriginList = (ReorderableList) null;
    this._displacedObject = (RectTransform) null;
    this._displacedObjectLE = (LayoutElement) null;
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    this._isDragging = false;
    if ((UnityEngine.Object) this._draggingObject != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this._currentReorderableListRaycasted != (UnityEngine.Object) null && (UnityEngine.Object) this._fakeElement.parent == (UnityEngine.Object) this._currentReorderableListRaycasted.Content)
      {
        ReorderableList.ReorderableListEventStruct reorderableListEventStruct = new ReorderableList.ReorderableListEventStruct()
        {
          DroppedObject = this._draggingObject.gameObject,
          IsAClone = this._reorderableList.CloneDraggedObject,
          SourceObject = this._reorderableList.CloneDraggedObject ? this.gameObject : this._draggingObject.gameObject,
          FromList = this._reorderableList,
          FromIndex = this._fromIndex,
          ToList = this._currentReorderableListRaycasted,
          ToIndex = this._fakeElement.GetSiblingIndex()
        };
        if ((bool) (UnityEngine.Object) this._reorderableList && this._reorderableList.OnElementDropped != null)
          this._reorderableList.OnElementDropped.Invoke(reorderableListEventStruct);
        if (!this.isValid)
        {
          this.CancelDrag();
          return;
        }
        this.RefreshSizes();
        this._draggingObject.SetParent((Transform) this._currentReorderableListRaycasted.Content, false);
        this._draggingObject.rotation = this._currentReorderableListRaycasted.transform.rotation;
        this._draggingObject.SetSiblingIndex(this._fakeElement.GetSiblingIndex());
        if (this.IsTransferable)
          this._draggingObject.GetComponent<CanvasGroup>().blocksRaycasts = true;
        this._reorderableList.Refresh();
        this._currentReorderableListRaycasted.Refresh();
        this._reorderableList.OnElementAdded.Invoke(reorderableListEventStruct);
        if ((UnityEngine.Object) this._displacedObject != (UnityEngine.Object) null)
          this.finishDisplacingElement();
        if (!this.isValid)
          throw new Exception("It's too late to cancel the Transfer! Do so in OnElementDropped!");
      }
      else
      {
        ReorderableList.ReorderableListEventStruct reorderableListEventStruct1;
        if (this.isDroppableInSpace)
        {
          ReorderableList.ReorderableListHandler onElementDropped = this._reorderableList.OnElementDropped;
          reorderableListEventStruct1 = new ReorderableList.ReorderableListEventStruct();
          reorderableListEventStruct1.DroppedObject = this._draggingObject.gameObject;
          reorderableListEventStruct1.IsAClone = this._reorderableList.CloneDraggedObject;
          reorderableListEventStruct1.SourceObject = this._reorderableList.CloneDraggedObject ? this.gameObject : this._draggingObject.gameObject;
          reorderableListEventStruct1.FromList = this._reorderableList;
          reorderableListEventStruct1.FromIndex = this._fromIndex;
          ReorderableList.ReorderableListEventStruct reorderableListEventStruct2 = reorderableListEventStruct1;
          onElementDropped.Invoke(reorderableListEventStruct2);
        }
        else
          this.CancelDrag();
        if ((UnityEngine.Object) this._currentReorderableListRaycasted != (UnityEngine.Object) null && (this._currentReorderableListRaycasted.Content.childCount >= this._currentReorderableListRaycasted.maxItems && !this._currentReorderableListRaycasted.IsDisplacable || this._currentReorderableListRaycasted.maxItems <= 0))
        {
          GameObject gameObject = this._draggingObject.gameObject;
          ReorderableList.ReorderableListHandler droppedWithMaxItems = this._reorderableList.OnElementDroppedWithMaxItems;
          reorderableListEventStruct1 = new ReorderableList.ReorderableListEventStruct();
          reorderableListEventStruct1.DroppedObject = gameObject;
          reorderableListEventStruct1.IsAClone = this._reorderableList.CloneDraggedObject;
          reorderableListEventStruct1.SourceObject = this._reorderableList.CloneDraggedObject ? this.gameObject : gameObject;
          reorderableListEventStruct1.FromList = this._reorderableList;
          reorderableListEventStruct1.ToList = this._currentReorderableListRaycasted;
          reorderableListEventStruct1.FromIndex = this._fromIndex;
          ReorderableList.ReorderableListEventStruct reorderableListEventStruct3 = reorderableListEventStruct1;
          droppedWithMaxItems.Invoke(reorderableListEventStruct3);
        }
      }
    }
    if ((UnityEngine.Object) this._fakeElement != (UnityEngine.Object) null)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this._fakeElement.gameObject);
      this._fakeElement = (RectTransform) null;
    }
    this._canvasGroup.blocksRaycasts = true;
  }

  private void CancelDrag()
  {
    this._isDragging = false;
    if (this._reorderableList.CloneDraggedObject)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this._draggingObject.gameObject);
    }
    else
    {
      this.RefreshSizes();
      this._draggingObject.SetParent((Transform) this._reorderableList.Content, false);
      this._draggingObject.rotation = this._reorderableList.Content.transform.rotation;
      this._draggingObject.SetSiblingIndex(this._fromIndex);
      ReorderableList.ReorderableListEventStruct reorderableListEventStruct = new ReorderableList.ReorderableListEventStruct()
      {
        DroppedObject = this._draggingObject.gameObject,
        IsAClone = this._reorderableList.CloneDraggedObject,
        SourceObject = this._reorderableList.CloneDraggedObject ? this.gameObject : this._draggingObject.gameObject,
        FromList = this._reorderableList,
        FromIndex = this._fromIndex,
        ToList = this._reorderableList,
        ToIndex = this._fromIndex
      };
      this._reorderableList.Refresh();
      this._reorderableList.OnElementAdded.Invoke(reorderableListEventStruct);
      if (!this.isValid)
        throw new Exception("Transfer is already Canceled.");
    }
    if ((UnityEngine.Object) this._fakeElement != (UnityEngine.Object) null)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this._fakeElement.gameObject);
      this._fakeElement = (RectTransform) null;
    }
    if ((UnityEngine.Object) this._displacedObject != (UnityEngine.Object) null)
      this.revertDisplacedElement();
    this._canvasGroup.blocksRaycasts = true;
  }

  private void RefreshSizes()
  {
    Vector2 vector2 = this._draggingObjectOriginalSize;
    if ((UnityEngine.Object) this._currentReorderableListRaycasted != (UnityEngine.Object) null && this._currentReorderableListRaycasted.IsDropable && this._currentReorderableListRaycasted.Content.childCount > 0 && this._currentReorderableListRaycasted.EqualizeSizesOnDrag)
    {
      Transform child = this._currentReorderableListRaycasted.Content.GetChild(0);
      if ((UnityEngine.Object) child != (UnityEngine.Object) null)
        vector2 = child.GetComponent<RectTransform>().rect.size;
    }
    this._draggingObject.sizeDelta = vector2;
    this._fakeElementLE.preferredHeight = this._draggingObjectLE.preferredHeight = vector2.y;
    this._fakeElementLE.preferredWidth = this._draggingObjectLE.preferredWidth = vector2.x;
    this._fakeElement.GetComponent<RectTransform>().sizeDelta = vector2;
  }

  public void Init(ReorderableList reorderableList)
  {
    this._reorderableList = reorderableList;
    this._rect = this.GetComponent<RectTransform>();
    this._canvasGroup = this.gameObject.GetOrAddComponent<CanvasGroup>();
  }
}
