// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.SecurityParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class SecurityParameters
{
  internal int entity = -1;
  internal int cipherSuite = -1;
  internal byte compressionAlgorithm;
  internal int prfAlgorithm = -1;
  internal int verifyDataLength = -1;
  internal byte[] masterSecret;
  internal byte[] clientRandom;
  internal byte[] serverRandom;
  internal byte[] sessionHash;
  internal byte[] pskIdentity;
  internal byte[] srpIdentity;
  internal short maxFragmentLength = -1;
  internal bool truncatedHMac;
  internal bool encryptThenMac;
  internal bool extendedMasterSecret;

  internal virtual void Clear()
  {
    if (this.masterSecret == null)
      return;
    Arrays.Fill(this.masterSecret, (byte) 0);
    this.masterSecret = (byte[]) null;
  }

  public virtual int Entity => this.entity;

  public virtual int CipherSuite => this.cipherSuite;

  public byte CompressionAlgorithm => this.compressionAlgorithm;

  public virtual int PrfAlgorithm => this.prfAlgorithm;

  public virtual int VerifyDataLength => this.verifyDataLength;

  public virtual byte[] MasterSecret => this.masterSecret;

  public virtual byte[] ClientRandom => this.clientRandom;

  public virtual byte[] ServerRandom => this.serverRandom;

  public virtual byte[] SessionHash => this.sessionHash;

  public virtual byte[] PskIdentity => this.pskIdentity;

  public virtual byte[] SrpIdentity => this.srpIdentity;
}
