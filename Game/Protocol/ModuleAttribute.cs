// Decompiled with JetBrains decompiler
// Type: Protocol.ModuleAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Protocol;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class ModuleAttribute : Attribute
{
  public int MessageCode;
  public string ModuleName;

  public ModuleAttribute(int messageCode, string moduleName)
  {
    this.MessageCode = messageCode;
    this.ModuleName = moduleName;
  }
}
