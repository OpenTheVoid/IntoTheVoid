// Decompiled with JetBrains decompiler
// Type: ObjectRemover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ObjectRemover : MonoBehaviour
{
  private RaycastHit hit;
  private GameObject previousHoveredObject;
  private Material[] hoveredObjectsMaterial;
  private bool matChanged;
  private GridSelector gridSelector;
  private ObjectSelector objectSelector;
  private ObjectPlacer objectPlacer;
  [SerializeField]
  private Material removePreviewMat;
  [SerializeField]
  private bool dragRemove;

  private void Awake()
  {
  }

  private void Start()
  {
    this.gridSelector = GridBuilder2Manager.Instance.GridSelector;
    this.objectPlacer = GridBuilder2Manager.Instance.ObjectPlacer;
    this.objectSelector = GridBuilder2Manager.Instance.ObjectSelector;
  }

  private void Update()
  {
    if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out this.hit, 10f, -5, QueryTriggerInteraction.Ignore))
    {
      if (this.hit.collider.TryGetBeUnitByCollider() is AlliedUnit beUnitByCollider)
      {
        if (!this.matChanged)
        {
          this.previousHoveredObject = beUnitByCollider.beObject.gameObject;
          Renderer[] componentsInChildren = this.previousHoveredObject.GetComponentsInChildren<Renderer>();
          this.hoveredObjectsMaterial = new Material[componentsInChildren.Length];
          for (int index = 0; index < componentsInChildren.Length; ++index)
            this.hoveredObjectsMaterial[index] = componentsInChildren[index].sharedMaterial;
          if ((bool) (Object) this.removePreviewMat)
            this.gridSelector.ChangeObjMat(beUnitByCollider.beObject.gameObject, this.removePreviewMat);
          this.matChanged = true;
        }
        if ((Object) this.previousHoveredObject != (Object) beUnitByCollider.beObject.gameObject)
          this.ChangeMatBack();
        if (!Singleton<WheelManager>.instance.GetIsPCPlatform())
          return;
        if (Input.GetMouseButtonUp(0) && !this.dragRemove)
          this.RemoveObject(beUnitByCollider);
        if (!Input.GetMouseButton(0) || !this.dragRemove || !(this.hit.collider.TryGetBeUnitByCollider() is AlliedUnit))
          return;
        this.RemoveObject(beUnitByCollider);
      }
      else
      {
        if (!((Object) this.previousHoveredObject != (Object) null) || !this.matChanged)
          return;
        this.ChangeMatBack();
      }
    }
    else
    {
      if (!((Object) this.previousHoveredObject != (Object) null) || !this.matChanged)
        return;
      this.ChangeMatBack();
    }
  }

  public void RemoveObject(AlliedUnit alliedUnit)
  {
    GridObject component = alliedUnit.beObject.gameObject.GetComponent<GridObject>();
    GridObject.Data data = component.data;
    this.UnblockCells(data.CheckPositions, data.GridSquare);
    if ((bool) (Object) this.objectPlacer && this.objectPlacer.HideCellsUnderPlacedObj)
      this.objectPlacer.ShowRemovedObjCells(data.GridSquare, data.CheckPositions);
    this.matChanged = false;
    ObjectStorage.RemoveTypeObject(data.PrefabId, alliedUnit.beObject.gameObject);
    ObjectStorage.GOInstanceList.Remove(data.InstanceId);
    ObjectRemover.CallOnBuildingRemoveInt(alliedUnit.beObject.gameObject);
    Object.Destroy((Object) component);
    alliedUnit.SetDead();
    if (!(bool) (Object) this.objectSelector)
      return;
    this.objectSelector.ResetCanvas();
  }

  public void RemoveObject(GameObject objToRemove, GridObject.Data gridObjectData)
  {
    Debug.Log((object) objToRemove);
    this.UnblockCells(gridObjectData.CheckPositions, gridObjectData.GridSquare);
    if ((bool) (Object) this.objectPlacer && this.objectPlacer.HideCellsUnderPlacedObj)
      this.objectPlacer.ShowRemovedObjCells(gridObjectData.GridSquare, gridObjectData.CheckPositions);
    this.matChanged = false;
    ObjectStorage.RemoveTypeObject(gridObjectData.PrefabId, objToRemove);
    ObjectStorage.GOInstanceList.Remove(gridObjectData.InstanceId);
    ObjectRemover.CallOnBuildingRemoveInt(objToRemove);
    Object.Destroy((Object) objToRemove);
    if (!(bool) (Object) this.objectSelector)
      return;
    this.objectSelector.ResetCanvas();
  }

  public void RemoveObject(GameObject objToRemove, List<Vector3> checkPositions, GridSquare grid)
  {
    this.UnblockCells(checkPositions, grid);
    if ((bool) (Object) this.objectPlacer && this.objectPlacer.HideCellsUnderPlacedObj)
      this.objectPlacer.ShowRemovedObjCells(grid, checkPositions);
    this.matChanged = false;
    ObjectRemover.CallOnBuildingRemoveInt(objToRemove);
    Object.Destroy((Object) objToRemove);
    if (!(bool) (Object) this.objectSelector)
      return;
    this.objectSelector.ResetCanvas();
  }

  public void RemoveObjectsOfType(int prefabId = 0)
  {
    List<GameObject> objectsOfType = ObjectStorage.GetObjectsOfType(prefabId);
    if (objectsOfType == null)
      return;
    for (int index = 0; index < objectsOfType.Count; ++index)
    {
      ObjectRemover.CallOnBuildingRemoveInt(objectsOfType[index]);
      Object.Destroy((Object) objectsOfType[index]);
    }
  }

  public void RemoveObjectByInstanceId(string id)
  {
    GameObject removedObj;
    if (!ObjectStorage.GOInstanceList.TryGetValue(id, out removedObj))
      return;
    ObjectRemover.CallOnBuildingRemoveInt(removedObj);
    Object.Destroy((Object) removedObj);
  }

  private void ChangeMatBack()
  {
    if ((bool) (Object) this.previousHoveredObject)
      this.previousHoveredObject.GetComponent<GridObject>().ReapplyOriginalMaterials();
    else
      this.objectSelector.ResetCanvas();
    this.matChanged = false;
  }

  public void UnblockCells(List<Vector3> checkPositions, GridSquare grid)
  {
    foreach (Vector3 checkPosition in checkPositions)
      grid.ChangeCellStatus(checkPosition, (GameObject) null);
  }

  public void CancelRemove()
  {
    if (!(bool) (Object) this.previousHoveredObject)
      return;
    this.ChangeMatBack();
  }

  private static void CallOnBuildingRemoveInt(GameObject removedObj)
  {
    foreach (IOnBuildingRemove component in removedObj.GetComponents<IOnBuildingRemove>())
      component.OnRemove(removedObj);
  }
}
