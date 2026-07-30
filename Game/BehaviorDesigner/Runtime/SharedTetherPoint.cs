// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedTetherPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UltimateSpawner.Spawning;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class SharedTetherPoint : SharedVariable<TetherPoint>
{
  public static implicit operator SharedTetherPoint(TetherPoint value)
  {
    SharedTetherPoint sharedTetherPoint = new SharedTetherPoint();
    sharedTetherPoint.mValue = value;
    return sharedTetherPoint;
  }
}
