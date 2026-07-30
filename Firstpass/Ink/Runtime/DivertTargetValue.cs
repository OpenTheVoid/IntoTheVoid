// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.DivertTargetValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Ink.Runtime;

public class DivertTargetValue : Value<Path>
{
  public Path targetPath
  {
    get => this.value;
    set => this.value = value;
  }

  public override ValueType valueType => ValueType.DivertTarget;

  public override bool isTruthy
  {
    get => throw new Exception("Shouldn't be checking the truthiness of a divert target");
  }

  public DivertTargetValue(Path targetPath)
    : base(targetPath)
  {
  }

  public DivertTargetValue()
    : base((Path) null)
  {
  }

  public override Value Cast(ValueType newType)
  {
    if (newType == this.valueType)
      return (Value) this;
    throw this.BadCastException(newType);
  }

  public override string ToString() => $"DivertTargetValue({this.targetPath?.ToString()})";
}
