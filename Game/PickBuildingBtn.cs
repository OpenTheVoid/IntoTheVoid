// Decompiled with JetBrains decompiler
// Type: PickBuildingBtn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Button))]
public class PickBuildingBtn : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  private GridSelector gridSelector;
  private RemoveMode removeMode;
  private ObjectPlacer objectPlacer;
  private ObjectSelector objectSelector;
  private bool dragAndDrop;
  private Button btn;
  [SerializeField]
  private Building buildingPrefab;

  private void Awake()
  {
    this.removeMode = Object.FindObjectOfType<RemoveMode>();
    this.btn = this.GetComponent<Button>();
  }

  private void Start()
  {
    this.objectPlacer = GridBuilder2Manager.Instance.ObjectPlacer;
    if ((bool) (Object) this.objectPlacer)
      this.dragAndDrop = this.objectPlacer.DragAndDrop;
    this.gridSelector = GridBuilder2Manager.Instance.GridSelector;
    this.objectSelector = GridBuilder2Manager.Instance.ObjectSelector;
    if ((bool) (Object) this.buildingPrefab)
      this.buildingPrefab.SaveStartChecks();
    if (this.dragAndDrop)
      return;
    this.btn.onClick.AddListener((UnityAction) (() => this.SetBuildObject()));
  }

  private void SetBuildObject()
  {
    if ((bool) (Object) this.removeMode)
    {
      this.removeMode.DisableRemoveMode();
      this.removeMode.ChangeText();
    }
    if ((bool) (Object) this.gridSelector)
    {
      this.gridSelector.ReturnAlreadyPlacedObjectOrDeselect();
      if ((bool) (Object) this.buildingPrefab)
      {
        this.buildingPrefab.ResetStartChecks();
        this.gridSelector.DragMove = false;
        this.gridSelector.SetGameObjectToPlace(this.buildingPrefab);
      }
    }
    if (!(bool) (Object) this.objectSelector || !(bool) (Object) this.objectSelector.SelectedObj)
      return;
    this.objectSelector.DeselectObject();
  }

  public void OnPointerDown(PointerEventData pointerData)
  {
    if (!this.objectPlacer.DragAndDrop || pointerData.button != PointerEventData.InputButton.Left)
      return;
    this.gridSelector.Dragging = true;
    this.SetBuildObject();
  }

  public void OnPointerUp(PointerEventData pointerData)
  {
    if (pointerData.button != PointerEventData.InputButton.Left)
      return;
    if (this.gridSelector.Dragging && !(bool) (Object) this.gridSelector.PreviewObj)
    {
      this.gridSelector.DeselectPreview();
      this.gridSelector.Dragging = false;
    }
    if (!this.gridSelector.Dragging || !(bool) (Object) this.gridSelector.PreviewObj || this.gridSelector.PreviewObj.activeSelf)
      return;
    this.gridSelector.DeselectPreview();
    this.gridSelector.Dragging = false;
  }
}
