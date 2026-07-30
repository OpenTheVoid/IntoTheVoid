// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1Exception
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

[Serializable]
public class Asn1Exception : IOException
{
  public Asn1Exception()
  {
  }

  public Asn1Exception(string message)
    : base(message)
  {
  }

  public Asn1Exception(string message, Exception exception)
    : base(message, exception)
  {
  }
}
