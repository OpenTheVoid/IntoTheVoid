// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Identifier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class Identifier
{
  public string name;
  public DebugMetadata debugMetadata;
  public static Identifier Done = new Identifier()
  {
    name = "DONE",
    debugMetadata = (DebugMetadata) null
  };

  public override string ToString() => this.name;
}
