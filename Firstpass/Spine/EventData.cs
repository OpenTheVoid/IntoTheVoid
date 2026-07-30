// Decompiled with JetBrains decompiler
// Type: Spine.EventData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class EventData
{
  internal string name;

  public string Name => this.name;

  public int Int { get; set; }

  public float Float { get; set; }

  public string String { get; set; }

  public string AudioPath { get; set; }

  public float Volume { get; set; }

  public float Balance { get; set; }

  public EventData(string name)
  {
    this.name = name != null ? name : throw new ArgumentNullException(nameof (name), "name cannot be null.");
  }

  public override string ToString() => this.Name;
}
