// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Wrap`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Parsed;

public class Wrap<T> : Object where T : Ink.Runtime.Object
{
  private T _objToWrap;

  public Wrap(T objToWrap) => this._objToWrap = objToWrap;

  public override Ink.Runtime.Object GenerateRuntimeObject() => (Ink.Runtime.Object) this._objToWrap;
}
