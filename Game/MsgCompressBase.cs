// Decompiled with JetBrains decompiler
// Type: MsgCompressBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;

#nullable disable
public abstract class MsgCompressBase
{
  private static int compressLimit = 5120;

  public abstract string GetCompressType();

  public string CompressString(string msg)
  {
    byte[] bytes = Encoding.GetEncoding("UTF-8").GetBytes(msg);
    string str;
    if (bytes.Length >= MsgCompressBase.compressLimit)
    {
      string base64String = Convert.ToBase64String(this.CompressBytes(bytes));
      str = (this.GetCompressType().Length > 9 ? this.GetCompressType().Length.ToString() : "0" + this.GetCompressType().Length.ToString()) + this.GetCompressType() + base64String;
    }
    else
      str = msg;
    return str;
  }

  public abstract byte[] CompressBytes(byte[] data);

  public string DecompressString(string cMsg)
  {
    string s;
    try
    {
      int num = int.Parse(cMsg.Substring(0, 2));
      s = cMsg.Substring(2 + num);
    }
    catch (Exception ex)
    {
      return cMsg;
    }
    byte[] bytes = this.DecompressBytes(Convert.FromBase64String(s));
    return Encoding.GetEncoding("UTF-8").GetString(bytes);
  }

  public abstract byte[] DecompressBytes(byte[] data);
}
