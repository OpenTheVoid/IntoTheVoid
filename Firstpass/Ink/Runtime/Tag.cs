// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Tag
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class Tag : Object
{
  public string text { get; private set; }

  public Tag(string tagText) => this.text = tagText;

  public override string ToString() => "# " + this.text;
}
