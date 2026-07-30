// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Object
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Parsed;

public abstract class Object
{
  private DebugMetadata _debugMetadata;
  private Ink.Runtime.Object _runtimeObject;
  private bool _alreadyHadError;
  private bool _alreadyHadWarning;

  public DebugMetadata debugMetadata
  {
    get
    {
      return this._debugMetadata == null && (bool) this.parent ? this.parent.debugMetadata : this._debugMetadata;
    }
    set => this._debugMetadata = value;
  }

  public bool hasOwnDebugMetadata => this._debugMetadata != null;

  public virtual string typeName => this.GetType().Name;

  public Object parent { get; set; }

  public List<Object> content { get; protected set; }

  public Story story
  {
    get
    {
      Object story = this;
      while ((bool) story.parent)
        story = story.parent;
      return story as Story;
    }
  }

  public Ink.Runtime.Object runtimeObject
  {
    get
    {
      if (this._runtimeObject == (Ink.Runtime.Object) null)
      {
        this._runtimeObject = this.GenerateRuntimeObject();
        if ((bool) this._runtimeObject)
          this._runtimeObject.debugMetadata = this.debugMetadata;
      }
      return this._runtimeObject;
    }
    set => this._runtimeObject = value;
  }

  public virtual Ink.Runtime.Path runtimePath => this.runtimeObject.path;

  public virtual Container containerForCounting => this.runtimeObject as Container;

  public Path PathRelativeTo(Object otherObj)
  {
    List<Object> ancestry1 = this.ancestry;
    List<Object> ancestry2 = otherObj.ancestry;
    Object object1 = (Object) null;
    int num = Math.Min(ancestry1.Count, ancestry2.Count);
    for (int index = 0; index < num; ++index)
    {
      Object object2 = this.ancestry[index];
      Object object3 = ancestry2[index];
      if (object2 == object3)
        object1 = object2;
      else
        break;
    }
    FlowBase flowBase1 = object1 as FlowBase;
    if ((Object) flowBase1 == (Object) null)
      flowBase1 = object1.ClosestFlowBase();
    List<Identifier> components = new List<Identifier>();
    bool flag = false;
    FlowLevel baseFlowLevel = FlowLevel.WeavePoint;
    Object object4 = this;
    while ((bool) object4 && object4 != (Object) flowBase1 && !(object4 is Story) && !(object4 == (Object) flowBase1))
    {
      if (!flag && object4 is IWeavePoint weavePoint && weavePoint.identifier != null)
      {
        components.Add(weavePoint.identifier);
        flag = true;
      }
      else
      {
        FlowBase flowBase2 = object4 as FlowBase;
        if ((bool) (Object) flowBase2)
        {
          components.Add(flowBase2.identifier);
          baseFlowLevel = flowBase2.flowLevel;
        }
        object4 = object4.parent;
      }
    }
    components.Reverse();
    return components.Count > 0 ? new Path(baseFlowLevel, components) : (Path) null;
  }

  public List<Object> ancestry
  {
    get
    {
      List<Object> ancestry = new List<Object>();
      for (Object parent = this.parent; (bool) parent; parent = parent.parent)
        ancestry.Add(parent);
      ancestry.Reverse();
      return ancestry;
    }
  }

  public string descriptionOfScope
  {
    get
    {
      List<string> stringList = new List<string>();
      for (Object @object = this; (bool) @object; @object = @object.parent)
      {
        FlowBase flowBase = @object as FlowBase;
        if ((bool) (Object) flowBase && flowBase.identifier != null)
          stringList.Add($"'{flowBase.identifier?.ToString()}'");
      }
      StringBuilder stringBuilder = new StringBuilder();
      if (stringList.Count > 0)
      {
        string str = string.Join(", ", stringList.ToArray());
        stringBuilder.Append(str);
        stringBuilder.Append(" and ");
      }
      stringBuilder.Append("at top scope");
      return stringBuilder.ToString();
    }
  }

  public T AddContent<T>(T subContent) where T : Object
  {
    if (this.content == null)
      this.content = new List<Object>();
    if ((bool) (Object) subContent)
    {
      subContent.parent = this;
      this.content.Add((Object) subContent);
    }
    return subContent;
  }

  public void AddContent<T>(List<T> listContent) where T : Object
  {
    foreach (T subContent in listContent)
      this.AddContent<T>(subContent);
  }

  public T InsertContent<T>(int index, T subContent) where T : Object
  {
    if (this.content == null)
      this.content = new List<Object>();
    subContent.parent = this;
    this.content.Insert(index, (Object) subContent);
    return subContent;
  }

  public T Find<T>(Object.FindQueryFunc<T> queryFunc = null) where T : class
  {
    if (this is T obj1 && (queryFunc == null || queryFunc(obj1)))
      return obj1;
    if (this.content == null)
      return default (T);
    foreach (Object @object in this.content)
    {
      T obj2 = @object.Find<T>(queryFunc);
      if ((object) obj2 != null)
        return obj2;
    }
    return default (T);
  }

  public List<T> FindAll<T>(Object.FindQueryFunc<T> queryFunc = null) where T : class
  {
    List<T> foundSoFar = new List<T>();
    this.FindAll<T>(queryFunc, foundSoFar);
    return foundSoFar;
  }

  private void FindAll<T>(Object.FindQueryFunc<T> queryFunc, List<T> foundSoFar) where T : class
  {
    if (this is T obj && (queryFunc == null || queryFunc(obj)))
      foundSoFar.Add(obj);
    if (this.content == null)
      return;
    foreach (Object @object in this.content)
      @object.FindAll<T>(queryFunc, foundSoFar);
  }

  public abstract Ink.Runtime.Object GenerateRuntimeObject();

  public virtual void ResolveReferences(Story context)
  {
    if (this.content == null)
      return;
    foreach (Object @object in this.content)
      @object.ResolveReferences(context);
  }

  public FlowBase ClosestFlowBase()
  {
    for (Object parent = this.parent; (bool) parent; parent = parent.parent)
    {
      if (parent is FlowBase)
        return (FlowBase) parent;
    }
    return (FlowBase) null;
  }

  public virtual void Error(string message, Object source = null, bool isWarning = false)
  {
    if (source == (Object) null)
      source = this;
    if (source._alreadyHadError && !isWarning || source._alreadyHadWarning & isWarning)
      return;
    if (!(bool) this.parent)
      throw new Exception("No parent object to send error to: " + message);
    this.parent.Error(message, source, isWarning);
    if (isWarning)
      source._alreadyHadWarning = true;
    else
      source._alreadyHadError = true;
  }

  public void Warning(string message, Object source = null) => this.Error(message, source, true);

  public static implicit operator bool(Object obj) => (object) obj != null;

  public static bool operator ==(Object a, Object b) => (object) a == (object) b;

  public static bool operator !=(Object a, Object b) => !(a == b);

  public override bool Equals(object obj) => obj == (object) this;

  public override int GetHashCode() => base.GetHashCode();

  public delegate bool FindQueryFunc<T>(T obj);
}
