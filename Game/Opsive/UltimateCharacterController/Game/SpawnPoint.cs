// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Game.SpawnPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Game;

public class SpawnPoint : MonoBehaviour
{
  [Tooltip("An index value used to group multiple sets of spawn points. A value of -1 will ignore the grouping.")]
  [SerializeField]
  protected int m_Grouping = -1;
  [Tooltip("Specifies the shape in which the spawn point should randomly be determined.")]
  [SerializeField]
  protected SpawnPoint.SpawnShape m_Shape;
  [Tooltip("The size of the spawn shape.")]
  [SerializeField]
  protected float m_Size;
  [Tooltip("Should the object be spawned randomly within the shape?")]
  [SerializeField]
  protected bool m_RandomShapeSpawn = true;
  [Tooltip("Specifies the height of the ground check.")]
  [SerializeField]
  protected float m_GroundSnapHeight;
  [Tooltip("Should the character spawn with a random y direction?")]
  [SerializeField]
  protected bool m_RandomDirection;
  [Tooltip("Should a check be performed to determine if there are any objects obstructing the spawn point?")]
  [SerializeField]
  protected bool m_CheckForObstruction;
  [Tooltip("The maximum number of collision points which the spawn points should check against.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 20;
  [Tooltip("The layers which can obstruct the spawn point.")]
  [SerializeField]
  protected LayerMask m_ObstructionLayers = (LayerMask) ~(1 << LayerManager.Default | 1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("If checking for obstruction, specifies how many times the location should be determined before it is decided that there are no valid spawn locations.")]
  [SerializeField]
  protected int m_PlacementAttempts = 10;
  private Transform m_Transform;
  private Collider[] m_ObstructionColliders;

  public int Grouping
  {
    get => this.m_Grouping;
    set
    {
      if (this.m_Grouping == value)
        return;
      if (Application.isPlaying)
        SpawnPointManager.UpdateSpawnPointGrouping(this, value);
      this.m_Grouping = value;
    }
  }

  public SpawnPoint.SpawnShape Shape
  {
    get => this.m_Shape;
    set => this.m_Shape = value;
  }

  public float Size
  {
    get => this.m_Size;
    set => this.m_Size = value;
  }

  public float GroundSnapHeight
  {
    get => this.m_GroundSnapHeight;
    set => this.m_GroundSnapHeight = value;
  }

  public bool RandomDirection
  {
    get => this.m_RandomDirection;
    set => this.m_RandomDirection = value;
  }

  public bool CheckForObstruction
  {
    get => this.m_CheckForObstruction;
    set => this.m_CheckForObstruction = value;
  }

  public int PlacementAttempts
  {
    get => this.m_PlacementAttempts;
    set => this.m_PlacementAttempts = value;
  }

  private void Awake()
  {
    this.m_Transform = this.transform;
    if (!this.m_CheckForObstruction)
      return;
    this.m_ObstructionColliders = new Collider[this.m_MaxCollisionCount];
  }

  private void OnEnable() => SpawnPointManager.AddSpawnPoint(this);

  public virtual bool GetPlacement(
    GameObject spawningObject,
    ref Vector3 position,
    ref Quaternion rotation)
  {
    position = this.RandomPosition(0);
    if (this.m_CheckForObstruction)
    {
      int attempt = 0;
      bool flag = false;
      while (attempt < this.m_PlacementAttempts)
      {
        if (this.m_Shape == SpawnPoint.SpawnShape.Point)
          flag = true;
        else if (this.m_Shape == SpawnPoint.SpawnShape.Sphere)
        {
          int num = Physics.OverlapSphereNonAlloc(position, this.m_Size / 2f, this.m_ObstructionColliders, (int) this.m_ObstructionLayers, QueryTriggerInteraction.Ignore);
          if ((Object) spawningObject != (Object) null)
          {
            for (int index = num - 1; index > -1 && this.m_ObstructionColliders[index].transform.IsChildOf(spawningObject.transform); --index)
              --num;
          }
          flag = num == 0;
          if (flag)
            break;
        }
        else
        {
          Vector3 zero = Vector3.zero;
          zero.x = zero.z = this.m_Size / 2f;
          zero.y = this.m_GroundSnapHeight / 2f;
          int num = Physics.OverlapBoxNonAlloc(this.m_Transform.TransformPoint(zero), zero, this.m_ObstructionColliders, this.m_Transform.rotation, (int) this.m_ObstructionLayers, QueryTriggerInteraction.Ignore);
          for (int index = num - 1; index > -1 && this.m_ObstructionColliders[index].transform.IsChildOf(spawningObject.transform); --index)
            --num;
          flag = num == 0;
          if (flag)
            break;
        }
        ++attempt;
        position = this.RandomPosition(attempt);
      }
      if (!flag)
        return false;
    }
    RaycastHit hitInfo;
    if ((double) this.m_GroundSnapHeight > 0.0 && Physics.Raycast(position + this.m_Transform.up * this.m_GroundSnapHeight, -this.m_Transform.up, out hitInfo, this.m_GroundSnapHeight + 0.2f, (int) this.m_ObstructionLayers, QueryTriggerInteraction.Ignore))
      position = hitInfo.point + this.m_Transform.up * 0.01f;
    rotation = !this.m_RandomDirection ? this.m_Transform.rotation : Quaternion.Euler(this.m_Transform.up * (float) Random.Range(0, 360));
    return true;
  }

  private Vector3 RandomPosition(int attempt)
  {
    if (attempt == 0 || !this.m_RandomShapeSpawn)
      return this.m_Transform.position;
    Vector3 position = Vector3.zero;
    if (this.m_Shape == SpawnPoint.SpawnShape.Sphere)
      position = (Random.insideUnitSphere * this.m_Size) with
      {
        y = 0.0f
      };
    else if (this.m_Shape == SpawnPoint.SpawnShape.Box)
    {
      float maxInclusive = this.m_Size / 2f;
      position.x = Random.Range(-maxInclusive, maxInclusive);
      position.z = Random.Range(-maxInclusive, maxInclusive);
    }
    return this.m_Transform.TransformPoint(position);
  }

  private void OnDisable() => SpawnPointManager.RemoveSpawnPoint(this);

  public enum SpawnShape
  {
    Point,
    Sphere,
    Box,
  }
}
