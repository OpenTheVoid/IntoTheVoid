// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.IVariableSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime;

public interface IVariableSource
{
  SharedVariable GetVariable(string name);

  List<SharedVariable> GetAllVariables();

  void SetVariable(string name, SharedVariable sharedVariable);

  void UpdateVariableName(SharedVariable sharedVariable, string name);

  void SetAllVariables(List<SharedVariable> variables);
}
