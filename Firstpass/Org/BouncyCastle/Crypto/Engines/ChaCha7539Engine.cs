// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Engines.ChaCha7539Engine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Engines;

public class ChaCha7539Engine : Salsa20Engine
{
  public override string AlgorithmName => "ChaCha" + this.rounds.ToString();

  protected override int NonceSize => 12;

  protected override void AdvanceCounter()
  {
    if (++this.engineState[12] == 0U)
      throw new InvalidOperationException("attempt to increase counter past 2^32.");
  }

  protected override void ResetCounter() => this.engineState[12] = 0U;

  protected override void SetKey(byte[] keyBytes, byte[] ivBytes)
  {
    if (keyBytes != null)
    {
      if (keyBytes.Length != 32 /*0x20*/)
        throw new ArgumentException(this.AlgorithmName + " requires 256 bit key");
      this.PackTauOrSigma(keyBytes.Length, this.engineState, 0);
      Pack.LE_To_UInt32(keyBytes, 0, this.engineState, 4, 8);
    }
    Pack.LE_To_UInt32(ivBytes, 0, this.engineState, 13, 3);
  }

  protected override void GenerateKeyStream(byte[] output)
  {
    ChaChaEngine.ChachaCore(this.rounds, this.engineState, this.x);
    Pack.UInt32_To_LE(this.x, output, 0);
  }
}
