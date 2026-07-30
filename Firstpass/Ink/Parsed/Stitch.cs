// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Stitch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class Stitch(
  Identifier name,
  List<Object> topLevelObjects,
  List<FlowBase.Argument> arguments,
  bool isFunction) : FlowBase(name, topLevelObjects, arguments, isFunction)
{
  public override FlowLevel flowLevel => FlowLevel.Stitch;
}
