// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Value`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public abstract class Value<T> : Value
{
  public T value { get; set; }

  public override object valueObject => (object) this.value;

  public Value(T val) => this.value = val;

  public override string ToString() => this.value.ToString();
}
