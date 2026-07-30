// Decompiled with JetBrains decompiler
// Type: Ink.DefaultFileHandler
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Ink;

public class DefaultFileHandler : IFileHandler
{
  public string ResolveInkFilename(string includeName)
  {
    return Path.Combine(Directory.GetCurrentDirectory(), includeName);
  }

  public string LoadInkFileContents(string fullFilename) => File.ReadAllText(fullFilename);
}
