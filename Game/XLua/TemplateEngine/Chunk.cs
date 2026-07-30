// Decompiled with JetBrains decompiler
// Type: XLua.TemplateEngine.Chunk
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace XLua.TemplateEngine;

public class Chunk
{
  public TokenType Type { get; private set; }

  public string Text { get; private set; }

  public Chunk(TokenType type, string text)
  {
    this.Type = type;
    this.Text = text;
  }
}
