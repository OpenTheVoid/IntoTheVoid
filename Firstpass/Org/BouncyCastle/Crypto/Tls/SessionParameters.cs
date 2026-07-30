// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.SessionParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public sealed class SessionParameters
{
  private int mCipherSuite;
  private byte mCompressionAlgorithm;
  private byte[] mMasterSecret;
  private Certificate mPeerCertificate;
  private byte[] mPskIdentity;
  private byte[] mSrpIdentity;
  private byte[] mEncodedServerExtensions;

  private SessionParameters(
    int cipherSuite,
    byte compressionAlgorithm,
    byte[] masterSecret,
    Certificate peerCertificate,
    byte[] pskIdentity,
    byte[] srpIdentity,
    byte[] encodedServerExtensions)
  {
    this.mCipherSuite = cipherSuite;
    this.mCompressionAlgorithm = compressionAlgorithm;
    this.mMasterSecret = Arrays.Clone(masterSecret);
    this.mPeerCertificate = peerCertificate;
    this.mPskIdentity = Arrays.Clone(pskIdentity);
    this.mSrpIdentity = Arrays.Clone(srpIdentity);
    this.mEncodedServerExtensions = encodedServerExtensions;
  }

  public void Clear()
  {
    if (this.mMasterSecret == null)
      return;
    Arrays.Fill(this.mMasterSecret, (byte) 0);
  }

  public SessionParameters Copy()
  {
    return new SessionParameters(this.mCipherSuite, this.mCompressionAlgorithm, this.mMasterSecret, this.mPeerCertificate, this.mPskIdentity, this.mSrpIdentity, this.mEncodedServerExtensions);
  }

  public int CipherSuite => this.mCipherSuite;

  public byte CompressionAlgorithm => this.mCompressionAlgorithm;

  public byte[] MasterSecret => this.mMasterSecret;

  public Certificate PeerCertificate => this.mPeerCertificate;

  public byte[] PskIdentity => this.mPskIdentity;

  public byte[] SrpIdentity => this.mSrpIdentity;

  public IDictionary ReadServerExtensions()
  {
    return this.mEncodedServerExtensions == null ? (IDictionary) null : TlsProtocol.ReadExtensions(new MemoryStream(this.mEncodedServerExtensions, false));
  }

  public sealed class Builder
  {
    private int mCipherSuite = -1;
    private short mCompressionAlgorithm = -1;
    private byte[] mMasterSecret;
    private Certificate mPeerCertificate;
    private byte[] mPskIdentity;
    private byte[] mSrpIdentity;
    private byte[] mEncodedServerExtensions;

    public SessionParameters Build()
    {
      this.Validate(this.mCipherSuite >= 0, "cipherSuite");
      this.Validate(this.mCompressionAlgorithm >= (short) 0, "compressionAlgorithm");
      this.Validate(this.mMasterSecret != null, "masterSecret");
      return new SessionParameters(this.mCipherSuite, (byte) this.mCompressionAlgorithm, this.mMasterSecret, this.mPeerCertificate, this.mPskIdentity, this.mSrpIdentity, this.mEncodedServerExtensions);
    }

    public SessionParameters.Builder SetCipherSuite(int cipherSuite)
    {
      this.mCipherSuite = cipherSuite;
      return this;
    }

    public SessionParameters.Builder SetCompressionAlgorithm(byte compressionAlgorithm)
    {
      this.mCompressionAlgorithm = (short) compressionAlgorithm;
      return this;
    }

    public SessionParameters.Builder SetMasterSecret(byte[] masterSecret)
    {
      this.mMasterSecret = masterSecret;
      return this;
    }

    public SessionParameters.Builder SetPeerCertificate(Certificate peerCertificate)
    {
      this.mPeerCertificate = peerCertificate;
      return this;
    }

    public SessionParameters.Builder SetPskIdentity(byte[] pskIdentity)
    {
      this.mPskIdentity = pskIdentity;
      return this;
    }

    public SessionParameters.Builder SetSrpIdentity(byte[] srpIdentity)
    {
      this.mSrpIdentity = srpIdentity;
      return this;
    }

    public SessionParameters.Builder SetServerExtensions(IDictionary serverExtensions)
    {
      if (serverExtensions == null)
      {
        this.mEncodedServerExtensions = (byte[]) null;
      }
      else
      {
        MemoryStream output = new MemoryStream();
        TlsProtocol.WriteExtensions((Stream) output, serverExtensions);
        this.mEncodedServerExtensions = output.ToArray();
      }
      return this;
    }

    private void Validate(bool condition, string parameter)
    {
      if (!condition)
        throw new InvalidOperationException($"Required session parameter '{parameter}' not configured");
    }
  }
}
