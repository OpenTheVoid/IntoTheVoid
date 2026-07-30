// Decompiled with JetBrains decompiler
// Type: XLua.SignatureLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Security.Cryptography;

#nullable disable
namespace XLua;

public class SignatureLoader
{
  private LuaEnv.CustomLoader userLoader;
  private RSACryptoServiceProvider rsa;
  private SHA1 sha;

  public SignatureLoader(string publicKey, LuaEnv.CustomLoader loader)
  {
    this.rsa = new RSACryptoServiceProvider();
    this.rsa.ImportCspBlob(Convert.FromBase64String(publicKey));
    this.sha = (SHA1) new SHA1CryptoServiceProvider();
    this.userLoader = loader;
  }

  private byte[] load_and_verify(ref string filepath)
  {
    byte[] sourceArray = this.userLoader(ref filepath);
    if (sourceArray == null)
      return (byte[]) null;
    if (sourceArray.Length < 128 /*0x80*/)
      throw new InvalidProgramException(filepath + " length less than 128!");
    byte[] numArray1 = new byte[128 /*0x80*/];
    byte[] numArray2 = new byte[sourceArray.Length - 128 /*0x80*/];
    Array.Copy((Array) sourceArray, (Array) numArray1, 128 /*0x80*/);
    Array.Copy((Array) sourceArray, 128 /*0x80*/, (Array) numArray2, 0, numArray2.Length);
    if (!this.rsa.VerifyData(numArray2, (object) this.sha, numArray1))
      throw new InvalidProgramException(filepath + " has invalid signature!");
    return numArray2;
  }

  public static implicit operator LuaEnv.CustomLoader(SignatureLoader signatureLoader)
  {
    return new LuaEnv.CustomLoader(signatureLoader.load_and_verify);
  }
}
