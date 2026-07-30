// Decompiled with JetBrains decompiler
// Type: ObjectPlacer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
public class ObjectPlacer : MonoBehaviour
{
  [SerializeField]
  private ObjectPlacer.PlacementType placementType;
  [SerializeField]
  private float placementHeight;
  [SerializeField]
  private bool overwrite;
  [SerializeField]
  private bool hideCellsUnderPlacedObj;
  [SerializeField]
  private Material buildMaterial;
  [SerializeField]
  private GameObject timerCanvas;
  [SerializeField]
  private float canvasHeight;
  private UnityEvent movedObjEvent = new UnityEvent();
  private GridSelector gridSelector;

  public UnityEvent MovedObjEvent => this.movedObjEvent;

  public bool HideCellsUnderPlacedObj => this.hideCellsUnderPlacedObj;

  public bool Overwrite => this.overwrite;

  public GameObject TimerCanvas => this.timerCanvas;

  public float PlacementHeight => this.placementHeight;

  public bool PlaceOne => this.placementType == ObjectPlacer.PlacementType.PlaceOne;

  public bool PlaceMultiple => this.placementType == ObjectPlacer.PlacementType.PlaceMultiple;

  public bool DragBuild => this.placementType == ObjectPlacer.PlacementType.DragBuild;

  public bool DragAndDrop => this.placementType == ObjectPlacer.PlacementType.DragAndDrop;

  private void Awake() => this.gridSelector = GridBuilder2Manager.Instance.GridSelector;

  private void Start()
  {
  }

  public void TpsPlaceObject(
    GameObject obj,
    GridObject.Data gridObjectData,
    int layer,
    Action<BeObject> OnCreateSuccess)
  {
    Vector3 vector3;
    Quaternion quaternion;
    if (gridObjectData.MoveOnPoints)
    {
      vector3 = gridObjectData.Position - new Vector3(this.gridSelector.SelectedCellSize * 0.5f, 0.0f, this.gridSelector.SelectedCellSize * 0.5f) + new Vector3(0.0f, this.placementHeight, 0.0f);
      quaternion = Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f);
    }
    else
    {
      vector3 = gridObjectData.Position + new Vector3(0.0f, this.placementHeight, 0.0f);
      quaternion = Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f);
    }
    this.gridSelector.StartBuildFunc(vector3, quaternion, (CreateBeObjectSuccessCallback) (beObject =>
    {
      GameObject gameObject = beObject.gameObject;
      gameObject.name = obj.name;
      Building.ObjectSize objectSizeInstance = this.gridSelector.CreateObjectSizeInstance(gridObjectData);
      GridObject gridObject = gameObject.AddComponent<GridObject>();
      gridObject.data = gridObjectData;
      gridObject.data.ObjSize = objectSizeInstance;
      gridObjectData.GridSquare.Loaded = false;
      ObjectStorage.AddTypeObject(gridObjectData.PrefabId, gameObject);
      ObjectStorage.GOInstanceList.Add(gridObjectData.InstanceId, gameObject);
      ObjectPlacer.CallOnBuildingPlaceInt(gameObject);
      this.gridSelector.ResetBuildMaterials(beObject.gameObject);
      OnCreateSuccess(beObject);
    }));
  }

  public GameObject PlaceObject(GameObject obj, GridObject.Data gridObjectData, int layer)
  {
    LogManager.LogError("[建造系统] 废弃的接口, @Lqh>>>>>>>>>>>>>>>>>>>>>>>>>>>");
    GameObject placedObj = !gridObjectData.MoveOnPoints ? UnityEngine.Object.Instantiate<GameObject>(obj, gridObjectData.Position + new Vector3(0.0f, this.placementHeight, 0.0f), Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f)) : UnityEngine.Object.Instantiate<GameObject>(obj, gridObjectData.Position - new Vector3(this.gridSelector.SelectedCellSize * 0.5f, 0.0f, this.gridSelector.SelectedCellSize * 0.5f) + new Vector3(0.0f, this.placementHeight, 0.0f), Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f));
    if ((bool) (UnityEngine.Object) obj.GetComponent<UpgradeData>())
    {
      UpgradeData component = obj.GetComponent<UpgradeData>();
      if (gridObjectData.UpgradeLevel > 1 && (bool) (UnityEngine.Object) component.UpgradePrefabs[component.CurrentUpgradeLevel - 1])
      {
        placedObj.GetComponent<MeshFilter>().sharedMesh = component.UpgradePrefabs[gridObjectData.UpgradeLevel - 2].GetComponent<MeshFilter>().sharedMesh;
        placedObj.GetComponent<MeshRenderer>().sharedMaterials = component.UpgradePrefabs[gridObjectData.UpgradeLevel - 2].GetComponent<MeshRenderer>().sharedMaterials;
      }
    }
    placedObj.name = obj.name;
    Building.ObjectSize objectSizeInstance = this.gridSelector.CreateObjectSizeInstance(gridObjectData);
    GridObject gridObject = placedObj.AddComponent<GridObject>();
    gridObject.data = gridObjectData;
    gridObject.data.ObjSize = objectSizeInstance;
    placedObj.layer = layer;
    foreach (Component componentsInChild in placedObj.GetComponentsInChildren<Transform>())
      componentsInChild.gameObject.layer = layer;
    placedObj.transform.parent = gridObjectData.GridSquare.GridObjectContainer.transform;
    gridObjectData.GridSquare.Loaded = false;
    ObjectStorage.AddTypeObject(gridObjectData.PrefabId, placedObj);
    ObjectStorage.GOInstanceList.Add(gridObjectData.InstanceId, placedObj);
    ObjectPlacer.CallOnBuildingPlaceInt(placedObj);
    return placedObj;
  }

  public GameObject PlaceObject(GameObject obj, Vector3 pos, GridSquare grid, int layer)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(obj, pos + new Vector3(0.0f, this.placementHeight, 0.0f), Quaternion.Euler(0.0f, obj.transform.rotation.eulerAngles.y, 0.0f));
    gameObject.name = obj.name;
    GridObject gridObject = gameObject.AddComponent<GridObject>();
    gridObject.data = new GridObject.Data();
    gridObject.data.Position = new Vector3(gameObject.transform.position.x, 0.0f, gameObject.transform.position.z);
    gridObject.data.GridSquare = grid;
    gameObject.layer = layer;
    foreach (Component componentsInChild in gameObject.GetComponentsInChildren<Transform>())
      componentsInChild.gameObject.layer = layer;
    gameObject.transform.parent = grid.GridObjectContainer.transform;
    grid.Loaded = false;
    return gameObject;
  }

  public GameObject DelayBuildStart(
    GameObject obj,
    GridObject.Data gridObjectData,
    int layer,
    int buildTime)
  {
    GameObject objInstance = (GameObject) null;
    this.StartCoroutine(this.DelayBuild(obj, gridObjectData, layer, buildTime, (Action<GameObject>) (returnObject =>
    {
      if (!(bool) (UnityEngine.Object) returnObject)
        return;
      objInstance = returnObject;
    })));
    return objInstance;
  }

  private IEnumerator DelayBuild(
    GameObject obj,
    GridObject.Data gridObjectData,
    int layer,
    int buildTime,
    Action<GameObject> clone)
  {
    GameObject clonedObj = !gridObjectData.MoveOnPoints ? UnityEngine.Object.Instantiate<GameObject>(obj, gridObjectData.Position + new Vector3(0.0f, this.placementHeight, 0.0f), Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f)) : UnityEngine.Object.Instantiate<GameObject>(obj, gridObjectData.Position - new Vector3(this.gridSelector.SelectedCellSize * 0.5f, 0.0f, this.gridSelector.SelectedCellSize * 0.5f) + new Vector3(0.0f, this.placementHeight, 0.0f), Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f));
    clonedObj.transform.parent = gridObjectData.GridSquare.gameObject.transform.GetChild(1).transform;
    Building.ObjectSize objectSizeInstance = this.gridSelector.CreateObjectSizeInstance(gridObjectData);
    if ((bool) (UnityEngine.Object) this.gridSelector)
      this.gridSelector.ChangeObjMat(clonedObj, this.buildMaterial);
    else
      Debug.Log((object) "You need a grid selector to change materials");
    GridObject clonedObjData = clonedObj.AddComponent<GridObject>();
    clonedObjData.data = gridObjectData;
    clonedObjData.data.ObjSize = objectSizeInstance;
    clonedObjData.data.BuildTime = buildTime;
    clone(clonedObj);
    if (clonedObjData.data.BuildTimeRemaining == 0)
      clonedObjData.data.BuildTimeRemaining = buildTime;
    if ((bool) (UnityEngine.Object) this.timerCanvas)
      this.CreateTimerCanvas(buildTime, clonedObj, clonedObjData);
    ObjectPlacer.CallOnBuildingTimerStartInt(clonedObj);
    yield return (object) new WaitForSeconds((float) gridObjectData.BuildTimeRemaining);
    ObjectPlacer.CallOnBuildingTimerEndInt(clonedObj);
    if ((bool) (UnityEngine.Object) clonedObj)
    {
      gridObjectData.BuildTimeRemaining = -1;
      GameObject gameObject = this.PlaceObject(obj, gridObjectData, layer);
      if (this.gridSelector.PreviewObjFloorTiles && this.gridSelector.PlaceTilesWithObject)
        clonedObj.transform.Find("FloorTileParent").gameObject.transform.parent = gameObject.transform;
      UnityEngine.Object.Destroy((UnityEngine.Object) clonedObj);
      foreach (Vector3 checkPosition in gridObjectData.CheckPositions)
        gridObjectData.GridSquare.ChangeCellStatus(checkPosition, gameObject);
    }
  }

  public GameObject CreateTimerCanvas(
    int buildTime,
    GameObject clonedObj,
    GridObject clonedObjData)
  {
    GameObject timerCanvas = UnityEngine.Object.Instantiate<GameObject>(this.timerCanvas, clonedObj.transform.position + new Vector3(0.0f, this.GetObjectHeight(clonedObj) + this.canvasHeight, 0.0f), this.timerCanvas.transform.rotation);
    timerCanvas.transform.SetParent(clonedObj.transform, true);
    timerCanvas.name = "Build Timer Canvas";
    if ((bool) (UnityEngine.Object) timerCanvas.GetComponentInChildren<Timer>())
    {
      Timer[] componentsInChildren = timerCanvas.transform.GetComponentsInChildren<Timer>();
      int num1 = buildTime / 60 / 60;
      int num2 = buildTime / 60 - num1 * 60;
      int num3 = buildTime - num1 * 60 * 60 - num2 * 60;
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        componentsInChildren[index].hours = num1;
        componentsInChildren[index].minutes = num2;
        componentsInChildren[index].seconds = num3;
        componentsInChildren[index].StartTimer((double) clonedObjData.data.BuildTimeRemaining);
      }
    }
    timerCanvas.gameObject.SetActive(true);
    return timerCanvas;
  }

  public void MoveObject(
    GameObject obj,
    GridObject.Data gridObjectData,
    int layer,
    bool ignoreCanvas = false)
  {
    if (!(!EventSystem.current.IsPointerOverGameObject() | ignoreCanvas))
      return;
    Vector3 vector3 = gridObjectData.Position + new Vector3(0.0f, this.placementHeight, 0.0f);
    Quaternion quaternion = Quaternion.Euler(0.0f, this.GetObjectRotation(gridObjectData, obj), 0.0f);
    obj.transform.position = !gridObjectData.MoveOnPoints ? vector3 : vector3 - new Vector3(this.gridSelector.SelectedCellSize * 0.5f, 0.0f, this.gridSelector.SelectedCellSize * 0.5f);
    obj.transform.rotation = quaternion;
    obj.GetComponent<GridObject>().data = gridObjectData;
    obj.layer = layer;
    foreach (Component componentsInChild in obj.GetComponentsInChildren<Transform>())
      componentsInChild.gameObject.layer = layer;
    obj.transform.parent = gridObjectData.GridSquare.GridObjectContainer.transform;
    gridObjectData.GridSquare.Loaded = false;
    ObjectPlacer.CallOnBuildingMoveEndInt(obj);
    this.movedObjEvent.Invoke();
  }

  public void MoveObject(GameObject obj, Vector3 pos, GridSquare grid, int layer)
  {
    if (EventSystem.current.IsPointerOverGameObject())
      return;
    Vector3 vector3 = pos + new Vector3(0.0f, this.placementHeight, 0.0f);
    Quaternion quaternion = Quaternion.Euler(0.0f, obj.transform.rotation.eulerAngles.y, 0.0f);
    obj.transform.position = vector3;
    obj.transform.rotation = quaternion;
    GridObject component = obj.GetComponent<GridObject>();
    component.data.Position = vector3;
    component.data.Rotation = quaternion.y;
    obj.layer = layer;
    foreach (Component componentsInChild in obj.GetComponentsInChildren<Transform>())
      componentsInChild.gameObject.layer = layer;
    obj.transform.parent = grid.GridObjectContainer.transform;
    grid.Loaded = false;
    ObjectPlacer.CallOnBuildingMoveEndInt(obj);
    this.movedObjEvent.Invoke();
  }

  public List<Vector3> GetSpecificCheckPositions(
    Vector3[] checkPositions,
    Building.ObjectSize objectSize)
  {
    List<Vector3> specificCheckPositions = new List<Vector3>();
    if (objectSize != null)
    {
      int index = 0;
      foreach (FieldInfo field in objectSize.GetType().GetFields())
      {
        if ((bool) field.GetValue((object) objectSize))
          specificCheckPositions.Add(checkPositions[index]);
        ++index;
      }
    }
    return specificCheckPositions;
  }

  public void BlockCells(List<Vector3> checkPositions, GameObject obj, GridSquare grid)
  {
    foreach (Vector3 checkPosition in checkPositions)
      grid.ChangeCellStatus(checkPosition, obj);
  }

  public void HidePlacedObjCells(GridSquare gridSquare, List<Vector3> checkPositions)
  {
    if (gridSquare.GetGridType == GridSquare.GridType.Simple || gridSquare.GetGridType == GridSquare.GridType.Points || gridSquare.GetGridType == GridSquare.GridType.Lines)
      return;
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (Vector3 checkPosition in checkPositions)
    {
      if ((UnityEngine.Object) gridSquare.GetCellObject(checkPosition) != (UnityEngine.Object) null)
        gameObjectList.Add(gridSquare.GetCellObject(checkPosition));
    }
    foreach (GameObject gameObject in gameObjectList)
      gameObject.SetActive(false);
  }

  public void ShowRemovedObjCells(GridSquare gridSquare, List<Vector3> checkPositions)
  {
    if (gridSquare.GetGridType == GridSquare.GridType.Simple || gridSquare.GetGridType == GridSquare.GridType.Points || gridSquare.GetGridType == GridSquare.GridType.Lines)
      return;
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (Vector3 checkPosition in checkPositions)
    {
      if ((UnityEngine.Object) gridSquare.GetCellObject(checkPosition) != (UnityEngine.Object) null)
        gameObjectList.Add(gridSquare.GetCellObject(checkPosition));
    }
    foreach (GameObject gameObject in gameObjectList)
      gameObject.SetActive(true);
  }

  public float GetObjectHeight(GameObject obj)
  {
    return (bool) (UnityEngine.Object) obj.GetComponent<Collider>() ? obj.GetComponent<Collider>().bounds.size.y : 0.0f;
  }

  private float GetObjectRotation(GridObject.Data gridObject, GameObject obj)
  {
    return (bool) (UnityEngine.Object) this.gridSelector && this.gridSelector.Rotation ? gridObject.Rotation : obj.transform.rotation.eulerAngles.y;
  }

  private static void CallOnBuildingPlaceInt(GameObject placedObj)
  {
    foreach (IOnBuildingPlace component in placedObj.GetComponents<IOnBuildingPlace>())
      component.OnPlace(placedObj);
  }

  private static void CallOnBuildingMoveEndInt(GameObject movedObj)
  {
    foreach (IOnBuildingMoveEnd component in movedObj.GetComponents<IOnBuildingMoveEnd>())
      component.OnMoveEnd(movedObj);
  }

  private static void CallOnBuildingTimerStartInt(GameObject timedObj)
  {
    foreach (IOnBuildingTimedStart component in timedObj.GetComponents<IOnBuildingTimedStart>())
      component.OnTimerStart(timedObj);
  }

  private static void CallOnBuildingTimerEndInt(GameObject timedObj)
  {
    if ((UnityEngine.Object) timedObj == (UnityEngine.Object) null)
      return;
    foreach (IOnBuildingTimedEnd component in timedObj.GetComponents<IOnBuildingTimedEnd>())
      component.OnTimerEnd();
  }

  public enum PlacementType
  {
    PlaceMultiple,
    PlaceOne,
    DragBuild,
    DragAndDrop,
  }
}
