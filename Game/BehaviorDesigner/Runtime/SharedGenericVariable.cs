// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedGenericVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedGenericVariable : SharedVariable<GenericVariable>
{
  public SharedGenericVariable() => this.mValue = new GenericVariable();

  public static implicit operator SharedGenericVariable(GenericVariable value)
  {
    SharedGenericVariable sharedGenericVariable = new SharedGenericVariable();
    sharedGenericVariable.mValue = value;
    return sharedGenericVariable;
  }
}
