// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.MenuManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Menu Manager")]
[DisallowMultipleComponent]
public class MenuManager : MonoBehaviour
{
  [SerializeField]
  private Menu[] menuScreens;
  [SerializeField]
  private int startScreen;
  private Stack<Menu> menuStack = new Stack<Menu>();

  public Menu[] MenuScreens
  {
    get => this.menuScreens;
    set => this.menuScreens = value;
  }

  public int StartScreen
  {
    get => this.startScreen;
    set => this.startScreen = value;
  }

  public static MenuManager Instance { get; set; }

  private void Start()
  {
    MenuManager.Instance = this;
    if (this.MenuScreens.Length > this.StartScreen)
      this.OpenMenu(this.CreateInstance(this.MenuScreens[this.StartScreen].name).GetMenu());
    else
      Debug.LogError((object) "Not enough Menu Screens configured");
  }

  private void OnDestroy() => MenuManager.Instance = (MenuManager) null;

  public GameObject CreateInstance(string MenuName)
  {
    return Object.Instantiate<GameObject>(this.GetPrefab(MenuName), this.transform);
  }

  public void CreateInstance(string MenuName, out GameObject menuInstance)
  {
    GameObject prefab = this.GetPrefab(MenuName);
    menuInstance = Object.Instantiate<GameObject>(prefab, this.transform);
  }

  public void OpenMenu(Menu menuInstance)
  {
    if (this.menuStack.Count > 0)
    {
      if (menuInstance.DisableMenusUnderneath)
      {
        foreach (Menu menu in this.menuStack)
        {
          menu.gameObject.SetActive(false);
          if (menu.DisableMenusUnderneath)
            break;
        }
      }
      menuInstance.GetComponent<Canvas>().sortingOrder = this.menuStack.Peek().GetComponent<Canvas>().sortingOrder + 1;
    }
    this.menuStack.Push(menuInstance);
  }

  private GameObject GetPrefab(string PrefabName)
  {
    for (int index = 0; index < this.MenuScreens.Length; ++index)
    {
      if (this.MenuScreens[index].name == PrefabName)
        return this.MenuScreens[index].gameObject;
    }
    throw new MissingReferenceException("Prefab not found for " + PrefabName);
  }

  public void CloseMenu(Menu menu)
  {
    if (this.menuStack.Count == 0)
      Debug.LogErrorFormat((Object) menu, "{0} cannot be closed because menu stack is empty", new object[1]
      {
        (object) menu.GetType()
      });
    else if ((Object) this.menuStack.Peek() != (Object) menu)
      Debug.LogErrorFormat((Object) menu, "{0} cannot be closed because it is not on top of stack", new object[1]
      {
        (object) menu.GetType()
      });
    else
      this.CloseTopMenu();
  }

  public void CloseTopMenu()
  {
    Menu menu1 = this.menuStack.Pop();
    if (menu1.DestroyWhenClosed)
      Object.Destroy((Object) menu1.gameObject);
    else
      menu1.gameObject.SetActive(false);
    foreach (Menu menu2 in this.menuStack)
    {
      menu2.gameObject.SetActive(true);
      if (menu2.DisableMenusUnderneath)
        break;
    }
  }

  private void Update()
  {
    if (!UIExtensionsInputManager.GetKeyDown(KeyCode.Escape) || this.menuStack.Count <= 0)
      return;
    this.menuStack.Peek().OnBackPressed();
  }
}
