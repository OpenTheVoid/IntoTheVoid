// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.AbstractTlsClient
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsClient : AbstractTlsPeer, TlsClient, TlsPeer
{
  protected TlsCipherFactory mCipherFactory;
  protected TlsClientContext mContext;
  protected IList mSupportedSignatureAlgorithms;
  protected int[] mNamedCurves;
  protected byte[] mClientECPointFormats;
  protected byte[] mServerECPointFormats;
  protected int mSelectedCipherSuite;
  protected short mSelectedCompressionMethod;

  public List<string> HostNames { get; set; }

  public AbstractTlsClient()
    : this((TlsCipherFactory) new DefaultTlsCipherFactory())
  {
  }

  public AbstractTlsClient(TlsCipherFactory cipherFactory) => this.mCipherFactory = cipherFactory;

  protected virtual bool AllowUnexpectedServerExtension(int extensionType, byte[] extensionData)
  {
    if (extensionType != 10)
      return false;
    TlsEccUtilities.ReadSupportedEllipticCurvesExtension(extensionData);
    return true;
  }

  protected virtual void CheckForUnexpectedServerExtension(
    IDictionary serverExtensions,
    int extensionType)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(serverExtensions, extensionType);
    if (extensionData != null && !this.AllowUnexpectedServerExtension(extensionType, extensionData))
      throw new TlsFatalAlert((byte) 47);
  }

  public virtual void Init(TlsClientContext context) => this.mContext = context;

  public virtual TlsSession GetSessionToResume() => (TlsSession) null;

  public virtual ProtocolVersion ClientHelloRecordLayerVersion => this.ClientVersion;

  public virtual ProtocolVersion ClientVersion => ProtocolVersion.TLSv12;

  public virtual bool IsFallback => false;

  public virtual IDictionary GetClientExtensions()
  {
    IDictionary extensions = (IDictionary) null;
    if (TlsUtilities.IsSignatureAlgorithmsExtensionAllowed(this.mContext.ClientVersion))
    {
      this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultSupportedSignatureAlgorithms();
      extensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(extensions);
      TlsUtilities.AddSignatureAlgorithmsExtension(extensions, this.mSupportedSignatureAlgorithms);
    }
    if (TlsEccUtilities.ContainsEccCipherSuites(this.GetCipherSuites()))
    {
      this.mNamedCurves = new int[2]{ 23, 24 };
      this.mClientECPointFormats = new byte[3]
      {
        (byte) 0,
        (byte) 1,
        (byte) 2
      };
      extensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(extensions);
      TlsEccUtilities.AddSupportedEllipticCurvesExtension(extensions, this.mNamedCurves);
      TlsEccUtilities.AddSupportedPointFormatsExtension(extensions, this.mClientECPointFormats);
    }
    if (this.HostNames != null && this.HostNames.Count > 0)
    {
      List<ServerName> serverNameList = new List<ServerName>(this.HostNames.Count);
      for (int index = 0; index < this.HostNames.Count; ++index)
        serverNameList.Add(new ServerName((byte) 0, (object) this.HostNames[index]));
      TlsExtensionsUtilities.AddServerNameExtension(extensions, new ServerNameList((IList) serverNameList));
    }
    return extensions;
  }

  public virtual ProtocolVersion MinimumVersion => ProtocolVersion.TLSv10;

  public virtual void NotifyServerVersion(ProtocolVersion serverVersion)
  {
    if (!this.MinimumVersion.IsEqualOrEarlierVersionOf(serverVersion))
      throw new TlsFatalAlert((byte) 70);
  }

  public abstract int[] GetCipherSuites();

  public virtual byte[] GetCompressionMethods() => new byte[1];

  public virtual void NotifySessionID(byte[] sessionID)
  {
  }

  public virtual void NotifySelectedCipherSuite(int selectedCipherSuite)
  {
    this.mSelectedCipherSuite = selectedCipherSuite;
  }

  public virtual void NotifySelectedCompressionMethod(byte selectedCompressionMethod)
  {
    this.mSelectedCompressionMethod = (short) selectedCompressionMethod;
  }

  public virtual void ProcessServerExtensions(IDictionary serverExtensions)
  {
    if (serverExtensions == null)
      return;
    this.CheckForUnexpectedServerExtension(serverExtensions, 13);
    this.CheckForUnexpectedServerExtension(serverExtensions, 10);
    if (TlsEccUtilities.IsEccCipherSuite(this.mSelectedCipherSuite))
      this.mServerECPointFormats = TlsEccUtilities.GetSupportedPointFormatsExtension(serverExtensions);
    else
      this.CheckForUnexpectedServerExtension(serverExtensions, 11);
    this.CheckForUnexpectedServerExtension(serverExtensions, 21);
  }

  public virtual void ProcessServerSupplementalData(IList serverSupplementalData)
  {
    if (serverSupplementalData != null)
      throw new TlsFatalAlert((byte) 10);
  }

  public abstract TlsKeyExchange GetKeyExchange();

  public abstract TlsAuthentication GetAuthentication();

  public virtual IList GetClientSupplementalData() => (IList) null;

  public override TlsCompression GetCompression()
  {
    switch (this.mSelectedCompressionMethod)
    {
      case 0:
        return (TlsCompression) new TlsNullCompression();
      case 1:
        return (TlsCompression) new TlsDeflateCompression();
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
  }

  public override TlsCipher GetCipher()
  {
    return this.mCipherFactory.CreateCipher((TlsContext) this.mContext, TlsUtilities.GetEncryptionAlgorithm(this.mSelectedCipherSuite), TlsUtilities.GetMacAlgorithm(this.mSelectedCipherSuite));
  }

  public virtual void NotifyNewSessionTicket(NewSessionTicket newSessionTicket)
  {
  }
}
