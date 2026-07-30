// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.SearchResult
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public struct SearchResult
{
  public Object obj;
  public bool approximate;

  public Object correctObj => !this.approximate ? this.obj : (Object) null;

  public Container container => this.obj as Container;
}
