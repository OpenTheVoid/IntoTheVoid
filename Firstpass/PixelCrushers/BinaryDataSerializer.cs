// Decompiled with JetBrains decompiler
// Type: PixelCrushers.BinaryDataSerializer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class BinaryDataSerializer : DataSerializer
{
  protected virtual void AddSurrogateSelectors(SurrogateSelector surrogateSelector)
  {
    surrogateSelector.AddSurrogate(typeof (Vector3), new StreamingContext(StreamingContextStates.All), (ISerializationSurrogate) new Vector3SerializationSurrogate());
    surrogateSelector.AddSurrogate(typeof (Quaternion), new StreamingContext(StreamingContextStates.All), (ISerializationSurrogate) new QuaternionSerializationSurrogate());
  }

  protected virtual BinaryFormatter CreateBinaryFormatter()
  {
    BinaryFormatter binaryFormatter = new BinaryFormatter();
    SurrogateSelector surrogateSelector = new SurrogateSelector();
    this.AddSurrogateSelectors(surrogateSelector);
    binaryFormatter.SurrogateSelector = (ISurrogateSelector) surrogateSelector;
    return binaryFormatter;
  }

  public override string Serialize(object data)
  {
    if (data == null || !data.GetType().IsSerializable)
      return string.Empty;
    using (MemoryStream serializationStream = new MemoryStream())
    {
      this.CreateBinaryFormatter().Serialize((Stream) serializationStream, data);
      return Convert.ToBase64String(serializationStream.ToArray());
    }
  }

  public override T Deserialize<T>(string s, T data = default)
  {
    if (string.IsNullOrEmpty(s))
      return default (T);
    using (MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(s)))
    {
      data = (T) this.CreateBinaryFormatter().Deserialize((Stream) serializationStream);
      return data;
    }
  }
}
