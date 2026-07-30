// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class SharedBeUnit : SharedVariable<BeUnit>
{
  public static implicit operator SharedBeUnit(BeUnit value)
  {
    SharedBeUnit sharedBeUnit = new SharedBeUnit();
    sharedBeUnit.mValue = value;
    return sharedBeUnit;
  }
}
