// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Pointer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public struct Pointer(Container container, int index)
{
  public Container container = container;
  public int index = index;
  public static Pointer Null = new Pointer()
  {
    container = (Container) null,
    index = -1
  };

  public Object Resolve()
  {
    if (this.index < 0)
      return (Object) this.container;
    if ((Object) this.container == (Object) null)
      return (Object) null;
    if (this.container.content.Count == 0)
      return (Object) this.container;
    return this.index >= this.container.content.Count ? (Object) null : this.container.content[this.index];
  }

  public bool isNull => (Object) this.container == (Object) null;

  public Path path
  {
    get
    {
      if (this.isNull)
        return (Path) null;
      return this.index >= 0 ? this.container.path.PathByAppendingComponent(new Path.Component(this.index)) : this.container.path;
    }
  }

  public override string ToString()
  {
    return (Object) this.container == (Object) null ? "Ink Pointer (null)" : $"Ink Pointer -> {this.container.path.ToString()} -- index {this.index.ToString()}";
  }

  public static Pointer StartOf(Container container)
  {
    return new Pointer()
    {
      container = container,
      index = 0
    };
  }
}
