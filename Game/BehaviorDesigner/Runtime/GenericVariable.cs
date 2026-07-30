// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.GenericVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class GenericVariable
{
  [SerializeField]
  public string type = "SharedString";
  [SerializeField]
  public SharedVariable value;

  public GenericVariable()
  {
    this.value = Activator.CreateInstance(TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.SharedString")) as SharedVariable;
  }
}
