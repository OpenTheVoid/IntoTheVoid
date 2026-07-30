// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.ListDefinition
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class ListDefinition : Object
{
  public Identifier identifier;
  public List<ListElementDefinition> itemDefinitions;
  public VariableAssignment variableAssignment;
  private Dictionary<string, ListElementDefinition> _elementsByName;

  public Ink.Runtime.ListDefinition runtimeListDefinition
  {
    get
    {
      Dictionary<string, int> items = new Dictionary<string, int>();
      foreach (ListElementDefinition itemDefinition in this.itemDefinitions)
      {
        if (!items.ContainsKey(itemDefinition.name))
          items.Add(itemDefinition.name, itemDefinition.seriesValue);
        else
          this.Error($"List '{this.identifier?.ToString()}' contains dupicate items called '{itemDefinition.name}'");
      }
      return new Ink.Runtime.ListDefinition(this.identifier?.name, items);
    }
  }

  public ListElementDefinition ItemNamed(string itemName)
  {
    if (this._elementsByName == null)
    {
      this._elementsByName = new Dictionary<string, ListElementDefinition>();
      foreach (ListElementDefinition itemDefinition in this.itemDefinitions)
        this._elementsByName[itemDefinition.name] = itemDefinition;
    }
    ListElementDefinition elementDefinition;
    return this._elementsByName.TryGetValue(itemName, out elementDefinition) ? elementDefinition : (ListElementDefinition) null;
  }

  public ListDefinition(List<ListElementDefinition> elements)
  {
    this.itemDefinitions = elements;
    int num = 1;
    foreach (ListElementDefinition itemDefinition in this.itemDefinitions)
    {
      if (itemDefinition.explicitValue.HasValue)
        num = itemDefinition.explicitValue.Value;
      itemDefinition.seriesValue = num;
      ++num;
    }
    this.AddContent<ListElementDefinition>(elements);
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    InkList list = new InkList();
    foreach (ListElementDefinition itemDefinition in this.itemDefinitions)
    {
      if (itemDefinition.inInitialList)
      {
        InkListItem key = new InkListItem(this.identifier?.name, itemDefinition.name);
        list[key] = itemDefinition.seriesValue;
      }
    }
    list.SetInitialOriginName(this.identifier?.name);
    return (Ink.Runtime.Object) new ListValue(list);
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    context.CheckForNamingCollisions((Object) this, this.identifier, Story.SymbolType.List);
  }

  public override string typeName => "List definition";
}
