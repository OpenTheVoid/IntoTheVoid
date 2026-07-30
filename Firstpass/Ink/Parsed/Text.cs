// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Text
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class Text : Object
{
  public string text { get; set; }

  public Text(string str) => this.text = str;

  public override Ink.Runtime.Object GenerateRuntimeObject() => (Ink.Runtime.Object) new StringValue(this.text);

  public override string ToString() => this.text;
}
