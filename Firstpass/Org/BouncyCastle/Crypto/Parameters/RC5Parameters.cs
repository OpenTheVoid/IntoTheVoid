// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.RC5Parameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class RC5Parameters : KeyParameter
{
  private readonly int rounds;

  public RC5Parameters(byte[] key, int rounds)
    : base(key)
  {
    if (key.Length > (int) byte.MaxValue)
      throw new ArgumentException("RC5 key length can be no greater than 255");
    this.rounds = rounds;
  }

  public int Rounds => this.rounds;
}
