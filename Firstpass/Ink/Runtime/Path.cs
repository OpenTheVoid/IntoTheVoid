// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Path
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Runtime;

public class Path : IEquatable<Path>
{
  private static string parentId = "^";
  private string _componentsString;
  private List<Path.Component> _components;

  public Path.Component GetComponent(int index) => this._components[index];

  public bool isRelative { get; private set; }

  public Path.Component head
  {
    get
    {
      return this._components.Count > 0 ? this._components.First<Path.Component>() : (Path.Component) null;
    }
  }

  public Path tail
  {
    get
    {
      return this._components.Count >= 2 ? new Path((IEnumerable<Path.Component>) this._components.GetRange(1, this._components.Count - 1)) : Path.self;
    }
  }

  public int length => this._components.Count;

  public Path.Component lastComponent
  {
    get
    {
      int index = this._components.Count - 1;
      return index >= 0 ? this._components[index] : (Path.Component) null;
    }
  }

  public bool containsNamedComponent
  {
    get
    {
      foreach (Path.Component component in this._components)
      {
        if (!component.isIndex)
          return true;
      }
      return false;
    }
  }

  public Path() => this._components = new List<Path.Component>();

  public Path(Path.Component head, Path tail)
    : this()
  {
    this._components.Add(head);
    this._components.AddRange((IEnumerable<Path.Component>) tail._components);
  }

  public Path(IEnumerable<Path.Component> components, bool relative = false)
    : this()
  {
    this._components.AddRange(components);
    this.isRelative = relative;
  }

  public Path(string componentsString)
    : this()
  {
    this.componentsString = componentsString;
  }

  public static Path self
  {
    get => new Path() { isRelative = true };
  }

  public Path PathByAppendingPath(Path pathToAppend)
  {
    Path path = new Path();
    int num = 0;
    for (int index = 0; index < pathToAppend._components.Count && pathToAppend._components[index].isParent; ++index)
      ++num;
    for (int index = 0; index < this._components.Count - num; ++index)
      path._components.Add(this._components[index]);
    for (int index = num; index < pathToAppend._components.Count; ++index)
      path._components.Add(pathToAppend._components[index]);
    return path;
  }

  public Path PathByAppendingComponent(Path.Component c)
  {
    Path path = new Path();
    path._components.AddRange((IEnumerable<Path.Component>) this._components);
    path._components.Add(c);
    return path;
  }

  public string componentsString
  {
    get
    {
      if (this._componentsString == null)
      {
        this._componentsString = StringExt.Join<Path.Component>(".", this._components);
        if (this.isRelative)
          this._componentsString = "." + this._componentsString;
      }
      return this._componentsString;
    }
    private set
    {
      this._components.Clear();
      this._componentsString = value;
      if (string.IsNullOrEmpty(this._componentsString))
        return;
      if (this._componentsString[0] == '.')
      {
        this.isRelative = true;
        this._componentsString = this._componentsString.Substring(1);
      }
      else
        this.isRelative = false;
      foreach (string str in this._componentsString.Split('.', StringSplitOptions.None))
      {
        int result;
        if (int.TryParse(str, out result))
          this._components.Add(new Path.Component(result));
        else
          this._components.Add(new Path.Component(str));
      }
    }
  }

  public override string ToString() => this.componentsString;

  public override bool Equals(object obj) => this.Equals(obj as Path);

  public bool Equals(Path otherPath)
  {
    return otherPath != null && otherPath._components.Count == this._components.Count && otherPath.isRelative == this.isRelative && otherPath._components.SequenceEqual<Path.Component>((IEnumerable<Path.Component>) this._components);
  }

  public override int GetHashCode() => this.ToString().GetHashCode();

  public class Component : IEquatable<Path.Component>
  {
    public int index { get; private set; }

    public string name { get; private set; }

    public bool isIndex => this.index >= 0;

    public bool isParent => this.name == Path.parentId;

    public Component(int index)
    {
      this.index = index;
      this.name = (string) null;
    }

    public Component(string name)
    {
      this.name = name;
      this.index = -1;
    }

    public static Path.Component ToParent() => new Path.Component(Path.parentId);

    public override string ToString() => this.isIndex ? this.index.ToString() : this.name;

    public override bool Equals(object obj) => this.Equals(obj as Path.Component);

    public bool Equals(Path.Component otherComp)
    {
      if (otherComp == null || otherComp.isIndex != this.isIndex)
        return false;
      return this.isIndex ? this.index == otherComp.index : this.name == otherComp.name;
    }

    public override int GetHashCode() => this.isIndex ? this.index : this.name.GetHashCode();
  }
}
