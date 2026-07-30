// Decompiled with JetBrains decompiler
// Type: TPS.Framework.Security.Cryptography.LuaSecurityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;

#nullable disable
namespace TPS.Framework.Security.Cryptography;

public class LuaSecurityData
{
  public bool enableSecurity;
  public int keySize;
  public string key;
  public string iv;

  private bool CanSecurity()
  {
    return this.enableSecurity && this.keySize > 0 && !string.IsNullOrEmpty(this.key) && !string.IsNullOrEmpty(this.iv);
  }

  public RijndaelCryptograph GetRijCryptograph()
  {
    try
    {
      if (this.CanSecurity())
        return new RijndaelCryptograph(this.keySize, Encoding.ASCII.GetBytes(this.key), Encoding.ASCII.GetBytes(this.iv));
    }
    catch (Exception ex)
    {
      LogManager.LogError("GetRijCryptograph is wrong =" + ex.ToString());
    }
    return (RijndaelCryptograph) null;
  }

  public LuaSecurityData(bool _enableSecu, int _keySize, string _key, string _iv)
  {
    this.enableSecurity = _enableSecu;
    this.keySize = _keySize;
    this.key = _key;
    this.iv = _iv;
  }
}
