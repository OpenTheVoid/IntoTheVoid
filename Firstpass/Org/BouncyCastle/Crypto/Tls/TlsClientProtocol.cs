// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsClientProtocol
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsClientProtocol : TlsProtocol
{
  protected TlsClient mTlsClient;
  internal TlsClientContextImpl mTlsClientContext;
  protected byte[] mSelectedSessionID;
  protected TlsKeyExchange mKeyExchange;
  protected TlsAuthentication mAuthentication;
  protected CertificateStatus mCertificateStatus;
  protected CertificateRequest mCertificateRequest;

  public TlsClientProtocol(Stream stream, SecureRandom secureRandom)
    : base(stream, secureRandom)
  {
  }

  public TlsClientProtocol(Stream input, Stream output, SecureRandom secureRandom)
    : base(input, output, secureRandom)
  {
  }

  public TlsClientProtocol(SecureRandom secureRandom)
    : base(secureRandom)
  {
  }

  public virtual void Connect(TlsClient tlsClient)
  {
    if (tlsClient == null)
      throw new ArgumentNullException(nameof (tlsClient));
    this.mTlsClient = this.mTlsClient == null ? tlsClient : throw new InvalidOperationException("'Connect' can only be called once");
    this.mSecurityParameters = new SecurityParameters();
    this.mSecurityParameters.entity = 1;
    this.mTlsClientContext = new TlsClientContextImpl(this.mSecureRandom, this.mSecurityParameters);
    this.mSecurityParameters.clientRandom = TlsProtocol.CreateRandomBlock(tlsClient.ShouldUseGmtUnixTime(), this.mTlsClientContext.NonceRandomGenerator);
    this.mTlsClient.Init((TlsClientContext) this.mTlsClientContext);
    this.mRecordStream.Init((TlsContext) this.mTlsClientContext);
    TlsSession sessionToResume = tlsClient.GetSessionToResume();
    if (sessionToResume != null && sessionToResume.IsResumable)
    {
      SessionParameters sessionParameters = sessionToResume.ExportSessionParameters();
      if (sessionParameters != null)
      {
        this.mTlsSession = sessionToResume;
        this.mSessionParameters = sessionParameters;
      }
    }
    this.SendClientHelloMessage();
    this.mConnectionState = (short) 1;
    this.BlockForHandshake();
  }

  protected override void CleanupHandshake()
  {
    base.CleanupHandshake();
    this.mSelectedSessionID = (byte[]) null;
    this.mKeyExchange = (TlsKeyExchange) null;
    this.mAuthentication = (TlsAuthentication) null;
    this.mCertificateStatus = (CertificateStatus) null;
    this.mCertificateRequest = (CertificateRequest) null;
  }

  protected override TlsContext Context => (TlsContext) this.mTlsClientContext;

  internal override AbstractTlsContext ContextAdmin => (AbstractTlsContext) this.mTlsClientContext;

  protected override TlsPeer Peer => (TlsPeer) this.mTlsClient;

  protected override void HandleHandshakeMessage(byte type, byte[] data)
  {
    MemoryStream memoryStream = new MemoryStream(data, false);
    if (this.mResumedSession)
    {
      if (type != (byte) 20 || this.mConnectionState != (short) 2)
        throw new TlsFatalAlert((byte) 10);
      this.ProcessFinishedMessage(memoryStream);
      this.mConnectionState = (short) 15;
      this.SendFinishedMessage();
      this.mConnectionState = (short) 13;
      this.mConnectionState = (short) 16 /*0x10*/;
      this.CompleteHandshake();
    }
    else
    {
      switch (type)
      {
        case 0:
          TlsProtocol.AssertEmpty(memoryStream);
          if (this.mConnectionState != (short) 16 /*0x10*/)
            break;
          this.RefuseRenegotiation();
          break;
        case 2:
          if (this.mConnectionState != (short) 1)
            throw new TlsFatalAlert((byte) 10);
          this.ReceiveServerHelloMessage(memoryStream);
          this.mConnectionState = (short) 2;
          this.mRecordStream.NotifyHelloComplete();
          this.ApplyMaxFragmentLengthExtension();
          if (this.mResumedSession)
          {
            this.mSecurityParameters.masterSecret = Arrays.Clone(this.mSessionParameters.MasterSecret);
            this.mRecordStream.SetPendingConnectionState(this.Peer.GetCompression(), this.Peer.GetCipher());
            this.SendChangeCipherSpecMessage();
            break;
          }
          this.InvalidateSession();
          if (this.mSelectedSessionID.Length == 0)
            break;
          this.mTlsSession = (TlsSession) new TlsSessionImpl(this.mSelectedSessionID, (SessionParameters) null);
          break;
        case 4:
          if (this.mConnectionState != (short) 13)
            throw new TlsFatalAlert((byte) 10);
          if (!this.mExpectSessionTicket)
            throw new TlsFatalAlert((byte) 10);
          this.InvalidateSession();
          this.ReceiveNewSessionTicketMessage(memoryStream);
          this.mConnectionState = (short) 14;
          break;
        case 11:
          switch (this.mConnectionState)
          {
            case 2:
            case 3:
              if (this.mConnectionState == (short) 2)
                this.HandleSupplementalData((IList) null);
              this.mPeerCertificate = Certificate.Parse((Stream) memoryStream);
              TlsProtocol.AssertEmpty(memoryStream);
              if (this.mPeerCertificate == null || this.mPeerCertificate.IsEmpty)
                this.mAllowCertificateStatus = false;
              this.mKeyExchange.ProcessServerCertificate(this.mPeerCertificate);
              this.mAuthentication = this.mTlsClient.GetAuthentication();
              this.mAuthentication.NotifyServerCertificate(this.mPeerCertificate);
              this.mConnectionState = (short) 4;
              return;
            default:
              throw new TlsFatalAlert((byte) 10);
          }
        case 12:
          switch (this.mConnectionState)
          {
            case 2:
            case 3:
            case 4:
            case 5:
              if (this.mConnectionState < (short) 3)
                this.HandleSupplementalData((IList) null);
              if (this.mConnectionState < (short) 4)
              {
                this.mKeyExchange.SkipServerCredentials();
                this.mAuthentication = (TlsAuthentication) null;
              }
              this.mKeyExchange.ProcessServerKeyExchange((Stream) memoryStream);
              TlsProtocol.AssertEmpty(memoryStream);
              this.mConnectionState = (short) 6;
              return;
            default:
              throw new TlsFatalAlert((byte) 10);
          }
        case 13:
          switch (this.mConnectionState)
          {
            case 4:
            case 5:
            case 6:
              if (this.mConnectionState != (short) 6)
                this.mKeyExchange.SkipServerKeyExchange();
              if (this.mAuthentication == null)
                throw new TlsFatalAlert((byte) 40);
              this.mCertificateRequest = CertificateRequest.Parse(this.Context, (Stream) memoryStream);
              TlsProtocol.AssertEmpty(memoryStream);
              this.mKeyExchange.ValidateCertificateRequest(this.mCertificateRequest);
              TlsUtilities.TrackHashAlgorithms(this.mRecordStream.HandshakeHash, this.mCertificateRequest.SupportedSignatureAlgorithms);
              this.mConnectionState = (short) 7;
              return;
            default:
              throw new TlsFatalAlert((byte) 10);
          }
        case 14:
          switch (this.mConnectionState)
          {
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
              if (this.mConnectionState < (short) 3)
                this.HandleSupplementalData((IList) null);
              if (this.mConnectionState < (short) 4)
              {
                this.mKeyExchange.SkipServerCredentials();
                this.mAuthentication = (TlsAuthentication) null;
              }
              if (this.mConnectionState < (short) 6)
                this.mKeyExchange.SkipServerKeyExchange();
              TlsProtocol.AssertEmpty(memoryStream);
              this.mConnectionState = (short) 8;
              this.mRecordStream.HandshakeHash.SealHashAlgorithms();
              IList supplementalData = this.mTlsClient.GetClientSupplementalData();
              if (supplementalData != null)
                this.SendSupplementalDataMessage(supplementalData);
              this.mConnectionState = (short) 9;
              TlsCredentials clientCredentials = (TlsCredentials) null;
              if (this.mCertificateRequest == null)
              {
                this.mKeyExchange.SkipClientCredentials();
              }
              else
              {
                clientCredentials = this.mAuthentication.GetClientCredentials(this.Context, this.mCertificateRequest);
                if (clientCredentials == null)
                {
                  this.mKeyExchange.SkipClientCredentials();
                  this.SendCertificateMessage(Certificate.EmptyChain);
                }
                else
                {
                  this.mKeyExchange.ProcessClientCredentials(clientCredentials);
                  this.SendCertificateMessage(clientCredentials.Certificate);
                }
              }
              this.mConnectionState = (short) 10;
              this.SendClientKeyExchangeMessage();
              this.mConnectionState = (short) 11;
              TlsHandshakeHash finish = this.mRecordStream.PrepareToFinish();
              this.mSecurityParameters.sessionHash = TlsProtocol.GetCurrentPrfHash(this.Context, finish, (byte[]) null);
              TlsProtocol.EstablishMasterSecret(this.Context, this.mKeyExchange);
              this.mRecordStream.SetPendingConnectionState(this.Peer.GetCompression(), this.Peer.GetCipher());
              if (clientCredentials != null && clientCredentials is TlsSignerCredentials)
              {
                TlsSignerCredentials signerCredentials = (TlsSignerCredentials) clientCredentials;
                SignatureAndHashAlgorithm andHashAlgorithm = TlsUtilities.GetSignatureAndHashAlgorithm(this.Context, signerCredentials);
                byte[] hash = andHashAlgorithm != null ? finish.GetFinalHash(andHashAlgorithm.Hash) : this.mSecurityParameters.SessionHash;
                byte[] certificateSignature = signerCredentials.GenerateCertificateSignature(hash);
                this.SendCertificateVerifyMessage(new DigitallySigned(andHashAlgorithm, certificateSignature));
                this.mConnectionState = (short) 12;
              }
              this.SendChangeCipherSpecMessage();
              this.SendFinishedMessage();
              this.mConnectionState = (short) 13;
              return;
            default:
              throw new TlsFatalAlert((byte) 40);
          }
        case 20:
          switch (this.mConnectionState)
          {
            case 13:
            case 14:
              if (this.mConnectionState == (short) 13 && this.mExpectSessionTicket)
                throw new TlsFatalAlert((byte) 10);
              this.ProcessFinishedMessage(memoryStream);
              this.mConnectionState = (short) 15;
              this.mConnectionState = (short) 16 /*0x10*/;
              this.CompleteHandshake();
              return;
            default:
              throw new TlsFatalAlert((byte) 10);
          }
        case 22:
          if (this.mConnectionState != (short) 4)
            throw new TlsFatalAlert((byte) 10);
          if (!this.mAllowCertificateStatus)
            throw new TlsFatalAlert((byte) 10);
          this.mCertificateStatus = CertificateStatus.Parse((Stream) memoryStream);
          TlsProtocol.AssertEmpty(memoryStream);
          this.mConnectionState = (short) 5;
          break;
        case 23:
          if (this.mConnectionState != (short) 2)
            throw new TlsFatalAlert((byte) 10);
          this.HandleSupplementalData(TlsProtocol.ReadSupplementalDataMessage(memoryStream));
          break;
        default:
          throw new TlsFatalAlert((byte) 10);
      }
    }
  }

  protected virtual void HandleSupplementalData(IList serverSupplementalData)
  {
    this.mTlsClient.ProcessServerSupplementalData(serverSupplementalData);
    this.mConnectionState = (short) 3;
    this.mKeyExchange = this.mTlsClient.GetKeyExchange();
    this.mKeyExchange.Init(this.Context);
  }

  protected virtual void ReceiveNewSessionTicketMessage(MemoryStream buf)
  {
    NewSessionTicket newSessionTicket = NewSessionTicket.Parse((Stream) buf);
    TlsProtocol.AssertEmpty(buf);
    this.mTlsClient.NotifyNewSessionTicket(newSessionTicket);
  }

  protected virtual void ReceiveServerHelloMessage(MemoryStream buf)
  {
    ProtocolVersion protocolVersion = TlsUtilities.ReadVersion((Stream) buf);
    if (protocolVersion.IsDtls)
      throw new TlsFatalAlert((byte) 47);
    if (!protocolVersion.Equals(this.mRecordStream.ReadVersion))
      throw new TlsFatalAlert((byte) 47);
    ProtocolVersion clientVersion = this.Context.ClientVersion;
    if (!protocolVersion.IsEqualOrEarlierVersionOf(clientVersion))
      throw new TlsFatalAlert((byte) 47);
    this.mRecordStream.SetWriteVersion(protocolVersion);
    this.ContextAdmin.SetServerVersion(protocolVersion);
    this.mTlsClient.NotifyServerVersion(protocolVersion);
    this.mSecurityParameters.serverRandom = TlsUtilities.ReadFully(32 /*0x20*/, (Stream) buf);
    this.mSelectedSessionID = TlsUtilities.ReadOpaque8((Stream) buf);
    if (this.mSelectedSessionID.Length > 32 /*0x20*/)
      throw new TlsFatalAlert((byte) 47);
    this.mTlsClient.NotifySessionID(this.mSelectedSessionID);
    this.mResumedSession = this.mSelectedSessionID.Length != 0 && this.mTlsSession != null && Arrays.AreEqual(this.mSelectedSessionID, this.mTlsSession.SessionID);
    int num1 = TlsUtilities.ReadUint16((Stream) buf);
    if (!Arrays.Contains(this.mOfferedCipherSuites, num1) || num1 == 0 || CipherSuite.IsScsv(num1) || !TlsUtilities.IsValidCipherSuiteForVersion(num1, this.Context.ServerVersion))
      throw new TlsFatalAlert((byte) 47);
    this.mTlsClient.NotifySelectedCipherSuite(num1);
    byte num2 = TlsUtilities.ReadUint8((Stream) buf);
    if (!Arrays.Contains(this.mOfferedCompressionMethods, num2))
      throw new TlsFatalAlert((byte) 47);
    this.mTlsClient.NotifySelectedCompressionMethod(num2);
    this.mServerExtensions = TlsProtocol.ReadExtensions(buf);
    if (this.mServerExtensions != null)
    {
      foreach (int key in (IEnumerable) this.mServerExtensions.Keys)
      {
        if (key != 65281)
        {
          if (TlsUtilities.GetExtensionData(this.mClientExtensions, key) == null)
            throw new TlsFatalAlert((byte) 110);
          int num3 = this.mResumedSession ? 1 : 0;
        }
      }
    }
    byte[] extensionData = TlsUtilities.GetExtensionData(this.mServerExtensions, 65281);
    if (extensionData != null)
    {
      this.mSecureRenegotiation = true;
      if (!Arrays.ConstantTimeAreEqual(extensionData, TlsProtocol.CreateRenegotiationInfo(TlsUtilities.EmptyBytes)))
        throw new TlsFatalAlert((byte) 40);
    }
    this.mTlsClient.NotifySecureRenegotiation(this.mSecureRenegotiation);
    IDictionary clientExtensions = this.mClientExtensions;
    IDictionary dictionary = this.mServerExtensions;
    if (this.mResumedSession)
    {
      if (num1 != this.mSessionParameters.CipherSuite || (int) num2 != (int) this.mSessionParameters.CompressionAlgorithm)
        throw new TlsFatalAlert((byte) 47);
      clientExtensions = (IDictionary) null;
      dictionary = this.mSessionParameters.ReadServerExtensions();
    }
    this.mSecurityParameters.cipherSuite = num1;
    this.mSecurityParameters.compressionAlgorithm = num2;
    if (dictionary != null)
    {
      bool flag = TlsExtensionsUtilities.HasEncryptThenMacExtension(dictionary);
      this.mSecurityParameters.encryptThenMac = !flag || TlsUtilities.IsBlockCipherSuite(num1) ? flag : throw new TlsFatalAlert((byte) 47);
      this.mSecurityParameters.extendedMasterSecret = TlsExtensionsUtilities.HasExtendedMasterSecretExtension(dictionary);
      this.mSecurityParameters.maxFragmentLength = this.ProcessMaxFragmentLengthExtension(clientExtensions, dictionary, (byte) 47);
      this.mSecurityParameters.truncatedHMac = TlsExtensionsUtilities.HasTruncatedHMacExtension(dictionary);
      this.mAllowCertificateStatus = !this.mResumedSession && TlsUtilities.HasExpectedEmptyExtensionData(dictionary, 5, (byte) 47);
      this.mExpectSessionTicket = !this.mResumedSession && TlsUtilities.HasExpectedEmptyExtensionData(dictionary, 35, (byte) 47);
    }
    if (clientExtensions != null)
      this.mTlsClient.ProcessServerExtensions(dictionary);
    this.mSecurityParameters.prfAlgorithm = TlsProtocol.GetPrfAlgorithm(this.Context, this.mSecurityParameters.CipherSuite);
    this.mSecurityParameters.verifyDataLength = 12;
  }

  protected virtual void SendCertificateVerifyMessage(DigitallySigned certificateVerify)
  {
    TlsProtocol.HandshakeMessage output = new TlsProtocol.HandshakeMessage((byte) 15);
    certificateVerify.Encode((Stream) output);
    output.WriteToRecordStream((TlsProtocol) this);
  }

  protected virtual void SendClientHelloMessage()
  {
    this.mRecordStream.SetWriteVersion(this.mTlsClient.ClientHelloRecordLayerVersion);
    ProtocolVersion clientVersion = this.mTlsClient.ClientVersion;
    if (clientVersion.IsDtls)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.ContextAdmin.SetClientVersion(clientVersion);
    byte[] buf = TlsUtilities.EmptyBytes;
    if (this.mTlsSession != null)
    {
      buf = this.mTlsSession.SessionID;
      if (buf == null || buf.Length > 32 /*0x20*/)
        buf = TlsUtilities.EmptyBytes;
    }
    int num = this.mTlsClient.IsFallback ? 1 : 0;
    this.mOfferedCipherSuites = this.mTlsClient.GetCipherSuites();
    this.mOfferedCompressionMethods = this.mTlsClient.GetCompressionMethods();
    if (buf.Length != 0 && this.mSessionParameters != null && (!Arrays.Contains(this.mOfferedCipherSuites, this.mSessionParameters.CipherSuite) || !Arrays.Contains(this.mOfferedCompressionMethods, this.mSessionParameters.CompressionAlgorithm)))
      buf = TlsUtilities.EmptyBytes;
    this.mClientExtensions = this.mTlsClient.GetClientExtensions();
    TlsProtocol.HandshakeMessage output = new TlsProtocol.HandshakeMessage((byte) 1);
    TlsUtilities.WriteVersion(clientVersion, (Stream) output);
    output.Write(this.mSecurityParameters.ClientRandom);
    TlsUtilities.WriteOpaque8(buf, (Stream) output);
    if (TlsUtilities.GetExtensionData(this.mClientExtensions, 65281) == null & !Arrays.Contains(this.mOfferedCipherSuites, (int) byte.MaxValue))
      this.mOfferedCipherSuites = Arrays.Append(this.mOfferedCipherSuites, (int) byte.MaxValue);
    if (num != 0 && !Arrays.Contains(this.mOfferedCipherSuites, 22016))
      this.mOfferedCipherSuites = Arrays.Append(this.mOfferedCipherSuites, 22016);
    TlsUtilities.WriteUint16ArrayWithUint16Length(this.mOfferedCipherSuites, (Stream) output);
    TlsUtilities.WriteUint8ArrayWithUint8Length(this.mOfferedCompressionMethods, (Stream) output);
    if (this.mClientExtensions != null)
      TlsProtocol.WriteExtensions((Stream) output, this.mClientExtensions);
    output.WriteToRecordStream((TlsProtocol) this);
  }

  protected virtual void SendClientKeyExchangeMessage()
  {
    TlsProtocol.HandshakeMessage output = new TlsProtocol.HandshakeMessage((byte) 16 /*0x10*/);
    this.mKeyExchange.GenerateClientKeyExchange((Stream) output);
    output.WriteToRecordStream((TlsProtocol) this);
  }
}
