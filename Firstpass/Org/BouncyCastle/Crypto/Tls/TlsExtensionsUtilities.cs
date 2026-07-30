// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsExtensionsUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsExtensionsUtilities
{
  public static IDictionary EnsureExtensionsInitialised(IDictionary extensions)
  {
    return extensions != null ? extensions : Platform.CreateHashtable();
  }

  public static void AddEncryptThenMacExtension(IDictionary extensions)
  {
    extensions[(object) 22] = (object) TlsExtensionsUtilities.CreateEncryptThenMacExtension();
  }

  public static void AddExtendedMasterSecretExtension(IDictionary extensions)
  {
    extensions[(object) 23] = (object) TlsExtensionsUtilities.CreateExtendedMasterSecretExtension();
  }

  public static void AddHeartbeatExtension(
    IDictionary extensions,
    HeartbeatExtension heartbeatExtension)
  {
    extensions[(object) 15] = (object) TlsExtensionsUtilities.CreateHeartbeatExtension(heartbeatExtension);
  }

  public static void AddMaxFragmentLengthExtension(IDictionary extensions, byte maxFragmentLength)
  {
    extensions[(object) 1] = (object) TlsExtensionsUtilities.CreateMaxFragmentLengthExtension(maxFragmentLength);
  }

  public static void AddPaddingExtension(IDictionary extensions, int dataLength)
  {
    extensions[(object) 21] = (object) TlsExtensionsUtilities.CreatePaddingExtension(dataLength);
  }

  public static void AddServerNameExtension(IDictionary extensions, ServerNameList serverNameList)
  {
    extensions[(object) 0] = (object) TlsExtensionsUtilities.CreateServerNameExtension(serverNameList);
  }

  public static void AddStatusRequestExtension(
    IDictionary extensions,
    CertificateStatusRequest statusRequest)
  {
    extensions[(object) 5] = (object) TlsExtensionsUtilities.CreateStatusRequestExtension(statusRequest);
  }

  public static void AddTruncatedHMacExtension(IDictionary extensions)
  {
    extensions[(object) 4] = (object) TlsExtensionsUtilities.CreateTruncatedHMacExtension();
  }

  public static HeartbeatExtension GetHeartbeatExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 15);
    return extensionData != null ? TlsExtensionsUtilities.ReadHeartbeatExtension(extensionData) : (HeartbeatExtension) null;
  }

  public static short GetMaxFragmentLengthExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 1);
    return extensionData != null ? TlsExtensionsUtilities.ReadMaxFragmentLengthExtension(extensionData) : (short) -1;
  }

  public static int GetPaddingExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 21);
    return extensionData != null ? TlsExtensionsUtilities.ReadPaddingExtension(extensionData) : -1;
  }

  public static ServerNameList GetServerNameExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 0);
    return extensionData != null ? TlsExtensionsUtilities.ReadServerNameExtension(extensionData) : (ServerNameList) null;
  }

  public static CertificateStatusRequest GetStatusRequestExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 5);
    return extensionData != null ? TlsExtensionsUtilities.ReadStatusRequestExtension(extensionData) : (CertificateStatusRequest) null;
  }

  public static bool HasEncryptThenMacExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 22);
    return extensionData != null && TlsExtensionsUtilities.ReadEncryptThenMacExtension(extensionData);
  }

  public static bool HasExtendedMasterSecretExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 23);
    return extensionData != null && TlsExtensionsUtilities.ReadExtendedMasterSecretExtension(extensionData);
  }

  public static bool HasTruncatedHMacExtension(IDictionary extensions)
  {
    byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 4);
    return extensionData != null && TlsExtensionsUtilities.ReadTruncatedHMacExtension(extensionData);
  }

  public static byte[] CreateEmptyExtensionData() => TlsUtilities.EmptyBytes;

  public static byte[] CreateEncryptThenMacExtension()
  {
    return TlsExtensionsUtilities.CreateEmptyExtensionData();
  }

  public static byte[] CreateExtendedMasterSecretExtension()
  {
    return TlsExtensionsUtilities.CreateEmptyExtensionData();
  }

  public static byte[] CreateHeartbeatExtension(HeartbeatExtension heartbeatExtension)
  {
    if (heartbeatExtension == null)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    MemoryStream output = new MemoryStream();
    heartbeatExtension.Encode((Stream) output);
    return output.ToArray();
  }

  public static byte[] CreateMaxFragmentLengthExtension(byte maxFragmentLength)
  {
    return new byte[1]{ maxFragmentLength };
  }

  public static byte[] CreatePaddingExtension(int dataLength)
  {
    TlsUtilities.CheckUint16(dataLength);
    return new byte[dataLength];
  }

  public static byte[] CreateServerNameExtension(ServerNameList serverNameList)
  {
    if (serverNameList == null)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    MemoryStream output = new MemoryStream();
    serverNameList.Encode((Stream) output);
    return output.ToArray();
  }

  public static byte[] CreateStatusRequestExtension(CertificateStatusRequest statusRequest)
  {
    if (statusRequest == null)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    MemoryStream output = new MemoryStream();
    statusRequest.Encode((Stream) output);
    return output.ToArray();
  }

  public static byte[] CreateTruncatedHMacExtension()
  {
    return TlsExtensionsUtilities.CreateEmptyExtensionData();
  }

  private static bool ReadEmptyExtensionData(byte[] extensionData)
  {
    if (extensionData == null)
      throw new ArgumentNullException(nameof (extensionData));
    if (extensionData.Length != 0)
      throw new TlsFatalAlert((byte) 47);
    return true;
  }

  public static bool ReadEncryptThenMacExtension(byte[] extensionData)
  {
    return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
  }

  public static bool ReadExtendedMasterSecretExtension(byte[] extensionData)
  {
    return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
  }

  public static HeartbeatExtension ReadHeartbeatExtension(byte[] extensionData)
  {
    MemoryStream memoryStream = extensionData != null ? new MemoryStream(extensionData, false) : throw new ArgumentNullException(nameof (extensionData));
    HeartbeatExtension heartbeatExtension = HeartbeatExtension.Parse((Stream) memoryStream);
    TlsProtocol.AssertEmpty(memoryStream);
    return heartbeatExtension;
  }

  public static short ReadMaxFragmentLengthExtension(byte[] extensionData)
  {
    if (extensionData == null)
      throw new ArgumentNullException(nameof (extensionData));
    return extensionData.Length == 1 ? (short) extensionData[0] : throw new TlsFatalAlert((byte) 50);
  }

  public static int ReadPaddingExtension(byte[] extensionData)
  {
    if (extensionData == null)
      throw new ArgumentNullException(nameof (extensionData));
    for (int index = 0; index < extensionData.Length; ++index)
    {
      if (extensionData[index] != (byte) 0)
        throw new TlsFatalAlert((byte) 47);
    }
    return extensionData.Length;
  }

  public static ServerNameList ReadServerNameExtension(byte[] extensionData)
  {
    MemoryStream memoryStream = extensionData != null ? new MemoryStream(extensionData, false) : throw new ArgumentNullException(nameof (extensionData));
    ServerNameList serverNameList = ServerNameList.Parse((Stream) memoryStream);
    TlsProtocol.AssertEmpty(memoryStream);
    return serverNameList;
  }

  public static CertificateStatusRequest ReadStatusRequestExtension(byte[] extensionData)
  {
    MemoryStream memoryStream = extensionData != null ? new MemoryStream(extensionData, false) : throw new ArgumentNullException(nameof (extensionData));
    CertificateStatusRequest certificateStatusRequest = CertificateStatusRequest.Parse((Stream) memoryStream);
    TlsProtocol.AssertEmpty(memoryStream);
    return certificateStatusRequest;
  }

  public static bool ReadTruncatedHMacExtension(byte[] extensionData)
  {
    return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
  }
}
