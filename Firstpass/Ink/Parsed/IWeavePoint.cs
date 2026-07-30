// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.IWeavePoint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public interface IWeavePoint
{
  int indentationDepth { get; }

  Container runtimeContainer { get; }

  List<Object> content { get; }

  string name { get; }

  Identifier identifier { get; }
}
