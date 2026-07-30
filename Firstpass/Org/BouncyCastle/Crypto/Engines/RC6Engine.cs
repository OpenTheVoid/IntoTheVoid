// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Engines.RC6Engine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Engines;

public class RC6Engine : IBlockCipher
{
  private static readonly int wordSize = 32 /*0x20*/;
  private static readonly int bytesPerWord = RC6Engine.wordSize / 8;
  private static readonly int _noRounds = 20;
  private int[] _S;
  private static readonly int P32 = -1209970333;
  private static readonly int Q32 = -1640531527;
  private static readonly int LGW = 5;
  private bool forEncryption;

  public virtual string AlgorithmName => "RC6";

  public virtual bool IsPartialBlockOkay => false;

  public virtual int GetBlockSize() => 4 * RC6Engine.bytesPerWord;

  public virtual void Init(bool forEncryption, ICipherParameters parameters)
  {
    if (!(parameters is KeyParameter))
      throw new ArgumentException("invalid parameter passed to RC6 init - " + Platform.GetTypeName((object) parameters));
    this.forEncryption = forEncryption;
    this.SetKey(((KeyParameter) parameters).GetKey());
  }

  public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
  {
    int blockSize = this.GetBlockSize();
    if (this._S == null)
      throw new InvalidOperationException("RC6 engine not initialised");
    Org.BouncyCastle.Crypto.Check.DataLength(input, inOff, blockSize, "input buffer too short");
    Org.BouncyCastle.Crypto.Check.OutputLength(output, outOff, blockSize, "output buffer too short");
    return !this.forEncryption ? this.DecryptBlock(input, inOff, output, outOff) : this.EncryptBlock(input, inOff, output, outOff);
  }

  public virtual void Reset()
  {
  }

  private void SetKey(byte[] key)
  {
    int num1 = (key.Length + (RC6Engine.bytesPerWord - 1)) / RC6Engine.bytesPerWord;
    int[] numArray = new int[(key.Length + RC6Engine.bytesPerWord - 1) / RC6Engine.bytesPerWord];
    for (int index = key.Length - 1; index >= 0; --index)
      numArray[index / RC6Engine.bytesPerWord] = (numArray[index / RC6Engine.bytesPerWord] << 8) + ((int) key[index] & (int) byte.MaxValue);
    this._S = new int[2 + 2 * RC6Engine._noRounds + 2];
    this._S[0] = RC6Engine.P32;
    for (int index = 1; index < this._S.Length; ++index)
      this._S[index] = this._S[index - 1] + RC6Engine.Q32;
    int num2 = numArray.Length <= this._S.Length ? 3 * this._S.Length : 3 * numArray.Length;
    int num3 = 0;
    int num4 = 0;
    int index1 = 0;
    int index2 = 0;
    for (int index3 = 0; index3 < num2; ++index3)
    {
      num3 = this._S[index1] = this.RotateLeft(this._S[index1] + num3 + num4, 3);
      num4 = numArray[index2] = this.RotateLeft(numArray[index2] + num3 + num4, num3 + num4);
      index1 = (index1 + 1) % this._S.Length;
      index2 = (index2 + 1) % numArray.Length;
    }
  }

  private int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
  {
    int num1 = this.BytesToWord(input, inOff);
    int word1 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord);
    int num2 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 2);
    int word2 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 3);
    int word3 = word1 + this._S[0];
    int word4 = word2 + this._S[1];
    for (int index = 1; index <= RC6Engine._noRounds; ++index)
    {
      int y1 = this.RotateLeft(word3 * (2 * word3 + 1), 5);
      int y2 = this.RotateLeft(word4 * (2 * word4 + 1), 5);
      int num3 = this.RotateLeft(num1 ^ y1, y2) + this._S[2 * index];
      int num4 = this.RotateLeft(num2 ^ y2, y1) + this._S[2 * index + 1];
      int num5 = num3;
      num1 = word3;
      word3 = num4;
      num2 = word4;
      word4 = num5;
    }
    int word5 = num1 + this._S[2 * RC6Engine._noRounds + 2];
    int word6 = num2 + this._S[2 * RC6Engine._noRounds + 3];
    this.WordToBytes(word5, outBytes, outOff);
    this.WordToBytes(word3, outBytes, outOff + RC6Engine.bytesPerWord);
    this.WordToBytes(word6, outBytes, outOff + RC6Engine.bytesPerWord * 2);
    this.WordToBytes(word4, outBytes, outOff + RC6Engine.bytesPerWord * 3);
    return 4 * RC6Engine.bytesPerWord;
  }

  private int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
  {
    int word1 = this.BytesToWord(input, inOff);
    int num1 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord);
    int word2 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 2);
    int num2 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 3);
    int word3 = word2 - this._S[2 * RC6Engine._noRounds + 3];
    int word4 = word1 - this._S[2 * RC6Engine._noRounds + 2];
    for (int noRounds = RC6Engine._noRounds; noRounds >= 1; --noRounds)
    {
      int num3 = num2;
      num2 = word3;
      int num4 = num1;
      num1 = word4;
      int num5 = num3;
      int y1 = this.RotateLeft(num1 * (2 * num1 + 1), RC6Engine.LGW);
      int y2 = this.RotateLeft(num2 * (2 * num2 + 1), RC6Engine.LGW);
      word3 = this.RotateRight(num4 - this._S[2 * noRounds + 1], y1) ^ y2;
      word4 = this.RotateRight(num5 - this._S[2 * noRounds], y2) ^ y1;
    }
    int word5 = num2 - this._S[1];
    int word6 = num1 - this._S[0];
    this.WordToBytes(word4, outBytes, outOff);
    this.WordToBytes(word6, outBytes, outOff + RC6Engine.bytesPerWord);
    this.WordToBytes(word3, outBytes, outOff + RC6Engine.bytesPerWord * 2);
    this.WordToBytes(word5, outBytes, outOff + RC6Engine.bytesPerWord * 3);
    return 4 * RC6Engine.bytesPerWord;
  }

  private int RotateLeft(int x, int y)
  {
    return x << (y & RC6Engine.wordSize - 1) | x >>> RC6Engine.wordSize - (y & RC6Engine.wordSize - 1);
  }

  private int RotateRight(int x, int y)
  {
    return x >>> (y & RC6Engine.wordSize - 1) | x << RC6Engine.wordSize - (y & RC6Engine.wordSize - 1);
  }

  private int BytesToWord(byte[] src, int srcOff)
  {
    int word = 0;
    for (int index = RC6Engine.bytesPerWord - 1; index >= 0; --index)
      word = (word << 8) + ((int) src[index + srcOff] & (int) byte.MaxValue);
    return word;
  }

  private void WordToBytes(int word, byte[] dst, int dstOff)
  {
    for (int index = 0; index < RC6Engine.bytesPerWord; ++index)
    {
      dst[index + dstOff] = (byte) word;
      word >>>= 8;
    }
  }
}
