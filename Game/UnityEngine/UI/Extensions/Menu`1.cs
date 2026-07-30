// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Menu`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class Menu<T> : Menu where T : Menu<T>
{
  public static T Instance { get; private set; }

  protected virtual void Awake() => Menu<T>.Instance = (T) this;

  protected virtual void OnDestroy() => Menu<T>.Instance = default (T);

  protected static void Open()
  {
    GameObject menuInstance = (GameObject) null;
    if ((Object) Menu<T>.Instance == (Object) null)
    {
      MenuManager.Instance.CreateInstance(typeof (T).Name, out menuInstance);
      MenuManager.Instance.OpenMenu(menuInstance.GetMenu());
    }
    else
    {
      Menu<T>.Instance.gameObject.SetActive(true);
      MenuManager.Instance.OpenMenu((Menu) Menu<T>.Instance);
    }
  }

  protected static void Close()
  {
    if ((Object) Menu<T>.Instance == (Object) null)
      Debug.LogErrorFormat("Trying to close menu {0} but Instance is null", new object[1]
      {
        (object) typeof (T)
      });
    else
      MenuManager.Instance.CloseMenu((Menu) Menu<T>.Instance);
  }

  public override void OnBackPressed() => Menu<T>.Close();
}
