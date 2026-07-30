// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Encodings.OaepEncoding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Encodings;

public class OaepEncoding : IAsymmetricBlockCipher
{
  private byte[] defHash;
  private IDigest hash;
  private IDigest mgf1Hash;
  private IAsymmetricBlockCipher engine;
  private SecureRandom random;
  private bool forEncryption;

  public OaepEncoding(IAsymmetricBlockCipher cipher)
    : this(cipher, (IDigest) new Sha1Digest(), (byte[]) null)
  {
  }

  public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash)
    : this(cipher, hash, (byte[]) null)
  {
  }

  public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, byte[] encodingParams)
    : this(cipher, hash, hash, encodingParams)
  {
  }

  public OaepEncoding(
    IAsymmetricBlockCipher cipher,
    IDigest hash,
    IDigest mgf1Hash,
    byte[] encodingParams)
  {
    this.engine = cipher;
    this.hash = hash;
    this.mgf1Hash = mgf1Hash;
    this.defHash = new byte[hash.GetDigestSize()];
    if (encodingParams != null)
      hash.BlockUpdate(encodingParams, 0, encodingParams.Length);
    hash.DoFinal(this.defHash, 0);
  }

  public IAsymmetricBlockCipher GetUnderlyingCipher() => this.engine;

  public string AlgorithmName => this.engine.AlgorithmName + "/OAEPPadding";

  public void Init(bool forEncryption, ICipherParameters param)
  {
    this.random = !(param is ParametersWithRandom) ? new SecureRandom() : ((ParametersWithRandom) param).Random;
    this.engine.Init(forEncryption, param);
    this.forEncryption = forEncryption;
  }

  public int GetInputBlockSize()
  {
    int inputBlockSize = this.engine.GetInputBlockSize();
    return this.forEncryption ? inputBlockSize - 1 - 2 * this.defHash.Length : inputBlockSize;
  }

  public int GetOutputBlockSize()
  {
    int outputBlockSize = this.engine.GetOutputBlockSize();
    return this.forEncryption ? outputBlockSize : outputBlockSize - 1 - 2 * this.defHash.Length;
  }

  public byte[] ProcessBlock(byte[] inBytes, int inOff, int inLen)
  {
    return this.forEncryption ? this.EncodeBlock(inBytes, inOff, inLen) : this.DecodeBlock(inBytes, inOff, inLen);
  }

  private byte[] EncodeBlock(byte[] inBytes, int inOff, int inLen)
  {
    byte[] numArray1 = new byte[this.GetInputBlockSize() + 1 + 2 * this.defHash.Length];
    Array.Copy((Array) inBytes, inOff, (Array) numArray1, numArray1.Length - inLen, inLen);
    numArray1[numArray1.Length - inLen - 1] = (byte) 1;
    Array.Copy((Array) this.defHash, 0, (Array) numArray1, this.defHash.Length, this.defHash.Length);
    byte[] nextBytes = SecureRandom.GetNextBytes(this.random, this.defHash.Length);
    byte[] numArray2 = this.maskGeneratorFunction1(nextBytes, 0, nextBytes.Length, numArray1.Length - this.defHash.Length);
    for (int length = this.defHash.Length; length != numArray1.Length; ++length)
      numArray1[length] ^= numArray2[length - this.defHash.Length];
    Array.Copy((Array) nextBytes, 0, (Array) numArray1, 0, this.defHash.Length);
    byte[] numArray3 = this.maskGeneratorFunction1(numArray1, this.defHash.Length, numArray1.Length - this.defHash.Length, this.defHash.Length);
    for (int index = 0; index != this.defHash.Length; ++index)
      numArray1[index] ^= numArray3[index];
    return this.engine.ProcessBlock(numArray1, 0, numArray1.Length);
  }

  private byte[] DecodeBlock(byte[] inBytes, int inOff, int inLen)
  {
    byte[] sourceArray = this.engine.ProcessBlock(inBytes, inOff, inLen);
    byte[] numArray1;
    if (sourceArray.Length < this.engine.GetOutputBlockSize())
    {
      numArray1 = new byte[this.engine.GetOutputBlockSize()];
      Array.Copy((Array) sourceArray, 0, (Array) numArray1, numArray1.Length - sourceArray.Length, sourceArray.Length);
    }
    else
      numArray1 = sourceArray;
    if (numArray1.Length < 2 * this.defHash.Length + 1)
      throw new InvalidCipherTextException("data too short");
    byte[] numArray2 = this.maskGeneratorFunction1(numArray1, this.defHash.Length, numArray1.Length - this.defHash.Length, this.defHash.Length);
    for (int index = 0; index != this.defHash.Length; ++index)
      numArray1[index] ^= numArray2[index];
    byte[] numArray3 = this.maskGeneratorFunction1(numArray1, 0, this.defHash.Length, numArray1.Length - this.defHash.Length);
    for (int length = this.defHash.Length; length != numArray1.Length; ++length)
      numArray1[length] ^= numArray3[length - this.defHash.Length];
    int num = 0;
    for (int index = 0; index < this.defHash.Length; ++index)
      num |= (int) (byte) ((uint) this.defHash[index] ^ (uint) numArray1[this.defHash.Length + index]);
    if (num != 0)
      throw new InvalidCipherTextException("data hash wrong");
    int index1 = 2 * this.defHash.Length;
    while (index1 != numArray1.Length && numArray1[index1] == (byte) 0)
      ++index1;
    if (index1 > numArray1.Length - 1 || numArray1[index1] != (byte) 1)
      throw new InvalidCipherTextException("data start wrong " + index1.ToString());
    int sourceIndex = index1 + 1;
    byte[] destinationArray = new byte[numArray1.Length - sourceIndex];
    Array.Copy((Array) numArray1, sourceIndex, (Array) destinationArray, 0, destinationArray.Length);
    return destinationArray;
  }

  private void ItoOSP(int i, byte[] sp)
  {
    sp[0] = (byte) (i >>> 24);
    sp[1] = (byte) (i >>> 16 /*0x10*/);
    sp[2] = (byte) (i >>> 8);
    sp[3] = (byte) i;
  }

  private byte[] maskGeneratorFunction1(byte[] Z, int zOff, int zLen, int length)
  {
    byte[] destinationArray = new byte[length];
    byte[] numArray1 = new byte[this.mgf1Hash.GetDigestSize()];
    byte[] numArray2 = new byte[4];
    int i = 0;
    this.hash.Reset();
    do
    {
      this.ItoOSP(i, numArray2);
      this.mgf1Hash.BlockUpdate(Z, zOff, zLen);
      this.mgf1Hash.BlockUpdate(numArray2, 0, numArray2.Length);
      this.mgf1Hash.DoFinal(numArray1, 0);
      Array.Copy((Array) numArray1, 0, (Array) destinationArray, i * numArray1.Length, numArray1.Length);
    }
    while (++i < length / numArray1.Length);
    if (i * numArray1.Length < length)
    {
      this.ItoOSP(i, numArray2);
      this.mgf1Hash.BlockUpdate(Z, zOff, zLen);
      this.mgf1Hash.BlockUpdate(numArray2, 0, numArray2.Length);
      this.mgf1Hash.DoFinal(numArray1, 0);
      Array.Copy((Array) numArray1, 0, (Array) destinationArray, i * numArray1.Length, destinationArray.Length - i * numArray1.Length);
    }
    return destinationArray;
  }
}
