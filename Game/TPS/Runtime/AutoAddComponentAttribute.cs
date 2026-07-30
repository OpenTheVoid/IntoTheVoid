// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AutoAddComponentAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class AutoAddComponentAttribute : Attribute
{
  public readonly System.Type mComponentType;

  public AutoAddComponentAttribute(System.Type componentType)
  {
    this.mComponentType = componentType;
  }

  public System.Type ComponentType => this.mComponentType;

  public void ExecuteAdd(GameObject gameObj)
  {
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null || (UnityEngine.Object) gameObj.GetComponent(this.mComponentType) != (UnityEngine.Object) null)
      return;
    gameObj.AddComponent(this.mComponentType);
  }

  public void ExecuteRemove()
  {
  }
}
