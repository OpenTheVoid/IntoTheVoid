// Decompiled with JetBrains decompiler
// Type: MEC.CoroutineHandle
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace MEC;

public struct CoroutineHandle : IEquatable<CoroutineHandle>
{
  private const byte ReservedSpace = 15;
  private static readonly int[] NextIndex = new int[16 /*0x10*/]
  {
    16 /*0x10*/,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0
  };
  private readonly int _id;

  public byte Key => (byte) (this._id & 15);

  public CoroutineHandle(byte ind)
  {
    if (ind > (byte) 15)
      ind -= (byte) 15;
    this._id = CoroutineHandle.NextIndex[(int) ind] + (int) ind;
    CoroutineHandle.NextIndex[(int) ind] += 16 /*0x10*/;
  }

  public bool Equals(CoroutineHandle other) => this._id == other._id;

  public override bool Equals(object other)
  {
    return other is CoroutineHandle other1 && this.Equals(other1);
  }

  public static bool operator ==(CoroutineHandle a, CoroutineHandle b) => a._id == b._id;

  public static bool operator !=(CoroutineHandle a, CoroutineHandle b) => a._id != b._id;

  public override int GetHashCode() => this._id;

  public bool IsValid => this.Key > (byte) 0;
}
