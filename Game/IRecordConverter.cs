// Decompiled with JetBrains decompiler
// Type: IRecordConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public interface IRecordConverter
{
  string GetFileExtend();

  string GetSaveDirectoryName();

  T String2Object<T>(string content);

  string Object2String(object obj);
}
