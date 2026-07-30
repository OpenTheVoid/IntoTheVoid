// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.SupplementalDataEntry
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class SupplementalDataEntry
{
  protected readonly int mDataType;
  protected readonly byte[] mData;

  public SupplementalDataEntry(int dataType, byte[] data)
  {
    this.mDataType = dataType;
    this.mData = data;
  }

  public virtual int DataType => this.mDataType;

  public virtual byte[] Data => this.mData;
}
