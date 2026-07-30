// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.RequiredComponentAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class RequiredComponentAttribute : Attribute
{
  public readonly Type mComponentType;

  public Type ComponentType => this.mComponentType;

  public RequiredComponentAttribute(Type componentType) => this.mComponentType = componentType;
}
