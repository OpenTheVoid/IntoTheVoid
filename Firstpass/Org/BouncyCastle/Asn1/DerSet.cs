// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerSet
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerSet : Asn1Set
{
  public static readonly DerSet Empty = new DerSet();

  public static DerSet FromVector(Asn1EncodableVector v)
  {
    return v.Count >= 1 ? new DerSet(v) : DerSet.Empty;
  }

  internal static DerSet FromVector(Asn1EncodableVector v, bool needsSorting)
  {
    return v.Count >= 1 ? new DerSet(v, needsSorting) : DerSet.Empty;
  }

  public DerSet()
    : base(0)
  {
  }

  public DerSet(Asn1Encodable obj)
    : base(1)
  {
    this.AddObject(obj);
  }

  public DerSet(params Asn1Encodable[] v)
    : base(v.Length)
  {
    foreach (Asn1Encodable asn1Encodable in v)
      this.AddObject(asn1Encodable);
    this.Sort();
  }

  public DerSet(Asn1EncodableVector v)
    : this(v, true)
  {
  }

  internal DerSet(Asn1EncodableVector v, bool needsSorting)
    : base(v.Count)
  {
    foreach (Asn1Encodable asn1Encodable in v)
      this.AddObject(asn1Encodable);
    if (!needsSorting)
      return;
    this.Sort();
  }

  internal override void Encode(DerOutputStream derOut)
  {
    MemoryStream os = new MemoryStream();
    DerOutputStream s = new DerOutputStream((Stream) os);
    foreach (Asn1Encodable asn1Encodable in (Asn1Set) this)
      s.WriteObject(asn1Encodable);
    Platform.Dispose((Stream) s);
    byte[] array = os.ToArray();
    derOut.WriteEncoded(49, array);
  }
}
