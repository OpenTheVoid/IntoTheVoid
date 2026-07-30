// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Object
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class Object
{
  private DebugMetadata _debugMetadata;
  private Path _path;

  public Object parent { get; set; }

  public DebugMetadata debugMetadata
  {
    get
    {
      return this._debugMetadata == null && (bool) this.parent ? this.parent.debugMetadata : this._debugMetadata;
    }
    set => this._debugMetadata = value;
  }

  public DebugMetadata ownDebugMetadata => this._debugMetadata;

  public int? DebugLineNumberOfPath(Path path)
  {
    if (path == null)
      return new int?();
    Container contentContainer = this.rootContentContainer;
    if ((bool) (Object) contentContainer)
    {
      Object @object = contentContainer.ContentAtPath(path).obj;
      if ((bool) @object)
      {
        DebugMetadata debugMetadata = @object.debugMetadata;
        if (debugMetadata != null)
          return new int?(debugMetadata.startLineNumber);
      }
    }
    return new int?();
  }

  public Path path
  {
    get
    {
      if (this._path == null)
      {
        if (this.parent == (Object) null)
        {
          this._path = new Path();
        }
        else
        {
          Stack<Path.Component> componentStack = new Stack<Path.Component>();
          Object @object = this;
          for (Container parent = @object.parent as Container; (bool) (Object) parent; parent = parent.parent as Container)
          {
            if (@object is INamedContent namedContent && namedContent.hasValidName)
              componentStack.Push(new Path.Component(namedContent.name));
            else
              componentStack.Push(new Path.Component(parent.content.IndexOf(@object)));
            @object = (Object) parent;
          }
          this._path = new Path((IEnumerable<Path.Component>) componentStack);
        }
      }
      return this._path;
    }
  }

  public SearchResult ResolvePath(Path path)
  {
    if (!path.isRelative)
      return this.rootContentContainer.ContentAtPath(path);
    Container container = this as Container;
    if (!(bool) (Object) container)
    {
      container = this.parent as Container;
      path = path.tail;
    }
    return container.ContentAtPath(path);
  }

  public Path ConvertPathToRelative(Path globalPath)
  {
    Path path = this.path;
    int num1 = Math.Min(globalPath.length, path.length);
    int num2 = -1;
    for (int index = 0; index < num1 && path.GetComponent(index).Equals(globalPath.GetComponent(index)); ++index)
      num2 = index;
    if (num2 == -1)
      return globalPath;
    int num3 = path.length - 1 - num2;
    List<Path.Component> componentList = new List<Path.Component>();
    for (int index = 0; index < num3; ++index)
      componentList.Add(Path.Component.ToParent());
    for (int index = num2 + 1; index < globalPath.length; ++index)
      componentList.Add(globalPath.GetComponent(index));
    return new Path((IEnumerable<Path.Component>) componentList, true);
  }

  public string CompactPathString(Path otherPath)
  {
    string componentsString1;
    string componentsString2;
    if (otherPath.isRelative)
    {
      componentsString1 = otherPath.componentsString;
      componentsString2 = this.path.PathByAppendingPath(otherPath).componentsString;
    }
    else
    {
      componentsString1 = this.ConvertPathToRelative(otherPath).componentsString;
      componentsString2 = otherPath.componentsString;
    }
    return componentsString1.Length < componentsString2.Length ? componentsString1 : componentsString2;
  }

  public Container rootContentContainer
  {
    get
    {
      Object contentContainer = this;
      while ((bool) contentContainer.parent)
        contentContainer = contentContainer.parent;
      return contentContainer as Container;
    }
  }

  public virtual Object Copy()
  {
    throw new NotImplementedException(this.GetType().Name + " doesn't support copying");
  }

  public void SetChild<T>(ref T obj, T value) where T : Object
  {
    if ((bool) (Object) obj)
      obj.parent = (Object) null;
    obj = value;
    if (!(bool) (Object) obj)
      return;
    obj.parent = this;
  }

  public static implicit operator bool(Object obj) => (object) obj != null;

  public static bool operator ==(Object a, Object b) => (object) a == (object) b;

  public static bool operator !=(Object a, Object b) => !(a == b);

  public override bool Equals(object obj) => obj == (object) this;

  public override int GetHashCode() => base.GetHashCode();
}
