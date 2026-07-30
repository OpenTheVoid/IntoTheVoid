// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyGroupMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemyGroupMono : MonoBehaviour
{
  [Header("怪物生成区域配置")]
  [SerializeField]
  [HideInInspector]
  private bool enableEnemySpawnBox;
  [SerializeField]
  [HideInInspector]
  private Vector3 enemySpawnBoxCenter = Vector3.zero;
  [SerializeField]
  [HideInInspector]
  private Vector3 enemySpawnBoxSize = Vector3.one;
  [SerializeField]
  [HideInInspector]
  private Vector3 enemySpawnBoxRotation = Vector3.zero;
  [Header("怪物销毁区域配置")]
  [SerializeField]
  [HideInInspector]
  private bool enableEnemyDestroyBox;
  [SerializeField]
  [HideInInspector]
  private Vector3 enemyDestroyBoxCenter = Vector3.zero;
  [SerializeField]
  [HideInInspector]
  private Vector3 enemyDestroyBoxSize = Vector3.one;
  [SerializeField]
  [HideInInspector]
  private Vector3 enemyDestroyBoxRotation = Vector3.zero;
  [Header("仇恨链接区域配置")]
  [SerializeField]
  [HideInInspector]
  private bool enableBoxSettings;
  [SerializeField]
  [HideInInspector]
  private AreaShape areaShape;
  [SerializeField]
  [HideInInspector]
  private Vector3 boxCenter = Vector3.zero;
  [SerializeField]
  [HideInInspector]
  private Vector3 boxSize = Vector3.one;
  [SerializeField]
  [HideInInspector]
  private Vector3 boxRotation = Vector3.zero;
  [SerializeField]
  [HideInInspector]
  private Vector3 sphereCenter = Vector3.zero;
  [SerializeField]
  [HideInInspector]
  private float sphereRadius;
  [SerializeField]
  [HideInInspector]
  private bool isFraEnemy;
  [SerializeField]
  [HideInInspector]
  private float minDistance;
  [SerializeField]
  [HideInInspector]
  private float maxDistance;
  [SerializeField]
  [HideInInspector]
  private bool farEnemyByWave;
  [SerializeField]
  [HideInInspector]
  private float fraWaveDiameter;

  public bool EnableEnemySpawnBox
  {
    get => this.enableEnemySpawnBox;
    set => this.enableEnemySpawnBox = value;
  }

  public Vector3 EnemySpawnBoxCenter
  {
    get => this.enemySpawnBoxCenter;
    set => this.enemySpawnBoxCenter = value;
  }

  public Vector3 EnemySpawnBoxSize
  {
    get => this.enemySpawnBoxSize;
    set => this.enemySpawnBoxSize = value;
  }

  public Vector3 EnemySpawnBoxRotation
  {
    get => this.enemySpawnBoxRotation;
    set => this.enemySpawnBoxRotation = value;
  }

  public bool EnableEnemyDestroyBox
  {
    get => this.enableEnemyDestroyBox;
    set => this.enableEnemyDestroyBox = value;
  }

  public Vector3 EnemyDestroyBoxCenter
  {
    get => this.enemyDestroyBoxCenter;
    set => this.enemyDestroyBoxCenter = value;
  }

  public Vector3 EnemyDestroyBoxSize
  {
    get => this.enemyDestroyBoxSize;
    set => this.enemyDestroyBoxSize = value;
  }

  public Vector3 EnemyDestroyBoxRotation
  {
    get => this.enemyDestroyBoxRotation;
    set => this.enemyDestroyBoxRotation = value;
  }

  public bool EnableBoxSettings
  {
    get => this.enableBoxSettings;
    set => this.enableBoxSettings = value;
  }

  public AreaShape AreaShape
  {
    get => this.areaShape;
    set => this.areaShape = value;
  }

  public Vector3 BoxCenter
  {
    get => this.boxCenter;
    set => this.boxCenter = value;
  }

  public Vector3 BoxSize
  {
    get => this.boxSize;
    set => this.boxSize = value;
  }

  public Vector3 BoxRotation
  {
    get => this.boxRotation;
    set => this.boxRotation = value;
  }

  public Vector3 SphereCenter
  {
    get => this.sphereCenter;
    set => this.sphereCenter = value;
  }

  public float SphereRadius
  {
    get => this.sphereRadius;
    set => this.sphereRadius = value;
  }

  public bool EnableFarEnemy
  {
    get => this.isFraEnemy;
    set => this.isFraEnemy = value;
  }

  public float MinDistance
  {
    get => this.minDistance;
    set => this.minDistance = value;
  }

  public float MaxDistance
  {
    get => this.maxDistance;
    set => this.maxDistance = value;
  }

  public bool FarEnemyByWave
  {
    get => this.farEnemyByWave;
    set => this.farEnemyByWave = value;
  }

  public float FraWaveDiameter
  {
    get => this.fraWaveDiameter;
    set => this.fraWaveDiameter = value;
  }
}
