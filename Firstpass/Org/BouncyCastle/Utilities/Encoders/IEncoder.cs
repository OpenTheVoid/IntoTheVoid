// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Encoders.IEncoder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.Encoders;

public interface IEncoder
{
  int Encode(byte[] data, int off, int length, Stream outStream);

  int Decode(byte[] data, int off, int length, Stream outStream);

  int DecodeString(string data, Stream outStream);
}
