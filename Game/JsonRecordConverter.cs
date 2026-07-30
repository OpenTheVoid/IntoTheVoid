// Decompiled with JetBrains decompiler
// Type: JsonRecordConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class JsonRecordConverter : IRecordConverter
{
  public string GetFileExtend() => ".json";

  public string GetSaveDirectoryName() => "Record";

  public string Object2String(object obj) => JsonUtils.ToJson(obj);

  public T String2Object<T>(string content)
  {
    T res = default (T);
    JsonUtils.TryFromJson<T>(out res, content);
    return res;
  }
}
