// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.GameEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityGameFramework.Runtime;

public static class GameEntry
{
  private static readonly GameFrameworkLinkedList<GameFrameworkComponent> s_GameFrameworkComponents = new GameFrameworkLinkedList<GameFrameworkComponent>();
  internal const int GameFrameworkSceneId = 0;

  public static T GetComponent<T>() where T : GameFrameworkComponent
  {
    return (T) GameEntry.GetComponent(typeof (T));
  }

  public static GameFrameworkComponent GetComponent(System.Type type)
  {
    for (LinkedListNode<GameFrameworkComponent> linkedListNode = GameEntry.s_GameFrameworkComponents.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
    {
      if (linkedListNode.Value.GetType() == type)
        return linkedListNode.Value;
    }
    return (GameFrameworkComponent) null;
  }

  public static GameFrameworkComponent GetComponent(string typeName)
  {
    for (LinkedListNode<GameFrameworkComponent> linkedListNode = GameEntry.s_GameFrameworkComponents.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
    {
      System.Type type = linkedListNode.Value.GetType();
      if (type.FullName == typeName || type.Name == typeName)
        return linkedListNode.Value;
    }
    return (GameFrameworkComponent) null;
  }

  public static void Shutdown(ShutdownType shutdownType)
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.Shutdown();
    GameEntry.s_GameFrameworkComponents.Clear();
    if (shutdownType == ShutdownType.None)
      return;
    if (shutdownType == ShutdownType.Restart)
    {
      SceneManager.LoadScene(0);
    }
    else
    {
      if (shutdownType != ShutdownType.Quit)
        return;
      Application.Quit();
    }
  }

  internal static void RegisterComponent(GameFrameworkComponent gameFrameworkComponent)
  {
    if ((UnityEngine.Object) gameFrameworkComponent == (UnityEngine.Object) null)
    {
      Log.Error("Game Framework component is invalid.");
    }
    else
    {
      System.Type type = gameFrameworkComponent.GetType();
      for (LinkedListNode<GameFrameworkComponent> linkedListNode = GameEntry.s_GameFrameworkComponents.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
      {
        if (linkedListNode.Value.GetType() == type)
        {
          Log.Error<string>("Game Framework component type '{0}' is already exist.", type.FullName);
          return;
        }
      }
      GameEntry.s_GameFrameworkComponents.AddLast(gameFrameworkComponent);
    }
  }
}
