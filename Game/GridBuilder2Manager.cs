// Decompiled with JetBrains decompiler
// Type: GridBuilder2Manager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GridBuilder2Manager : MonoBehaviour
{
  [SerializeField]
  private GridSelector gridSelector;
  [SerializeField]
  private ObjectPlacer objectPlacer;
  [SerializeField]
  private ObjectRemover objectRemover;
  [SerializeField]
  private ObjectSelector objectSelector;
  [SerializeField]
  private GridObjectOptions gridObjectOptions;

  public static GridBuilder2Manager Instance { get; private set; }

  public GridSelector GridSelector
  {
    get => this.gridSelector;
    set => this.gridSelector = value;
  }

  public ObjectPlacer ObjectPlacer
  {
    get => this.objectPlacer;
    set => this.objectPlacer = value;
  }

  public ObjectRemover ObjectRemover
  {
    get => this.objectRemover;
    set => this.objectRemover = value;
  }

  public ObjectSelector ObjectSelector
  {
    get => this.objectSelector;
    set => this.objectSelector = value;
  }

  public GridObjectOptions GridObjectOptions
  {
    get => this.gridObjectOptions;
    set => this.gridObjectOptions = value;
  }

  private void Awake()
  {
    if ((Object) GridBuilder2Manager.Instance != (Object) null && (Object) GridBuilder2Manager.Instance != (Object) this)
    {
      Object.Destroy((Object) this);
    }
    else
    {
      GridBuilder2Manager.Instance = this;
      Singleton<WheelManager>.instance.InitGridSquareBuild();
    }
  }

  private void OnDestroy() => Singleton<WheelManager>.instance.ResetGridSquare();
}
