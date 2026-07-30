// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.VariablePointerValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Ink.Runtime;

public class VariablePointerValue : Value<string>
{
  public string variableName
  {
    get => this.value;
    set => this.value = value;
  }

  public override ValueType valueType => ValueType.VariablePointer;

  public override bool isTruthy
  {
    get => throw new Exception("Shouldn't be checking the truthiness of a variable pointer");
  }

  public int contextIndex { get; set; }

  public VariablePointerValue(string variableName, int contextIndex = -1)
    : base(variableName)
  {
    this.contextIndex = contextIndex;
  }

  public VariablePointerValue()
    : this((string) null)
  {
  }

  public override Value Cast(ValueType newType)
  {
    if (newType == this.valueType)
      return (Value) this;
    throw this.BadCastException(newType);
  }

  public override string ToString() => $"VariablePointerValue({this.variableName})";

  public override Object Copy()
  {
    return (Object) new VariablePointerValue(this.variableName, this.contextIndex);
  }
}
