// Decompiled with JetBrains decompiler
// Type: Spine.Attachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public abstract class Attachment
{
  public string Name { get; private set; }

  protected Attachment(string name)
  {
    this.Name = name != null ? name : throw new ArgumentNullException(nameof (name), "name cannot be null");
  }

  public override string ToString() => this.Name;
}
