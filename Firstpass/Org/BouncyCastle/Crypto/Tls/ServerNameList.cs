// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ServerNameList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class ServerNameList
{
  protected readonly IList mServerNameList;

  public ServerNameList(IList serverNameList)
  {
    this.mServerNameList = serverNameList != null ? serverNameList : throw new ArgumentNullException(nameof (serverNameList));
  }

  public virtual IList ServerNames => this.mServerNameList;

  public virtual void Encode(Stream output)
  {
    MemoryStream output1 = new MemoryStream();
    byte[] nameTypesSeen = TlsUtilities.EmptyBytes;
    foreach (ServerName serverName in (IEnumerable) this.ServerNames)
    {
      nameTypesSeen = ServerNameList.CheckNameType(nameTypesSeen, serverName.NameType);
      if (nameTypesSeen == null)
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
      serverName.Encode((Stream) output1);
    }
    TlsUtilities.CheckUint16(output1.Length);
    TlsUtilities.WriteUint16((int) output1.Length, output);
    output1.WriteTo(output);
  }

  public static ServerNameList Parse(Stream input)
  {
    int length = TlsUtilities.ReadUint16(input);
    MemoryStream input1 = length >= 1 ? new MemoryStream(TlsUtilities.ReadFully(length, input), false) : throw new TlsFatalAlert((byte) 50);
    byte[] nameTypesSeen = TlsUtilities.EmptyBytes;
    IList arrayList = Platform.CreateArrayList();
    while (input1.Position < input1.Length)
    {
      ServerName serverName = ServerName.Parse((Stream) input1);
      nameTypesSeen = ServerNameList.CheckNameType(nameTypesSeen, serverName.NameType);
      if (nameTypesSeen == null)
        throw new TlsFatalAlert((byte) 47);
      arrayList.Add((object) serverName);
    }
    return new ServerNameList(arrayList);
  }

  private static byte[] CheckNameType(byte[] nameTypesSeen, byte nameType)
  {
    return !NameType.IsValid(nameType) || Arrays.Contains(nameTypesSeen, nameType) ? (byte[]) null : Arrays.Append(nameTypesSeen, nameType);
  }
}
