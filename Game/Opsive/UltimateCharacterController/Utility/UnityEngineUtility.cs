// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.UnityEngineUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

public class UnityEngineUtility
{
  private static Dictionary<string, System.Type> s_TypeLookup = new Dictionary<string, System.Type>();
  private static List<Assembly> s_LoadedAssemblies = (List<Assembly>) null;
  private static Dictionary<GameObject, UnityEngine.Camera> s_GameObjectCameraMap = new Dictionary<GameObject, UnityEngine.Camera>();
  public static HashSet<object> s_ObjectUpdated = new HashSet<object>();
  public static ScheduledEventBase s_ObjectClearEvent;
  private static Dictionary<FieldInfo, Dictionary<System.Type, bool>> s_FieldAttributeMap;
  private static Dictionary<PropertyInfo, Dictionary<System.Type, bool>> s_PropertyAttributeMap;

  public static System.Type GetType(string name)
  {
    if (string.IsNullOrEmpty(name))
      return (System.Type) null;
    System.Type type;
    if (UnityEngineUtility.s_TypeLookup.TryGetValue(name, out type))
      return type;
    type = System.Type.GetType(name);
    if (type == (System.Type) null)
    {
      if (UnityEngineUtility.s_LoadedAssemblies == null || UnityEngineUtility.s_LoadedAssemblies.Count == 0)
      {
        UnityEngineUtility.s_LoadedAssemblies = new List<Assembly>();
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
          UnityEngineUtility.s_LoadedAssemblies.Add(assembly);
      }
      for (int index = 0; index < UnityEngineUtility.s_LoadedAssemblies.Count; ++index)
      {
        type = UnityEngineUtility.s_LoadedAssemblies[index].GetType(name);
        if (type != (System.Type) null)
          break;
      }
    }
    if (type == (System.Type) null)
    {
      switch (name)
      {
        case "Opsive.UltimateCharacterController.Character.Abilities.StartMovement":
          return UnityEngineUtility.GetType("Opsive.UltimateCharacterController.Character.Abilities.QuickStart");
        case "Opsive.UltimateCharacterController.Character.Abilities.StopMovement":
          return UnityEngineUtility.GetType("Opsive.UltimateCharacterController.Character.Abilities.QuickStop");
        default:
          if (name.Contains("Opsive.UltimateCharacterController.Addons."))
            return UnityEngineUtility.GetType(name.Replace("Opsive.UltimateCharacterController.Addons.", "Opsive.UltimateCharacterController.AddOns."));
          break;
      }
    }
    if (type != (System.Type) null)
      UnityEngineUtility.s_TypeLookup.Add(name, type);
    return type;
  }

  public static string GetFriendlyName(System.Type type)
  {
    return UnityEngineUtility.GetFriendlyName(type.FullName, type.Name);
  }

  public static string GetFriendlyName(string fullName, string name)
  {
    if (fullName.Contains("FirstPersonController"))
      return "First Person " + name;
    return fullName.Contains("ThirdPersonController") ? "Third Person " + name : name;
  }

  public static bool HasAttribute(FieldInfo field, System.Type attribute)
  {
    if (field == (FieldInfo) null)
      return false;
    if (UnityEngineUtility.s_FieldAttributeMap == null)
      UnityEngineUtility.s_FieldAttributeMap = new Dictionary<FieldInfo, Dictionary<System.Type, bool>>();
    Dictionary<System.Type, bool> dictionary;
    if (!UnityEngineUtility.s_FieldAttributeMap.TryGetValue(field, out dictionary))
    {
      dictionary = new Dictionary<System.Type, bool>();
      UnityEngineUtility.s_FieldAttributeMap.Add(field, dictionary);
    }
    bool flag = false;
    if (!dictionary.TryGetValue(attribute, out flag))
    {
      flag = field.GetCustomAttributes(attribute, false).Length != 0;
      dictionary.Add(attribute, flag);
    }
    return flag;
  }

  public static bool HasAttribute(PropertyInfo property, System.Type attribute)
  {
    if (property == (PropertyInfo) null)
      return false;
    if (UnityEngineUtility.s_PropertyAttributeMap == null)
      UnityEngineUtility.s_PropertyAttributeMap = new Dictionary<PropertyInfo, Dictionary<System.Type, bool>>();
    Dictionary<System.Type, bool> dictionary;
    if (!UnityEngineUtility.s_PropertyAttributeMap.TryGetValue(property, out dictionary))
    {
      dictionary = new Dictionary<System.Type, bool>();
      UnityEngineUtility.s_PropertyAttributeMap.Add(property, dictionary);
    }
    bool flag = false;
    if (!dictionary.TryGetValue(attribute, out flag))
    {
      flag = property.GetCustomAttributes(attribute, false).Length != 0;
      dictionary.Add(attribute, flag);
    }
    return flag;
  }

  public static UnityEngine.Camera FindCamera(GameObject character)
  {
    UnityEngine.Camera camera1;
    if ((UnityEngine.Object) character != (UnityEngine.Object) null && UnityEngineUtility.s_GameObjectCameraMap.TryGetValue(character, out camera1))
    {
      if ((UnityEngine.Object) camera1 != (UnityEngine.Object) null)
        return camera1;
      UnityEngineUtility.s_GameObjectCameraMap.Remove(character);
    }
    UnityEngine.Camera camera2 = UnityEngineUtility.SearchForCamera(character);
    if ((UnityEngine.Object) camera2 == (UnityEngine.Object) null)
    {
      camera2 = UnityEngineUtility.SearchForCamera((GameObject) null);
      if ((UnityEngine.Object) camera2 != (UnityEngine.Object) null)
      {
        Opsive.UltimateCharacterController.Camera.CameraController component = camera2.GetComponent<Opsive.UltimateCharacterController.Camera.CameraController>();
        if ((UnityEngine.Object) component.Character != (UnityEngine.Object) null && (UnityEngine.Object) component.Character != (UnityEngine.Object) character)
          camera2 = (UnityEngine.Camera) null;
      }
    }
    if ((UnityEngine.Object) camera2 != (UnityEngine.Object) null && (UnityEngine.Object) character != (UnityEngine.Object) null)
      UnityEngineUtility.s_GameObjectCameraMap.Add(character, camera2);
    return camera2;
  }

  private static UnityEngine.Camera SearchForCamera(GameObject character)
  {
    UnityEngine.Camera main;
    Opsive.UltimateCharacterController.Camera.CameraController component;
    if ((UnityEngine.Object) (main = UnityEngine.Camera.main) != (UnityEngine.Object) null && (UnityEngine.Object) (component = main.GetComponent<Opsive.UltimateCharacterController.Camera.CameraController>()) != (UnityEngine.Object) null && ((UnityEngine.Object) character == (UnityEngine.Object) null || (UnityEngine.Object) component.Character == (UnityEngine.Object) character))
      return main;
    Opsive.UltimateCharacterController.Camera.CameraController[] objectsOfType = UnityEngine.Object.FindObjectsOfType<Opsive.UltimateCharacterController.Camera.CameraController>();
    for (int index = 0; index < objectsOfType.Length; ++index)
    {
      if ((UnityEngine.Object) character == (UnityEngine.Object) null || (UnityEngine.Object) objectsOfType[index].Character == (UnityEngine.Object) character)
        return objectsOfType[index].GetComponent<UnityEngine.Camera>();
    }
    return (UnityEngine.Camera) null;
  }

  public static bool HasUpdatedObject(object obj)
  {
    return UnityEngineUtility.s_ObjectUpdated.Contains(obj);
  }

  public static void AddUpdatedObject(object obj)
  {
    UnityEngineUtility.AddUpdatedObject(obj, false);
  }

  public static void AddUpdatedObject(object obj, bool autoClear)
  {
    UnityEngineUtility.s_ObjectUpdated.Add(obj);
    if (!autoClear || UnityEngineUtility.s_ObjectClearEvent != null)
      return;
    UnityEngineUtility.s_ObjectClearEvent = SchedulerBase.Schedule(0.0001f, new Action(UnityEngineUtility.ClearUpdatedObjectsEvent));
  }

  public static void ClearUpdatedObjects() => UnityEngineUtility.s_ObjectUpdated.Clear();

  private static void ClearUpdatedObjectsEvent()
  {
    UnityEngineUtility.ClearUpdatedObjects();
    UnityEngineUtility.s_ObjectClearEvent = (ScheduledEventBase) null;
  }

  public static void SizeSprite(Sprite sprite, RectTransform spriteRectTransform)
  {
    if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
      return;
    Vector2 sizeDelta = spriteRectTransform.sizeDelta;
    ref Vector2 local1 = ref sizeDelta;
    Rect textureRect = sprite.textureRect;
    double width = (double) textureRect.width;
    local1.x = (float) width;
    ref Vector2 local2 = ref sizeDelta;
    textureRect = sprite.textureRect;
    double height = (double) textureRect.height;
    local2.y = (float) height;
    spriteRectTransform.sizeDelta = sizeDelta;
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  public static void ClearCache()
  {
    if (UnityEngineUtility.s_TypeLookup != null)
      UnityEngineUtility.s_TypeLookup.Clear();
    if (UnityEngineUtility.s_GameObjectCameraMap != null)
      UnityEngineUtility.s_GameObjectCameraMap.Clear();
    if (UnityEngineUtility.s_ObjectUpdated != null)
      UnityEngineUtility.s_ObjectUpdated.Clear();
    if (UnityEngineUtility.s_LoadedAssemblies != null)
      UnityEngineUtility.s_LoadedAssemblies.Clear();
    if (UnityEngineUtility.s_FieldAttributeMap != null)
      UnityEngineUtility.s_FieldAttributeMap.Clear();
    if (UnityEngineUtility.s_PropertyAttributeMap == null)
      return;
    UnityEngineUtility.s_PropertyAttributeMap.Clear();
  }

  public class RaycastHitComparer : IComparer<RaycastHit>
  {
    public int Compare(RaycastHit x, RaycastHit y)
    {
      if ((UnityEngine.Object) x.transform == (UnityEngine.Object) null)
        return int.MaxValue;
      return (UnityEngine.Object) y.transform == (UnityEngine.Object) null ? int.MinValue : x.distance.CompareTo(y.distance);
    }
  }

  public class GroundPriorityRaycastHitComparer : IComparer<RaycastHit>
  {
    public int Compare(RaycastHit x, RaycastHit y)
    {
      if ((UnityEngine.Object) x.transform == (UnityEngine.Object) null)
        return int.MaxValue;
      if ((UnityEngine.Object) y.transform == (UnityEngine.Object) null)
        return int.MinValue;
      int colliderPriority1 = this.GetColliderPriority(x.collider);
      int colliderPriority2 = this.GetColliderPriority(y.collider);
      return colliderPriority1 != colliderPriority2 ? colliderPriority1.CompareTo(colliderPriority2) : x.distance.CompareTo(y.distance);
    }

    private int GetColliderPriority(Collider collider) => this.IsGroundCollider(collider) ? 1 : 4;

    private bool IsGroundCollider(Collider collider)
    {
      return collider.gameObject.layer == LayerManager.MovingPlatform;
    }
  }

  [StructLayout(LayoutKind.Sequential, Size = 1)]
  public struct RaycastHitEqualityComparer : IEqualityComparer<RaycastHit>
  {
    public bool Equals(RaycastHit x, RaycastHit y)
    {
      return (double) x.distance == (double) y.distance && !(x.point != y.point) && !(x.normal != y.normal) && !((UnityEngine.Object) x.transform != (UnityEngine.Object) y.transform);
    }

    public int GetHashCode(RaycastHit hit)
    {
      return (int) ((double) hit.distance * 10000.0) ^ (int) ((double) hit.point.x * 10000.0) ^ (int) ((double) hit.point.y * 10000.0) ^ (int) ((double) hit.point.z * 10000.0) ^ (int) ((double) hit.normal.x * 10000.0) ^ (int) ((double) hit.normal.y * 10000.0) ^ (int) ((double) hit.normal.z * 10000.0);
    }
  }
}
