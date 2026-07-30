// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.List
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class List : Expression
{
  public List<Identifier> itemIdentifierList;

  public List(List<Identifier> itemIdentifierList) => this.itemIdentifierList = itemIdentifierList;

  public override void GenerateIntoContainer(Container container)
  {
    InkList list = new InkList();
    if (this.itemIdentifierList != null)
    {
      foreach (Identifier itemIdentifier in this.itemIdentifierList)
      {
        string[] strArray = itemIdentifier?.name.Split('.', StringSplitOptions.None);
        string str = (string) null;
        string itemName;
        if (strArray.Length > 1)
        {
          str = strArray[0];
          itemName = strArray[1];
        }
        else
          itemName = strArray[0];
        ListElementDefinition elementDefinition = this.story.ResolveListItem(str, itemName, (Object) this);
        if ((Object) elementDefinition == (Object) null)
        {
          if (str == null)
            this.Error($"Could not find list definition that contains item '{itemIdentifier?.ToString()}'");
          else
            this.Error("Could not find list item " + itemIdentifier?.ToString());
        }
        else
        {
          if (str == null)
            str = ((ListDefinition) elementDefinition.parent).identifier?.name;
          InkListItem key = new InkListItem(str, elementDefinition.name);
          if (list.ContainsKey(key))
            this.Warning($"Duplicate of item '{itemIdentifier?.ToString()}' in list.");
          else
            list[key] = elementDefinition.seriesValue;
        }
      }
    }
    container.AddContent((Ink.Runtime.Object) new ListValue(list));
  }
}
