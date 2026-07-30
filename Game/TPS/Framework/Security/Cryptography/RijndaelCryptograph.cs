// Decompiled with JetBrains decompiler
// Type: TPS.Framework.Security.Cryptography.RijndaelCryptograph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

#nullable disable
namespace TPS.Framework.Security.Cryptography;

public class RijndaelCryptograph : IStreamDecryptor, IDecryptor, IStreamEncryptor, IEncryptor
{
  private const int IV_SIZE = 16 /*0x10*/;
  private static readonly byte[] DEFAULT_IV = new byte[16 /*0x10*/]
  {
    (byte) 45,
    (byte) 23,
    (byte) 12,
    (byte) 33,
    (byte) 44,
    (byte) 98,
    (byte) 67,
    (byte) 69,
    (byte) 22,
    (byte) 56,
    (byte) 22,
    (byte) 98,
    (byte) 99,
    (byte) 68,
    (byte) 75,
    (byte) 74
  };
  private static readonly byte[] DEFAULT_KEY = new byte[32 /*0x20*/]
  {
    (byte) 67,
    (byte) 69,
    (byte) 44,
    (byte) 98,
    (byte) 22,
    (byte) 12,
    (byte) 33,
    (byte) 12,
    (byte) 33,
    (byte) 44,
    (byte) 98,
    (byte) 67,
    (byte) 99,
    (byte) 68,
    (byte) 75,
    (byte) 74,
    (byte) 69,
    (byte) 22,
    (byte) 56,
    (byte) 22,
    (byte) 98,
    (byte) 98,
    (byte) 99,
    (byte) 68,
    (byte) 75,
    (byte) 74,
    (byte) 45,
    (byte) 23,
    (byte) 22,
    (byte) 56,
    (byte) 45,
    (byte) 23
  };
  private static readonly char[] arr = new char[60]
  {
    'a',
    'b',
    'd',
    'c',
    'e',
    'f',
    'g',
    'h',
    'i',
    'j',
    'k',
    'l',
    'm',
    'n',
    'p',
    'r',
    'q',
    's',
    't',
    'u',
    'v',
    'w',
    'z',
    'y',
    'x',
    '0',
    '1',
    '2',
    '3',
    '4',
    '5',
    '6',
    '7',
    '8',
    '9',
    'A',
    'B',
    'C',
    'D',
    'E',
    'F',
    'G',
    'H',
    'I',
    'J',
    'K',
    'L',
    'M',
    'N',
    'Q',
    'P',
    'R',
    'T',
    'S',
    'V',
    'U',
    'W',
    'X',
    'Y',
    'Z'
  };
  private string algorithmName;
  private RijndaelManaged rijndael;
  private byte[] key;
  private byte[] iv;

  public static string GenerateIV()
  {
    StringBuilder stringBuilder = new StringBuilder();
    Random random = new Random(DateTime.Now.Millisecond);
    for (int index = 0; index < 16 /*0x10*/; ++index)
      stringBuilder.Append(RijndaelCryptograph.arr[random.Next(0, RijndaelCryptograph.arr.Length)]);
    return stringBuilder.ToString();
  }

  public static string GenerateKey(int size)
  {
    if (size != 16 /*0x10*/ && size != 24 && size != 32 /*0x20*/)
      throw new ArgumentNullException("The 'size' must be 16 24 or 32.");
    StringBuilder stringBuilder = new StringBuilder();
    Random random = new Random(DateTime.Now.Millisecond);
    for (int index = 0; index < size; ++index)
      stringBuilder.Append(RijndaelCryptograph.arr[random.Next(0, RijndaelCryptograph.arr.Length)]);
    return stringBuilder.ToString();
  }

  public RijndaelCryptograph()
    : this(256 /*0x0100*/, RijndaelCryptograph.DEFAULT_KEY, RijndaelCryptograph.DEFAULT_IV)
  {
  }

  public RijndaelCryptograph(byte[] key, byte[] iv)
    : this(256 /*0x0100*/, key, iv)
  {
  }

  public RijndaelCryptograph(int keySize, byte[] key, byte[] iv)
  {
    this.CheckKeySize(keySize);
    this.CheckIV(iv);
    this.CheckKey(keySize, key);
    if (key != RijndaelCryptograph.DEFAULT_KEY)
    {
      byte[] defaultIv = RijndaelCryptograph.DEFAULT_IV;
    }
    this.key = key;
    this.iv = iv;
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Mode = CipherMode.CBC;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    rijndaelManaged.KeySize = keySize;
    rijndaelManaged.BlockSize = 128 /*0x80*/;
    rijndaelManaged.FeedbackSize = 128 /*0x80*/;
    this.rijndael = rijndaelManaged;
    this.algorithmName = $"AES{this.rijndael.KeySize}_{this.rijndael.Mode}_{this.rijndael.Padding}";
  }

  public RijndaelCryptograph(RijndaelManaged rijndael, byte[] key, byte[] iv)
  {
    int keySize = rijndael != null ? rijndael.KeySize : 256 /*0x0100*/;
    this.CheckIV(iv);
    this.CheckKey(keySize, key);
    if (key != RijndaelCryptograph.DEFAULT_KEY)
    {
      byte[] defaultIv = RijndaelCryptograph.DEFAULT_IV;
    }
    this.key = key;
    this.iv = iv;
    this.rijndael = rijndael;
    if (this.rijndael == null)
    {
      RijndaelManaged rijndaelManaged = new RijndaelManaged();
      rijndaelManaged.Mode = CipherMode.CBC;
      rijndaelManaged.Padding = PaddingMode.PKCS7;
      rijndaelManaged.KeySize = keySize;
      rijndaelManaged.BlockSize = 128 /*0x80*/;
      rijndaelManaged.FeedbackSize = 128 /*0x80*/;
      this.rijndael = rijndaelManaged;
    }
    this.algorithmName = $"AES{rijndael.KeySize}_{rijndael.Mode}_{rijndael.Padding}";
  }

  protected virtual void CheckKeySize(int keySize)
  {
    if (keySize != 128 /*0x80*/ && keySize != 192 /*0xC0*/ && keySize != 256 /*0x0100*/)
      throw new ArgumentException("The key size must be 128, 192, or 256.");
  }

  protected virtual void CheckKey(int keySize, byte[] bytes)
  {
    if (bytes == null || bytes.Length * 8 != keySize)
      throw new ArgumentException($"The 'Key' must be {keySize / 8} byte!");
  }

  protected virtual void CheckIV(byte[] bytes)
  {
    if (bytes == null || bytes.Length != 16 /*0x10*/)
      throw new ArgumentException("The 'IV' must be 16 byte!");
  }

  public virtual string AlgorithmName => this.algorithmName;

  public virtual byte[] Decrypt(byte[] buffer)
  {
    using (ICryptoTransform decryptor = this.rijndael.CreateDecryptor(this.key, this.iv))
      return decryptor.TransformFinalBlock(buffer, 0, buffer.Length);
  }

  public virtual Stream Decrypt(Stream input)
  {
    return (Stream) new CryptoStream(input, this.rijndael.CreateDecryptor(this.key, this.iv), CryptoStreamMode.Read);
  }

  public virtual byte[] Encrypt(byte[] buffer)
  {
    using (ICryptoTransform encryptor = this.rijndael.CreateEncryptor(this.key, this.iv))
      return encryptor.TransformFinalBlock(buffer, 0, buffer.Length);
  }

  public virtual Stream Encrypt(Stream input)
  {
    return (Stream) new CryptoStream(input, this.rijndael.CreateEncryptor(this.key, this.iv), CryptoStreamMode.Read);
  }
}
