// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultSettingSerializer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class DefaultSettingSerializer : GameFrameworkSerializer<DefaultSetting>
{
  private static readonly byte[] Header = new byte[3]
  {
    (byte) 71,
    (byte) 70,
    (byte) 83
  };

  protected override byte[] GetHeader() => DefaultSettingSerializer.Header;
}
