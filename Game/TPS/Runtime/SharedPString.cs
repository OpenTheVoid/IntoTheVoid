// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class SharedPString : SharedParams<string>
{
  public static SharedPString Acquire() => ReferencePool.Acquire<SharedPString>();

  public static SharedPString Acquire(string value)
  {
    SharedPString sharedPstring = ReferencePool.Acquire<SharedPString>();
    sharedPstring.SetValue(value);
    return sharedPstring;
  }

  public SharedPString Copy()
  {
    return this.CopyToParam<SharedPString>(ReferencePool.Acquire<SharedPString>());
  }

  public override SharedParams<string> CopySelf()
  {
    return (SharedParams<string>) this.CopyToParam<SharedPString>(ReferencePool.Acquire<SharedPString>());
  }
}
