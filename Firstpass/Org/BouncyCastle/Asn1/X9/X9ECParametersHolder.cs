// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X9.X9ECParametersHolder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1.X9;

public abstract class X9ECParametersHolder
{
  private X9ECParameters parameters;

  public X9ECParameters Parameters
  {
    get
    {
      lock (this)
      {
        if (this.parameters == null)
          this.parameters = this.CreateParameters();
        return this.parameters;
      }
    }
  }

  protected abstract X9ECParameters CreateParameters();
}
