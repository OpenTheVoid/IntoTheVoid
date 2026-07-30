// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.IBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

public interface IBehavior
{
  string GetOwnerName();

  int GetInstanceID();

  BehaviorSource GetBehaviorSource();

  void SetBehaviorSource(BehaviorSource behaviorSource);

  Object GetObject();

  SharedVariable GetVariable(string name);

  void SetVariable(string name, SharedVariable item);

  void SetVariableValue(string name, object value);
}
