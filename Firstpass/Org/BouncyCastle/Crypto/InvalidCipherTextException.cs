// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.InvalidCipherTextException
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto;

[Serializable]
public class InvalidCipherTextException : CryptoException
{
  public InvalidCipherTextException()
  {
  }

  public InvalidCipherTextException(string message)
    : base(message)
  {
  }

  public InvalidCipherTextException(string message, Exception exception)
    : base(message, exception)
  {
  }
}
