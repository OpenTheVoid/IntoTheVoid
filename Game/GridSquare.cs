// Decompiled with JetBrains decompiler
// Type: GridSquare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (MeshFilter), typeof (MeshRenderer))]
public class GridSquare : MonoBehaviour
{
  private Vector3[] gridPoints;
  private Vector3[] cells;
  private int numCells;
  public Dictionary<Vector3, GameObject> gridCellsStatus;
  public Dictionary<Vector3, GameObject> gridCells;
  private static List<MeshRenderer> freeCells = new List<MeshRenderer>();
  private static List<MeshRenderer> blockedCells = new List<MeshRenderer>();
  private Mesh mesh;
  private Vector3[] meshVertices;
  private int[] meshTriangles;
  private BoxCollider meshCollider;
  private float colliderThickness = 0.01f;
  private Vector2[] uvs;
  private Renderer rend;
  private GameObject cellContainer;
  private GameObject pointsContainer;
  private GameObject gridObjContainer;
  private Mesh linesMesh;
  private Vector3[] linesVertices;
  private int[] linesTriangles;
  private GameObject line;
  private GameObject linesContainer;
  private Vector3 checkBoxSize;
  private Transform pointsArr;
  private GridSelector gridSelector;
  private ObjectPlacer objectPlacer;
  private GridObjectOptions gridObjectOptions;
  private GridCreationData gridCreationData;
  private bool loaded;
  private bool created;
  private bool createInEditor;
  private bool autoCellBlockPreview;
  [SerializeField]
  private bool editorExtension;
  [SerializeField]
  private string id;
  [SerializeField]
  private bool visualOnly;
  [Min(1f)]
  [SerializeField]
  private int gridWidth = 10;
  [Min(1f)]
  [SerializeField]
  private int gridHeight = 10;
  [Min(0.001f)]
  [SerializeField]
  private float cellSize = 1f;
  [SerializeField]
  private GridSquare.GridType gridType;
  [SerializeField]
  private GridSquare.DecorateType decorateType;
  [SerializeField]
  private bool drawSimple;
  [Min(0.0f)]
  [SerializeField]
  private int autoSaveInterval;
  [SerializeField]
  private bool saveGridOnExit;
  [SerializeField]
  private bool loadSaveOnStart;
  [SerializeField]
  private bool loadConfigOnStart;
  [SerializeField]
  private bool checkMatRuntime;
  [SerializeField]
  private float tileX = 2f;
  [SerializeField]
  private float tileY = 2f;
  [Range(0.0f, 1f)]
  [SerializeField]
  private float pointRadius;
  [Range(0.0f, 0.5f)]
  [SerializeField]
  private float linesThickness;
  [SerializeField]
  private bool autoCellBlocking;
  [SerializeField]
  private GridSquare.BlockType blocktype;
  [SerializeField]
  private LayerMask ignoreLayers;
  [SerializeField]
  private int groundLayer;
  [SerializeField]
  private float groundDistance = 0.05f;
  [SerializeField]
  private float aboveCheckBoxSize = 1f;
  [SerializeField]
  private float aboveCheckBoxHeight = 1f;
  [SerializeField]
  private float checkBoxOffset;
  [SerializeField]
  private bool showAboveBoxColliders;
  [SerializeField]
  private bool showBelowRays;
  [SerializeField]
  private bool checkGroundHits;
  [SerializeField]
  private GameObject gridCellPrefab;
  [SerializeField]
  private GameObject secondGridCellPrefab;
  [SerializeField]
  private GameObject blockedAboveCellPrefab;
  [SerializeField]
  private GameObject blockedBelowCellPrefab;
  [SerializeField]
  private GameObject pointsPrefab;
  [SerializeField]
  private bool drawGridPositions;
  [SerializeField]
  private bool drawCellPositions;
  private Vector3[] _cornersPos;

  public string Id
  {
    get => this.id;
    set => this.id = value;
  }

  public Transform PointsArr => this.pointsArr;

  public bool VisualOnly => this.visualOnly;

  public GridSquare.GridType GetGridType => this.gridType;

  public GridSquare.DecorateType GetDecorateType => this.decorateType;

  public int GridWidth => this.gridWidth;

  public int GridHeight => this.gridHeight;

  public float LinesThickness => this.linesThickness;

  public float PointRadius => this.pointRadius;

  public bool Created
  {
    get => this.created;
    set => this.created = value;
  }

  public GameObject GridObjectContainer => this.gridObjContainer;

  public float CellSize => this.cellSize;

  public bool Loaded
  {
    set => this.loaded = value;
  }

  public int GroundLayer => this.groundLayer;

  public Vector3[] Cells
  {
    get => this.cells;
    set => this.cells = value;
  }

  public GameObject CellContainer
  {
    get => this.cellContainer;
    set => this.cellContainer = value;
  }

  public List<MeshRenderer> FreeCells
  {
    get => GridSquare.freeCells;
    set => GridSquare.freeCells = value;
  }

  public List<MeshRenderer> BlockedCells
  {
    get => GridSquare.blockedCells;
    set => GridSquare.blockedCells = value;
  }

  public float GroundDistance
  {
    get => this.groundDistance;
    set => this.groundDistance = value;
  }

  public GridSquare.BlockType Blocktype
  {
    get => this.blocktype;
    set => this.blocktype = value;
  }

  public bool EditorExtension
  {
    get => this.editorExtension;
    set => this.editorExtension = value;
  }

  public bool UseFixedUpdate
  {
    get => this.createInEditor;
    set => this.createInEditor = value;
  }

  public GridCreationData GridCreationData
  {
    get => this.gridCreationData;
    set => this.gridCreationData = value;
  }

  public Vector3[] GridPoints
  {
    get => this.gridPoints;
    set => this.gridPoints = value;
  }

  public bool AutoCellBlockPreview
  {
    get => this.autoCellBlockPreview;
    set => this.autoCellBlockPreview = value;
  }

  public Vector3[] cornersPos
  {
    get
    {
      if (this._cornersPos == null)
      {
        this._cornersPos = new Vector3[4];
        this._cornersPos[0] = this.transform.position;
        this._cornersPos[1] = this.transform.position + new Vector3((float) this.GridWidth * this.CellSize, 0.0f, 0.0f);
        this._cornersPos[2] = this._cornersPos[1] + new Vector3(0.0f, 0.0f, (float) this.GridHeight * this.CellSize);
        this._cornersPos[3] = new Vector3(this._cornersPos[0].x, this._cornersPos[0].y, this._cornersPos[2].z);
      }
      return this._cornersPos;
    }
  }

  private void Awake()
  {
    if ((Object) GridBuilder2Manager.Instance != (Object) null)
    {
      this.objectPlacer = GridBuilder2Manager.Instance.ObjectPlacer;
      this.gridObjectOptions = GridBuilder2Manager.Instance.GridObjectOptions;
      this.gridSelector = GridBuilder2Manager.Instance.GridSelector;
    }
    this.LoadGridCreationData();
    this.createInEditor = false;
    if (!((Object) this.gridCreationData != (Object) null))
      return;
    this.created = true;
  }

  public void LoadGridCreationData()
  {
    this.gridCreationData = Resources.Load<GridCreationData>($"GridCreationData/{this.gameObject.scene.name}/{this.name}-{this.id}".Replace(" ", string.Empty));
    if (!((Object) this.gridCreationData != (Object) null))
      return;
    this.gridCreationData.RebuildData(this);
  }

  public void StartGridCR()
  {
    this.createInEditor = true;
    this.StartCoroutine(this.Start());
  }

  private IEnumerator Start()
  {
    GridSquare gridSquare = this;
    if (!gridSquare.created)
    {
      gridSquare.RemoveAutoCellBlockPreview();
      if (gridSquare.createInEditor || !gridSquare.editorExtension)
        gridSquare.InitialiseDataStructures();
      if (!gridSquare.createInEditor)
        yield return (object) new WaitForFixedUpdate();
      yield return (object) null;
      switch (gridSquare.gridType)
      {
        case GridSquare.GridType.SingleCell:
        case GridSquare.GridType.Chequered:
          gridSquare.cellContainer = new GameObject("CellContainer");
          gridSquare.cellContainer.transform.parent = gridSquare.transform;
          if ((bool) (Object) Object.FindObjectOfType<BuildMode>())
            gridSquare.cellContainer.SetActive(false);
          gridSquare.CreateSingleCellGrid();
          break;
        case GridSquare.GridType.Simple:
          gridSquare.mesh = new Mesh();
          gridSquare.GetComponent<MeshFilter>().mesh = gridSquare.mesh;
          gridSquare.rend = gridSquare.GetComponent<Renderer>();
          gridSquare.CreateSimpleGrid();
          break;
        case GridSquare.GridType.Points:
          gridSquare.pointsContainer = new GameObject("PointsContainer");
          gridSquare.pointsContainer.transform.parent = gridSquare.transform;
          if ((bool) (Object) Object.FindObjectOfType<BuildMode>())
            gridSquare.pointsContainer.SetActive(false);
          gridSquare.rend = gridSquare.GetComponent<Renderer>();
          gridSquare.CreatePointGrid();
          gridSquare.pointsArr = gridSquare.pointsContainer.GetComponentInChildren<Transform>();
          break;
        case GridSquare.GridType.Lines:
          gridSquare.linesContainer = new GameObject("LinesContainer");
          gridSquare.linesContainer.transform.parent = gridSquare.transform;
          if ((bool) (Object) Object.FindObjectOfType<BuildMode>())
            gridSquare.linesContainer.SetActive(false);
          gridSquare.linesMesh = new Mesh();
          gridSquare.CreateLinesGrid();
          break;
      }
      gridSquare.gridObjContainer = new GameObject("GridObjContainer");
      gridSquare.gridObjContainer.transform.parent = gridSquare.transform;
      if (!gridSquare.visualOnly)
      {
        gridSquare.meshCollider = gridSquare.gameObject.AddComponent<BoxCollider>();
        gridSquare.meshCollider.isTrigger = true;
        gridSquare.SetColliderSize();
      }
      if (gridSquare.createInEditor)
        gridSquare.gridCreationData = SaveLoadGrid.CreateGridCreationData(gridSquare);
      gridSquare.created = true;
    }
    else
      gridSquare.gridObjContainer = gridSquare.gameObject.transform.Find("GridObjContainer").gameObject;
    if (gridSquare.loadSaveOnStart)
      gridSquare.LoadGrid();
    if (gridSquare.loadConfigOnStart)
      gridSquare.LoadPreconfiguration();
    if (gridSquare.autoSaveInterval > 0)
      gridSquare.InvokeRepeating("SaveGrid", (float) (gridSquare.autoSaveInterval * 60), (float) (gridSquare.autoSaveInterval * 60));
  }

  private void InitialiseDataStructures()
  {
    this.CreateGrid();
    this.CreateGridCells();
    this.CreateGridStatus();
    this.CreateGridCellStatus();
  }

  private void RemoveAutoCellBlockPreview()
  {
    if (this.gameObject.transform.childCount <= 0)
      return;
    Transform[] componentsInChildren = this.gameObject.transform.GetComponentsInChildren<Transform>();
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (!(bool) (Object) componentsInChildren[index].GetComponent<GridSquare>())
        Object.Destroy((Object) componentsInChildren[index].gameObject);
    }
  }

  private void Update()
  {
    if (this.gridType != GridSquare.GridType.Simple || !this.checkMatRuntime)
      return;
    this.UpdateMaterial();
  }

  private void OnApplicationQuit()
  {
    if (!this.saveGridOnExit)
      return;
    this.SaveGrid();
  }

  public void SaveGrid()
  {
    if (!this.gameObject.activeSelf)
      return;
    SaveLoadGrid.SaveCurrentGrid(this);
  }

  public void LoadGrid()
  {
    if (this.loaded || this.loadConfigOnStart)
      return;
    ObjectStorage.GOTypeList.Clear();
    ObjectStorage.GOInstanceList.Clear();
    List<GameObject> gameObjectList = new List<GameObject>();
    List<Vector3> vector3List = new List<Vector3>();
    if (this.gridCellsStatus != null)
    {
      foreach (KeyValuePair<Vector3, GameObject> gridCellsStatu in this.gridCellsStatus)
      {
        if ((Object) gridCellsStatu.Value != (Object) null && (Object) gridCellsStatu.Value != (Object) this.gameObject)
        {
          gameObjectList.Add(gridCellsStatu.Value);
          vector3List.Add(gridCellsStatu.Key);
        }
      }
    }
    if (gameObjectList.Count > 0)
    {
      Debug.Log((object) "There are unsaved changes, loading old save");
      for (int index = 0; index < gameObjectList.Count; ++index)
      {
        this.ChangeCellStatus(vector3List[index], (GameObject) null);
        Object.Destroy((Object) gameObjectList[index].gameObject);
      }
    }
    if (!this.gameObject.activeSelf)
      return;
    int index1 = 0;
    int num1 = 0;
    int index2 = 0;
    GridData gridData = SaveLoadGrid.LoadCurrentGrid(this);
    if (gridData != null)
    {
      for (int index3 = 0; index3 < gridData.objectName.Count; ++index3)
      {
        GameObject gameObject1 = (GameObject) Resources.Load("PlaceableObjects/" + gridData.objectName[index3]);
        Vector3 cellPos = new Vector3(gridData.xPositions[index3], gridData.yPositions[index3], gridData.zPositions[index3]);
        Vector3 vector3_1 = new Vector3(gridData.xOffsetPositions[index3], gridData.yOffsetPositions[index3], gridData.zOffsetPositions[index3]);
        Vector3 vector3_2 = new Vector3(gridData.xOriginalOffsetPos[index3], gridData.yOriginalOffsetPos[index3], gridData.zOriginalOffsetPos[index3]);
        float num2 = gridData.rotationY[index3];
        Building.ObjectSize objectSize = new Building.ObjectSize();
        bool moveOnPoint = gridData.moveOnPoints[index3];
        List<Vector3> checkPositions = new List<Vector3>();
        int num3 = gridData.buildTime[index3];
        int num4 = gridData.buildTimeRemaining[index3];
        int num5 = gridData.upgradeLevel[index3];
        if ((bool) (Object) gameObject1)
        {
          for (int index4 = 0; index4 < gridData.amountOfCheckPositions[index3]; ++index4)
          {
            Vector3 vector3_3 = new Vector3(gridData.xcheckPositions[index1], gridData.ycheckPositions[index1], gridData.zcheckPositions[index1]);
            checkPositions.Add(vector3_3);
            ++index1;
          }
          int index5 = 0;
          FieldInfo[] fields = objectSize.GetType().GetFields();
          foreach (FieldInfo field in objectSize.GetType().GetFields())
          {
            fields[index5].SetValue((object) objectSize, (object) gridData.selectChecks[index5 + num1]);
            ++index5;
          }
          num1 += objectSize.GetNum();
          GridObject.Data gridObjectData = new GridObject.Data();
          gridObjectData.ObjName = gridData.objectName[index3];
          gridObjectData.PrefabId = gridData.prefabID[index3];
          gridObjectData.InstanceId = gridData.instanceID[index3];
          gridObjectData.Position = cellPos;
          gridObjectData.CheckPositions = checkPositions;
          gridObjectData.Offset = vector3_1;
          gridObjectData.OriginalOffset = vector3_2;
          gridObjectData.Rotation = num2;
          gridObjectData.GridSquare = this;
          gridObjectData.ObjSize = objectSize;
          gridObjectData.MoveOnPoints = moveOnPoint;
          gridObjectData.BuildTime = num3;
          gridObjectData.BuildTimeRemaining = num4;
          gridObjectData.UpgradeLevel = num5;
          int num6 = 0;
          if (num6 < 0)
            num6 = 0;
          gridObjectData.BuildTimeRemaining = num4 - num6;
          GameObject gameObject2;
          if ((bool) (Object) this.objectPlacer)
          {
            gameObject2 = gridObjectData.BuildTimeRemaining <= 0 ? this.objectPlacer.PlaceObject(gameObject1, gridObjectData, gameObject1.layer) : (num5 < 1 ? this.objectPlacer.DelayBuildStart(gameObject1, gridObjectData, gameObject1.layer, gridObjectData.BuildTime) : this.objectPlacer.PlaceObject(gameObject1, gridObjectData, gameObject1.layer));
            if ((bool) (Object) gameObject2.GetComponent<UpgradeData>())
            {
              gameObject2.GetComponent<UpgradeData>().CurrentUpgradeLevel = num5;
              if (num4 > 0 && num5 >= 1 && (bool) (Object) this.gridObjectOptions)
              {
                this.gridObjectOptions.SelectedObject = gameObject2;
                this.gridObjectOptions.StartUpgrade();
              }
            }
            if (this.gridSelector.PreviewObjFloorTiles && this.gridSelector.PlaceTilesWithObject && (bool) (Object) this.gridSelector.PreviewObjFloorTilePrefab)
            {
              GameObject gameObject3 = new GameObject("FloorTileParent");
              gameObject3.transform.position = gameObject2.transform.position;
              gameObject3.transform.parent = gameObject2.transform;
              foreach (Vector3 vector3_4 in checkPositions)
                Object.Instantiate<GameObject>(this.gridSelector.PreviewObjFloorTilePrefab, vector3_4 + new Vector3(0.0f, this.gridSelector.HoverDistance, 0.0f), Quaternion.identity, gameObject3.transform).name = "previewFloorTile";
              gameObject3.transform.localRotation = Quaternion.Euler(0.0f, -num2, 0.0f);
            }
            if (this.objectPlacer.HideCellsUnderPlacedObj)
              this.objectPlacer.HidePlacedObjCells(this, checkPositions);
          }
          else
          {
            gameObject2 = (GameObject) null;
            Debug.Log((object) "Cannot load objects, need an object placer in the scene");
          }
          this.ChangeCellStatus(cellPos, gameObject2);
          for (int index6 = 0; index6 < gridData.amountOfCheckPositions[index3]; ++index6)
          {
            this.ChangeCellStatus(new Vector3(gridData.xcheckPositions[index2], gridData.ycheckPositions[index2], gridData.zcheckPositions[index2]), gameObject2);
            ++index2;
          }
        }
        else
        {
          ++index1;
          ++num1;
          ++index2;
          Debug.Log((object) (gridData.objectName[index3] + " not found in Resources/PlaceableObjects/"));
        }
      }
    }
    this.loaded = true;
  }

  public void DeleteGridSave() => SaveLoadGrid.DeleteCurrentGridSaveData(this);

  public void LoadPreconfiguration()
  {
    if (this.loaded || this.loadSaveOnStart)
      return;
    ObjectStorage.GOTypeList.Clear();
    ObjectStorage.GOInstanceList.Clear();
    List<GameObject> gameObjectList = new List<GameObject>();
    List<Vector3> vector3List = new List<Vector3>();
    if (this.gridCellsStatus != null)
    {
      foreach (KeyValuePair<Vector3, GameObject> gridCellsStatu in this.gridCellsStatus)
      {
        if ((Object) gridCellsStatu.Value != (Object) null && (Object) gridCellsStatu.Value != (Object) this.gameObject)
        {
          gameObjectList.Add(gridCellsStatu.Value);
          vector3List.Add(gridCellsStatu.Key);
        }
      }
    }
    if (gameObjectList.Count > 0)
    {
      Debug.Log((object) "There are unsaved changes, loading old save");
      for (int index = 0; index < gameObjectList.Count; ++index)
      {
        this.ChangeCellStatus(vector3List[index], (GameObject) null);
        Object.Destroy((Object) gameObjectList[index].gameObject);
      }
    }
    if (!this.gameObject.activeSelf)
      return;
    int index1 = 0;
    int num1 = 0;
    int index2 = 0;
    GridData gridData = SaveLoadGrid.LoadPreconfiguration(this);
    if (gridData != null)
    {
      for (int index3 = 0; index3 < gridData.objectName.Count; ++index3)
      {
        GameObject gameObject1 = (GameObject) Resources.Load("PlaceableObjects/" + gridData.objectName[index3]);
        Vector3 cellPos = new Vector3(gridData.xPositions[index3], gridData.yPositions[index3], gridData.zPositions[index3]);
        Vector3 vector3_1 = new Vector3(gridData.xOffsetPositions[index3], gridData.yOffsetPositions[index3], gridData.zOffsetPositions[index3]);
        Vector3 vector3_2 = new Vector3(gridData.xOriginalOffsetPos[index3], gridData.yOriginalOffsetPos[index3], gridData.zOriginalOffsetPos[index3]);
        float num2 = gridData.rotationY[index3];
        Building.ObjectSize objectSize = new Building.ObjectSize();
        bool moveOnPoint = gridData.moveOnPoints[index3];
        List<Vector3> checkPositions = new List<Vector3>();
        int num3 = gridData.buildTime[index3];
        int num4 = gridData.buildTimeRemaining[index3];
        int num5 = gridData.upgradeLevel[index3];
        if ((bool) (Object) gameObject1)
        {
          for (int index4 = 0; index4 < gridData.amountOfCheckPositions[index3]; ++index4)
          {
            Vector3 vector3_3 = new Vector3(gridData.xcheckPositions[index1], gridData.ycheckPositions[index1], gridData.zcheckPositions[index1]);
            checkPositions.Add(vector3_3);
            ++index1;
          }
          int index5 = 0;
          FieldInfo[] fields = objectSize.GetType().GetFields();
          foreach (FieldInfo field in objectSize.GetType().GetFields())
          {
            fields[index5].SetValue((object) objectSize, (object) gridData.selectChecks[index5 + num1]);
            ++index5;
          }
          num1 += objectSize.GetNum();
          GridObject.Data gridObjectData = new GridObject.Data();
          gridObjectData.ObjName = gridData.objectName[index3];
          gridObjectData.PrefabId = gridData.prefabID[index3];
          gridObjectData.InstanceId = gridData.instanceID[index3];
          gridObjectData.Position = cellPos;
          gridObjectData.CheckPositions = checkPositions;
          gridObjectData.Offset = vector3_1;
          gridObjectData.OriginalOffset = vector3_2;
          gridObjectData.Rotation = num2;
          gridObjectData.GridSquare = this;
          gridObjectData.ObjSize = objectSize;
          gridObjectData.MoveOnPoints = moveOnPoint;
          gridObjectData.BuildTime = num3;
          gridObjectData.BuildTimeRemaining = num4;
          gridObjectData.UpgradeLevel = num5;
          GameObject gameObject2;
          if ((bool) (Object) this.objectPlacer)
          {
            gameObject2 = num4 <= 0 ? this.objectPlacer.PlaceObject(gameObject1, gridObjectData, gameObject1.layer) : (num5 < 1 ? this.objectPlacer.DelayBuildStart(gameObject1, gridObjectData, gameObject1.layer, gridObjectData.BuildTime) : this.objectPlacer.PlaceObject(gameObject1, gridObjectData, gameObject1.layer));
            if ((bool) (Object) gameObject2.GetComponent<UpgradeData>())
            {
              gameObject2.GetComponent<UpgradeData>().CurrentUpgradeLevel = num5;
              if (num4 > 0 && num5 >= 1 && (bool) (Object) this.gridObjectOptions)
              {
                this.gridObjectOptions.SelectedObject = gameObject2;
                this.gridObjectOptions.StartUpgrade();
              }
            }
            if (this.gridSelector.PreviewObjFloorTiles && this.gridSelector.PlaceTilesWithObject && (bool) (Object) this.gridSelector.PreviewObjFloorTilePrefab)
            {
              GameObject gameObject3 = new GameObject("FloorTileParent");
              gameObject3.transform.position = gameObject2.transform.position;
              gameObject3.transform.parent = gameObject2.transform;
              foreach (Vector3 vector3_4 in checkPositions)
                Object.Instantiate<GameObject>(this.gridSelector.PreviewObjFloorTilePrefab, vector3_4 + new Vector3(0.0f, this.gridSelector.HoverDistance, 0.0f), Quaternion.identity, gameObject3.transform).name = "previewFloorTile";
              gameObject3.transform.localRotation = Quaternion.Euler(0.0f, -num2, 0.0f);
            }
            if (this.objectPlacer.HideCellsUnderPlacedObj)
              this.objectPlacer.HidePlacedObjCells(this, checkPositions);
          }
          else
          {
            gameObject2 = (GameObject) null;
            Debug.Log((object) "Cannot load objects, need an object placer in the scene");
          }
          this.ChangeCellStatus(cellPos, gameObject2);
          for (int index6 = 0; index6 < gridData.amountOfCheckPositions[index3]; ++index6)
          {
            this.ChangeCellStatus(new Vector3(gridData.xcheckPositions[index2], gridData.ycheckPositions[index2], gridData.zcheckPositions[index2]), gameObject2);
            ++index2;
          }
        }
        else
        {
          ++index1;
          ++num1;
          ++index2;
          Debug.Log((object) (gridData.objectName[index3] + " not found in Resources/PlaceableObjects/"));
        }
      }
    }
    this.loaded = true;
  }

  private void CreatePointObjects(GameObject prefab, int i)
  {
    float num = this.cellSize * 0.5f;
    Vector3 threeDp1 = this.TrimToThreeDP(this.gridPoints[i] + new Vector3(-num, 0.0f, num));
    Vector3 threeDp2 = this.TrimToThreeDP(this.gridPoints[i] + new Vector3(num, 0.0f, num));
    Vector3 threeDp3 = this.TrimToThreeDP(this.gridPoints[i] + new Vector3(num, 0.0f, -num));
    Vector3 threeDp4 = this.TrimToThreeDP(this.gridPoints[i] + new Vector3(-num, 0.0f, -num));
    switch (this.blocktype)
    {
      case GridSquare.BlockType.BlockBoth:
        RaycastHit hitInfo1;
        if (!Physics.Raycast(this.gridPoints[i], Vector3.down, out hitInfo1, this.GroundDistance) || (double) hitInfo1.distance >= (double) this.GroundDistance)
          break;
        if (this.checkGroundHits)
          Debug.Log((object) hitInfo1.distance);
        if (!this.CheckCellStatus(threeDp1) && !this.CheckCellStatus(threeDp2) && !this.CheckCellStatus(threeDp3) && !this.CheckCellStatus(threeDp4))
          break;
        this.createPhysicalGridCellObject(prefab, i, false);
        break;
      case GridSquare.BlockType.BlockAbove:
        if (!this.CheckCellStatus(threeDp1) && !this.CheckCellStatus(threeDp2) && !this.CheckCellStatus(threeDp3) && !this.CheckCellStatus(threeDp4))
          break;
        this.createPhysicalGridCellObject(prefab, i, false);
        break;
      case GridSquare.BlockType.BlockBelow:
        RaycastHit hitInfo2;
        if (!Physics.Raycast(this.gridPoints[i], Vector3.down, out hitInfo2, this.GroundDistance) || (double) hitInfo2.distance >= (double) this.GroundDistance)
          break;
        if (this.checkGroundHits)
          Debug.Log((object) hitInfo2.distance);
        this.createPhysicalGridCellObject(prefab, i, false);
        break;
    }
  }

  private Vector3 TrimToThreeDP(Vector3 num)
  {
    num.x = float.Parse(num.x.ToString("F3"));
    num.y = float.Parse(num.y.ToString("F3"));
    num.z = float.Parse(num.z.ToString("F3"));
    return num;
  }

  public void CreateAutoCellBlock(GameObject prefab, int i, bool preview)
  {
    float num = this.cellSize * 0.5f;
    Vector3 cellPoint1 = new Vector3(-num, 0.0f, num);
    Vector3 cellPoint2 = new Vector3(num, 0.0f, num);
    Vector3 cellPoint3 = new Vector3(num, 0.0f, -num);
    Vector3 cellPoint4 = new Vector3(-num, 0.0f, -num);
    bool flag1 = CheckPoint(cellPoint1);
    bool flag2 = CheckPoint(cellPoint2);
    bool flag3 = CheckPoint(cellPoint3);
    bool flag4 = CheckPoint(cellPoint4);
    this.ClearAbove(i);
    switch (this.blocktype)
    {
      case GridSquare.BlockType.BlockBoth:
        if (((this.decorateType != GridSquare.DecorateType.None ? 1 : (flag1 & flag2 & flag3 ? 1 : 0)) & (flag4 ? 1 : 0)) != 0 && this.ClearAbove(i))
        {
          if (this.gridType != GridSquare.GridType.Points)
          {
            this.createPhysicalGridCellObject(prefab, i, false);
            if (!this.autoCellBlockPreview)
              break;
            GridSquare.freeCells.Add(prefab.GetComponent<MeshRenderer>());
            break;
          }
          if (!this.autoCellBlockPreview)
            break;
          this.createPhysicalGridCellObject(prefab, i, false);
          GridSquare.freeCells.Add(prefab.GetComponent<MeshRenderer>());
          break;
        }
        if ((Object) this.blockedAboveCellPrefab != (Object) null && (this.decorateType != GridSquare.DecorateType.None || flag1 & flag2 & flag3))
          this.createPhysicalGridCellObject(this.blockedAboveCellPrefab, i, true);
        if ((Object) this.blockedBelowCellPrefab != (Object) null && this.ClearAbove(i))
          this.createPhysicalGridCellObject(this.blockedBelowCellPrefab, i, true);
        if (!this.autoCellBlockPreview)
        {
          this.ChangeCellStatus(this.cells[i], this.gameObject);
          break;
        }
        if (preview)
          this.createPhysicalGridCellObject(prefab, i, true);
        else
          this.ChangeCellStatus(this.cells[i], this.gameObject);
        if (!this.autoCellBlockPreview)
          break;
        GridSquare.blockedCells.Add(prefab.GetComponent<MeshRenderer>());
        break;
      case GridSquare.BlockType.BlockAbove:
        if (this.ClearAbove(i))
        {
          if (this.gridType != GridSquare.GridType.Points)
          {
            this.createPhysicalGridCellObject(prefab, i, false);
            if (!this.autoCellBlockPreview)
              break;
            GridSquare.freeCells.Add(prefab.GetComponent<MeshRenderer>());
            break;
          }
          if (!this.autoCellBlockPreview)
            break;
          this.createPhysicalGridCellObject(prefab, i, false);
          GridSquare.freeCells.Add(prefab.GetComponent<MeshRenderer>());
          break;
        }
        if ((Object) this.blockedAboveCellPrefab != (Object) null)
          this.createPhysicalGridCellObject(this.blockedAboveCellPrefab, i, true);
        if (Application.isPlaying)
        {
          this.ChangeCellStatus(this.cells[i], this.gameObject);
          break;
        }
        if (preview)
          this.createPhysicalGridCellObject(prefab, i, true);
        else
          this.ChangeCellStatus(this.cells[i], this.gameObject);
        if (!this.autoCellBlockPreview)
          break;
        GridSquare.blockedCells.Add(prefab.GetComponent<MeshRenderer>());
        break;
      case GridSquare.BlockType.BlockBelow:
        if (flag1 & flag2 & flag3 & flag4)
        {
          if (this.gridType != GridSquare.GridType.Points)
          {
            this.createPhysicalGridCellObject(prefab, i, false);
            if (!this.autoCellBlockPreview)
              break;
            GridSquare.freeCells.Add(prefab.GetComponent<MeshRenderer>());
            break;
          }
          if (!this.autoCellBlockPreview)
            break;
          this.createPhysicalGridCellObject(prefab, i, false);
          GridSquare.freeCells.Add(prefab.GetComponent<MeshRenderer>());
          break;
        }
        if ((Object) this.blockedBelowCellPrefab != (Object) null)
          this.createPhysicalGridCellObject(this.blockedBelowCellPrefab, i, true);
        if (Application.isPlaying)
        {
          this.ChangeCellStatus(this.cells[i], this.gameObject);
          break;
        }
        if (preview)
          this.createPhysicalGridCellObject(prefab, i, true);
        else
          this.ChangeCellStatus(this.cells[i], this.gameObject);
        if (!this.autoCellBlockPreview)
          break;
        GridSquare.blockedCells.Add(prefab.GetComponent<MeshRenderer>());
        break;
    }
    RaycastHit hit;

    bool CheckPoint(Vector3 cellPoint)
    {
      if (!Physics.Raycast(this.cells[i] + cellPoint, Vector3.down, out hit, this.GroundDistance, 1 << this.groundLayer) || (double) hit.distance >= (double) this.GroundDistance)
        return false;
      if (this.checkGroundHits)
        Debug.Log((object) hit.distance);
      return true;
    }
  }

  private bool ClearAbove(int i)
  {
    if (this.decorateType != GridSquare.DecorateType.None)
      return true;
    bool flag = true;
    foreach (Collider collider in Physics.OverlapBox(this.cells[i] + new Vector3(0.0f, this.checkBoxOffset + this.aboveCheckBoxHeight * 0.5f, 0.0f), this.GetCheckBoxSize(), Quaternion.identity, -1, QueryTriggerInteraction.Ignore))
    {
      if (!(bool) (Object) collider.GetComponent<GridSquare>() && (int) this.ignoreLayers != ((int) this.ignoreLayers | 1 << collider.gameObject.layer))
        flag = false;
    }
    return flag;
  }

  private void createPhysicalGridCellObject(GameObject prefab, int i, bool blocked)
  {
    if (this.gridType == GridSquare.GridType.Points && !(bool) (Object) this.pointsPrefab || this.gridType != GridSquare.GridType.Points && this.gridType != GridSquare.GridType.Lines && Application.isPlaying && (Object) this.gridCellPrefab == (Object) null)
      return;
    switch (this.gridType)
    {
      case GridSquare.GridType.SingleCell:
      case GridSquare.GridType.Chequered:
      case GridSquare.GridType.Simple:
        this.CreateSingleGridCellInstance(prefab, i, blocked);
        break;
      case GridSquare.GridType.Points:
        if (Application.isPlaying || this.createInEditor && !this.autoCellBlockPreview)
        {
          GameObject gameObject = Object.Instantiate<GameObject>(prefab, this.gridPoints[i], Quaternion.identity);
          gameObject.transform.parent = this.pointsContainer.transform;
          gameObject.transform.localScale = gameObject.transform.localScale with
          {
            x = this.pointRadius,
            z = this.pointRadius
          };
          gameObject.name = "GridPoint: " + this.gridPoints[i].ToString();
          break;
        }
        this.CreateSingleGridCellInstance(prefab, i, blocked);
        break;
      case GridSquare.GridType.Lines:
        if (Application.isPlaying || this.createInEditor && !this.autoCellBlockPreview)
        {
          GameObject gameObject = Object.Instantiate<GameObject>(prefab, this.cells[i], Quaternion.identity);
          gameObject.transform.parent = this.linesContainer.transform;
          gameObject.name = "GridLine";
          break;
        }
        this.CreateSingleGridCellInstance(prefab, i, blocked);
        break;
    }
  }

  private GameObject CreateSingleGridCellInstance(GameObject prefab, int i, bool blocked)
  {
    GameObject gridCellInstance = !((Object) prefab != (Object) null) ? new GameObject() : Object.Instantiate<GameObject>(prefab, this.cells[i], prefab.transform.rotation);
    gridCellInstance.transform.parent = this.cellContainer.transform;
    Vector3 localScale = gridCellInstance.transform.localScale;
    localScale.x *= this.cellSize;
    localScale.z *= this.cellSize;
    gridCellInstance.transform.localScale = localScale;
    if (!blocked)
      gridCellInstance.name = "GridCell: " + this.cells[i].ToString();
    else
      gridCellInstance.name = "BlockedCell: " + this.cells[i].ToString();
    if (!this.autoCellBlockPreview)
      this.ChangeGridCellStatus(this.cells[i], gridCellInstance);
    else if (!blocked)
      GridSquare.freeCells.Add(gridCellInstance.GetComponent<MeshRenderer>());
    else
      GridSquare.blockedCells.Add(gridCellInstance.GetComponent<MeshRenderer>());
    return gridCellInstance;
  }

  public Vector3 GetCheckBoxSize()
  {
    this.checkBoxSize = new Vector3((float) ((double) this.cellSize * (double) this.aboveCheckBoxSize * 0.5), this.aboveCheckBoxHeight * 0.5f, (float) ((double) this.cellSize * (double) this.aboveCheckBoxSize * 0.5));
    return this.checkBoxSize;
  }

  public void CreateGrid()
  {
    if (this.gridWidth <= 0 || this.gridHeight <= 0)
      return;
    this.gridPoints = new Vector3[(this.gridWidth + 1) * (this.gridHeight + 1)];
    int index1 = 0;
    for (int index2 = 0; index2 <= this.gridWidth; ++index2)
    {
      for (int index3 = 0; index3 <= this.gridHeight; ++index3)
      {
        this.gridPoints[index1] = new Vector3(this.transform.position.x + (float) index2 * this.cellSize, this.transform.position.y, this.transform.position.z + (float) index3 * this.cellSize);
        ++index1;
      }
    }
  }

  public void CreateGridCells()
  {
    this.numCells = this.gridHeight * this.gridWidth;
    this.cells = new Vector3[this.numCells];
    if (this.gridPoints == null)
      return;
    int num = 1;
    int index = 0;
    for (; num < this.gridPoints.Length - this.gridHeight; ++num)
    {
      if (num % (this.gridHeight + 1) != 0)
      {
        this.cells[index] = this.gridPoints[num - 1] + new Vector3(this.cellSize, 0.0f, this.cellSize) * 0.5f;
        float x = float.Parse(this.cells[index].x.ToString("F3"));
        float y = float.Parse(this.cells[index].y.ToString("F3"));
        float z = float.Parse(this.cells[index].z.ToString("F3"));
        this.cells[index] = new Vector3(x, y, z);
        ++index;
      }
    }
  }

  public void CreateGridStatus()
  {
    this.gridCellsStatus = new Dictionary<Vector3, GameObject>();
    for (int index = 0; index < this.cells.Length; ++index)
      this.gridCellsStatus.Add(this.cells[index], (GameObject) null);
  }

  public void CreateGridCellStatus()
  {
    this.gridCells = new Dictionary<Vector3, GameObject>();
    for (int index = 0; index < this.cells.Length; ++index)
      this.gridCells.Add(this.cells[index], (GameObject) null);
  }

  public bool CheckCellStatus(Vector3 cellPos)
  {
    GameObject gameObject;
    bool flag = this.gridCellsStatus.TryGetValue(cellPos, out gameObject);
    return (Object) gameObject == (Object) null & flag;
  }

  public bool CheckIfOnGrid(Vector3 cellPos)
  {
    GameObject gameObject;
    this.gridCellsStatus.TryGetValue(cellPos, out gameObject);
    return !((Object) gameObject != (Object) this.gameObject);
  }

  public void ChangeCellStatus(Vector3 cellPos, GameObject obj)
  {
    this.gridCellsStatus[cellPos] = obj;
  }

  public void ChangeGridCellStatus(Vector3 cellPrefabPos, GameObject obj)
  {
    this.gridCells[cellPrefabPos] = obj;
  }

  public GameObject GetCellObject(Vector3 pos)
  {
    GameObject cellObject;
    this.gridCells.TryGetValue(pos, out cellObject);
    return cellObject;
  }

  public GameObject GetGridObject(Vector3 pos)
  {
    GameObject gridObject;
    this.gridCellsStatus.TryGetValue(pos, out gridObject);
    return gridObject;
  }

  private void CreateSingleCellGrid()
  {
    if (this.gridType == GridSquare.GridType.Chequered)
    {
      if (this.autoCellBlocking)
      {
        int i = 0;
        for (int index1 = 0; index1 < this.gridWidth; ++index1)
        {
          for (int index2 = 0; index2 < this.gridHeight; ++index2)
          {
            if ((index1 + index2) % 2 == 0)
              this.CreateAutoCellBlock(this.gridCellPrefab, i, false);
            else if ((bool) (Object) this.secondGridCellPrefab)
            {
              this.CreateAutoCellBlock(this.secondGridCellPrefab, i, false);
            }
            else
            {
              this.ChangeGridCellStatus(this.cells[i], this.gameObject);
              Debug.Log((object) "Assign a second prefab in inspector for checkered pattern");
            }
            ++i;
          }
        }
      }
      else
      {
        int i = 0;
        for (int index3 = 0; index3 < this.gridWidth; ++index3)
        {
          for (int index4 = 0; index4 < this.gridHeight; ++index4)
          {
            if ((index3 + index4) % 2 == 0)
              this.createPhysicalGridCellObject(this.gridCellPrefab, i, false);
            else if ((bool) (Object) this.secondGridCellPrefab)
              this.createPhysicalGridCellObject(this.secondGridCellPrefab, i, false);
            else
              Debug.Log((object) "Assign a second prefab in inspector for checkered pattern");
            ++i;
          }
        }
      }
    }
    if (this.gridType != GridSquare.GridType.SingleCell)
      return;
    if (this.autoCellBlocking)
    {
      for (int i = 0; i < this.cells.Length; ++i)
        this.CreateAutoCellBlock(this.gridCellPrefab, i, false);
    }
    else
    {
      for (int i = 0; i < this.cells.Length; ++i)
        this.createPhysicalGridCellObject(this.gridCellPrefab, i, false);
    }
  }

  private void CreateSimpleGrid()
  {
    this.meshVertices = new Vector3[4]
    {
      this.gridPoints[0] - this.transform.position,
      this.gridPoints[this.gridHeight] - this.transform.position,
      this.gridPoints[this.gridWidth * (this.gridHeight + 1)] - this.transform.position,
      this.gridPoints[this.gridPoints.Length - 1] - this.transform.position
    };
    this.meshTriangles = new int[6]{ 0, 1, 2, 1, 3, 2 };
    this.CreateMesh();
  }

  private void CreateMesh()
  {
    this.mesh.Clear();
    this.mesh.vertices = this.meshVertices;
    this.mesh.triangles = this.meshTriangles;
    this.mesh.name = "SimpleGridMesh";
    this.CreateUVs();
    this.mesh.uv = this.uvs;
    this.UpdateMaterial();
    this.mesh.RecalculateNormals();
  }

  private void CreateUVs()
  {
    this.uvs = new Vector2[this.meshVertices.Length];
    this.uvs[0] = new Vector2(0.0f, 0.0f);
    this.uvs[1] = new Vector2(0.0f, 1f);
    this.uvs[2] = new Vector2(1f, 0.0f);
    this.uvs[3] = new Vector2(1f, 1f);
  }

  private void UpdateMaterial()
  {
    if (!(bool) (Object) this.rend)
      return;
    this.rend.sharedMaterial.mainTextureScale = new Vector2((float) this.gridWidth / this.tileX, (float) this.gridHeight / this.tileY);
  }

  private void CreatePointGrid()
  {
    if (this.autoCellBlocking)
    {
      for (int i = 0; i < this.cells.Length; ++i)
        this.CreateAutoCellBlock(this.pointsPrefab, i, false);
      for (int i = 0; i < this.gridPoints.Length; ++i)
        this.CreatePointObjects(this.pointsPrefab, i);
    }
    else
    {
      for (int i = 0; i < this.gridPoints.Length; ++i)
        this.createPhysicalGridCellObject(this.pointsPrefab, i, false);
    }
  }

  private void CreateLinesGrid()
  {
    Vector3 vector3 = new Vector3((float) (-(double) this.cellSize * 0.5), 0.0f, (float) (-(double) this.cellSize * 0.5));
    this.linesVertices = new Vector3[8]
    {
      new Vector3(this.linesThickness, 0.0f, this.linesThickness) + vector3,
      new Vector3(-this.linesThickness, 0.0f, -this.linesThickness) + vector3,
      new Vector3(-this.linesThickness, 0.0f, this.cellSize + this.linesThickness) + vector3,
      new Vector3(this.linesThickness, 0.0f, this.cellSize - this.linesThickness) + vector3,
      new Vector3(this.cellSize + this.LinesThickness, 0.0f, this.cellSize + this.LinesThickness) + vector3,
      new Vector3(this.cellSize - this.LinesThickness, 0.0f, this.cellSize - this.LinesThickness) + vector3,
      new Vector3(this.cellSize + this.linesThickness, 0.0f, -this.linesThickness) + vector3,
      new Vector3(this.cellSize - this.linesThickness, 0.0f, this.linesThickness) + vector3
    };
    this.linesTriangles = new int[24]
    {
      0,
      1,
      2,
      0,
      2,
      3,
      2,
      4,
      3,
      3,
      4,
      5,
      4,
      6,
      5,
      5,
      6,
      7,
      7,
      6,
      1,
      0,
      7,
      1
    };
    this.linesMesh.Clear();
    this.linesMesh.vertices = this.linesVertices;
    this.linesMesh.triangles = this.linesTriangles;
    this.linesMesh.name = "LinesMesh";
    this.line = new GameObject("Line");
    this.line.AddComponent<MeshFilter>().mesh = this.linesMesh;
    MeshRenderer component = this.GetComponent<MeshRenderer>();
    MeshRenderer meshRenderer = this.line.AddComponent<MeshRenderer>();
    meshRenderer.sharedMaterial = component.sharedMaterial;
    meshRenderer.shadowCastingMode = component.shadowCastingMode;
    meshRenderer.receiveShadows = component.receiveShadows;
    meshRenderer.allowOcclusionWhenDynamic = component.allowOcclusionWhenDynamic;
    for (int i = 0; i < this.cells.Length; ++i)
    {
      if (this.autoCellBlocking)
        this.CreateAutoCellBlock(this.line, i, false);
      else
        this.createPhysicalGridCellObject(this.line, i, false);
    }
    if (this.createInEditor)
      Object.DestroyImmediate((Object) this.line);
    else
      Object.Destroy((Object) this.line);
  }

  private void SetColliderSize()
  {
    this.meshCollider.size = new Vector3((float) this.gridWidth * this.cellSize, this.colliderThickness, (float) this.gridHeight * this.cellSize);
    this.meshCollider.center = new Vector3((float) ((double) this.gridWidth * (double) this.cellSize / 2.0), this.colliderThickness / 2f, (float) ((double) this.gridHeight * (double) this.cellSize / 2.0));
  }

  private void OnValidate()
  {
    if (Application.isPlaying)
      return;
    this.CreateGrid();
    this.CreateGridCells();
  }

  private void OnDrawGizmos()
  {
    Gizmos.color = Color.red;
    if (!this.transform.hasChanged)
      return;
    this.CreateGrid();
    this.CreateGridCells();
    this.transform.hasChanged = false;
  }

  private void DrawSimpleLines()
  {
    Gizmos.DrawLine(this.gridPoints[0], this.gridPoints[this.gridHeight]);
    Gizmos.DrawLine(this.gridPoints[this.gridHeight], this.gridPoints[this.gridPoints.Length - 1]);
    Gizmos.DrawLine(this.gridPoints[this.gridPoints.Length - 1], this.gridPoints[this.gridPoints.Length - 1 - this.gridHeight]);
    Gizmos.DrawLine(this.gridPoints[0], this.gridPoints[this.gridPoints.Length - 1 - this.gridHeight]);
  }

  private void DrawAutoCellBlockingRays()
  {
    for (int index = 0; index < this.gridPoints.Length; ++index)
      Gizmos.DrawLine(this.gridPoints[index], this.gridPoints[index] + new Vector3(0.0f, -this.GroundDistance, 0.0f));
  }

  private void DrawAutoCellBlockingBoxes()
  {
    if (this.cells == null)
      return;
    for (int index = 0; index < this.cells.Length; ++index)
      Gizmos.DrawWireCube(this.cells[index] + new Vector3(0.0f, this.checkBoxOffset + this.aboveCheckBoxHeight * 0.5f, 0.0f), new Vector3(this.cellSize * this.aboveCheckBoxSize, this.aboveCheckBoxHeight, this.cellSize * this.aboveCheckBoxSize));
  }

  private void DrawLines()
  {
    if (this.gridHeight <= 0 || this.gridWidth <= 0)
      return;
    for (int index1 = 0; index1 < this.gridWidth + 1; ++index1)
    {
      for (int index2 = 0; index2 < this.gridHeight; ++index2)
        Gizmos.DrawLine(this.gridPoints[index1 * (this.gridHeight + 1) + index2], this.gridPoints[index1 * (this.gridHeight + 1) + index2 + 1]);
    }
    for (int index3 = 0; index3 < this.gridHeight + 1; ++index3)
    {
      for (int index4 = 0; index4 < this.gridWidth; ++index4)
        Gizmos.DrawLine(this.gridPoints[index3 * this.gridWidth + index4], this.gridPoints[index3 * this.gridWidth + (this.gridHeight + 1) + index4]);
    }
  }

  public List<GameObject> GetCellsDictionary()
  {
    List<GameObject> cellsDictionary = new List<GameObject>();
    foreach (KeyValuePair<Vector3, GameObject> gridCellsStatu in this.gridCellsStatus)
      cellsDictionary.Add(gridCellsStatu.Value);
    return cellsDictionary;
  }

  public List<GameObject> GetGridCellsDictionary()
  {
    List<GameObject> gridCellsDictionary = new List<GameObject>();
    foreach (KeyValuePair<Vector3, GameObject> gridCell in this.gridCells)
      gridCellsDictionary.Add(gridCell.Value);
    return gridCellsDictionary;
  }

  public enum GridType
  {
    SingleCell,
    Chequered,
    Simple,
    Points,
    Lines,
  }

  public enum BlockType
  {
    BlockBoth,
    BlockAbove,
    BlockBelow,
  }

  public enum DecorateType
  {
    None,
    Down,
    Top,
    Wall,
  }
}
