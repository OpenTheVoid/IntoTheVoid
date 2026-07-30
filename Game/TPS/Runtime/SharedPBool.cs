// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class SharedPBool : SharedParams<bool>
{
  public static SharedPBool Acquire() => ReferencePool.Acquire<SharedPBool>();

  public static SharedPBool EditorAcquire(bool result = false)
  {
    SharedPBool sharedPbool = new SharedPBool();
    sharedPbool.SetValue(result);
    return sharedPbool;
  }

  public static SharedPBool Acquire(bool value)
  {
    SharedPBool sharedPbool = ReferencePool.Acquire<SharedPBool>();
    sharedPbool.SetValue(value);
    return sharedPbool;
  }

  public SharedPBool Copy() => this.CopyToParam<SharedPBool>(ReferencePool.Acquire<SharedPBool>());

  public override SharedParams<bool> CopySelf()
  {
    return (SharedParams<bool>) this.CopyToParam<SharedPBool>(ReferencePool.Acquire<SharedPBool>());
  }
}
