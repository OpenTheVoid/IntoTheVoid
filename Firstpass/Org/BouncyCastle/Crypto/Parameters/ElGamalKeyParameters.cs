// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ElGamalKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalKeyParameters : AsymmetricKeyParameter
{
  private readonly ElGamalParameters parameters;

  protected ElGamalKeyParameters(bool isPrivate, ElGamalParameters parameters)
    : base(isPrivate)
  {
    this.parameters = parameters;
  }

  public ElGamalParameters Parameters => this.parameters;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is ElGamalKeyParameters other && this.Equals(other);
  }

  protected bool Equals(ElGamalKeyParameters other)
  {
    return object.Equals((object) this.parameters, (object) other.parameters) && this.Equals((AsymmetricKeyParameter) other);
  }

  public override int GetHashCode()
  {
    int hashCode = base.GetHashCode();
    if (this.parameters != null)
      hashCode ^= this.parameters.GetHashCode();
    return hashCode;
  }
}
