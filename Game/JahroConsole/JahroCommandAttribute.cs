// Decompiled with JetBrains decompiler
// Type: JahroConsole.JahroCommandAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace JahroConsole;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
public class JahroCommandAttribute : Attribute
{
  private readonly string methodName;
  private readonly string methodDescription;
  private readonly string groupName;

  public JahroCommandAttribute(string methodName)
    : this(methodName, "", "")
  {
  }

  public JahroCommandAttribute(string methodName, string methodDescription)
    : this(methodName, methodDescription, "")
  {
  }

  public JahroCommandAttribute(string methodName, string methodDescription, string groupName)
  {
    this.methodName = methodName;
    this.methodDescription = methodDescription;
    this.groupName = groupName;
  }

  public string MethodName => this.methodName;

  public string MethodDescription => this.methodDescription;

  public string GroupName => this.groupName;
}
