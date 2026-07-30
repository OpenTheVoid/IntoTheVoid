// Decompiled with JetBrains decompiler
// Type: ObjectSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class ObjectSelector : MonoBehaviour
{
  private Ray ray;
  private RaycastHit hit;
  private float left;
  private float top;
  private float right;
  private float bottom;
  private float cellSize;
  private RectTransform cornerImage;
  private Vector2 widthHeight;
  private Vector2 canvasPos;
  private float width;
  private float height;
  private float distance;
  private bool adjusting;
  private bool reset;
  private bool hovered;
  private bool previewObj;
  private bool dragMove;
  private bool dragAfterSelect;
  private GameObject hoveredObject;
  private GameObject previousHoveredObject;
  private GridSelector gridSelector;
  private GridObjectOptions gridObjectOptions;
  private ObjectRemover objectRemover;
  private GridSquare gridSquare;
  private GameObject selectedObj;
  [SerializeField]
  private Material selectedMaterial;
  [SerializeField]
  private Material hoveredMaterial;
  [SerializeField]
  private Canvas selectorCanvas;
  [SerializeField]
  private bool hideCanvasOnPreview;
  [SerializeField]
  private float selectorCanvasHeight;
  [SerializeField]
  private bool smoothCornerAdjust;
  [SerializeField]
  private float cornerMoveSpeedPerSecond;
  [SerializeField]
  private float cornerAdjustPadding;

  public Material SelectedMaterial
  {
    get => this.selectedMaterial;
    set => this.selectedMaterial = value;
  }

  public GameObject SelectedObj => this.selectedObj;

  public Canvas SelectorCanvas => this.selectorCanvas;

  public float SelectorCanvasHeight => this.selectorCanvasHeight;

  public bool HideCanvasOnPreview => this.hideCanvasOnPreview;

  public GameObject HoveredObject
  {
    set => this.hoveredObject = value;
  }

  public bool PreviewObj
  {
    get => this.previewObj;
    set => this.previewObj = value;
  }

  private void Awake()
  {
    this.gridSquare = Object.FindObjectOfType<GridSquare>();
    if (!(bool) (Object) this.gridSquare)
      return;
    this.cellSize = this.gridSquare.CellSize;
  }

  private void Start()
  {
    this.gridSelector = GridBuilder2Manager.Instance.GridSelector;
    this.objectRemover = GridBuilder2Manager.Instance.ObjectRemover;
    this.gridObjectOptions = GridBuilder2Manager.Instance.GridObjectOptions;
    if ((bool) (Object) this.gridObjectOptions)
    {
      this.dragMove = this.gridObjectOptions.DragMove;
      this.dragAfterSelect = this.gridObjectOptions.DragAfterSelect;
    }
    if (!(bool) (Object) this.selectorCanvas)
      return;
    this.ResetCanvas();
  }

  private void Update()
  {
    this.ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    if ((bool) (Object) this.gridSelector && !(bool) (Object) this.gridSelector.SelectedGameObjectToPlace)
    {
      if (Physics.Raycast(this.ray, out this.hit))
      {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
          GridObject component = this.hit.collider.GetComponent<GridObject>();
          if ((bool) (Object) component)
          {
            if ((Object) component.gameObject != (Object) this.selectedObj && (bool) (Object) this.selectedObj)
              this.DeselectObject();
            if ((bool) (Object) this.objectRemover && this.objectRemover.enabled)
              return;
            if (this.CheckForBuildingStatus())
            {
              if (!(bool) (Object) this.selectedObj)
              {
                if (!this.dragMove || this.dragAfterSelect)
                {
                  if ((bool) (Object) this.gridObjectOptions)
                  {
                    if ((double) this.gridObjectOptions.MoveTimeout == 0.0)
                    {
                      this.selectedObj = this.hit.collider.gameObject;
                      this.SelectObject(this.selectedObj);
                    }
                  }
                  else
                  {
                    this.selectedObj = this.hit.collider.gameObject;
                    this.SelectObject(this.selectedObj);
                  }
                }
                else if (!this.dragAfterSelect)
                {
                  this.selectedObj = this.hit.collider.gameObject;
                  this.gridObjectOptions.SelectedObject = this.selectedObj;
                  this.gridObjectOptions.DragMoveStart();
                }
              }
              else if (this.dragAfterSelect && this.dragMove)
              {
                if ((bool) (Object) this.selectedObj)
                {
                  this.selectedObj = this.hit.collider.gameObject;
                  this.SelectObject(this.selectedObj);
                  this.selectedObj = this.hit.collider.gameObject;
                  this.gridObjectOptions.SelectedObject = this.selectedObj;
                  this.gridObjectOptions.DragMoveStart();
                }
                else
                {
                  this.selectedObj = this.hit.collider.gameObject;
                  this.SelectObject(this.selectedObj);
                }
              }
            }
          }
          else if (!EventSystem.current.IsPointerOverGameObject())
          {
            this.DeselectObject();
            this.ResetCanvas();
          }
        }
        if ((bool) (Object) this.hoveredMaterial || (bool) (Object) this.selectorCanvas)
        {
          if (!EventSystem.current.IsPointerOverGameObject())
          {
            if ((bool) (Object) this.hit.collider.gameObject.GetComponent<GridObject>())
            {
              if (!this.hovered)
              {
                this.previousHoveredObject = this.hit.collider.gameObject;
                this.IsHovered();
                this.hovered = true;
                if ((bool) (Object) this.selectorCanvas)
                {
                  this.cornerImage = this.selectorCanvas.transform.GetChild(0).GetComponent<RectTransform>();
                  this.ShowCanvas();
                  this.GetObjectWidthHeight(this.GetGridObjectCheckPositions());
                  this.AdjustCanvasImage();
                }
              }
              if ((bool) (Object) this.previousHoveredObject && (Object) this.previousHoveredObject != (Object) this.hit.collider.gameObject)
              {
                if ((Object) this.previousHoveredObject != (Object) this.selectedObj)
                {
                  this.ApplyOriginalMaterial(this.previousHoveredObject);
                  this.hovered = false;
                }
                else
                  this.hovered = false;
              }
            }
            else if ((Object) this.previousHoveredObject != (Object) null)
            {
              if (this.hovered && (Object) this.selectedObj != (Object) this.hoveredObject)
              {
                this.ApplyOriginalMaterial(this.previousHoveredObject);
                this.ResetCanvas();
              }
              if ((bool) (Object) this.selectedObj && !this.reset)
                this.ResetCanvas();
            }
            else
              this.ResetCanvas();
          }
          else
          {
            if ((Object) this.previousHoveredObject != (Object) null && this.hovered && (Object) this.selectedObj != (Object) this.hoveredObject)
            {
              this.ApplyOriginalMaterial(this.previousHoveredObject);
              this.ResetCanvas();
            }
            if ((Object) this.selectedObj != (Object) null && !(bool) (Object) this.hit.collider.gameObject.GetComponent<GridObject>())
              this.ResetCanvas();
          }
        }
      }
      else if ((Object) this.previousHoveredObject != (Object) null && this.hovered)
      {
        this.ApplyOriginalMaterial(this.previousHoveredObject);
        this.ResetCanvas();
        this.HideCanvas();
      }
    }
    if (!(bool) (Object) this.cornerImage || !this.adjusting)
      return;
    this.cornerImage.sizeDelta = Vector2.MoveTowards(this.cornerImage.sizeDelta, this.widthHeight, this.distance / this.cornerMoveSpeedPerSecond * Time.deltaTime);
    if (!(this.cornerImage.sizeDelta == this.widthHeight))
      return;
    this.adjusting = false;
  }

  public void HideCanvas()
  {
    if (!(bool) (Object) this.selectorCanvas)
      return;
    this.selectorCanvas.gameObject.SetActive(false);
  }

  public void ShowCanvas()
  {
    if (!(bool) (Object) this.selectorCanvas)
      return;
    this.selectorCanvas.gameObject.SetActive(true);
  }

  public void ResetCanvas()
  {
    if (this.reset || !(bool) (Object) this.selectorCanvas || EventSystem.current.IsPointerOverGameObject())
      return;
    this.width = this.cellSize;
    this.height = this.cellSize;
    this.widthHeight = new Vector2(this.width + this.cornerAdjustPadding, this.height + this.cornerAdjustPadding);
    this.cornerImage = this.selectorCanvas.transform.GetChild(0).GetComponent<RectTransform>();
    if (!this.smoothCornerAdjust)
    {
      this.cornerImage.sizeDelta = new Vector2(this.width + this.cornerAdjustPadding, this.height + this.cornerAdjustPadding);
    }
    else
    {
      this.CalcDistance();
      this.adjusting = true;
    }
    this.hovered = false;
    this.previewObj = false;
    this.reset = true;
  }

  private void CalcDistance()
  {
    this.distance = Vector2.Distance(this.cornerImage.sizeDelta, this.widthHeight);
  }

  public void AdjustCanvasImage()
  {
    this.widthHeight = new Vector2(this.width + this.cornerAdjustPadding, this.height + this.cornerAdjustPadding);
    this.selectorCanvas.transform.position = new Vector3(this.canvasPos.x, this.selectorCanvasHeight + this.gridSelector.transform.position.y, this.canvasPos.y);
    if (this.smoothCornerAdjust)
    {
      this.CalcDistance();
      this.adjusting = true;
    }
    else
      this.cornerImage.sizeDelta = this.widthHeight;
    this.reset = false;
  }

  private List<Vector3> GetGridObjectCheckPositions()
  {
    if (this.hoveredObject.GetComponent<GridObject>().data.CheckPositions != null)
      return this.hoveredObject.GetComponent<GridObject>().data.CheckPositions;
    return new List<Vector3>()
    {
      this.hoveredObject.GetComponent<GridObject>().data.Position
    };
  }

  public Vector2 GetObjectWidthHeight(List<Vector3> checkPosList)
  {
    if (checkPosList.Count > 0)
    {
      this.left = checkPosList[0].x;
      this.right = checkPosList[0].x;
      this.top = checkPosList[0].z;
      this.bottom = checkPosList[0].z;
      foreach (Vector3 checkPos in checkPosList)
      {
        if ((double) checkPos.x < (double) this.left)
          this.left = checkPos.x;
        if ((double) checkPos.x > (double) this.right)
          this.right = checkPos.x;
        if ((double) checkPos.z > (double) this.top)
          this.top = checkPos.z;
        if ((double) checkPos.z < (double) this.bottom)
          this.bottom = checkPos.z;
      }
      this.GetCanvasPos();
      this.width = Mathf.Abs(this.left - this.right) + 1f;
      this.height = Mathf.Abs(this.top - this.bottom) + 1f;
    }
    else
    {
      this.width = this.cellSize;
      this.height = this.cellSize;
    }
    return new Vector2(this.width, this.height);
  }

  private Vector2 GetCanvasPos()
  {
    this.canvasPos = new Vector2((float) (((double) this.left + (double) this.right) * 0.5), (float) (((double) this.top + (double) this.bottom) * 0.5));
    return this.canvasPos;
  }

  private bool CheckForBuildingStatus()
  {
    bool flag = true;
    if ((bool) (Object) this.selectedObj && (bool) (Object) this.selectedObj.GetComponent<GridObject>())
      flag = this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining <= 0;
    if ((bool) (Object) this.hit.collider.gameObject.GetComponent<GridObject>())
      flag = this.hit.collider.gameObject.GetComponent<GridObject>().data.BuildTimeRemaining <= 0;
    return flag;
  }

  private void IsHovered()
  {
    if (!(bool) (Object) this.gridSelector)
      return;
    this.hoveredObject = this.hit.collider.gameObject;
    if (!(bool) (Object) this.hoveredMaterial || !((Object) this.selectedObj != (Object) this.hoveredObject) || !this.CheckForBuildingStatus())
      return;
    this.gridSelector.ChangeObjMat(this.hoveredObject, this.hoveredMaterial);
    ObjectSelector.CallOnBuildingOverInt(this.hoveredObject);
  }

  public void DeselectObject()
  {
    if ((bool) (Object) this.selectedObj)
    {
      if ((bool) (Object) this.selectedMaterial && this.CheckForBuildingStatus())
        this.ApplyOriginalMaterial(this.selectedObj);
      ObjectSelector.CallOnBuildingDeselectInt(this.selectedObj);
    }
    if ((bool) (Object) this.gridObjectOptions)
      this.gridObjectOptions.CloseMenu();
    this.selectedObj = (GameObject) null;
  }

  public void SelectObject(GameObject selectedObj)
  {
    if ((Object) selectedObj != (Object) this.selectedObj)
      this.selectedObj = selectedObj;
    if (EventSystem.current.IsPointerOverGameObject())
      return;
    if ((bool) (Object) this.selectedMaterial && (bool) (Object) this.gridSelector)
      this.gridSelector.ChangeObjMat(selectedObj, this.selectedMaterial);
    if ((bool) (Object) this.gridObjectOptions)
    {
      this.gridObjectOptions.SelectedObject = this.selectedObj;
      ObjectSelector.CallOnBuildingSelectInt(this.selectedObj);
      this.gridObjectOptions.OpenMenu(selectedObj.transform.position, selectedObj);
      if ((bool) (Object) this.selectorCanvas && (bool) (Object) selectedObj.GetComponent<GridObject>())
      {
        this.GetObjectWidthHeight(selectedObj.GetComponent<GridObject>().data.CheckPositions);
        this.AdjustCanvasImage();
      }
    }
    this.hovered = false;
  }

  private void ApplyOriginalMaterial(GameObject obj)
  {
    if (!(bool) (Object) obj.GetComponent<GridObject>() || obj.GetComponent<GridObject>().data.BuildTimeRemaining > 0)
      return;
    obj.GetComponent<GridObject>().ReapplyOriginalMaterials();
    ObjectSelector.CallOnBuildingExitInt(obj);
    this.hovered = false;
  }

  private static void CallOnBuildingSelectInt(GameObject selectedObj)
  {
    foreach (IOnBuildingSelect component in selectedObj.GetComponents<IOnBuildingSelect>())
      component.OnSelect(selectedObj);
  }

  private static void CallOnBuildingDeselectInt(GameObject deselectedObj)
  {
    foreach (IOnBuildingDeselect component in deselectedObj.GetComponents<IOnBuildingDeselect>())
      component.OnDeselect(deselectedObj);
  }

  private static void CallOnBuildingOverInt(GameObject overObj)
  {
    foreach (IOnBuildingOver component in overObj.GetComponents<IOnBuildingOver>())
      component.OnBuildingOver(overObj);
  }

  private static void CallOnBuildingExitInt(GameObject exitObj)
  {
    foreach (IOnBuildingExit component in exitObj.GetComponents<IOnBuildingExit>())
      component.OnBuildingExit(exitObj);
  }
}
