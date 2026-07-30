// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsCipher
{
  int GetPlaintextLimit(int ciphertextLimit);

  byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len);

  byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len);
}
