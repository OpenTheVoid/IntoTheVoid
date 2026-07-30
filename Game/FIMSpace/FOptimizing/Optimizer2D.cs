// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizer2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/2D Optimizer", 2)]
public class Optimizer2D : EssentialOptimizer, IDropHandler, IEventSystemHandler, IFHierarchyIcon
{
  public new string EditorIconPath
  {
    get => PlayerPrefs.GetInt("OptH", 1) == 0 ? "" : "FIMSpace/Optimizers 2/OptEsIconSmall";
  }

  public new void OnDrop(PointerEventData data)
  {
  }

  protected override void Reset()
  {
    this.LODLevels = 1;
    base.Reset();
    this.MaxDistance = 25f;
  }

  protected override void Start()
  {
    this.DetectionBounds.z = 1f;
    this.DetectionOffset.z = 0.0f;
    base.Start();
  }

  public override float GetReferenceDistance()
  {
    return Vector2.Distance((Vector2) this.PreviousPosition, (Vector2) this.LastDynamicCheckCameraPosition);
  }

  public override Vector3 GetReferencePosition()
  {
    return this.transform.position with
    {
      z = OptimizersManager.MainCamera.transform.position.z
    };
  }

  public override void OnValidate()
  {
    this.OptimizingMethod = EOptimizingMethod.Dynamic;
    base.OnValidate();
  }
}
