// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedPointType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedPointType : SharedVariable<PointType>
{
  public static implicit operator SharedPointType(PointType value)
  {
    SharedPointType sharedPointType = new SharedPointType();
    sharedPointType.mValue = value;
    return sharedPointType;
  }
}
