// Decompiled with JetBrains decompiler
// Type: GridCreationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class GridCreationData : ScriptableObject
{
  [SerializeReference]
  private Vector3[] gridPoints;
  [SerializeReference]
  private Vector3[] cells;
  [SerializeReference]
  private List<Vector3> gridCellStatusPos;
  [SerializeReference]
  private List<bool> gridCellStatusEmpty;

  private void OnEnable() => this.hideFlags = HideFlags.DontUnloadUnusedAsset;

  public void Initialise(
    Vector3[] gridPoints,
    Vector3[] cells,
    Dictionary<Vector3, GameObject> gridCellsStatus)
  {
    this.gridPoints = gridPoints;
    this.cells = cells;
    this.gridCellStatusPos = gridCellsStatus.Keys.ToList<Vector3>();
    this.gridCellStatusEmpty = new List<bool>();
    foreach (Object @object in gridCellsStatus.Values.ToList<GameObject>())
    {
      if (@object == (Object) null)
        this.gridCellStatusEmpty.Add(true);
      else
        this.gridCellStatusEmpty.Add(false);
    }
  }

  public void RebuildData(GridSquare grid)
  {
    grid.GridPoints = this.gridPoints;
    grid.Cells = this.cells;
    grid.CreateGridStatus();
    grid.CreateGridCellStatus();
    for (int index = 0; index < this.gridCellStatusPos.Count; ++index)
    {
      if (this.gridCellStatusEmpty[index])
        grid.ChangeCellStatus(this.gridCellStatusPos[index], (GameObject) null);
      else
        grid.ChangeCellStatus(this.gridCellStatusPos[index], grid.gameObject);
    }
    if (grid.GetGridType != GridSquare.GridType.SingleCell && grid.GetGridType != GridSquare.GridType.Chequered)
      return;
    List<Transform> list = ((IEnumerable<Transform>) grid.transform.Find("CellContainer").GetComponentsInChildren<Transform>()).ToList<Transform>();
    Transform transform = grid.transform.Find("CellContainer");
    list.Remove(transform);
    for (int index = 0; index < list.Count; ++index)
      grid.ChangeGridCellStatus(list[index].position, list[index].gameObject);
  }
}
