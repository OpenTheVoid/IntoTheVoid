// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.DebugMetadata
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Ink.Runtime;

public class DebugMetadata
{
  public int startLineNumber;
  public int endLineNumber;
  public int startCharacterNumber;
  public int endCharacterNumber;
  public string fileName;
  public string sourceName;

  public DebugMetadata Merge(DebugMetadata dm)
  {
    DebugMetadata debugMetadata = new DebugMetadata();
    debugMetadata.fileName = this.fileName;
    debugMetadata.sourceName = this.sourceName;
    if (this.startLineNumber < dm.startLineNumber)
    {
      debugMetadata.startLineNumber = this.startLineNumber;
      debugMetadata.startCharacterNumber = this.startCharacterNumber;
    }
    else if (this.startLineNumber > dm.startLineNumber)
    {
      debugMetadata.startLineNumber = dm.startLineNumber;
      debugMetadata.startCharacterNumber = dm.startCharacterNumber;
    }
    else
    {
      debugMetadata.startLineNumber = this.startLineNumber;
      debugMetadata.startCharacterNumber = Math.Min(this.startCharacterNumber, dm.startCharacterNumber);
    }
    if (this.endLineNumber > dm.endLineNumber)
    {
      debugMetadata.endLineNumber = this.endLineNumber;
      debugMetadata.endCharacterNumber = this.endCharacterNumber;
    }
    else if (this.endLineNumber < dm.endLineNumber)
    {
      debugMetadata.endLineNumber = dm.endLineNumber;
      debugMetadata.endCharacterNumber = dm.endCharacterNumber;
    }
    else
    {
      debugMetadata.endLineNumber = this.endLineNumber;
      debugMetadata.endCharacterNumber = Math.Max(this.endCharacterNumber, dm.endCharacterNumber);
    }
    return debugMetadata;
  }

  public override string ToString()
  {
    return this.fileName != null ? $"line {this.startLineNumber} of {this.fileName}" : "line " + this.startLineNumber.ToString();
  }
}
