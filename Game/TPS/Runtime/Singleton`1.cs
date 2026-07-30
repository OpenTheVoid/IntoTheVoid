// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Singleton`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class Singleton<T> where T : class, new()
{
  protected static T s_instance;
  protected bool m_Init;

  protected Singleton()
  {
  }

  public static void CreateInstance(bool bInit = true)
  {
    if ((object) Singleton<T>.s_instance != null)
      return;
    Singleton<T>.s_instance = new T();
    if (!bInit)
      return;
    ((object) Singleton<T>.s_instance as Singleton<T>).Init();
  }

  public static void SafeExit()
  {
    if (!(Singleton<T>.s_instance is Singleton<T> instance))
      return;
    instance.OnExit();
  }

  protected virtual void OnExit()
  {
  }

  public static void DestroyInstance()
  {
    if ((object) Singleton<T>.s_instance == null)
      return;
    ((object) Singleton<T>.s_instance as Singleton<T>).UnInit();
    Singleton<T>.s_instance = default (T);
  }

  public static T GetInstance()
  {
    if ((object) Singleton<T>.s_instance == null)
      Singleton<T>.CreateInstance();
    return Singleton<T>.s_instance;
  }

  public static bool HasInstance() => (object) Singleton<T>.s_instance != null;

  public virtual void Init() => this.m_Init = true;

  public virtual void UnInit() => this.m_Init = false;

  public static void Initialize()
  {
    if ((object) Singleton<T>.s_instance != null)
      return;
    Singleton<T>.CreateInstance();
  }

  public static T instance
  {
    get
    {
      if ((object) Singleton<T>.s_instance == null)
        Singleton<T>.CreateInstance();
      return Singleton<T>.s_instance;
    }
  }
}
