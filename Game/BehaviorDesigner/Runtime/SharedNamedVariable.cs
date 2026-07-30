// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedNamedVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedNamedVariable : SharedVariable<NamedVariable>
{
  public SharedNamedVariable() => this.mValue = new NamedVariable();

  public static implicit operator SharedNamedVariable(NamedVariable value)
  {
    SharedNamedVariable sharedNamedVariable = new SharedNamedVariable();
    sharedNamedVariable.mValue = value;
    return sharedNamedVariable;
  }
}
