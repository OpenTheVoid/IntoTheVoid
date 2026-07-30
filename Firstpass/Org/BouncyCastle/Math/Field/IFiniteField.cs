// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.Field.IFiniteField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.Field;

public interface IFiniteField
{
  BigInteger Characteristic { get; }

  int Dimension { get; }
}
