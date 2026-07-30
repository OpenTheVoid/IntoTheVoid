// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ParametersWithSalt
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithSalt : ICipherParameters
{
  private byte[] salt;
  private ICipherParameters parameters;

  public ParametersWithSalt(ICipherParameters parameters, byte[] salt)
    : this(parameters, salt, 0, salt.Length)
  {
  }

  public ParametersWithSalt(ICipherParameters parameters, byte[] salt, int saltOff, int saltLen)
  {
    this.salt = new byte[saltLen];
    this.parameters = parameters;
    Array.Copy((Array) salt, saltOff, (Array) this.salt, 0, saltLen);
  }

  public byte[] GetSalt() => this.salt;

  public ICipherParameters Parameters => this.parameters;
}
