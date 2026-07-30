// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_CullingContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public class Optimizers_CullingContainer
{
  private int MaxSlots = 1000;
  public bool Destroying;

  public int ID { get; private set; }

  public bool HaveFreeSlots => this.HighestIndex < this.MaxSlots - 1;

  public CullingGroup CullingGroup { get; private set; }

  public Optimizer_Base[] Optimizers { get; private set; }

  public BoundingSphere[] CullingSpheres { get; private set; }

  public int BoundingCount { get; private set; }

  public float[] DistanceLevels { get; private set; }

  public int HighestIndex { get; private set; }

  public int LowestFreeIndex { get; private set; }

  public int SlotsTaken { get; private set; }

  public Optimizers_CullingContainer(int maxSlots)
  {
    this.MaxSlots = maxSlots;
    this.SlotsTaken = 0;
    this.Optimizers = new Optimizer_Base[this.MaxSlots];
    this.HighestIndex = 0;
  }

  public void InitializeContainer(int id, float[] distances, Camera targetCamera)
  {
    this.ID = id;
    this.DistanceLevels = new float[distances.Length + 2];
    this.DistanceLevels[0] = Mathf.Epsilon;
    for (int index = 1; index < distances.Length + 1; ++index)
      this.DistanceLevels[index] = distances[index - 1];
    this.DistanceLevels[this.DistanceLevels.Length - 1] = distances[distances.Length - 1] * 1.5f;
    this.CullingGroup = new CullingGroup()
    {
      targetCamera = targetCamera
    };
    this.CullingSpheres = new BoundingSphere[this.MaxSlots];
    this.CullingGroup.SetBoundingSpheres(this.CullingSpheres);
    this.BoundingCount = 0;
    this.HighestIndex = -1;
    this.LowestFreeIndex = -1;
    this.CullingGroup.SetBoundingSphereCount(this.BoundingCount);
    this.CullingGroup.onStateChanged = new CullingGroup.StateChanged(this.CullingGroupStateChanged);
    this.CullingGroup.SetBoundingDistances(this.DistanceLevels);
    if (!(bool) (Object) targetCamera)
      return;
    this.CullingGroup.SetDistanceReferencePoint(targetCamera.transform);
  }

  public void SetNewCamera(Camera cam)
  {
    if ((Object) cam == (Object) null)
      return;
    this.CullingGroup.targetCamera = cam;
    this.CullingGroup.SetDistanceReferencePoint(cam.transform);
    for (int index = 0; index < this.Optimizers.Length; ++index)
    {
      if (!((Object) this.Optimizers[index] == (Object) null))
        this.Optimizers[index].RefreshCamera(cam);
    }
  }

  public bool AddOptimizer(Optimizer_Base optimizer)
  {
    if (!this.HaveFreeSlots)
      return false;
    if (!optimizer.UseMultiShape)
    {
      int sphereId = this.HighestIndex + 1;
      this.CullingSpheres[sphereId].position = optimizer.GetReferencePosition();
      this.CullingSpheres[sphereId].radius = optimizer.GetDetectionRadiusRaw() * Optimizer_Base.GetScaler(optimizer.transform);
      this.Optimizers[sphereId] = optimizer;
      optimizer.AssignToContainer(this, sphereId, ref this.CullingSpheres[sphereId]);
      ++this.HighestIndex;
      ++this.BoundingCount;
      this.CullingGroup.SetBoundingSphereCount(this.BoundingCount);
      ++this.SlotsTaken;
    }
    else
    {
      int[] sphereIds = new int[optimizer.Shapes.Count];
      for (int index1 = 0; index1 < optimizer.Shapes.Count; ++index1)
      {
        int index2 = this.HighestIndex + 1;
        sphereIds[index1] = index2;
        if ((Object) optimizer.Shapes[index1].transform == (Object) null)
        {
          this.CullingSpheres[index2].radius = optimizer.Shapes[index1].radius * optimizer.DetectionRadius;
          this.CullingSpheres[index2].position = optimizer.transform.TransformPoint(optimizer.Shapes[index1].position);
        }
        else
        {
          this.CullingSpheres[index2].position = optimizer.Shapes[index1].transform.TransformPoint(optimizer.Shapes[index1].position);
          this.CullingSpheres[index2].radius = optimizer.Shapes[index1].radius * optimizer.DetectionRadius;
        }
        this.Optimizers[index2] = optimizer;
        ++this.HighestIndex;
        ++this.BoundingCount;
        this.CullingGroup.SetBoundingSphereCount(this.BoundingCount);
        ++this.SlotsTaken;
      }
      optimizer.AssignToContainer(this, sphereIds);
    }
    return true;
  }

  public void RemoveOptimizer(Optimizer_Base optimizer)
  {
    if (this.Optimizers == null)
      return;
    if (!optimizer.UseMultiShape)
    {
      this.LowestFreeIndex = optimizer.ContainerSphereId;
      this.CullingSpheres[this.LowestFreeIndex].radius = 0.0f;
      this.Optimizers[this.LowestFreeIndex] = (Optimizer_Base) null;
      this.MoveStackOptimizerToFreeSlot();
      --this.SlotsTaken;
      this.CullingGroup.SetBoundingSphereCount(this.BoundingCount);
    }
    else
    {
      for (int index = 0; index < optimizer.ContainerSphereIds.Length; ++index)
      {
        int lowestFreeIndex = this.LowestFreeIndex;
        this.LowestFreeIndex = optimizer.ContainerSphereIds[index];
        this.CullingSpheres[this.LowestFreeIndex].radius = 0.0f;
        this.Optimizers[this.LowestFreeIndex] = (Optimizer_Base) null;
        this.MoveStackOptimizerToFreeSlot();
        --this.SlotsTaken;
        this.CullingGroup.SetBoundingSphereCount(this.BoundingCount);
      }
    }
  }

  private void MoveStackOptimizerToFreeSlot()
  {
    if (this.Optimizers == null || this.HighestIndex >= this.Optimizers.Length)
      return;
    Optimizer_Base optimizer = this.Optimizers[this.HighestIndex];
    this.Optimizers[this.HighestIndex] = (Optimizer_Base) null;
    --this.HighestIndex;
    --this.BoundingCount;
    if ((Object) optimizer == (Object) null)
      return;
    int lowestFreeIndex = this.LowestFreeIndex;
    this.LowestFreeIndex = this.HighestIndex + 1;
    if (lowestFreeIndex < 0 || lowestFreeIndex >= this.CullingSpheres.Length)
      return;
    if (!optimizer.UseMultiShape)
    {
      this.CullingSpheres[lowestFreeIndex].position = optimizer.GetReferencePosition();
      this.CullingSpheres[lowestFreeIndex].radius = optimizer.GetDetectionRadiusRaw() * Optimizer_Base.GetScaler(optimizer.transform);
      this.Optimizers[lowestFreeIndex] = optimizer;
      optimizer.AssignToContainer(this, lowestFreeIndex, ref this.CullingSpheres[lowestFreeIndex]);
    }
    else
    {
      int index1 = -1;
      for (int index2 = 0; index2 < optimizer.ContainerSphereIds.Length; ++index2)
      {
        if (optimizer.ContainerSphereIds[index2] == this.HighestIndex + 1)
        {
          index1 = index2;
          break;
        }
      }
      if (index1 == -1)
        return;
      optimizer.ContainerSphereIds[index1] = lowestFreeIndex;
      this.CullingSpheres[lowestFreeIndex].position = !((Object) optimizer.Shapes[index1].transform == (Object) null) ? optimizer.Shapes[index1].transform.TransformPoint(optimizer.Shapes[index1].position) : optimizer.transform.TransformPoint(optimizer.Shapes[index1].position);
      this.CullingSpheres[lowestFreeIndex].radius = optimizer.Shapes[index1].radius * optimizer.DetectionRadius;
      this.Optimizers[lowestFreeIndex] = optimizer;
      optimizer.AssignToContainer(this, lowestFreeIndex, ref this.CullingSpheres[lowestFreeIndex]);
    }
  }

  private void CullingGroupStateChanged(CullingGroupEvent cullingEvent)
  {
    if (!((Object) this.Optimizers[cullingEvent.index] != (Object) null))
      return;
    this.Optimizers[cullingEvent.index].CullingGroupStateChanged(cullingEvent);
  }

  public void Dispose()
  {
    this.CullingGroup.Dispose();
    this.CullingGroup = (CullingGroup) null;
    this.Optimizers = (Optimizer_Base[]) null;
  }

  public static int GetId(float[] distances)
  {
    float num = (float) (distances.Length * 179);
    if (distances.Length != 0)
    {
      num += distances[0];
      if (distances.Length > 1)
      {
        num += distances[1];
        if (distances.Length > 2)
        {
          num += distances[2];
          if (distances.Length > 3)
          {
            num += distances[3];
            if (distances.Length > 4)
            {
              num += distances[4];
              if (distances.Length > 5)
              {
                num += distances[5];
                if (distances.Length > 6)
                {
                  num += distances[6];
                  if (distances.Length > 7)
                    num += distances[7];
                }
              }
            }
          }
        }
      }
    }
    return num.GetHashCode();
  }
}
