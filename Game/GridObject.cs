// Decompiled with JetBrains decompiler
// Type: GridObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GridObject : MonoBehaviour
{
  private GridSelector gridSelector;
  private Material[] ownMats;
  private Renderer[] children;
  private int layer;
  private bool runOneTime = true;
  public GridObject.Data data;

  public Material[] OwnMats => this.ownMats;

  private void Awake()
  {
    this.layer = this.gameObject.layer;
    this.InitObject();
  }

  private void Start() => this.gridSelector = GridBuilder2Manager.Instance.GridSelector;

  private void InitObject()
  {
    this.children = this.GetComponentsInChildren<Renderer>();
    this.ownMats = new Material[this.children.Length];
    for (int index = 0; index < this.children.Length; ++index)
      this.ownMats[index] = this.children[index].sharedMaterial;
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) this.gridSelector || (bool) (UnityEngine.Object) this.gridSelector.SelectedGameObjectToPlace || this.gameObject.layer != LayerMask.NameToLayer("Ignore Raycast") || this.runOneTime)
      return;
    this.gameObject.layer = this.layer;
    this.runOneTime = true;
  }

  public void ReapplyOriginalMaterials()
  {
    for (int index = 0; index < this.children.Length; ++index)
      this.children[index].sharedMaterial = this.ownMats[index];
  }

  private void OnMouseEnter()
  {
    if (!(bool) (UnityEngine.Object) this.gridSelector || !(bool) (UnityEngine.Object) this.gridSelector.SelectedGameObjectToPlace)
      return;
    this.IgnoreRaycastChange();
  }

  private void IgnoreRaycastChange()
  {
    this.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
    this.runOneTime = false;
  }

  [Serializable]
  public class Data
  {
    private string objName;
    private int prefabId;
    private string instanceId;
    private Vector3 position;
    private Vector3 offset;
    private Vector3 originalOffset;
    private List<Vector3> checkPositions;
    private float rotation;
    private GridSquare gridSquare;
    private Building.ObjectSize objSize;
    private bool moveOnPoints;
    private int buildTime;
    private int buildTimeRemaining;
    private int upgradeLevel;

    public string ObjName
    {
      get => this.objName;
      set => this.objName = value;
    }

    public int PrefabId
    {
      get => this.prefabId;
      set => this.prefabId = value;
    }

    public string InstanceId
    {
      get => this.instanceId;
      set => this.instanceId = value;
    }

    public Vector3 Position
    {
      get => this.position;
      set => this.position = value;
    }

    public Vector3 Offset
    {
      get => this.offset;
      set => this.offset = value;
    }

    public Vector3 OriginalOffset
    {
      get => this.originalOffset;
      set => this.originalOffset = value;
    }

    public List<Vector3> CheckPositions
    {
      get => this.checkPositions;
      set => this.checkPositions = value;
    }

    public float Rotation
    {
      get => this.rotation;
      set => this.rotation = value;
    }

    public GridSquare GridSquare
    {
      get => this.gridSquare;
      set => this.gridSquare = value;
    }

    public Building.ObjectSize ObjSize
    {
      get => this.objSize;
      set => this.objSize = value;
    }

    public bool MoveOnPoints
    {
      get => this.moveOnPoints;
      set => this.moveOnPoints = value;
    }

    public int BuildTime
    {
      get => this.buildTime;
      set => this.buildTime = value;
    }

    public int BuildTimeRemaining
    {
      get => this.buildTimeRemaining;
      set => this.buildTimeRemaining = value;
    }

    public int UpgradeLevel
    {
      get => this.upgradeLevel;
      set => this.upgradeLevel = value;
    }
  }
}
