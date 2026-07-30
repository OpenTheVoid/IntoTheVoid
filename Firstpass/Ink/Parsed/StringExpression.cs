// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.StringExpression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Parsed;

public class StringExpression : Expression
{
  public bool isSingleString => this.content.Count == 1 && this.content[0] is Ink.Parsed.Text;

  public StringExpression(List<Object> content) => this.AddContent<Object>(content);

  public override void GenerateIntoContainer(Container container)
  {
    container.AddContent((Ink.Runtime.Object) ControlCommand.BeginString());
    foreach (Object @object in this.content)
      container.AddContent(@object.runtimeObject);
    container.AddContent((Ink.Runtime.Object) ControlCommand.EndString());
  }

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (Object @object in this.content)
      stringBuilder.Append(@object.ToString());
    return stringBuilder.ToString();
  }

  public override bool Equals(object obj)
  {
    StringExpression stringExpression = obj as StringExpression;
    return !((Object) stringExpression == (Object) null) && this.isSingleString && stringExpression.isSingleString && this.ToString().Equals(stringExpression.ToString());
  }

  public override int GetHashCode() => this.ToString().GetHashCode();
}
