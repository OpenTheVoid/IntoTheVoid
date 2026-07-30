// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.JSONDeserialization
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class JSONDeserialization : UnityEngine.Object
{
  private static Dictionary<JSONDeserialization.TaskField, List<int>> taskIDs = (Dictionary<JSONDeserialization.TaskField, List<int>>) null;
  private static GlobalVariables globalVariables = (GlobalVariables) null;
  public static bool updatedSerialization = true;
  private static Dictionary<int, Dictionary<string, object>> serializationCache = new Dictionary<int, Dictionary<string, object>>();

  public static Dictionary<JSONDeserialization.TaskField, List<int>> TaskIDs
  {
    get => JSONDeserialization.taskIDs;
    set => JSONDeserialization.taskIDs = value;
  }

  public static void Load(TaskSerializationData taskData, BehaviorSource behaviorSource)
  {
    behaviorSource.EntryTask = (Task) null;
    behaviorSource.RootTask = (Task) null;
    behaviorSource.DetachedTasks = (List<Task>) null;
    behaviorSource.Variables = (List<SharedVariable>) null;
    Dictionary<string, object> dict1;
    if (!JSONDeserialization.serializationCache.TryGetValue(taskData.JSONSerialization.GetHashCode(), out dict1))
    {
      dict1 = MiniJSON.Deserialize(taskData.JSONSerialization) as Dictionary<string, object>;
      JSONDeserialization.serializationCache.Add(taskData.JSONSerialization.GetHashCode(), dict1);
    }
    if (dict1 == null)
    {
      Debug.Log((object) "Failed to deserialize");
    }
    else
    {
      JSONDeserialization.taskIDs = new Dictionary<JSONDeserialization.TaskField, List<int>>();
      JSONDeserialization.updatedSerialization = new Version(taskData.Version).CompareTo(new Version("1.5.7")) >= 0;
      Dictionary<int, Task> IDtoTask = new Dictionary<int, Task>();
      JSONDeserialization.DeserializeVariables((IVariableSource) behaviorSource, dict1, taskData.fieldSerializationData.unityObjects);
      if (dict1.ContainsKey("EntryTask"))
        behaviorSource.EntryTask = JSONDeserialization.DeserializeTask(behaviorSource, dict1["EntryTask"] as Dictionary<string, object>, ref IDtoTask, taskData.fieldSerializationData.unityObjects);
      if (dict1.ContainsKey("RootTask"))
        behaviorSource.RootTask = JSONDeserialization.DeserializeTask(behaviorSource, dict1["RootTask"] as Dictionary<string, object>, ref IDtoTask, taskData.fieldSerializationData.unityObjects);
      if (dict1.ContainsKey("DetachedTasks"))
      {
        List<Task> taskList = new List<Task>();
        foreach (Dictionary<string, object> dict2 in dict1["DetachedTasks"] as IEnumerable)
          taskList.Add(JSONDeserialization.DeserializeTask(behaviorSource, dict2, ref IDtoTask, taskData.fieldSerializationData.unityObjects));
        behaviorSource.DetachedTasks = taskList;
      }
      if (JSONDeserialization.taskIDs == null || JSONDeserialization.taskIDs.Count <= 0)
        return;
      foreach (JSONDeserialization.TaskField key in JSONDeserialization.taskIDs.Keys)
      {
        List<int> taskId = JSONDeserialization.taskIDs[key];
        System.Type fieldType = key.fieldInfo.FieldType;
        if (key.fieldInfo.FieldType.IsArray)
        {
          int length = 0;
          for (int index = 0; index < taskId.Count; ++index)
          {
            Task task = IDtoTask[taskId[index]];
            if (task.GetType().Equals(fieldType.GetElementType()) || task.GetType().IsSubclassOf(fieldType.GetElementType()))
              ++length;
          }
          Array instance = Array.CreateInstance(fieldType.GetElementType(), length);
          int index1 = 0;
          for (int index2 = 0; index2 < taskId.Count; ++index2)
          {
            Task task = IDtoTask[taskId[index2]];
            if (task.GetType().Equals(fieldType.GetElementType()) || task.GetType().IsSubclassOf(fieldType.GetElementType()))
            {
              instance.SetValue((object) task, index1);
              ++index1;
            }
          }
          key.fieldInfo.SetValue((object) key.task, (object) instance);
        }
        else
        {
          Task task = IDtoTask[taskId[0]];
          if (task.GetType().Equals(key.fieldInfo.FieldType) || task.GetType().IsSubclassOf(key.fieldInfo.FieldType))
            key.fieldInfo.SetValue((object) key.task, (object) task);
        }
      }
      JSONDeserialization.taskIDs = (Dictionary<JSONDeserialization.TaskField, List<int>>) null;
    }
  }

  public static void Load(string serialization, GlobalVariables globalVariables, string version)
  {
    if ((UnityEngine.Object) globalVariables == (UnityEngine.Object) null)
      return;
    if (!(MiniJSON.Deserialize(serialization) is Dictionary<string, object> dict))
    {
      Debug.Log((object) "Failed to deserialize");
    }
    else
    {
      if (globalVariables.VariableData == null)
        globalVariables.VariableData = new VariableSerializationData();
      JSONDeserialization.updatedSerialization = new Version(globalVariables.Version).CompareTo(new Version("1.5.7")) >= 0;
      JSONDeserialization.DeserializeVariables((IVariableSource) globalVariables, dict, globalVariables.VariableData.fieldSerializationData.unityObjects);
    }
  }

  private static void DeserializeVariables(
    IVariableSource variableSource,
    Dictionary<string, object> dict,
    List<UnityEngine.Object> unityObjects)
  {
    object obj;
    if (!dict.TryGetValue("Variables", out obj))
      return;
    List<SharedVariable> variables = new List<SharedVariable>();
    IList list = obj as IList;
    for (int index = 0; index < list.Count; ++index)
    {
      SharedVariable sharedVariable = JSONDeserialization.DeserializeSharedVariable(list[index] as Dictionary<string, object>, variableSource, true, unityObjects);
      variables.Add(sharedVariable);
    }
    variableSource.SetAllVariables(variables);
  }

  public static Task DeserializeTask(
    BehaviorSource behaviorSource,
    Dictionary<string, object> dict,
    ref Dictionary<int, Task> IDtoTask,
    List<UnityEngine.Object> unityObjects)
  {
    Task task = (Task) null;
    try
    {
      System.Type t = TaskUtility.GetTypeWithinAssembly(dict["Type"] as string);
      if (t == (System.Type) null)
        t = !dict.ContainsKey("Children") ? typeof (UnknownTask) : typeof (UnknownParentTask);
      task = TaskUtility.CreateInstance(t) as Task;
      if (task is UnknownTask)
        (task as UnknownTask).JSONSerialization = MiniJSON.Serialize((object) dict);
    }
    catch (Exception ex)
    {
    }
    if (task == null)
      return (Task) null;
    task.Owner = behaviorSource.Owner.GetObject() as Behavior;
    task.ID = Convert.ToInt32(dict["ID"], (IFormatProvider) CultureInfo.InvariantCulture);
    object obj;
    if (dict.TryGetValue("Name", out obj))
      task.FriendlyName = (string) obj;
    if (dict.TryGetValue("Instant", out obj))
      task.IsInstant = Convert.ToBoolean(obj, (IFormatProvider) CultureInfo.InvariantCulture);
    if (dict.TryGetValue("Disabled", out obj))
      task.Disabled = Convert.ToBoolean(obj, (IFormatProvider) CultureInfo.InvariantCulture);
    IDtoTask.Add(task.ID, task);
    JSONDeserialization.DeserializeObject(task, (object) task, dict, (IVariableSource) behaviorSource, unityObjects);
    if (task is ParentTask && dict.TryGetValue("Children", out obj) && task is ParentTask parentTask)
    {
      foreach (Dictionary<string, object> dict1 in obj as IEnumerable)
      {
        Task child = JSONDeserialization.DeserializeTask(behaviorSource, dict1, ref IDtoTask, unityObjects);
        int count = parentTask.Children == null ? 0 : parentTask.Children.Count;
        parentTask.AddChild(child, count);
      }
    }
    return task;
  }

  private static SharedVariable DeserializeSharedVariable(
    Dictionary<string, object> dict,
    IVariableSource variableSource,
    bool fromSource,
    List<UnityEngine.Object> unityObjects)
  {
    if (dict == null)
      return (SharedVariable) null;
    SharedVariable sharedVariable = (SharedVariable) null;
    object name;
    if (!fromSource && variableSource != null && dict.TryGetValue("Name", out name) && (BehaviorManager.IsPlaying || !dict.ContainsKey("IsDynamic")))
    {
      object obj;
      dict.TryGetValue("IsGlobal", out obj);
      if (!dict.TryGetValue("IsGlobal", out obj) || !Convert.ToBoolean(obj, (IFormatProvider) CultureInfo.InvariantCulture))
      {
        sharedVariable = variableSource.GetVariable(name as string);
      }
      else
      {
        if ((UnityEngine.Object) JSONDeserialization.globalVariables == (UnityEngine.Object) null)
          JSONDeserialization.globalVariables = GlobalVariables.Instance;
        if ((UnityEngine.Object) JSONDeserialization.globalVariables != (UnityEngine.Object) null)
          sharedVariable = JSONDeserialization.globalVariables.GetVariable(name as string);
      }
    }
    System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(dict["Type"] as string);
    if (typeWithinAssembly == (System.Type) null)
      return (SharedVariable) null;
    bool flag = true;
    if (sharedVariable == null || !(flag = sharedVariable.GetType().Equals(typeWithinAssembly)))
    {
      sharedVariable = TaskUtility.CreateInstance(typeWithinAssembly) as SharedVariable;
      sharedVariable.Name = dict["Name"] as string;
      object obj;
      if (dict.TryGetValue("IsShared", out obj))
        sharedVariable.IsShared = Convert.ToBoolean(obj, (IFormatProvider) CultureInfo.InvariantCulture);
      if (dict.TryGetValue("IsGlobal", out obj))
        sharedVariable.IsGlobal = Convert.ToBoolean(obj, (IFormatProvider) CultureInfo.InvariantCulture);
      if (dict.TryGetValue("IsDynamic", out obj))
      {
        sharedVariable.IsDynamic = Convert.ToBoolean(obj, (IFormatProvider) CultureInfo.InvariantCulture);
        if (BehaviorManager.IsPlaying)
          variableSource.SetVariable(sharedVariable.Name, sharedVariable);
      }
      if (!sharedVariable.IsGlobal && dict.TryGetValue("PropertyMapping", out obj))
      {
        sharedVariable.PropertyMapping = obj as string;
        if (dict.TryGetValue("PropertyMappingOwner", out obj))
          sharedVariable.PropertyMappingOwner = JSONDeserialization.IndexToUnityObject(Convert.ToInt32(obj, (IFormatProvider) CultureInfo.InvariantCulture), unityObjects) as GameObject;
        sharedVariable.InitializePropertyMapping(variableSource as BehaviorSource);
      }
      if (!flag)
        sharedVariable.IsShared = true;
      JSONDeserialization.DeserializeObject((Task) null, (object) sharedVariable, dict, variableSource, unityObjects);
    }
    sharedVariable.Owner = (variableSource as BehaviorSource).Owner as Behavior;
    return sharedVariable;
  }

  private static void DeserializeObject(
    Task task,
    object obj,
    Dictionary<string, object> dict,
    IVariableSource variableSource,
    List<UnityEngine.Object> unityObjects)
  {
    if (dict == null || obj == null)
      return;
    FieldInfo[] serializableFields = TaskUtility.GetSerializableFields(obj.GetType());
    for (int index1 = 0; index1 < serializableFields.Length; ++index1)
    {
      int num;
      string str;
      if (!JSONDeserialization.updatedSerialization)
      {
        num = serializableFields[index1].FieldType.Name.GetHashCode() + serializableFields[index1].Name.GetHashCode();
        str = num.ToString();
      }
      else
        str = serializableFields[index1].FieldType.Name + serializableFields[index1].Name;
      string key1 = str;
      object obj1;
      if (dict.TryGetValue(key1, out obj1))
      {
        if (typeof (IList).IsAssignableFrom(serializableFields[index1].FieldType))
        {
          if (obj1 is IList list)
          {
            System.Type elementType;
            if (serializableFields[index1].FieldType.IsArray)
            {
              elementType = serializableFields[index1].FieldType.GetElementType();
            }
            else
            {
              System.Type type = serializableFields[index1].FieldType;
              while (!type.IsGenericType)
                type = type.BaseType;
              elementType = type.GetGenericArguments()[0];
            }
            if ((elementType.Equals(typeof (Task)) || elementType.IsSubclassOf(typeof (Task)) ? (!TaskUtility.HasAttribute(serializableFields[index1], typeof (InspectTaskAttribute)) ? 1 : 0) : 0) != 0)
            {
              if (JSONDeserialization.taskIDs != null)
              {
                List<int> intList = new List<int>();
                for (int index2 = 0; index2 < list.Count; ++index2)
                  intList.Add(Convert.ToInt32(list[index2], (IFormatProvider) CultureInfo.InvariantCulture));
                JSONDeserialization.taskIDs.Add(new JSONDeserialization.TaskField(task, serializableFields[index1]), intList);
              }
            }
            else if (serializableFields[index1].FieldType.IsArray)
            {
              Array instance = Array.CreateInstance(elementType, list.Count);
              for (int index3 = 0; index3 < list.Count; ++index3)
              {
                if (list[index3] == null)
                {
                  instance.SetValue((object) null, index3);
                }
                else
                {
                  System.Type type;
                  object obj2;
                  if (list[index3] is Dictionary<string, object>)
                  {
                    Dictionary<string, object> dictionary = (Dictionary<string, object>) list[index3];
                    type = TaskUtility.GetTypeWithinAssembly((string) dictionary["Type"]);
                    if (!dictionary.TryGetValue("Value", out obj2))
                      obj2 = list[index3];
                  }
                  else
                  {
                    type = elementType;
                    obj2 = list[index3];
                  }
                  object o = JSONDeserialization.ValueToObject(task, type, obj2, variableSource, unityObjects);
                  if (!elementType.IsInstanceOfType(o))
                    instance.SetValue((object) null, index3);
                  else
                    instance.SetValue(o, index3);
                }
              }
              serializableFields[index1].SetValue(obj, (object) instance);
            }
            else
            {
              IList instance;
              if (serializableFields[index1].FieldType.IsGenericType)
                instance = TaskUtility.CreateInstance(typeof (List<>).MakeGenericType(elementType)) as IList;
              else
                instance = TaskUtility.CreateInstance(serializableFields[index1].FieldType) as IList;
              for (int index4 = 0; index4 < list.Count; ++index4)
              {
                if (list[index4] == null)
                {
                  instance.Add((object) null);
                }
                else
                {
                  System.Type type = elementType;
                  object obj3 = list[index4];
                  if (obj3 is Dictionary<string, object>)
                  {
                    Dictionary<string, object> dictionary = (Dictionary<string, object>) obj3;
                    object typeName;
                    if (dictionary.TryGetValue("Type", out typeName))
                    {
                      type = TaskUtility.GetTypeWithinAssembly((string) typeName);
                      if (!dictionary.TryGetValue("Value", out obj3))
                        obj3 = list[index4];
                    }
                  }
                  object obj4 = JSONDeserialization.ValueToObject(task, type, obj3, variableSource, unityObjects);
                  if (obj4 != null && !obj4.Equals((object) null))
                    instance.Add(obj4);
                  else
                    instance.Add((object) null);
                }
              }
              serializableFields[index1].SetValue(obj, (object) instance);
            }
          }
        }
        else
        {
          System.Type fieldType = serializableFields[index1].FieldType;
          if (fieldType.Equals(typeof (Task)) || fieldType.IsSubclassOf(typeof (Task)))
          {
            if (TaskUtility.HasAttribute(serializableFields[index1], typeof (InspectTaskAttribute)))
            {
              Dictionary<string, object> dict1 = obj1 as Dictionary<string, object>;
              System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(dict1["Type"] as string);
              if (typeWithinAssembly != (System.Type) null)
              {
                Task instance = TaskUtility.CreateInstance(typeWithinAssembly) as Task;
                JSONDeserialization.DeserializeObject(instance, (object) instance, dict1, variableSource, unityObjects);
                serializableFields[index1].SetValue((object) task, (object) instance);
              }
            }
            else if (JSONDeserialization.taskIDs != null)
              JSONDeserialization.taskIDs.Add(new JSONDeserialization.TaskField(task, serializableFields[index1]), new List<int>()
              {
                Convert.ToInt32(obj1, (IFormatProvider) CultureInfo.InvariantCulture)
              });
          }
          else
          {
            object obj5 = JSONDeserialization.ValueToObject(task, fieldType, obj1, variableSource, unityObjects);
            if (obj5 != null && !obj5.Equals((object) null) && fieldType.IsAssignableFrom(obj5.GetType()))
              serializableFields[index1].SetValue(obj, obj5);
          }
        }
      }
      else if (typeof (SharedVariable).IsAssignableFrom(serializableFields[index1].FieldType) && !serializableFields[index1].FieldType.IsAbstract)
      {
        Dictionary<string, object> dictionary = dict;
        num = serializableFields[index1].FieldType.Name.GetHashCode() + serializableFields[index1].Name.GetHashCode();
        string key2 = num.ToString();
        ref object local = ref obj1;
        if (dictionary.TryGetValue(key2, out local))
        {
          SharedVariable instance = TaskUtility.CreateInstance(serializableFields[index1].FieldType) as SharedVariable;
          instance.SetValue(JSONDeserialization.ValueToObject(task, serializableFields[index1].FieldType, obj1, variableSource, unityObjects));
          serializableFields[index1].SetValue(obj, (object) instance);
        }
        else
        {
          SharedVariable instance = TaskUtility.CreateInstance(serializableFields[index1].FieldType) as SharedVariable;
          if (serializableFields[index1].GetValue(obj) is SharedVariable sharedVariable)
            instance.SetValue(sharedVariable.GetValue());
          serializableFields[index1].SetValue(obj, (object) instance);
        }
      }
    }
  }

  private static object ValueToObject(
    Task task,
    System.Type type,
    object obj,
    IVariableSource variableSource,
    List<UnityEngine.Object> unityObjects)
  {
    if (typeof (SharedVariable).IsAssignableFrom(type))
      return (object) (JSONDeserialization.DeserializeSharedVariable(obj as Dictionary<string, object>, variableSource, false, unityObjects) ?? TaskUtility.CreateInstance(type) as SharedVariable);
    if (type.Equals(typeof (UnityEngine.Object)) || type.IsSubclassOf(typeof (UnityEngine.Object)))
      return (object) JSONDeserialization.IndexToUnityObject(Convert.ToInt32(obj, (IFormatProvider) CultureInfo.InvariantCulture), unityObjects);
    if (type.IsPrimitive || type.Equals(typeof (string)))
    {
      try
      {
        return Convert.ChangeType(obj, type);
      }
      catch (Exception ex)
      {
        return (object) null;
      }
    }
    else if (type.IsSubclassOf(typeof (Enum)))
    {
      try
      {
        return Enum.Parse(type, (string) obj);
      }
      catch (Exception ex)
      {
        return (object) null;
      }
    }
    else
    {
      if (type.Equals(typeof (Vector2)))
        return (object) JSONDeserialization.StringToVector2((string) obj);
      if (type.Equals(typeof (Vector2Int)))
        return (object) JSONDeserialization.StringToVector2Int((string) obj);
      if (type.Equals(typeof (Vector3)))
        return (object) JSONDeserialization.StringToVector3((string) obj);
      if (type.Equals(typeof (Vector3Int)))
        return (object) JSONDeserialization.StringToVector3Int((string) obj);
      if (type.Equals(typeof (Vector4)))
        return (object) JSONDeserialization.StringToVector4((string) obj);
      if (type.Equals(typeof (Quaternion)))
        return (object) JSONDeserialization.StringToQuaternion((string) obj);
      if (type.Equals(typeof (Matrix4x4)))
        return (object) JSONDeserialization.StringToMatrix4x4((string) obj);
      if (type.Equals(typeof (Color)))
        return (object) JSONDeserialization.StringToColor((string) obj);
      if (type.Equals(typeof (Rect)))
        return (object) JSONDeserialization.StringToRect((string) obj);
      if (type.Equals(typeof (LayerMask)))
        return (object) JSONDeserialization.ValueToLayerMask(Convert.ToInt32(obj, (IFormatProvider) CultureInfo.InvariantCulture));
      if (type.Equals(typeof (AnimationCurve)))
        return (object) JSONDeserialization.ValueToAnimationCurve((Dictionary<string, object>) obj);
      object instance = TaskUtility.CreateInstance(type);
      JSONDeserialization.DeserializeObject(task, instance, obj as Dictionary<string, object>, variableSource, unityObjects);
      return instance;
    }
  }

  private static Vector2 StringToVector2(string vector2String)
  {
    string[] strArray = vector2String.Substring(1, vector2String.Length - 2).Split(',', StringSplitOptions.None);
    return new Vector2(float.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Vector2Int StringToVector2Int(string vector2String)
  {
    string[] strArray = vector2String.Substring(1, vector2String.Length - 2).Split(',', StringSplitOptions.None);
    return new Vector2Int(int.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture), int.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Vector3 StringToVector3(string vector3String)
  {
    string[] strArray = vector3String.Substring(1, vector3String.Length - 2).Split(',', StringSplitOptions.None);
    return new Vector3(float.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[2], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Vector3Int StringToVector3Int(string vector3String)
  {
    string[] strArray = vector3String.Substring(1, vector3String.Length - 2).Split(',', StringSplitOptions.None);
    return new Vector3Int(int.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture), int.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture), int.Parse(strArray[2], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Vector4 StringToVector4(string vector4String)
  {
    string[] strArray = vector4String.Substring(1, vector4String.Length - 2).Split(',', StringSplitOptions.None);
    return new Vector4(float.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[2], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[3], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Quaternion StringToQuaternion(string quaternionString)
  {
    string[] strArray = quaternionString.Substring(1, quaternionString.Length - 2).Split(',', StringSplitOptions.None);
    return new Quaternion(float.Parse(strArray[0]), float.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[2], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[3], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Matrix4x4 StringToMatrix4x4(string matrixString)
  {
    string[] strArray = matrixString.Split((char[]) null);
    return new Matrix4x4()
    {
      m00 = float.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture),
      m01 = float.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture),
      m02 = float.Parse(strArray[2], (IFormatProvider) CultureInfo.InvariantCulture),
      m03 = float.Parse(strArray[3], (IFormatProvider) CultureInfo.InvariantCulture),
      m10 = float.Parse(strArray[4], (IFormatProvider) CultureInfo.InvariantCulture),
      m11 = float.Parse(strArray[5], (IFormatProvider) CultureInfo.InvariantCulture),
      m12 = float.Parse(strArray[6], (IFormatProvider) CultureInfo.InvariantCulture),
      m13 = float.Parse(strArray[7], (IFormatProvider) CultureInfo.InvariantCulture),
      m20 = float.Parse(strArray[8], (IFormatProvider) CultureInfo.InvariantCulture),
      m21 = float.Parse(strArray[9], (IFormatProvider) CultureInfo.InvariantCulture),
      m22 = float.Parse(strArray[10], (IFormatProvider) CultureInfo.InvariantCulture),
      m23 = float.Parse(strArray[11], (IFormatProvider) CultureInfo.InvariantCulture),
      m30 = float.Parse(strArray[12], (IFormatProvider) CultureInfo.InvariantCulture),
      m31 = float.Parse(strArray[13], (IFormatProvider) CultureInfo.InvariantCulture),
      m32 = float.Parse(strArray[14], (IFormatProvider) CultureInfo.InvariantCulture),
      m33 = float.Parse(strArray[15], (IFormatProvider) CultureInfo.InvariantCulture)
    };
  }

  private static Color StringToColor(string colorString)
  {
    string[] strArray = colorString.Substring(5, colorString.Length - 6).Split(',', StringSplitOptions.None);
    return new Color(float.Parse(strArray[0], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[1], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[2], (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[3], (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static Rect StringToRect(string rectString)
  {
    string[] strArray = rectString.Substring(1, rectString.Length - 2).Split(',', StringSplitOptions.None);
    return new Rect(float.Parse(strArray[0].Substring(2, strArray[0].Length - 2), (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[1].Substring(3, strArray[1].Length - 3), (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[2].Substring(7, strArray[2].Length - 7), (IFormatProvider) CultureInfo.InvariantCulture), float.Parse(strArray[3].Substring(8, strArray[3].Length - 8), (IFormatProvider) CultureInfo.InvariantCulture));
  }

  private static LayerMask ValueToLayerMask(int value)
  {
    return new LayerMask() { value = value };
  }

  private static AnimationCurve ValueToAnimationCurve(Dictionary<string, object> value)
  {
    AnimationCurve animationCurve = new AnimationCurve();
    object obj;
    if (value.TryGetValue("Keys", out obj))
    {
      List<object> objectList1 = obj as List<object>;
      for (int index = 0; index < objectList1.Count; ++index)
      {
        List<object> objectList2 = objectList1[index] as List<object>;
        Keyframe key = new Keyframe((float) Convert.ChangeType(objectList2[0], typeof (float), (IFormatProvider) CultureInfo.InvariantCulture), (float) Convert.ChangeType(objectList2[1], typeof (float), (IFormatProvider) CultureInfo.InvariantCulture), (float) Convert.ChangeType(objectList2[2], typeof (float), (IFormatProvider) CultureInfo.InvariantCulture), (float) Convert.ChangeType(objectList2[3], typeof (float), (IFormatProvider) CultureInfo.InvariantCulture));
        animationCurve.AddKey(key);
      }
    }
    if (value.TryGetValue("PreWrapMode", out obj))
      animationCurve.preWrapMode = (WrapMode) Enum.Parse(typeof (WrapMode), (string) obj);
    if (value.TryGetValue("PostWrapMode", out obj))
      animationCurve.postWrapMode = (WrapMode) Enum.Parse(typeof (WrapMode), (string) obj);
    return animationCurve;
  }

  private static UnityEngine.Object IndexToUnityObject(int index, List<UnityEngine.Object> unityObjects)
  {
    return index < 0 || index >= unityObjects.Count ? (UnityEngine.Object) null : unityObjects[index];
  }

  public struct TaskField(Task t, FieldInfo f)
  {
    public Task task = t;
    public FieldInfo fieldInfo = f;
  }
}
