// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Util
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Mathematics;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public static class Util
{
  public static Vector3 RandomColliderVolumePoint(Collider collider)
  {
    Transform transform = collider.transform;
    Vector3 position = Vector3.zero;
    switch (collider)
    {
      case BoxCollider _:
        BoxCollider boxCollider = (BoxCollider) collider;
        Vector3 size = boxCollider.size;
        Vector3 center = boxCollider.center;
        position = new Vector3(center.x + UnityEngine.Random.Range(size.x * -0.5f, size.x * 0.5f), center.y + UnityEngine.Random.Range(size.y * -0.5f, size.y * 0.5f), center.z + UnityEngine.Random.Range(size.z * -0.5f, size.z * 0.5f));
        break;
      case SphereCollider _:
        SphereCollider sphereCollider = (SphereCollider) collider;
        position = sphereCollider.center + UnityEngine.Random.insideUnitSphere * sphereCollider.radius;
        break;
      case CapsuleCollider _:
        CapsuleCollider capsuleCollider = (CapsuleCollider) collider;
        float radius1 = capsuleCollider.radius;
        float height1 = Mathf.Max(capsuleCollider.height - radius1, 0.0f);
        float sphereVolume1 = Util.CalculateSphereVolume(radius1);
        float cylinderVolume1 = Util.CalculateCylinderVolume(radius1, height1);
        if ((double) UnityEngine.Random.Range(0.0f, sphereVolume1 + cylinderVolume1) <= (double) sphereVolume1)
        {
          position = UnityEngine.Random.insideUnitSphere * radius1;
          float num = (float) (((double) UnityEngine.Random.Range(0, 2) * 2.0 - 1.0) * (double) height1 * 0.5);
          switch (capsuleCollider.direction)
          {
            case 0:
              position.x += num;
              break;
            case 1:
              position.y += num;
              break;
            case 2:
              position.z += num;
              break;
          }
        }
        else
        {
          Vector2 vector2 = UnityEngine.Random.insideUnitCircle * radius1;
          float num = UnityEngine.Random.Range(height1 * -0.5f, height1 * 0.5f);
          switch (capsuleCollider.direction)
          {
            case 0:
              position = new Vector3(num, vector2.x, vector2.y);
              break;
            case 1:
              position = new Vector3(vector2.x, num, vector2.y);
              break;
            case 2:
              position = new Vector3(vector2.x, vector2.y, num);
              break;
          }
        }
        position += capsuleCollider.center;
        break;
      case CharacterController _:
        CharacterController characterController = (CharacterController) collider;
        float radius2 = characterController.radius;
        float height2 = Mathf.Max(characterController.height - radius2, 0.0f);
        float sphereVolume2 = Util.CalculateSphereVolume(radius2);
        float cylinderVolume2 = Util.CalculateCylinderVolume(radius2, height2);
        if ((double) UnityEngine.Random.Range(0.0f, sphereVolume2 + cylinderVolume2) <= (double) sphereVolume2)
        {
          position = UnityEngine.Random.insideUnitSphere * radius2;
          float num = (float) (((double) UnityEngine.Random.Range(0, 2) * 2.0 - 1.0) * (double) height2 * 0.5);
          position.y += num;
        }
        else
        {
          Vector2 vector2 = UnityEngine.Random.insideUnitCircle * radius2;
          float y = UnityEngine.Random.Range(height2 * -0.5f, height2 * 0.5f);
          position = new Vector3(vector2.x, y, vector2.y);
        }
        position += characterController.center;
        break;
    }
    return transform.TransformPoint(position);
  }

  public static void CapsuleColliderEndCaps(
    CollisionType capsuleCollider,
    Transform entity,
    Vector3 position,
    Quaternion rotation,
    out Vector3 point0,
    out Vector3 point1)
  {
    SharedPVector3 dynamicCenter = capsuleCollider.dynamicCenter;
    Vector3 a = dynamicCenter != null ? dynamicCenter.Value : capsuleCollider.center;
    Vector3 vector3 = capsuleCollider.CapsuleColliderDirection();
    float num1 = capsuleCollider.CapsuleColliderHeightMultiplier(entity);
    float num2 = capsuleCollider.ColliderRadiusMultiplier(entity);
    point0 = MathUtility.TransformPoint(position, rotation, Vector3.Scale(a, entity.lossyScale) + vector3 * (float) (-((double) capsuleCollider.height.Value * (double) num1 * 0.5) + (double) capsuleCollider.radius * (double) num2));
    point1 = point0 + rotation * vector3 * (float) ((double) capsuleCollider.height.Value * (double) num1 - (double) capsuleCollider.radius * (double) num2 * 2.0);
  }

  public static void CapsuleColliderEndCaps(
    CapsuleCast capsuleCollider,
    Transform entity,
    Vector3 position,
    Quaternion rotation,
    out Vector3 point0,
    out Vector3 point1)
  {
    Vector3 center = capsuleCollider.center;
    Vector3 right = Vector3.right;
    float x = entity.lossyScale.x;
    float num = capsuleCollider.ColliderRadiusMultiplier(entity);
    point0 = MathUtility.TransformPoint(position, rotation, Vector3.Scale(center, entity.lossyScale) + right * (float) (-((double) capsuleCollider.height * (double) x * 0.5) + (double) capsuleCollider.radius * (double) num));
    point1 = point0 + rotation * right * (float) ((double) capsuleCollider.height * (double) x - (double) capsuleCollider.radius * (double) num * 2.0);
  }

  public static float CalculateSphereVolume(float radius) => 4.18879032f * radius * radius * radius;

  public static float CalculateCylinderVolume(float radius, float height)
  {
    return 3.14159274f * radius * radius * height;
  }

  public static bool GetEnumFromString<T>(string value, out T returnValue) where T : struct, IConvertible
  {
    returnValue = default (T);
    if (!typeof (T).IsEnum)
      throw new ArgumentException("T must be an enumerated type");
    return Enum.TryParse<T>(value, out returnValue);
  }

  public static T GetEnumFromInt<T>(int value) where T : struct, IConvertible
  {
    if (!typeof (T).IsEnum)
      throw new ArgumentException("T must be an enumerated type");
    return (T) Enum.Parse(typeof (T), Enum.GetName(typeof (T), (object) value));
  }

  public static int GetMaxNumInEnum<T>() where T : struct, IConvertible
  {
    if (!typeof (T).IsEnum)
      throw new ArgumentException("T must be an Enum type");
    int maxNumInEnum = -1;
    foreach (int num in Enum.GetValues(typeof (T)))
      maxNumInEnum = maxNumInEnum < num ? num : maxNumInEnum;
    return maxNumInEnum;
  }

  public static int EnumIntToIndex(int enumInt)
  {
    if (enumInt <= 0)
      return 0;
    if ((enumInt & enumInt - 1) == 0)
      return (int) math.log2((float) enumInt);
    LogManager.LogError($"数据不合法,num={enumInt},该接口必须是2的次方");
    return 0;
  }

  public static string ReplaceString(string oldStr, string findStr, string replaceStr)
  {
    return oldStr.Replace(findStr, replaceStr);
  }

  public static int GetMinNumInEnum<T>() where T : struct, IConvertible
  {
    if (!typeof (T).IsEnum)
      throw new ArgumentException("T must be an Enum type");
    int minNumInEnum = -1;
    foreach (int num in Enum.GetValues(typeof (T)))
      minNumInEnum = minNumInEnum > num ? num : minNumInEnum;
    return minNumInEnum;
  }

  public static float GetRandomFloat(float[] randomArray)
  {
    return randomArray == null || randomArray.Length <= 1 ? 0.0f : UnityEngine.Random.Range(randomArray[0], randomArray[randomArray.Length - 1]);
  }

  public static int GetRandomArrayIndex(int length)
  {
    if (length > 0)
      return GameFramework.Utility.Random.GetRandom(0, length);
    LogManager.LogError($"Length 长度不对 length={length}");
    return -1;
  }

  public static void RandomArrayT<T>(T[] array)
  {
    for (int index1 = array.Length - 1; index1 > 0; --index1)
    {
      int random = GameFramework.Utility.Random.GetRandom(index1 + 1);
      T[] objArray1 = array;
      int index2 = index1;
      T[] objArray2 = array;
      int num = random;
      T obj1 = array[random];
      T obj2 = array[index1];
      objArray1[index2] = obj1;
      int index3 = num;
      T obj3 = obj2;
      objArray2[index3] = obj3;
    }
  }

  public static List<T> RandomSort<T>(IReadOnlyList<T> ListT)
  {
    List<T> objList = new List<T>();
    foreach (T obj in (IEnumerable<T>) ListT)
      objList.Insert(GameFramework.Utility.Random.GetRandom(objList.Count + 1), obj);
    return objList;
  }

  public static List<T> RandomSort<T>(List<T> ListT)
  {
    List<T> objList = new List<T>();
    foreach (T obj in ListT)
      objList.Insert(GameFramework.Utility.Random.GetRandom(objList.Count + 1), obj);
    return objList;
  }

  public static List<int> RandomIndexArray(int num, int min, int max)
  {
    if (num <= 0 || max - min < num)
    {
      LogManager.LogError("随机数据不正确");
      return (List<int>) null;
    }
    List<int> intList = new List<int>();
    while (intList.Count < num)
    {
      int random = GameFramework.Utility.Random.GetRandom(min, max);
      if (!intList.Contains(random))
        intList.Add(random);
    }
    return intList;
  }

  public static int ClamArrayIndex(int index, int length)
  {
    if (length == 0 || index < 0)
    {
      Debug.LogError((object) $"[Util]=>数组长度无效 index={index}, length={length}");
      return -1;
    }
    return index >= length ? length - 1 : index;
  }

  public static bool GetSpawnerPosByRadioArray(
    Transform trans,
    float[] radius,
    ref Vector3 spawnerPos,
    bool raycastCheck = true,
    float circleCheck = 0.0f,
    float higth = 0.0f,
    bool isSkyObj = false)
  {
    for (int index = 0; index < 10; ++index)
    {
      float randomFloat = Util.GetRandomFloat(radius);
      if ((double) randomFloat > 0.0 && Util.GetSpawnerRandomPosInCircle(trans, randomFloat, ref spawnerPos, raycastCheck, circleCheck, higth, isSkyObj))
        return true;
    }
    return false;
  }

  public static float GetClampAngle(float angle)
  {
    float num = angle * ((float) Math.PI / 180f);
    return (double) num > 6.2831854820251465 ? num - 6.28318548f : num;
  }

  public static bool GetSpawnerRandomPosInCircle(
    Transform trans,
    float Radius,
    ref Vector3 spawnPos,
    bool raycastCheck = true,
    float circleCheck = 0.0f,
    float hight = 0.0f,
    bool isSkyObj = false)
  {
    Vector2[] spanPosInCircle = Util.GetSpanPosInCircle(10, Radius);
    if (spanPosInCircle == null || spanPosInCircle.Length == 0)
      return false;
    for (int index1 = 0; index1 < spanPosInCircle.Length; ++index1)
    {
      Vector3 vector3_1 = trans.position + new Vector3(spanPosInCircle[index1].x, hight, spanPosInCircle[index1].y);
      if (raycastCheck)
      {
        Collider[] colliderArray1 = Physics.OverlapSphere(vector3_1, circleCheck, -2 << LayerManager.IgnoreRaycast);
        bool flag1 = colliderArray1 != null && colliderArray1.Length != 0;
        if (flag1)
        {
          int num = 0;
          while (num < colliderArray1.Length)
            ++num;
        }
        RaycastHit hitInfo1;
        if (isSkyObj)
        {
          if (!flag1 && !Physics.Linecast(trans.transform.position, vector3_1, 1 << LayerManager.MovingPlatform))
          {
            spawnPos = vector3_1;
            return true;
          }
        }
        else if (flag1)
        {
          if (colliderArray1.Length == 1 && colliderArray1[0].gameObject.layer == LayerManager.MovingPlatform && !Util.IsContain(vector3_1, circleCheck, colliderArray1[0]))
          {
            bool flag2 = false;
            Vector3 origin = new Vector3(vector3_1.x - circleCheck, vector3_1.y, vector3_1.z - circleCheck);
            Vector3 vector3_2 = new Vector3(vector3_1.x + circleCheck, vector3_1.y, vector3_1.z + circleCheck);
            if (Physics.Raycast(new Ray(vector3_1, Vector3.down), out hitInfo1, circleCheck + 50f, 1 << LayerManager.MovingPlatform))
            {
              RaycastHit hitInfo2;
              bool flag3 = Physics.Raycast(new Ray(origin, Vector3.down), out hitInfo2, circleCheck + 50f, 1 << LayerManager.MovingPlatform);
              RaycastHit hitInfo3;
              bool flag4 = Physics.Raycast(new Ray(origin, Vector3.down), out hitInfo3, circleCheck + 50f, 1 << LayerManager.MovingPlatform);
              flag2 = (UnityEngine.Object) hitInfo1.collider == (UnityEngine.Object) colliderArray1[0] & flag3 & flag4 && (UnityEngine.Object) hitInfo2.collider == (UnityEngine.Object) colliderArray1[0] && (UnityEngine.Object) hitInfo3.collider == (UnityEngine.Object) colliderArray1[0];
            }
            if (flag2)
            {
              spawnPos = hitInfo1.point;
              return true;
            }
          }
        }
        else if (!Physics.SphereCast(vector3_1, circleCheck, Vector3.down, out hitInfo1, hight + 50f, -2 << LayerManager.IgnoreRaycast, QueryTriggerInteraction.Ignore))
        {
          if (Physics.Raycast(new Ray(vector3_1 + Vector3.down * 5f, Vector3.up), out hitInfo1, hight + 100f, 1 << LayerManager.MovingPlatform))
          {
            Collider[] colliderArray2 = Physics.OverlapSphere(hitInfo1.point, circleCheck, -2 << LayerManager.IgnoreRaycast);
            if (colliderArray2 != null && colliderArray2.Length != 0)
            {
              bool flag5 = true;
              for (int index2 = 0; index2 < colliderArray2.Length; ++index2)
              {
                if ((UnityEngine.Object) colliderArray2[index2] != (UnityEngine.Object) null && (UnityEngine.Object) colliderArray2[index2].gameObject != (UnityEngine.Object) hitInfo1.collider.gameObject)
                  flag5 = false;
              }
              if (flag5)
              {
                spawnPos = hitInfo1.point;
                return true;
              }
            }
          }
        }
        else if (hitInfo1.collider.gameObject.layer == LayerManager.MovingPlatform)
        {
          spawnPos = hitInfo1.point;
          return true;
        }
      }
      else
      {
        spawnPos = vector3_1;
        return true;
      }
    }
    return false;
  }

  public static bool IsContain(Vector3 pos, float rad, Collider obj)
  {
    Collider[] colliderArray1 = Physics.OverlapBox(pos, new Vector3(rad * 2f, 0.0f, 0.0f));
    bool flag = colliderArray1 != null && colliderArray1.Length != 0;
    if (!flag)
    {
      Collider[] colliderArray2 = Physics.OverlapBox(pos, new Vector3(0.0f, 0.0f, rad * 2f));
      flag = colliderArray2 != null && colliderArray2.Length != 0;
    }
    if (flag)
      Debug.LogFormat("<color=#f78111>[Spawner]=>检测到出生点被包含在movingplatform内部，将被舍弃,collierObj={0},pos={1}</color>", new object[2]
      {
        (object) obj.transform.name,
        (object) pos
      });
    return flag;
  }

  public static Vector3 GetSpwnerPosByAngle(Transform target, float angle, float radius)
  {
    System.Random random = new System.Random();
    Quaternion rotation1 = target.rotation;
    float num1 = UnityEngine.Random.Range(1, 11) % 2 == 0 ? angle / 2f : (float) -((double) angle / 2.0);
    float num2 = (float) random.NextDouble() * num1;
    Quaternion rotation2 = target.rotation;
    double x = (double) rotation2.eulerAngles.x;
    rotation2 = target.rotation;
    double y = (double) rotation2.eulerAngles.y + (double) num2;
    rotation2 = target.rotation;
    double z = (double) rotation2.eulerAngles.z;
    return Quaternion.Euler((float) x, (float) y, (float) z) * Vector3.forward * radius;
  }

  public static Vector2[] GetSpanPosInCircle(int count, float radius)
  {
    if (count <= 0 || (double) radius < 0.0)
    {
      Debug.LogError((object) "[Spawner]=>Parms Is Wrong");
      return (Vector2[]) null;
    }
    Vector2[] spanPosInCircle = new Vector2[count];
    System.Random random = new System.Random();
    float num1 = 6.28318548f / (float) count;
    int num2 = UnityEngine.Random.Range(1, count + 1);
    for (int index = 1; index <= count; ++index)
    {
      double num3 = (double) UnityEngine.Random.Range(0.0f, radius);
      double num4 = (double) num1 * (double) (index - 1);
      double num5 = (double) num1 * (double) index - num4;
      double num6 = random.NextDouble();
      double num7 = num4 + num5 * num6;
      Vector2 vector2 = new Vector2((float) (num3 * Math.Cos(num7)), (float) (num3 * Math.Sin(num7)));
      spanPosInCircle[index - 1] = vector2;
      ++num2;
    }
    return spanPosInCircle;
  }

  public static Vector3 GetRandomPositionInRange(Vector3 targetPosition, float radius = 15f)
  {
    float f = UnityEngine.Random.Range(0.0f, 360f) * ((float) Math.PI / 180f);
    float num = UnityEngine.Random.Range(0.0f, radius);
    Vector3 vector3 = new Vector3(Mathf.Cos(f) * num, 0.0f, Mathf.Sin(f) * num);
    return targetPosition + vector3;
  }

  public static Vector3 GetRandomPositionInSphere(Vector3 targetPosition, float radius = 15f)
  {
    Vector3 vector3 = UnityEngine.Random.insideUnitSphere * radius;
    return targetPosition + vector3;
  }

  public static void GenerateRandomPointsInRing(
    Vector3 center,
    float minDistance,
    float maxDistance,
    int count,
    ref List<Vector3> points)
  {
    if (points == null)
      points = new List<Vector3>();
    for (int index = 0; index < count; ++index)
    {
      float f = UnityEngine.Random.Range(0.0f, 6.28318548f);
      float num = Mathf.Sqrt(UnityEngine.Random.Range(minDistance * minDistance, maxDistance * maxDistance));
      float x = center.x + num * Mathf.Cos(f);
      float z = center.z + num * Mathf.Sin(f);
      points.Add(new Vector3(x, center.y, z));
    }
  }

  public static string GetChineseString(long number)
  {
    string[] strArray = new string[10]
    {
      "零",
      "一",
      "二",
      "三",
      "四",
      "五",
      "六",
      "七",
      "八",
      "九"
    };
    if (number == 0L)
      return strArray[0];
    string str = "";
    for (int y = number.ToString().Length - 1; y >= 0; --y)
    {
      int num = (int) ((double) number / Math.Pow(10.0, (double) y));
      str += strArray[num % 10];
    }
    string chineseString = Regex.Replace(Regex.Replace(str.Replace("零十", "零").Replace("零百", "零").Replace("零千", "零").Replace("亿万", "亿"), "零([万, 亿])", "$1"), "零+", "零");
    if (chineseString.StartsWith("一十"))
      chineseString = chineseString.Substring(1);
    while (chineseString.EndsWith("零"))
    {
      chineseString = chineseString.Substring(0, chineseString.Length - 1);
      if (!chineseString.EndsWith("零"))
        break;
    }
    return chineseString;
  }

  public static bool CheckObstacleLinecast(
    Vector3 startPoint,
    Vector3 endPoint,
    LayerMask _impactLayers,
    out RaycastHit hit)
  {
    return Physics.Linecast(startPoint, endPoint, out hit, (int) _impactLayers, QueryTriggerInteraction.Ignore);
  }

  public static bool CompareTwoPointDisWithMax(
    Vector3 pos1,
    Vector3 pos2,
    float maxDis,
    out float realDis)
  {
    realDis = Vector3.Distance(pos1, pos2);
    return (double) realDis > (double) maxDis;
  }

  public static bool IsPossiblyVisible(Camera camera, Vector3 targetPos)
  {
    return Util.IsPossiblyVisible(camera, targetPos, 1.2f);
  }

  public static bool IsPossiblyVisible(Camera camera, Vector3 position, float size)
  {
    if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
      return false;
    Vector3 viewportPoint = camera.WorldToViewportPoint(position);
    if ((double) viewportPoint.z < 0.0)
      return false;
    size = Mathf.Abs(size);
    float num = size - 1f;
    return (double) viewportPoint.x > -(double) num && (double) viewportPoint.x < (double) size && (double) viewportPoint.y > -(double) num && (double) viewportPoint.y < (double) size;
  }

  public static double DoubleMod(double a, double b)
  {
    int num = b != 0.0 ? (int) Math.Floor(a / b) : throw new DivideByZeroException("除数不能为零");
    return a - (double) num * b;
  }
}
