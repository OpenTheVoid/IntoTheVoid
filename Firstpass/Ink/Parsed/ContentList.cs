// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.ContentList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Parsed;

public class ContentList : Object
{
  public bool dontFlatten { get; set; }

  public Container runtimeContainer => (Container) this.runtimeObject;

  public ContentList(List<Object> objects)
  {
    if (objects == null)
      return;
    this.AddContent<Object>(objects);
  }

  public ContentList(params Object[] objects)
  {
    if (objects == null)
      return;
    this.AddContent<Object>(new List<Object>((IEnumerable<Object>) objects));
  }

  public ContentList()
  {
  }

  public void TrimTrailingWhitespace()
  {
    for (int index = this.content.Count - 1; index >= 0; --index)
    {
      Ink.Parsed.Text text = this.content[index] as Ink.Parsed.Text;
      if ((Object) text == (Object) null)
        break;
      text.text = text.text.TrimEnd(' ', '\t');
      if (text.text.Length != 0)
        break;
      this.content.RemoveAt(index);
    }
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container container = new Container();
    if (this.content != null)
    {
      foreach (Object @object in this.content)
      {
        Ink.Runtime.Object runtimeObject = @object.runtimeObject;
        if ((bool) runtimeObject)
          container.AddContent(runtimeObject);
      }
    }
    if (this.dontFlatten)
      this.story.DontFlattenContainer(container);
    return (Ink.Runtime.Object) container;
  }

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append("ContentList(");
    stringBuilder.Append(string.Join(", ", this.content.ToStringsArray<Object>()));
    stringBuilder.Append(")");
    return stringBuilder.ToString();
  }
}
