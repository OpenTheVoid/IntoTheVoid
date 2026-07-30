// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LazyValue`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class LazyValue<T> where T : new()
{
  private T _value;
  private bool _initialized;
  private LazyValue<T>.InitializerDelegate _initializer;

  public LazyValue(LazyValue<T>.InitializerDelegate initializer) => this._initializer = initializer;

  public T Value
  {
    get
    {
      this.ForceInit();
      return this._value;
    }
    set
    {
      this._initialized = true;
      this._value = value;
    }
  }

  public void ForceInit()
  {
    if (this._initialized)
      return;
    this._value = this._initializer == null ? new T() : this._initializer();
    this._initialized = true;
  }

  public delegate T InitializerDelegate();
}
