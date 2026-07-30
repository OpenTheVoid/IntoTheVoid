// Decompiled with JetBrains decompiler
// Type: Spine.Event
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class Event
{
  internal readonly EventData data;
  internal readonly float time;
  internal int intValue;
  internal float floatValue;
  internal string stringValue;
  internal float volume;
  internal float balance;

  public EventData Data => this.data;

  public float Time => this.time;

  public int Int
  {
    get => this.intValue;
    set => this.intValue = value;
  }

  public float Float
  {
    get => this.floatValue;
    set => this.floatValue = value;
  }

  public string String
  {
    get => this.stringValue;
    set => this.stringValue = value;
  }

  public float Volume
  {
    get => this.volume;
    set => this.volume = value;
  }

  public float Balance
  {
    get => this.balance;
    set => this.balance = value;
  }

  public Event(float time, EventData data)
  {
    if (data == null)
      throw new ArgumentNullException(nameof (data), "data cannot be null.");
    this.time = time;
    this.data = data;
  }

  public override string ToString() => this.data.Name;
}
