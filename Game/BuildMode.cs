// Decompiled with JetBrains decompiler
// Type: BuildMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class BuildMode : MonoBehaviour
{
  private Button btn;
  private RemoveMode removeMode;
  private GridSelector gridSelector;
  private ObjectSelector objectSelector;
  private GameObject[] gridsCellContainers;
  private GameObject[] gridsObjectContainers;
  private bool buildMode;
  [Tooltip("You would place a menu GameObject here that holds all of your buildable objects(SelectObject.cs)")]
  [SerializeField]
  private GameObject buildMenu;
  [SerializeField]
  private bool hideGridObjectsWithCells;
  [Tooltip("If the Grid Selector has place tiles with building enabled, this will also hide them as well")]
  [SerializeField]
  private bool hideTilesWithCells;

  private void Awake()
  {
    this.btn = this.GetComponent<Button>();
    this.removeMode = UnityEngine.Object.FindObjectOfType<RemoveMode>();
    this.gridSelector = UnityEngine.Object.FindObjectOfType<GridSelector>();
    this.objectSelector = UnityEngine.Object.FindObjectOfType<ObjectSelector>();
  }

  private void Start()
  {
    this.StartCoroutine(this.GetGridContainers());
    this.btn.onClick.AddListener((UnityAction) (() =>
    {
      if (this.buildMode)
        this.BuildModeOff();
      else
        this.BuildModeOn();
    }));
  }

  private IEnumerator GetGridContainers()
  {
    GridSquare[] grids = UnityEngine.Object.FindObjectsOfType<GridSquare>();
    this.gridsCellContainers = new GameObject[grids.Length];
    this.gridsObjectContainers = new GameObject[grids.Length];
    for (int i = 0; i < grids.Length; ++i)
    {
      yield return (object) new WaitUntil((Func<bool>) (() => grids[i].Created));
      this.gridsObjectContainers[i] = grids[i].transform.GetChild(1).gameObject;
      this.gridsCellContainers[i] = grids[i].transform.GetChild(0).gameObject;
    }
    this.BuildModeOff();
  }

  private void BuildModeOff()
  {
    if ((bool) (UnityEngine.Object) this.gridSelector)
      this.gridSelector.DeselectPreview();
    if ((bool) (UnityEngine.Object) this.removeMode)
    {
      this.removeMode.DisableRemoveMode();
      this.removeMode.ChangeText();
    }
    if ((bool) (UnityEngine.Object) this.objectSelector)
    {
      this.objectSelector.enabled = false;
      if ((bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
        this.objectSelector.SelectorCanvas.gameObject.SetActive(false);
    }
    foreach (GameObject gridsCellContainer in this.gridsCellContainers)
      gridsCellContainer.SetActive(false);
    if (this.gridSelector.PlaceTilesWithObject && this.hideTilesWithCells)
    {
      foreach (GameObject gridsObjectContainer in this.gridsObjectContainers)
      {
        foreach (Component componentsInChild in gridsObjectContainer.GetComponentsInChildren<Transform>(true))
          componentsInChild.transform.Find("FloorTileParent")?.gameObject.SetActive(false);
      }
    }
    if (this.hideGridObjectsWithCells)
    {
      foreach (GameObject gridsObjectContainer in this.gridsObjectContainers)
        gridsObjectContainer.SetActive(false);
    }
    if ((bool) (UnityEngine.Object) this.gridSelector)
    {
      this.gridSelector.enabled = false;
      this.gridSelector.gameObject.SetActive(false);
    }
    this.buildMenu.SetActive(false);
    this.buildMode = false;
  }

  private void BuildModeOn()
  {
    foreach (GameObject gridsCellContainer in this.gridsCellContainers)
      gridsCellContainer.SetActive(true);
    if (this.hideGridObjectsWithCells)
    {
      foreach (GameObject gridsObjectContainer in this.gridsObjectContainers)
        gridsObjectContainer.SetActive(true);
    }
    if ((bool) (UnityEngine.Object) this.objectSelector)
    {
      this.objectSelector.enabled = true;
      if ((bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
        this.objectSelector.SelectorCanvas.gameObject.SetActive(true);
    }
    if (this.gridSelector.PlaceTilesWithObject && this.hideTilesWithCells)
    {
      foreach (GameObject gridsObjectContainer in this.gridsObjectContainers)
      {
        foreach (Component componentsInChild in gridsObjectContainer.GetComponentsInChildren<Transform>(true))
          componentsInChild.transform.Find("FloorTileParent")?.gameObject.SetActive(true);
      }
    }
    if ((bool) (UnityEngine.Object) this.gridSelector)
    {
      this.gridSelector.enabled = true;
      this.gridSelector.gameObject.SetActive(true);
    }
    this.buildMenu.SetActive(true);
    this.buildMode = true;
  }
}
