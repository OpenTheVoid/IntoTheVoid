// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.IntValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class IntValue(int intVal) : Value<int>(intVal)
{
  public override ValueType valueType => ValueType.Int;

  public override bool isTruthy => this.value != 0;

  public IntValue()
    : this(0)
  {
  }

  public override Value Cast(ValueType newType)
  {
    if (newType == this.valueType)
      return (Value) this;
    switch (newType)
    {
      case ValueType.Bool:
        return (Value) new BoolValue(this.value != 0);
      case ValueType.Float:
        return (Value) new FloatValue((float) this.value);
      case ValueType.String:
        return (Value) new StringValue(this.value.ToString() ?? "");
      default:
        throw this.BadCastException(newType);
    }
  }
}
