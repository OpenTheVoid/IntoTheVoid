// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsSessionImpl
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsSessionImpl : TlsSession
{
  internal readonly byte[] mSessionID;
  internal SessionParameters mSessionParameters;

  internal TlsSessionImpl(byte[] sessionID, SessionParameters sessionParameters)
  {
    if (sessionID == null)
      throw new ArgumentNullException(nameof (sessionID));
    this.mSessionID = sessionID.Length >= 1 && sessionID.Length <= 32 /*0x20*/ ? Arrays.Clone(sessionID) : throw new ArgumentException("must have length between 1 and 32 bytes, inclusive", nameof (sessionID));
    this.mSessionParameters = sessionParameters;
  }

  public virtual SessionParameters ExportSessionParameters()
  {
    lock (this)
      return this.mSessionParameters == null ? (SessionParameters) null : this.mSessionParameters.Copy();
  }

  public virtual byte[] SessionID
  {
    get
    {
      lock (this)
        return this.mSessionID;
    }
  }

  public virtual void Invalidate()
  {
    lock (this)
    {
      if (this.mSessionParameters == null)
        return;
      this.mSessionParameters.Clear();
      this.mSessionParameters = (SessionParameters) null;
    }
  }

  public virtual bool IsResumable
  {
    get
    {
      lock (this)
        return this.mSessionParameters != null;
    }
  }
}
