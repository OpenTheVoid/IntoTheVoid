// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Choice
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class Choice : Object
{
  public string sourcePath;
  public Path targetPath;
  public int originalThreadIndex;
  public bool isInvisibleDefault;

  public string text { get; set; }

  public string pathStringOnChoice
  {
    get => this.targetPath.ToString();
    set => this.targetPath = new Path(value);
  }

  public int index { get; set; }

  public CallStack.Thread threadAtGeneration { get; set; }
}
