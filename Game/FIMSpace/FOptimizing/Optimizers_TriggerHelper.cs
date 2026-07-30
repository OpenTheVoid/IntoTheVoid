// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_TriggerHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Optimizers 2/Utilities/Optimizers Trigger Helper")]
public class Optimizers_TriggerHelper : MonoBehaviour
{
  public Optimizer_Base Optimizer;
  public int TriggerIndex = -1;

  public Optimizers_TriggerHelper Initialize(Optimizer_Base optimizer, int index)
  {
    this.Optimizer = optimizer;
    this.TriggerIndex = index;
    return this;
  }

  private void OnTriggerEnter(Collider other)
  {
    if ((Object) this.Optimizer == (Object) null)
    {
      Object.Destroy((Object) this.gameObject);
    }
    else
    {
      if ((Object) other.transform != (Object) this.Optimizer.TargetCamera)
        return;
      this.Optimizer.OnTriggerChange(this, false);
    }
  }

  private void OnTriggerExit(Collider other)
  {
    if ((Object) this.Optimizer == (Object) null)
    {
      Object.Destroy((Object) this.gameObject);
    }
    else
    {
      if ((Object) other.transform != (Object) this.Optimizer.TargetCamera)
        return;
      this.Optimizer.OnTriggerChange(this, true);
    }
  }
}
