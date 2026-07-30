// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.VariableReference
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class VariableReference : Object
{
  public string name { get; set; }

  public Path pathForCount { get; set; }

  public Container containerForCount => this.ResolvePath(this.pathForCount).container;

  public string pathStringForCount
  {
    get => this.pathForCount == null ? (string) null : this.CompactPathString(this.pathForCount);
    set
    {
      if (value == null)
        this.pathForCount = (Path) null;
      else
        this.pathForCount = new Path(value);
    }
  }

  public VariableReference(string name) => this.name = name;

  public VariableReference()
  {
  }

  public override string ToString()
  {
    return this.name != null ? $"var({this.name})" : $"read_count({this.pathStringForCount})";
  }
}
