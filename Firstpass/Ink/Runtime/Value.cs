// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Value
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public abstract class Value : Object
{
  public abstract ValueType valueType { get; }

  public abstract bool isTruthy { get; }

  public abstract Value Cast(ValueType newType);

  public abstract object valueObject { get; }

  public static Value Create(object val)
  {
    if (val is double)
      val = (object) (float) (double) val;
    if (val is bool boolVal)
      return (Value) new BoolValue(boolVal);
    if (val is int intVal1)
      return (Value) new IntValue(intVal1);
    if (val is long intVal2)
      return (Value) new IntValue((int) intVal2);
    if (val is float val1)
      return (Value) new FloatValue(val1);
    if (val is double val2)
      return (Value) new FloatValue((float) val2);
    if (val is string)
      return (Value) new StringValue((string) val);
    if (val is Path)
      return (Value) new DivertTargetValue((Path) val);
    return val is InkList ? (Value) new ListValue((InkList) val) : (Value) null;
  }

  public override Object Copy() => (Object) Value.Create(this.valueObject);

  protected StoryException BadCastException(ValueType targetType)
  {
    return new StoryException($"Can't cast {this.valueObject?.ToString()} from {this.valueType.ToString()} to {targetType.ToString()}");
  }
}
