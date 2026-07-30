// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.BoolValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class BoolValue(bool boolVal) : Value<bool>(boolVal)
{
  public override ValueType valueType => ValueType.Bool;

  public override bool isTruthy => this.value;

  public BoolValue()
    : this(false)
  {
  }

  public override Value Cast(ValueType newType)
  {
    if (newType == this.valueType)
      return (Value) this;
    switch (newType)
    {
      case ValueType.Int:
        return (Value) new IntValue(this.value ? 1 : 0);
      case ValueType.Float:
        return (Value) new FloatValue(this.value ? 1f : 0.0f);
      case ValueType.String:
        return (Value) new StringValue(this.value ? "true" : "false");
      default:
        throw this.BadCastException(newType);
    }
  }

  public override string ToString() => !this.value ? "false" : "true";
}
