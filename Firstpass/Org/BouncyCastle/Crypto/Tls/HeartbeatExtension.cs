// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.HeartbeatExtension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class HeartbeatExtension
{
  protected readonly byte mMode;

  public HeartbeatExtension(byte mode)
  {
    this.mMode = HeartbeatMode.IsValid(mode) ? mode : throw new ArgumentException("not a valid HeartbeatMode value", nameof (mode));
  }

  public virtual byte Mode => this.mMode;

  public virtual void Encode(Stream output) => TlsUtilities.WriteUint8(this.mMode, output);

  public static HeartbeatExtension Parse(Stream input)
  {
    int num = (int) TlsUtilities.ReadUint8(input);
    return HeartbeatMode.IsValid((byte) num) ? new HeartbeatExtension((byte) num) : throw new TlsFatalAlert((byte) 47);
  }
}
