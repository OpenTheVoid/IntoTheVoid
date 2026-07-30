// Decompiled with JetBrains decompiler
// Type: ByteTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

#nullable disable
public class ByteTool
{
  public static byte[] Object2Bytes(object obj)
  {
    using (MemoryStream serializationStream = new MemoryStream())
    {
      new BinaryFormatter().Serialize((Stream) serializationStream, obj);
      return serializationStream.GetBuffer();
    }
  }
}
