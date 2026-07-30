// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.SelectionBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Canvas))]
[AddComponentMenu("UI/Extensions/Selection Box")]
public class SelectionBox : MonoBehaviour
{
  public Color color;
  public Sprite art;
  private Vector2 origin;
  public RectTransform selectionMask;
  private RectTransform boxRect;
  private IBoxSelectable[] selectables;
  private MonoBehaviour[] selectableGroup;
  private IBoxSelectable clickedBeforeDrag;
  private IBoxSelectable clickedAfterDrag;
  public SelectionBox.SelectionEvent onSelectionChange = new SelectionBox.SelectionEvent();

  private void ValidateCanvas()
  {
    CanvasScaler canvasScaler = this.gameObject.GetComponent<Canvas>().renderMode == RenderMode.ScreenSpaceOverlay ? this.gameObject.GetComponent<CanvasScaler>() : throw new Exception("SelectionBox component must be placed on a canvas in Screen Space Overlay mode.");
    if (!(bool) (UnityEngine.Object) canvasScaler || !canvasScaler.enabled || Mathf.Approximately(canvasScaler.scaleFactor, 1f) && canvasScaler.uiScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize)
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) canvasScaler);
    Debug.LogWarning((object) "SelectionBox component is on a gameObject with a Canvas Scaler component. As of now, Canvas Scalers without the default settings throw off the coordinates of the selection box. Canvas Scaler has been removed.");
  }

  private void SetSelectableGroup(IEnumerable<MonoBehaviour> behaviourCollection)
  {
    if (behaviourCollection == null)
    {
      this.selectableGroup = (MonoBehaviour[]) null;
    }
    else
    {
      List<MonoBehaviour> monoBehaviourList = new List<MonoBehaviour>();
      foreach (MonoBehaviour behaviour in behaviourCollection)
      {
        if (behaviour is IBoxSelectable)
          monoBehaviourList.Add(behaviour);
      }
      this.selectableGroup = monoBehaviourList.ToArray();
    }
  }

  private void CreateBoxRect()
  {
    GameObject gameObject = new GameObject();
    gameObject.name = "Selection Box";
    gameObject.transform.parent = this.transform;
    gameObject.AddComponent<Image>();
    this.boxRect = gameObject.transform as RectTransform;
  }

  private void ResetBoxRect()
  {
    Image component = this.boxRect.GetComponent<Image>();
    component.color = this.color;
    component.sprite = this.art;
    this.origin = Vector2.zero;
    this.boxRect.anchoredPosition = Vector2.zero;
    this.boxRect.sizeDelta = Vector2.zero;
    this.boxRect.anchorMax = Vector2.zero;
    this.boxRect.anchorMin = Vector2.zero;
    this.boxRect.pivot = Vector2.zero;
    this.boxRect.gameObject.SetActive(false);
  }

  private void BeginSelection()
  {
    if (!UIExtensionsInputManager.GetMouseButtonDown(0))
      return;
    this.boxRect.gameObject.SetActive(true);
    this.origin = new Vector2(UIExtensionsInputManager.MousePosition.x, UIExtensionsInputManager.MousePosition.y);
    if (!this.PointIsValidAgainstSelectionMask(this.origin))
    {
      this.ResetBoxRect();
    }
    else
    {
      this.boxRect.anchoredPosition = this.origin;
      MonoBehaviour[] monoBehaviourArray = this.selectableGroup != null ? this.selectableGroup : UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();
      List<IBoxSelectable> boxSelectableList = new List<IBoxSelectable>();
      foreach (MonoBehaviour monoBehaviour in monoBehaviourArray)
      {
        if (monoBehaviour is IBoxSelectable boxSelectable)
        {
          boxSelectableList.Add(boxSelectable);
          if (!UIExtensionsInputManager.GetKey(KeyCode.LeftShift))
            boxSelectable.selected = false;
        }
      }
      this.selectables = boxSelectableList.ToArray();
      this.clickedBeforeDrag = this.GetSelectableAtMousePosition();
    }
  }

  private bool PointIsValidAgainstSelectionMask(Vector2 screenPoint)
  {
    if (!(bool) (UnityEngine.Object) this.selectionMask)
      return true;
    Camera screenPointCamera = this.GetScreenPointCamera(this.selectionMask);
    return RectTransformUtility.RectangleContainsScreenPoint(this.selectionMask, screenPoint, screenPointCamera);
  }

  private IBoxSelectable GetSelectableAtMousePosition()
  {
    if (!this.PointIsValidAgainstSelectionMask((Vector2) UIExtensionsInputManager.MousePosition))
      return (IBoxSelectable) null;
    foreach (IBoxSelectable selectable in this.selectables)
    {
      RectTransform transform = selectable.transform as RectTransform;
      if ((bool) (UnityEngine.Object) transform)
      {
        Camera screenPointCamera = this.GetScreenPointCamera(transform);
        if (RectTransformUtility.RectangleContainsScreenPoint(transform, (Vector2) UIExtensionsInputManager.MousePosition, screenPointCamera))
          return selectable;
      }
      else
      {
        float magnitude = selectable.transform.GetComponent<Renderer>().bounds.extents.magnitude;
        if ((double) Vector2.Distance(this.GetScreenPointOfSelectable(selectable), (Vector2) UIExtensionsInputManager.MousePosition) <= (double) magnitude)
          return selectable;
      }
    }
    return (IBoxSelectable) null;
  }

  private void DragSelection()
  {
    if (!UIExtensionsInputManager.GetMouseButton(0) || !this.boxRect.gameObject.activeSelf)
      return;
    Vector2 vector2_1 = new Vector2(UIExtensionsInputManager.MousePosition.x, UIExtensionsInputManager.MousePosition.y);
    Vector2 vector2_2 = vector2_1 - this.origin;
    Vector2 origin = this.origin;
    if ((double) vector2_2.x < 0.0)
    {
      origin.x = vector2_1.x;
      vector2_2.x = -vector2_2.x;
    }
    if ((double) vector2_2.y < 0.0)
    {
      origin.y = vector2_1.y;
      vector2_2.y = -vector2_2.y;
    }
    this.boxRect.anchoredPosition = origin;
    this.boxRect.sizeDelta = vector2_2;
    foreach (IBoxSelectable selectable in this.selectables)
    {
      Vector3 pointOfSelectable = (Vector3) this.GetScreenPointOfSelectable(selectable);
      selectable.preSelected = RectTransformUtility.RectangleContainsScreenPoint(this.boxRect, (Vector2) pointOfSelectable, (Camera) null) && this.PointIsValidAgainstSelectionMask((Vector2) pointOfSelectable);
    }
    if (this.clickedBeforeDrag == null)
      return;
    this.clickedBeforeDrag.preSelected = true;
  }

  private void ApplySingleClickDeselection()
  {
    if (this.clickedBeforeDrag == null || this.clickedAfterDrag == null || !this.clickedBeforeDrag.selected || !((UnityEngine.Object) this.clickedBeforeDrag.transform == (UnityEngine.Object) this.clickedAfterDrag.transform))
      return;
    this.clickedBeforeDrag.selected = false;
    this.clickedBeforeDrag.preSelected = false;
  }

  private void ApplyPreSelections()
  {
    foreach (IBoxSelectable selectable in this.selectables)
    {
      if (selectable.preSelected)
      {
        selectable.selected = true;
        selectable.preSelected = false;
      }
    }
  }

  private Vector2 GetScreenPointOfSelectable(IBoxSelectable selectable)
  {
    RectTransform transform = selectable.transform as RectTransform;
    return (bool) (UnityEngine.Object) transform ? RectTransformUtility.WorldToScreenPoint(this.GetScreenPointCamera(transform), selectable.transform.position) : (Vector2) Camera.main.WorldToScreenPoint(selectable.transform.position);
  }

  private Camera GetScreenPointCamera(RectTransform rectTransform)
  {
    RectTransform rectTransform1 = rectTransform;
    Canvas canvas;
    do
    {
      canvas = rectTransform1.GetComponent<Canvas>();
      if ((bool) (UnityEngine.Object) canvas && !canvas.isRootCanvas)
        canvas = (Canvas) null;
      rectTransform1 = (RectTransform) rectTransform1.parent;
    }
    while ((UnityEngine.Object) canvas == (UnityEngine.Object) null);
    switch (canvas.renderMode)
    {
      case RenderMode.ScreenSpaceOverlay:
        return (Camera) null;
      case RenderMode.ScreenSpaceCamera:
        return !(bool) (UnityEngine.Object) canvas.worldCamera ? Camera.main : canvas.worldCamera;
      default:
        return Camera.main;
    }
  }

  public IBoxSelectable[] GetAllSelected()
  {
    if (this.selectables == null)
      return new IBoxSelectable[0];
    List<IBoxSelectable> boxSelectableList = new List<IBoxSelectable>();
    foreach (IBoxSelectable selectable in this.selectables)
    {
      if (selectable.selected)
        boxSelectableList.Add(selectable);
    }
    return boxSelectableList.ToArray();
  }

  private void EndSelection()
  {
    if (!UIExtensionsInputManager.GetMouseButtonUp(0) || !this.boxRect.gameObject.activeSelf)
      return;
    this.clickedAfterDrag = this.GetSelectableAtMousePosition();
    this.ApplySingleClickDeselection();
    this.ApplyPreSelections();
    this.ResetBoxRect();
    this.onSelectionChange.Invoke(this.GetAllSelected());
  }

  private void Start()
  {
    this.ValidateCanvas();
    this.CreateBoxRect();
    this.ResetBoxRect();
  }

  private void Update()
  {
    this.BeginSelection();
    this.DragSelection();
    this.EndSelection();
  }

  public class SelectionEvent : UnityEvent<IBoxSelectable[]>
  {
  }
}
