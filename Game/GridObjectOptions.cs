// Decompiled with JetBrains decompiler
// Type: GridObjectOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class GridObjectOptions : MonoBehaviour
{
  private GridSelector gridSelector;
  private ObjectPlacer objectPlacer;
  private ObjectRemover objectRemover;
  private ObjectSelector objectSelector;
  private GameObject selectedObj;
  private bool moving;
  private float moveTimeout;
  [Tooltip("Make sure to link up your camera to the canvas in world space and link your grid object options function to the relevent button")]
  [SerializeField]
  private GameObject menuCanvas;
  [SerializeField]
  private float menuHover;
  [SerializeField]
  private bool dragMove;
  [SerializeField]
  private bool dragAfterSelect;
  [SerializeField]
  private Material upgradeMaterial;
  [SerializeField]
  private bool swapMeshBeforeUpgrade;

  public GameObject SelectedObject
  {
    set => this.selectedObj = value;
  }

  public bool DragMove => this.dragMove;

  public bool Moving => this.moving;

  public bool DragAfterSelect => this.dragAfterSelect;

  public GameObject MenuCanvas => this.menuCanvas;

  public float MoveTimeout => this.moveTimeout;

  private void Awake()
  {
  }

  private void Start()
  {
    this.gridSelector = GridBuilder2Manager.Instance.GridSelector;
    this.objectPlacer = GridBuilder2Manager.Instance.ObjectPlacer;
    this.objectRemover = GridBuilder2Manager.Instance.ObjectRemover;
    this.objectSelector = GridBuilder2Manager.Instance.ObjectSelector;
  }

  private void Update()
  {
    if (this.dragMove && (bool) (Object) this.gridSelector && (bool) (Object) this.gridSelector.SelectedGameObjectToPlace && this.moving && Input.GetMouseButtonUp(0))
      this.DragMoveEnd();
    if (this.moving)
      return;
    if ((double) this.moveTimeout > 0.0)
      this.moveTimeout -= Time.deltaTime;
    else
      this.moveTimeout = 0.0f;
  }

  public void OpenMenu(Vector3 pos, GameObject obj)
  {
    if (!(bool) (Object) this.menuCanvas)
      return;
    this.menuCanvas.SetActive(true);
    this.menuCanvas.transform.position = new Vector3(pos.x, pos.y + (this.objectPlacer.GetObjectHeight(obj) + this.menuHover), pos.z);
  }

  public void CloseMenu()
  {
    if (!(bool) (Object) this.menuCanvas)
      return;
    this.menuCanvas.SetActive(false);
  }

  public void Move()
  {
    if (!(bool) (Object) this.selectedObj || !(bool) (Object) this.selectedObj.GetComponent<GridObject>() || !(bool) (Object) this.objectPlacer || !(bool) (Object) this.objectRemover || !(bool) (Object) this.gridSelector)
      return;
    this.moving = true;
    this.moveTimeout = 0.0f;
    GridObject.Data data = this.selectedObj.GetComponent<GridObject>().data;
    this.objectRemover.UnblockCells(data.CheckPositions, data.GridSquare);
    if ((bool) (Object) this.objectPlacer && this.objectPlacer.HideCellsUnderPlacedObj)
      this.objectPlacer.ShowRemovedObjCells(data.GridSquare, data.CheckPositions);
    this.gridSelector.SetGameObjectToPlace(this.selectedObj.GetComponent<Building>());
    this.CloseMenu();
    this.objectPlacer.MovedObjEvent.AddListener((UnityAction) (() =>
    {
      this.moveTimeout = 0.1f;
      this.moving = false;
      this.objectSelector.DeselectObject();
    }));
  }

  public void DragMoveStart()
  {
    if (!(bool) (Object) this.selectedObj || !(bool) (Object) this.selectedObj.GetComponent<GridObject>() || !(bool) (Object) this.objectPlacer || !(bool) (Object) this.objectRemover || !(bool) (Object) this.gridSelector)
      return;
    this.gridSelector.DragMove = true;
    this.moving = true;
    GridObject.Data data = this.selectedObj.GetComponent<GridObject>().data;
    this.objectRemover.UnblockCells(data.CheckPositions, data.GridSquare);
    if (this.objectPlacer.HideCellsUnderPlacedObj)
      this.objectPlacer.ShowRemovedObjCells(data.GridSquare, data.CheckPositions);
    this.gridSelector.SetGameObjectToPlace(this.selectedObj.GetComponent<Building>());
    this.CloseMenu();
  }

  public void DragMoveEnd()
  {
    if (!(bool) (Object) this.objectPlacer || !(bool) (Object) this.objectRemover || !(bool) (Object) this.gridSelector)
      return;
    this.gridSelector.PlaceObjectIfEmpty(this.gridSelector.CurrentGrid);
    if ((bool) (Object) this.selectedObj && (Object) this.objectSelector.SelectedMaterial != (Object) null)
      this.selectedObj.GetComponent<GridObject>().ReapplyOriginalMaterials();
    this.objectSelector.DeselectObject();
    this.moving = false;
    this.gridSelector.DragMove = false;
  }

  public void StartUpgrade() => this.StartCoroutine(this.Upgrade());

  private IEnumerator Upgrade()
  {
    if ((bool) (Object) this.objectPlacer && (bool) (Object) this.objectRemover && (bool) (Object) this.gridSelector && (bool) (Object) this.selectedObj && (bool) (Object) this.selectedObj.GetComponent<UpgradeData>())
    {
      UpgradeData upgradeData = this.selectedObj.GetComponent<UpgradeData>();
      if (upgradeData.UpgradePrefabs.Count > upgradeData.CurrentUpgradeLevel - 1)
      {
        GameObject upgradePrefab = upgradeData.UpgradePrefabs[upgradeData.CurrentUpgradeLevel - 1];
        MeshFilter meshFilter = this.selectedObj.GetComponent<MeshFilter>();
        MeshRenderer meshRend = this.selectedObj.GetComponent<MeshRenderer>();
        MeshFilter upgradeMeshFilter = (MeshFilter) null;
        MeshRenderer upgradeMeshRend = (MeshRenderer) null;
        if ((bool) (Object) upgradeData.UpgradePrefabs[upgradeData.CurrentUpgradeLevel - 1])
        {
          upgradeMeshFilter = upgradePrefab.GetComponent<MeshFilter>();
          upgradeMeshRend = upgradePrefab.GetComponent<MeshRenderer>();
        }
        this.CloseMenu();
        GameObject timerCanvas = (GameObject) null;
        if (upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1] > 0 && (bool) (Object) this.objectPlacer.TimerCanvas)
        {
          if (this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining == -1 || this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining == 0)
            this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining = upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1];
          timerCanvas = this.objectPlacer.CreateTimerCanvas(upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1], this.selectedObj, this.selectedObj.GetComponent<GridObject>());
        }
        if (this.swapMeshBeforeUpgrade)
        {
          if ((Object) this.selectedObj != (Object) null && (bool) (Object) upgradeData.UpgradePrefabs[upgradeData.CurrentUpgradeLevel - 1])
          {
            meshFilter.sharedMesh = upgradeMeshFilter.sharedMesh;
            meshRend.sharedMaterials = upgradeMeshRend.sharedMaterials;
          }
          if ((bool) (Object) this.upgradeMaterial)
            this.gridSelector.ChangeObjMat(this.selectedObj, this.upgradeMaterial);
          if (this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining < upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1])
            yield return (object) new WaitForSeconds((float) this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining);
          else
            yield return (object) new WaitForSeconds((float) upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1]);
          if ((Object) timerCanvas != (Object) null)
            Object.Destroy((Object) timerCanvas);
          if ((Object) this.selectedObj != (Object) null)
          {
            meshRend.gameObject.GetComponent<GridObject>().data.BuildTimeRemaining = -1;
            meshRend.gameObject.GetComponent<GridObject>().ReapplyOriginalMaterials();
          }
        }
        else
        {
          if ((bool) (Object) this.upgradeMaterial)
            this.gridSelector.ChangeObjMat(this.selectedObj, this.upgradeMaterial);
          if (this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining < upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1])
            yield return (object) new WaitForSeconds((float) this.selectedObj.GetComponent<GridObject>().data.BuildTimeRemaining);
          else
            yield return (object) new WaitForSeconds((float) upgradeData.UpgradeTimes[upgradeData.CurrentUpgradeLevel - 1]);
          if ((Object) timerCanvas != (Object) null)
            Object.Destroy((Object) timerCanvas);
          if ((Object) this.selectedObj != (Object) null)
          {
            meshRend.gameObject.GetComponent<GridObject>().data.BuildTimeRemaining = -1;
            if ((bool) (Object) upgradeData.UpgradePrefabs[upgradeData.CurrentUpgradeLevel - 1])
            {
              meshFilter.sharedMesh = upgradeMeshFilter.sharedMesh;
              meshRend.sharedMaterials = upgradeMeshRend.sharedMaterials;
            }
          }
        }
        if ((Object) meshRend.gameObject == (Object) this.selectedObj)
          this.objectSelector.DeselectObject();
        ++upgradeData.CurrentUpgradeLevel;
        ++meshRend.gameObject.GetComponent<GridObject>().data.UpgradeLevel;
        meshFilter = (MeshFilter) null;
        meshRend = (MeshRenderer) null;
        upgradeMeshFilter = (MeshFilter) null;
        upgradeMeshRend = (MeshRenderer) null;
        timerCanvas = (GameObject) null;
      }
      upgradeData = (UpgradeData) null;
    }
  }
}
