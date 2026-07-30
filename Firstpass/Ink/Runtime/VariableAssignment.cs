// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.VariableAssignment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class VariableAssignment : Object
{
  public string variableName { get; protected set; }

  public bool isNewDeclaration { get; protected set; }

  public bool isGlobal { get; set; }

  public VariableAssignment(string variableName, bool isNewDeclaration)
  {
    this.variableName = variableName;
    this.isNewDeclaration = isNewDeclaration;
  }

  public VariableAssignment()
    : this((string) null, false)
  {
  }

  public override string ToString() => "VarAssign to " + this.variableName;
}
