// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedBool : SharedVariable<bool>
{
  public static implicit operator SharedBool(bool value)
  {
    SharedBool sharedBool = new SharedBool();
    sharedBool.mValue = value;
    return sharedBool;
  }
}
