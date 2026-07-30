// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Container
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class Container : Object, INamedContent
{
  private List<Object> _content;
  private Path _pathToFirstLeafContent;

  public string name { get; set; }

  public List<Object> content
  {
    get => this._content;
    set => this.AddContent((IList<Object>) value);
  }

  public Dictionary<string, INamedContent> namedContent { get; set; }

  public Dictionary<string, Object> namedOnlyContent
  {
    get
    {
      Dictionary<string, Object> namedOnlyContent = new Dictionary<string, Object>();
      foreach (KeyValuePair<string, INamedContent> keyValuePair in this.namedContent)
        namedOnlyContent[keyValuePair.Key] = (Object) keyValuePair.Value;
      foreach (Object @object in this.content)
      {
        if (@object is INamedContent namedContent && namedContent.hasValidName)
          namedOnlyContent.Remove(namedContent.name);
      }
      if (namedOnlyContent.Count == 0)
        namedOnlyContent = (Dictionary<string, Object>) null;
      return namedOnlyContent;
    }
    set
    {
      Dictionary<string, Object> namedOnlyContent = this.namedOnlyContent;
      if (namedOnlyContent != null)
      {
        foreach (KeyValuePair<string, Object> keyValuePair in namedOnlyContent)
          this.namedContent.Remove(keyValuePair.Key);
      }
      if (value == null)
        return;
      foreach (KeyValuePair<string, Object> keyValuePair in value)
      {
        if (keyValuePair.Value is INamedContent namedContentObj)
          this.AddToNamedContentOnly(namedContentObj);
      }
    }
  }

  public bool visitsShouldBeCounted { get; set; }

  public bool turnIndexShouldBeCounted { get; set; }

  public bool countingAtStartOnly { get; set; }

  public int countFlags
  {
    get
    {
      Container.CountFlags countFlags = (Container.CountFlags) 0;
      if (this.visitsShouldBeCounted)
        countFlags |= Container.CountFlags.Visits;
      if (this.turnIndexShouldBeCounted)
        countFlags |= Container.CountFlags.Turns;
      if (this.countingAtStartOnly)
        countFlags |= Container.CountFlags.CountStartOnly;
      if (countFlags == Container.CountFlags.CountStartOnly)
        countFlags = (Container.CountFlags) 0;
      return (int) countFlags;
    }
    set
    {
      int num = value;
      if ((num & 1) > 0)
        this.visitsShouldBeCounted = true;
      if ((num & 2) > 0)
        this.turnIndexShouldBeCounted = true;
      if ((num & 4) <= 0)
        return;
      this.countingAtStartOnly = true;
    }
  }

  public bool hasValidName => this.name != null && this.name.Length > 0;

  public Path pathToFirstLeafContent
  {
    get
    {
      if (this._pathToFirstLeafContent == null)
        this._pathToFirstLeafContent = this.path.PathByAppendingPath(this.internalPathToFirstLeafContent);
      return this._pathToFirstLeafContent;
    }
  }

  private Path internalPathToFirstLeafContent
  {
    get
    {
      List<Path.Component> componentList = new List<Path.Component>();
      Container container = this;
      while ((Object) container != (Object) null)
      {
        if (container.content.Count > 0)
        {
          componentList.Add(new Path.Component(0));
          container = container.content[0] as Container;
        }
      }
      return new Path((IEnumerable<Path.Component>) componentList);
    }
  }

  public Container()
  {
    this._content = new List<Object>();
    this.namedContent = new Dictionary<string, INamedContent>();
  }

  public void AddContent(Object contentObj)
  {
    this.content.Add(contentObj);
    contentObj.parent = !(bool) contentObj.parent ? (Object) this : throw new Exception("content is already in " + contentObj.parent?.ToString());
    this.TryAddNamedContent(contentObj);
  }

  public void AddContent(IList<Object> contentList)
  {
    foreach (Object content in (IEnumerable<Object>) contentList)
      this.AddContent(content);
  }

  public void InsertContent(Object contentObj, int index)
  {
    this.content.Insert(index, contentObj);
    contentObj.parent = !(bool) contentObj.parent ? (Object) this : throw new Exception("content is already in " + contentObj.parent?.ToString());
    this.TryAddNamedContent(contentObj);
  }

  public void TryAddNamedContent(Object contentObj)
  {
    if (!(contentObj is INamedContent namedContentObj) || !namedContentObj.hasValidName)
      return;
    this.AddToNamedContentOnly(namedContentObj);
  }

  public void AddToNamedContentOnly(INamedContent namedContentObj)
  {
    ((Object) namedContentObj).parent = (Object) this;
    this.namedContent[namedContentObj.name] = namedContentObj;
  }

  public void AddContentsOfContainer(Container otherContainer)
  {
    this.content.AddRange((IEnumerable<Object>) otherContainer.content);
    foreach (Object contentObj in otherContainer.content)
    {
      contentObj.parent = (Object) this;
      this.TryAddNamedContent(contentObj);
    }
  }

  protected Object ContentWithPathComponent(Path.Component component)
  {
    if (component.isIndex)
      return component.index >= 0 && component.index < this.content.Count ? this.content[component.index] : (Object) null;
    if (component.isParent)
      return this.parent;
    INamedContent namedContent = (INamedContent) null;
    return this.namedContent.TryGetValue(component.name, out namedContent) ? (Object) namedContent : (Object) null;
  }

  public SearchResult ContentAtPath(Path path, int partialPathStart = 0, int partialPathLength = -1)
  {
    if (partialPathLength == -1)
      partialPathLength = path.length;
    SearchResult searchResult = new SearchResult();
    searchResult.approximate = false;
    Container container = this;
    Object object1 = (Object) this;
    for (int index = partialPathStart; index < partialPathLength; ++index)
    {
      Path.Component component = path.GetComponent(index);
      if ((Object) container == (Object) null)
      {
        searchResult.approximate = true;
        break;
      }
      Object object2 = container.ContentWithPathComponent(component);
      if (object2 == (Object) null)
      {
        searchResult.approximate = true;
        break;
      }
      object1 = object2;
      container = object2 as Container;
    }
    searchResult.obj = object1;
    return searchResult;
  }

  public void BuildStringOfHierarchy(StringBuilder sb, int indentation, Object pointedObj)
  {
    Action action = (Action) (() =>
    {
      for (int index = 0; index < 4 * indentation; ++index)
        sb.Append(" ");
    });
    action();
    sb.Append("[");
    if (this.hasValidName)
      sb.AppendFormat(" ({0})", (object) this.name);
    if ((Object) this == pointedObj)
      sb.Append("  <---");
    sb.AppendLine();
    indentation++;
    for (int index = 0; index < this.content.Count; ++index)
    {
      Object @object = this.content[index];
      if (@object is Container)
      {
        ((Container) @object).BuildStringOfHierarchy(sb, indentation, pointedObj);
      }
      else
      {
        action();
        if (@object is StringValue)
        {
          sb.Append("\"");
          sb.Append(@object.ToString().Replace("\n", "\\n"));
          sb.Append("\"");
        }
        else
          sb.Append(@object.ToString());
      }
      if (index != this.content.Count - 1)
        sb.Append(",");
      if (!(@object is Container) && @object == pointedObj)
        sb.Append("  <---");
      sb.AppendLine();
    }
    Dictionary<string, INamedContent> dictionary = new Dictionary<string, INamedContent>();
    foreach (KeyValuePair<string, INamedContent> keyValuePair in this.namedContent)
    {
      if (!this.content.Contains((Object) keyValuePair.Value))
        dictionary.Add(keyValuePair.Key, keyValuePair.Value);
    }
    if (dictionary.Count > 0)
    {
      action();
      sb.AppendLine("-- named: --");
      foreach (KeyValuePair<string, INamedContent> keyValuePair in dictionary)
      {
        ((Container) keyValuePair.Value).BuildStringOfHierarchy(sb, indentation, pointedObj);
        sb.AppendLine();
      }
    }
    indentation--;
    action();
    sb.Append("]");
  }

  public virtual string BuildStringOfHierarchy()
  {
    StringBuilder sb = new StringBuilder();
    this.BuildStringOfHierarchy(sb, 0, (Object) null);
    return sb.ToString();
  }

  [Flags]
  public enum CountFlags
  {
    Visits = 1,
    Turns = 2,
    CountStartOnly = 4,
  }
}
