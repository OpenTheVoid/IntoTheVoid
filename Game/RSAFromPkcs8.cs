// Decompiled with JetBrains decompiler
// Type: RSAFromPkcs8
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

#nullable disable
public sealed class RSAFromPkcs8
{
  public const string APP_PUB = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQDVQMjTveycl81lTG0+ucuMpToXKDkjMGBuaLEKAxda6t6fIROr08lK8qLrSTJtL141YyBbCKeZoZSUQShPdJD/wpljHNmQ/LGuAXj+hfj8bwBYFZFu9+YLDb07szI77CdBiR3LZFNMEN9C2u2xrQjt5D7AAesKjgB3OSJKp6uKfwIDAQAB";
  private const int MAX_DECRYPT_BLOCK = 128 /*0x80*/;

  public static string encryptData(string data, string publicKey, Encoding encoding)
  {
    return RSAFromPkcs8.encrypt(Encoding.ASCII.GetBytes(data), publicKey, encoding);
  }

  public static string decryptData(string encrypted, string privateKey, Encoding encoding)
  {
    byte[] numArray = Convert.FromBase64String(encrypted);
    string str = "";
    for (int index1 = 0; index1 < numArray.Length / 128 /*0x80*/; ++index1)
    {
      byte[] byteEncrypted = new byte[128 /*0x80*/];
      for (int index2 = 0; index2 < 128 /*0x80*/; ++index2)
        byteEncrypted[index2] = numArray[index2 + 128 /*0x80*/ * index1];
      str += RSAFromPkcs8.decrypt(byteEncrypted, privateKey, encoding);
    }
    return str;
  }

  public static string sign(string data, string privateKey, Encoding encoding)
  {
    byte[] bytes = encoding.GetBytes(data);
    RSACryptoServiceProvider cryptoServiceProvider = RSAFromPkcs8.DecodePemPrivateKey(privateKey);
    SHA1 shA1 = (SHA1) new SHA1CryptoServiceProvider();
    byte[] buffer = bytes;
    SHA1 halg = shA1;
    return Convert.ToBase64String(cryptoServiceProvider.SignData(buffer, (object) halg));
  }

  public static bool verify(string data, string signed, string publicKey, Encoding encoding)
  {
    byte[] bytes = encoding.GetBytes(data);
    byte[] numArray = Convert.FromBase64String(signed);
    RSACryptoServiceProvider cryptoServiceProvider = RSAFromPkcs8.DecodePemPublicKey(publicKey);
    SHA1 shA1 = (SHA1) new SHA1CryptoServiceProvider();
    byte[] buffer = bytes;
    SHA1 halg = shA1;
    byte[] signature = numArray;
    return cryptoServiceProvider.VerifyData(buffer, (object) halg, signature);
  }

  private static string encrypt(byte[] byteData, string publicKey, Encoding encoding)
  {
    RSACryptoServiceProvider cryptoServiceProvider1 = RSAFromPkcs8.DecodePemPublicKey(publicKey);
    SHA1CryptoServiceProvider cryptoServiceProvider2 = new SHA1CryptoServiceProvider();
    byte[] rgb = byteData;
    return Convert.ToBase64String(cryptoServiceProvider1.Encrypt(rgb, false));
  }

  private static string decrypt(byte[] byteEncrypted, string privateKey, Encoding encoding)
  {
    RSACryptoServiceProvider cryptoServiceProvider1 = RSAFromPkcs8.DecodePemPrivateKey(privateKey);
    SHA1CryptoServiceProvider cryptoServiceProvider2 = new SHA1CryptoServiceProvider();
    byte[] rgb = byteEncrypted;
    byte[] bytes = cryptoServiceProvider1.Decrypt(rgb, false);
    char[] chars = new char[encoding.GetCharCount(bytes, 0, bytes.Length)];
    encoding.GetChars(bytes, 0, bytes.Length, chars, 0);
    return new string(chars);
  }

  private static RSACryptoServiceProvider DecodePemPublicKey(string publicKey)
  {
    byte[] publicKey1 = Convert.FromBase64String(publicKey);
    return publicKey1 != null ? RSAFromPkcs8.DecodeRSAPublicKey(publicKey1) : (RSACryptoServiceProvider) null;
  }

  private static RSACryptoServiceProvider DecodePemPrivateKey(string privateKey)
  {
    byte[] pkcs8 = Convert.FromBase64String(privateKey);
    return pkcs8 != null ? RSAFromPkcs8.DecodePrivateKeyInfo(pkcs8) : (RSACryptoServiceProvider) null;
  }

  private static RSACryptoServiceProvider DecodeRSAPublicKey(byte[] publicKey)
  {
    byte[] b = new byte[15]
    {
      (byte) 48 /*0x30*/,
      (byte) 13,
      (byte) 6,
      (byte) 9,
      (byte) 42,
      (byte) 134,
      (byte) 72,
      (byte) 134,
      (byte) 247,
      (byte) 13,
      (byte) 1,
      (byte) 1,
      (byte) 1,
      (byte) 5,
      (byte) 0
    };
    byte[] numArray1 = new byte[15];
    BinaryReader binaryReader = new BinaryReader((Stream) new MemoryStream(publicKey));
    try
    {
      switch (binaryReader.ReadUInt16())
      {
        case 33072:
          int num1 = (int) binaryReader.ReadByte();
          break;
        case 33328:
          int num2 = (int) binaryReader.ReadInt16();
          break;
        default:
          return (RSACryptoServiceProvider) null;
      }
      if (!RSAFromPkcs8.CompareBytearrays(binaryReader.ReadBytes(15), b))
        return (RSACryptoServiceProvider) null;
      switch (binaryReader.ReadUInt16())
      {
        case 33027:
          int num3 = (int) binaryReader.ReadByte();
          break;
        case 33283:
          int num4 = (int) binaryReader.ReadInt16();
          break;
        default:
          return (RSACryptoServiceProvider) null;
      }
      if (binaryReader.ReadByte() != (byte) 0)
        return (RSACryptoServiceProvider) null;
      switch (binaryReader.ReadUInt16())
      {
        case 33072:
          int num5 = (int) binaryReader.ReadByte();
          break;
        case 33328:
          int num6 = (int) binaryReader.ReadInt16();
          break;
        default:
          return (RSACryptoServiceProvider) null;
      }
      ushort num7 = binaryReader.ReadUInt16();
      byte num8 = 0;
      byte num9;
      switch (num7)
      {
        case 33026:
          num9 = binaryReader.ReadByte();
          break;
        case 33282:
          num8 = binaryReader.ReadByte();
          num9 = binaryReader.ReadByte();
          break;
        default:
          return (RSACryptoServiceProvider) null;
      }
      int int32 = BitConverter.ToInt32(new byte[4]
      {
        num9,
        num8,
        (byte) 0,
        (byte) 0
      }, 0);
      byte num10 = binaryReader.ReadByte();
      binaryReader.BaseStream.Seek(-1L, SeekOrigin.Current);
      if (num10 == (byte) 0)
      {
        int num11 = (int) binaryReader.ReadByte();
        --int32;
      }
      byte[] numArray2 = binaryReader.ReadBytes(int32);
      if (binaryReader.ReadByte() != (byte) 2)
        return (RSACryptoServiceProvider) null;
      int count = (int) binaryReader.ReadByte();
      byte[] numArray3 = binaryReader.ReadBytes(count);
      RSACryptoServiceProvider cryptoServiceProvider = new RSACryptoServiceProvider();
      cryptoServiceProvider.ImportParameters(new RSAParameters()
      {
        Modulus = numArray2,
        Exponent = numArray3
      });
      return cryptoServiceProvider;
    }
    catch (Exception ex)
    {
      return (RSACryptoServiceProvider) null;
    }
    finally
    {
      binaryReader.Close();
    }
  }

  private static RSACryptoServiceProvider DecodePrivateKeyInfo(byte[] pkcs8)
  {
    byte[] b = new byte[15]
    {
      (byte) 48 /*0x30*/,
      (byte) 13,
      (byte) 6,
      (byte) 9,
      (byte) 42,
      (byte) 134,
      (byte) 72,
      (byte) 134,
      (byte) 247,
      (byte) 13,
      (byte) 1,
      (byte) 1,
      (byte) 1,
      (byte) 5,
      (byte) 0
    };
    byte[] numArray = new byte[15];
    MemoryStream input = new MemoryStream(pkcs8);
    int length = (int) input.Length;
    BinaryReader binaryReader = new BinaryReader((Stream) input);
    try
    {
      switch (binaryReader.ReadUInt16())
      {
        case 33072:
          int num1 = (int) binaryReader.ReadByte();
          break;
        case 33328:
          int num2 = (int) binaryReader.ReadInt16();
          break;
        default:
          return (RSACryptoServiceProvider) null;
      }
      if (binaryReader.ReadByte() != (byte) 2 || binaryReader.ReadUInt16() != (ushort) 1 || !RSAFromPkcs8.CompareBytearrays(binaryReader.ReadBytes(15), b) || binaryReader.ReadByte() != (byte) 4)
        return (RSACryptoServiceProvider) null;
      switch (binaryReader.ReadByte())
      {
        case 129:
          int num3 = (int) binaryReader.ReadByte();
          break;
        case 130:
          int num4 = (int) binaryReader.ReadUInt16();
          break;
      }
      return RSAFromPkcs8.DecodeRSAPrivateKey(binaryReader.ReadBytes((int) ((long) length - input.Position)));
    }
    catch (Exception ex)
    {
      return (RSACryptoServiceProvider) null;
    }
    finally
    {
      binaryReader.Close();
    }
  }

  private static RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
  {
    BinaryReader binr = new BinaryReader((Stream) new MemoryStream(privkey));
    try
    {
      switch (binr.ReadUInt16())
      {
        case 33072:
          int num1 = (int) binr.ReadByte();
          break;
        case 33328:
          int num2 = (int) binr.ReadInt16();
          break;
        default:
          return (RSACryptoServiceProvider) null;
      }
      if (binr.ReadUInt16() != (ushort) 258 || binr.ReadByte() != (byte) 0)
        return (RSACryptoServiceProvider) null;
      int integerSize1 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray1 = binr.ReadBytes(integerSize1);
      int integerSize2 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray2 = binr.ReadBytes(integerSize2);
      int integerSize3 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray3 = binr.ReadBytes(integerSize3);
      int integerSize4 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray4 = binr.ReadBytes(integerSize4);
      int integerSize5 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray5 = binr.ReadBytes(integerSize5);
      int integerSize6 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray6 = binr.ReadBytes(integerSize6);
      int integerSize7 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray7 = binr.ReadBytes(integerSize7);
      int integerSize8 = RSAFromPkcs8.GetIntegerSize(binr);
      byte[] numArray8 = binr.ReadBytes(integerSize8);
      RSACryptoServiceProvider cryptoServiceProvider = new RSACryptoServiceProvider();
      cryptoServiceProvider.ImportParameters(new RSAParameters()
      {
        Modulus = numArray1,
        Exponent = numArray2,
        D = numArray3,
        P = numArray4,
        Q = numArray5,
        DP = numArray6,
        DQ = numArray7,
        InverseQ = numArray8
      });
      return cryptoServiceProvider;
    }
    catch (Exception ex)
    {
      return (RSACryptoServiceProvider) null;
    }
    finally
    {
      binr.Close();
    }
  }

  private static bool CompareBytearrays(byte[] a, byte[] b)
  {
    if (a.Length != b.Length)
      return false;
    int index = 0;
    foreach (int num in a)
    {
      if (num != (int) b[index])
        return false;
      ++index;
    }
    return true;
  }

  private static int GetIntegerSize(BinaryReader binr)
  {
    if (binr.ReadByte() != (byte) 2)
      return 0;
    byte num1 = binr.ReadByte();
    int integerSize;
    switch (num1)
    {
      case 129:
        integerSize = (int) binr.ReadByte();
        break;
      case 130:
        byte num2 = binr.ReadByte();
        integerSize = BitConverter.ToInt32(new byte[4]
        {
          binr.ReadByte(),
          num2,
          (byte) 0,
          (byte) 0
        }, 0);
        break;
      default:
        integerSize = (int) num1;
        break;
    }
    while (binr.ReadByte() == (byte) 0)
      --integerSize;
    binr.BaseStream.Seek(-1L, SeekOrigin.Current);
    return integerSize;
  }

  public static string deconstructPemFormat(string pemFormatKey)
  {
    string str1 = "-----";
    string[] separator = new string[2]{ "\r", "\n" };
    string[] strArray = pemFormatKey.Split(separator, StringSplitOptions.RemoveEmptyEntries);
    StringBuilder stringBuilder = new StringBuilder();
    foreach (string str2 in strArray)
    {
      if (!str2.StartsWith(str1))
        stringBuilder.Append(str2);
    }
    return stringBuilder.ToString();
  }
}
