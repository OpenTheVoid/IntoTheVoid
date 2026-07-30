// Decompiled with JetBrains decompiler
// Type: Ink.IPlugin
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink;

public interface IPlugin
{
  void PostParse(Ink.Parsed.Story parsedStory);

  void PostExport(Ink.Parsed.Story parsedStory, Ink.Runtime.Story runtimeStory);
}
