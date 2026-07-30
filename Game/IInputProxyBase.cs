// Decompiled with JetBrains decompiler
// Type: IInputProxyBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public abstract class IInputProxyBase
{
  private static bool s_isActive = true;

  public static bool IsActive
  {
    get => IInputProxyBase.s_isActive;
    set => IInputProxyBase.s_isActive = value;
  }

  public static T GetEvent<T>(string eventKey) where T : IInputEventBase, new()
  {
    T obj = HeapObjectPool<T>.GetObject();
    obj.EventKey = eventKey;
    return obj;
  }
}
