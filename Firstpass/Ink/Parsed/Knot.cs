// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Knot
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class Knot(
  Identifier name,
  List<Object> topLevelObjects,
  List<FlowBase.Argument> arguments,
  bool isFunction) : FlowBase(name, topLevelObjects, arguments, isFunction)
{
  public override FlowLevel flowLevel => FlowLevel.Knot;

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    Story story = this.story;
    foreach (KeyValuePair<string, FlowBase> keyValuePair in this.subFlowsByName)
    {
      string key = keyValuePair.Key;
      Object @object = story.ContentWithNameAtLevel(key, new FlowLevel?(FlowLevel.Knot));
      if ((bool) @object)
      {
        FlowBase source = keyValuePair.Value;
        this.Error($"Stitch '{source.identifier}' has the same name as a knot (on {@object.debugMetadata})", (Object) source);
      }
    }
  }
}
