// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.KeyParameter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class KeyParameter : ICipherParameters
{
  private readonly byte[] key;

  public KeyParameter(byte[] key)
  {
    this.key = key != null ? (byte[]) key.Clone() : throw new ArgumentNullException(nameof (key));
  }

  public KeyParameter(byte[] key, int keyOff, int keyLen)
  {
    if (key == null)
      throw new ArgumentNullException(nameof (key));
    if (keyOff < 0 || keyOff > key.Length)
      throw new ArgumentOutOfRangeException(nameof (keyOff));
    if (keyLen < 0 || keyOff + keyLen > key.Length)
      throw new ArgumentOutOfRangeException(nameof (keyLen));
    this.key = new byte[keyLen];
    Array.Copy((Array) key, keyOff, (Array) this.key, 0, keyLen);
  }

  public byte[] GetKey() => (byte[]) this.key.Clone();
}
