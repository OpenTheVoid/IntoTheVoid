// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.IncludedFile
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Parsed;

public class IncludedFile : Object
{
  public Story includedStory { get; private set; }

  public IncludedFile(Story includedStory) => this.includedStory = includedStory;

  public override Ink.Runtime.Object GenerateRuntimeObject() => (Ink.Runtime.Object) null;
}
