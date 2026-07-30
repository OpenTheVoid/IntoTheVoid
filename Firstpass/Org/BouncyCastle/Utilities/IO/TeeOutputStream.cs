// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.TeeOutputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

public class TeeOutputStream : BaseOutputStream
{
  private readonly Stream output;
  private readonly Stream tee;

  public TeeOutputStream(Stream output, Stream tee)
  {
    this.output = output;
    this.tee = tee;
  }

  public override void Close()
  {
    Platform.Dispose(this.output);
    Platform.Dispose(this.tee);
    base.Close();
  }

  public override void Write(byte[] buffer, int offset, int count)
  {
    this.output.Write(buffer, offset, count);
    this.tee.Write(buffer, offset, count);
  }

  public override void WriteByte(byte b)
  {
    this.output.WriteByte(b);
    this.tee.WriteByte(b);
  }
}
