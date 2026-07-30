// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedFloat : SharedVariable<float>
{
  public static implicit operator SharedFloat(float value)
  {
    SharedFloat sharedFloat = new SharedFloat();
    sharedFloat.Value = value;
    return sharedFloat;
  }
}
