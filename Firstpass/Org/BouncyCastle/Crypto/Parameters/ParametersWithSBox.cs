// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ParametersWithSBox
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithSBox : ICipherParameters
{
  private ICipherParameters parameters;
  private byte[] sBox;

  public ParametersWithSBox(ICipherParameters parameters, byte[] sBox)
  {
    this.parameters = parameters;
    this.sBox = sBox;
  }

  public byte[] GetSBox() => this.sBox;

  public ICipherParameters Parameters => this.parameters;
}
