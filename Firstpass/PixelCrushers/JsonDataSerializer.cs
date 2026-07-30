// Decompiled with JetBrains decompiler
// Type: PixelCrushers.JsonDataSerializer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class JsonDataSerializer : DataSerializer
{
  [Tooltip("Use larger but more human-readable format.")]
  [SerializeField]
  private bool m_prettyPrint;

  public bool prettyPrint
  {
    get => this.m_prettyPrint;
    set => this.m_prettyPrint = value;
  }

  public override string Serialize(object data) => JsonUtility.ToJson(data, this.m_prettyPrint);

  public override T Deserialize<T>(string s, T data = default)
  {
    if (object.Equals((object) data, (object) default (T)))
      return JsonUtility.FromJson<T>(s);
    JsonUtility.FromJsonOverwrite(s, (object) data);
    return data;
  }
}
