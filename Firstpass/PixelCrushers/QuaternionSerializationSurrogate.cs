// Decompiled with JetBrains decompiler
// Type: PixelCrushers.QuaternionSerializationSurrogate
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Runtime.Serialization;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class QuaternionSerializationSurrogate : ISerializationSurrogate
{
  public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
  {
    Quaternion quaternion = (Quaternion) obj;
    info.AddValue("w", quaternion.w);
    info.AddValue("x", quaternion.x);
    info.AddValue("y", quaternion.y);
    info.AddValue("z", quaternion.z);
  }

  public object SetObjectData(
    object obj,
    SerializationInfo info,
    StreamingContext context,
    ISurrogateSelector selector)
  {
    obj = (object) ((Quaternion) obj with
    {
      w = (float) info.GetValue("w", typeof (float)),
      x = (float) info.GetValue("x", typeof (float)),
      y = (float) info.GetValue("y", typeof (float)),
      z = (float) info.GetValue("z", typeof (float))
    });
    return obj;
  }
}
