// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ServerName
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class ServerName
{
  protected readonly byte mNameType;
  protected readonly object mName;

  public ServerName(byte nameType, object name)
  {
    this.mNameType = ServerName.IsCorrectType(nameType, name) ? nameType : throw new ArgumentException("not an instance of the correct type", nameof (name));
    this.mName = name;
  }

  public virtual byte NameType => this.mNameType;

  public virtual object Name => this.mName;

  public virtual string GetHostName()
  {
    return ServerName.IsCorrectType((byte) 0, this.mName) ? (string) this.mName : throw new InvalidOperationException("'name' is not a HostName string");
  }

  public virtual void Encode(Stream output)
  {
    TlsUtilities.WriteUint8(this.mNameType, output);
    if (this.mNameType != (byte) 0)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    byte[] asciiByteArray = Strings.ToAsciiByteArray((string) this.mName);
    if (asciiByteArray.Length < 1)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    TlsUtilities.WriteOpaque16(asciiByteArray, output);
  }

  public static ServerName Parse(Stream input)
  {
    int nameType = (int) TlsUtilities.ReadUint8(input);
    if (nameType != 0)
      throw new TlsFatalAlert((byte) 50);
    byte[] bytes = TlsUtilities.ReadOpaque16(input);
    return bytes.Length >= 1 ? new ServerName((byte) nameType, (object) Strings.FromAsciiByteArray(bytes)) : throw new TlsFatalAlert((byte) 50);
  }

  protected static bool IsCorrectType(byte nameType, object name)
  {
    if (nameType == (byte) 0)
      return name is string;
    throw new ArgumentException("unsupported value", nameof (name));
  }
}
