// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ReorderableList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[DisallowMultipleComponent]
[AddComponentMenu("UI/Extensions/Re-orderable list")]
public class ReorderableList : MonoBehaviour
{
  [Tooltip("Child container with re-orderable items in a layout group")]
  public LayoutGroup ContentLayout;
  [Tooltip("Parent area to draw the dragged element on top of containers. Defaults to the root Canvas")]
  public RectTransform DraggableArea;
  [Tooltip("Can items be dragged from the container?")]
  public bool IsDraggable = true;
  [Tooltip("Should the draggable components be removed or cloned?")]
  public bool CloneDraggedObject;
  [Tooltip("Can new draggable items be dropped in to the container?")]
  public bool IsDropable = true;
  [Tooltip("Should dropped items displace a current item if the list is full?\n Depending on the dropped items origin list, the displaced item may be added, dropped in space or deleted.")]
  public bool IsDisplacable;
  [Tooltip("Should items being dragged over this list have their sizes equalized?")]
  public bool EqualizeSizesOnDrag;
  public int maxItems = int.MaxValue;
  [Header("UI Re-orderable Events")]
  public ReorderableList.ReorderableListHandler OnElementDropped = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementGrabbed = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementRemoved = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementAdded = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementDisplacedFrom = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementDisplacedTo = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementDisplacedFromReturned = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementDisplacedToReturned = new ReorderableList.ReorderableListHandler();
  public ReorderableList.ReorderableListHandler OnElementDroppedWithMaxItems = new ReorderableList.ReorderableListHandler();
  private RectTransform _content;
  private ReorderableListContent _listContent;

  public RectTransform Content
  {
    get
    {
      if ((UnityEngine.Object) this._content == (UnityEngine.Object) null)
        this._content = this.ContentLayout.GetComponent<RectTransform>();
      return this._content;
    }
  }

  private Canvas GetCanvas()
  {
    Transform transform = this.transform;
    Canvas canvas = (Canvas) null;
    int num = 100;
    for (int index = 0; (UnityEngine.Object) canvas == (UnityEngine.Object) null && index < num; ++index)
    {
      canvas = transform.gameObject.GetComponent<Canvas>();
      if ((UnityEngine.Object) canvas == (UnityEngine.Object) null)
        transform = transform.parent;
    }
    return canvas;
  }

  public void Refresh()
  {
    this._listContent = this.ContentLayout.gameObject.GetOrAddComponent<ReorderableListContent>();
    this._listContent.Init(this);
  }

  private void Start()
  {
    if ((UnityEngine.Object) this.ContentLayout == (UnityEngine.Object) null)
    {
      Debug.LogError((object) ("You need to have a child LayoutGroup content set for the list: " + this.name), (UnityEngine.Object) this.gameObject);
    }
    else
    {
      if ((UnityEngine.Object) this.DraggableArea == (UnityEngine.Object) null)
        this.DraggableArea = this.transform.root.GetComponentInChildren<Canvas>().GetComponent<RectTransform>();
      if (this.IsDropable && !(bool) (UnityEngine.Object) this.GetComponent<Graphic>())
        Debug.LogError((object) $"You need to have a Graphic control (such as an Image) for the list [{this.name}] to be droppable", (UnityEngine.Object) this.gameObject);
      else
        this.Refresh();
    }
  }

  public void TestReOrderableListTarget(ReorderableList.ReorderableListEventStruct item)
  {
    Debug.Log((object) "Event Received");
    Debug.Log((object) $"Hello World, is my item a clone? [{item.IsAClone.ToString()}]");
  }

  [Serializable]
  public struct ReorderableListEventStruct
  {
    public GameObject DroppedObject;
    public int FromIndex;
    public ReorderableList FromList;
    public bool IsAClone;
    public GameObject SourceObject;
    public int ToIndex;
    public ReorderableList ToList;

    public void Cancel()
    {
      this.SourceObject.GetComponent<ReorderableListElement>().isValid = false;
    }
  }

  [Serializable]
  public class ReorderableListHandler : UnityEvent<ReorderableList.ReorderableListEventStruct>
  {
  }
}
