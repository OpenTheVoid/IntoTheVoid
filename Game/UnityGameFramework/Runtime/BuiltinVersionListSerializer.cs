// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.BuiltinVersionListSerializer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace UnityGameFramework.Runtime;

public static class BuiltinVersionListSerializer
{
  private const string DefaultExtension = "dat";
  private const int CachedHashBytesLength = 4;
  private static readonly byte[] s_CachedHashBytes = new byte[4];

  private static int AssetNameToDependencyAssetNamesComparer(
    KeyValuePair<string, string[]> a,
    KeyValuePair<string, string[]> b)
  {
    return a.Key.CompareTo(b.Key);
  }

  private static int GetAssetNameIndex(
    List<KeyValuePair<string, string[]>> assetNameToDependencyAssetNames,
    string assetName)
  {
    return BuiltinVersionListSerializer.GetAssetNameIndexWithBinarySearch(assetNameToDependencyAssetNames, assetName, 0, assetNameToDependencyAssetNames.Count - 1);
  }

  private static int GetAssetNameIndexWithBinarySearch(
    List<KeyValuePair<string, string[]>> assetNameToDependencyAssetNames,
    string assetName,
    int leftIndex,
    int rightIndex)
  {
    if (leftIndex > rightIndex)
      return -1;
    int index = (leftIndex + rightIndex) / 2;
    KeyValuePair<string, string[]> dependencyAssetName = assetNameToDependencyAssetNames[index];
    if (dependencyAssetName.Key == assetName)
      return index;
    dependencyAssetName = assetNameToDependencyAssetNames[index];
    return dependencyAssetName.Key.CompareTo(assetName) > 0 ? BuiltinVersionListSerializer.GetAssetNameIndexWithBinarySearch(assetNameToDependencyAssetNames, assetName, leftIndex, index - 1) : BuiltinVersionListSerializer.GetAssetNameIndexWithBinarySearch(assetNameToDependencyAssetNames, assetName, index + 1, rightIndex);
  }

  public static LocalVersionList LocalVersionListDeserializeCallback_V0(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      int length = binaryReader.ReadInt32();
      LocalVersionList.Resource[] resourceArray = length > 0 ? new LocalVersionList.Resource[length] : (LocalVersionList.Resource[]) null;
      for (int index = 0; index < length; ++index)
      {
        string str1 = binaryReader.ReadEncryptedString(encryptBytes);
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        byte num1 = binaryReader.ReadByte();
        int num2 = binaryReader.ReadInt32();
        int num3 = binaryReader.ReadInt32();
        resourceArray[index] = new LocalVersionList.Resource(str1, str2, (string) null, num1, num2, num3);
      }
      return new LocalVersionList(resourceArray, (LocalVersionList.FileSystem[]) null);
    }
  }

  public static LocalVersionList LocalVersionListDeserializeCallback_V1(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      int length = binaryReader.Read7BitEncodedInt32();
      LocalVersionList.Resource[] resourceArray = length > 0 ? new LocalVersionList.Resource[length] : (LocalVersionList.Resource[]) null;
      for (int index = 0; index < length; ++index)
      {
        string str1 = binaryReader.ReadEncryptedString(encryptBytes);
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        string str3 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num1 = binaryReader.ReadByte();
        int num2 = binaryReader.Read7BitEncodedInt32();
        int num3 = binaryReader.ReadInt32();
        resourceArray[index] = new LocalVersionList.Resource(str1, str2, str3, num1, num2, num3);
      }
      return new LocalVersionList(resourceArray, (LocalVersionList.FileSystem[]) null);
    }
  }

  public static LocalVersionList LocalVersionListDeserializeCallback_V2(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      int length1 = binaryReader.Read7BitEncodedInt32();
      LocalVersionList.Resource[] resourceArray = length1 > 0 ? new LocalVersionList.Resource[length1] : (LocalVersionList.Resource[]) null;
      for (int index = 0; index < length1; ++index)
      {
        string str1 = binaryReader.ReadEncryptedString(encryptBytes);
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        string str3 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num1 = binaryReader.ReadByte();
        int num2 = binaryReader.Read7BitEncodedInt32();
        int num3 = binaryReader.ReadInt32();
        resourceArray[index] = new LocalVersionList.Resource(str1, str2, str3, num1, num2, num3);
      }
      int length2 = binaryReader.Read7BitEncodedInt32();
      LocalVersionList.FileSystem[] fileSystemArray = length2 > 0 ? new LocalVersionList.FileSystem[length2] : (LocalVersionList.FileSystem[]) null;
      for (int index1 = 0; index1 < length2; ++index1)
      {
        string str = binaryReader.ReadEncryptedString(encryptBytes);
        int length3 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length3 > 0 ? new int[length3] : (int[]) null;
        for (int index2 = 0; index2 < length3; ++index2)
          numArray[index2] = binaryReader.Read7BitEncodedInt32();
        fileSystemArray[index1] = new LocalVersionList.FileSystem(str, numArray);
      }
      return new LocalVersionList(resourceArray, fileSystemArray);
    }
  }

  public static bool LocalVersionListSerializeCallback_V0(
    Stream stream,
    LocalVersionList versionList)
  {
    if (!(versionList).IsValid)
      return false;
    GameFramework.Utility.Random.GetRandomBytes(BuiltinVersionListSerializer.s_CachedHashBytes);
    using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.UTF8))
    {
      binaryWriter.Write(BuiltinVersionListSerializer.s_CachedHashBytes);
      LocalVersionList.Resource[] resources = (versionList).GetResources();
      binaryWriter.Write(resources.Length);
      foreach (LocalVersionList.Resource resource in resources)
      {
        binaryWriter.WriteEncryptedString((resource).Name, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.WriteEncryptedString((resource).Variant, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.Write((resource).LoadType);
        binaryWriter.Write((resource).Length);
        binaryWriter.Write((resource).HashCode);
      }
    }
    Array.Clear((Array) BuiltinVersionListSerializer.s_CachedHashBytes, 0, 4);
    return true;
  }

  public static bool LocalVersionListSerializeCallback_V1(
    Stream stream,
    LocalVersionList versionList)
  {
    if (!(versionList).IsValid)
      return false;
    GameFramework.Utility.Random.GetRandomBytes(BuiltinVersionListSerializer.s_CachedHashBytes);
    using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.UTF8))
    {
      binaryWriter.Write(BuiltinVersionListSerializer.s_CachedHashBytes);
      LocalVersionList.Resource[] resources = (versionList).GetResources();
      binaryWriter.Write7BitEncodedInt32(resources.Length);
      foreach (LocalVersionList.Resource resource in resources)
      {
        binaryWriter.WriteEncryptedString((resource).Name, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.WriteEncryptedString((resource).Variant, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.WriteEncryptedString((resource).Extension != "dat" ? (resource).Extension : (string) null, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.Write((resource).LoadType);
        binaryWriter.Write7BitEncodedInt32((resource).Length);
        binaryWriter.Write((resource).HashCode);
      }
    }
    Array.Clear((Array) BuiltinVersionListSerializer.s_CachedHashBytes, 0, 4);
    return true;
  }

  public static bool LocalVersionListSerializeCallback_V2(
    Stream stream,
    LocalVersionList versionList)
  {
    if (!(versionList).IsValid)
      return false;
    GameFramework.Utility.Random.GetRandomBytes(BuiltinVersionListSerializer.s_CachedHashBytes);
    using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.UTF8))
    {
      binaryWriter.Write(BuiltinVersionListSerializer.s_CachedHashBytes);
      LocalVersionList.Resource[] resources = (versionList).GetResources();
      binaryWriter.Write7BitEncodedInt32(resources.Length);
      foreach (LocalVersionList.Resource resource in resources)
      {
        binaryWriter.WriteEncryptedString((resource).Name, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.WriteEncryptedString((resource).Variant, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.WriteEncryptedString((resource).Extension != "dat" ? (resource).Extension : (string) null, BuiltinVersionListSerializer.s_CachedHashBytes);
        binaryWriter.Write((resource).LoadType);
        binaryWriter.Write7BitEncodedInt32((resource).Length);
        binaryWriter.Write((resource).HashCode);
      }
      LocalVersionList.FileSystem[] fileSystems = (versionList).GetFileSystems();
      binaryWriter.Write7BitEncodedInt32(fileSystems.Length);
      foreach (LocalVersionList.FileSystem fileSystem in fileSystems)
      {
        binaryWriter.WriteEncryptedString((fileSystem).Name, BuiltinVersionListSerializer.s_CachedHashBytes);
        int[] resourceIndexes = (fileSystem).GetResourceIndexes();
        binaryWriter.Write7BitEncodedInt32(resourceIndexes.Length);
        foreach (int num in resourceIndexes)
          binaryWriter.Write7BitEncodedInt32(num);
      }
    }
    Array.Clear((Array) BuiltinVersionListSerializer.s_CachedHashBytes, 0, 4);
    return true;
  }

  public static PackageVersionList PackageVersionListDeserializeCallback_V0(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      string str1 = binaryReader.ReadEncryptedString(encryptBytes);
      int num1 = binaryReader.ReadInt32();
      int capacity = binaryReader.ReadInt32();
      PackageVersionList.Asset[] assetArray = capacity > 0 ? new PackageVersionList.Asset[capacity] : (PackageVersionList.Asset[]) null;
      int length1 = binaryReader.ReadInt32();
      PackageVersionList.Resource[] resourceArray = length1 > 0 ? new PackageVersionList.Resource[length1] : (PackageVersionList.Resource[]) null;
      string[][] strArray1 = new string[length1][];
      List<KeyValuePair<string, string[]>> assetNameToDependencyAssetNames = new List<KeyValuePair<string, string[]>>(capacity);
      for (int index1 = 0; index1 < length1; ++index1)
      {
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        string str3 = binaryReader.ReadEncryptedString(encryptBytes);
        byte num2 = binaryReader.ReadByte();
        int num3 = binaryReader.ReadInt32();
        int num4 = binaryReader.ReadInt32();
        Utility.Converter.GetBytes(num4, BuiltinVersionListSerializer.s_CachedHashBytes);
        int length2 = binaryReader.ReadInt32();
        string[] strArray2 = new string[length2];
        for (int index2 = 0; index2 < length2; ++index2)
        {
          strArray2[index2] = binaryReader.ReadEncryptedString(BuiltinVersionListSerializer.s_CachedHashBytes);
          int length3 = binaryReader.ReadInt32();
          string[] strArray3 = length3 > 0 ? new string[length3] : (string[]) null;
          for (int index3 = 0; index3 < length3; ++index3)
            strArray3[index3] = binaryReader.ReadEncryptedString(BuiltinVersionListSerializer.s_CachedHashBytes);
          assetNameToDependencyAssetNames.Add(new KeyValuePair<string, string[]>(strArray2[index2], strArray3));
        }
        strArray1[index1] = strArray2;
        resourceArray[index1] = new PackageVersionList.Resource(str2, str3, (string) null, num2, num3, num4, length2 > 0 ? new int[length2] : (int[]) null);
      }
      assetNameToDependencyAssetNames.Sort(new Comparison<KeyValuePair<string, string[]>>(BuiltinVersionListSerializer.AssetNameToDependencyAssetNamesComparer));
      Array.Clear((Array) BuiltinVersionListSerializer.s_CachedHashBytes, 0, 4);
      int num5 = 0;
      foreach (KeyValuePair<string, string[]> keyValuePair in assetNameToDependencyAssetNames)
      {
        if (keyValuePair.Value != null)
        {
          int[] numArray = new int[keyValuePair.Value.Length];
          for (int index = 0; index < keyValuePair.Value.Length; ++index)
            numArray[index] = BuiltinVersionListSerializer.GetAssetNameIndex(assetNameToDependencyAssetNames, keyValuePair.Value[index]);
          assetArray[num5++] = new PackageVersionList.Asset(keyValuePair.Key, numArray);
        }
        else
          assetArray[num5++] = new PackageVersionList.Asset(keyValuePair.Key, (int[]) null);
      }
      for (int index4 = 0; index4 < resourceArray.Length; ++index4)
      {
        int[] assetIndexes = (resourceArray[index4]).GetAssetIndexes();
        for (int index5 = 0; index5 < assetIndexes.Length; ++index5)
          assetIndexes[index5] = BuiltinVersionListSerializer.GetAssetNameIndex(assetNameToDependencyAssetNames, strArray1[index4][index5]);
      }
      int length4 = binaryReader.ReadInt32();
      PackageVersionList.ResourceGroup[] resourceGroupArray = length4 > 0 ? new PackageVersionList.ResourceGroup[length4] : (PackageVersionList.ResourceGroup[]) null;
      for (int index6 = 0; index6 < length4; ++index6)
      {
        string str4 = binaryReader.ReadEncryptedString(encryptBytes);
        int length5 = binaryReader.ReadInt32();
        int[] numArray = length5 > 0 ? new int[length5] : (int[]) null;
        for (int index7 = 0; index7 < length5; ++index7)
          numArray[index7] = (int) binaryReader.ReadUInt16();
        resourceGroupArray[index6] = new PackageVersionList.ResourceGroup(str4, numArray);
      }
      return new PackageVersionList(str1, num1, assetArray, resourceArray, (PackageVersionList.FileSystem[]) null, resourceGroupArray);
    }
  }

  public static PackageVersionList PackageVersionListDeserializeCallback_V1(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      string str1 = binaryReader.ReadEncryptedString(encryptBytes);
      int num1 = binaryReader.Read7BitEncodedInt32();
      int length1 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.Asset[] assetArray = length1 > 0 ? new PackageVersionList.Asset[length1] : (PackageVersionList.Asset[]) null;
      for (int index1 = 0; index1 < length1; ++index1)
      {
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        int length2 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length2 > 0 ? new int[length2] : (int[]) null;
        for (int index2 = 0; index2 < length2; ++index2)
          numArray[index2] = binaryReader.Read7BitEncodedInt32();
        assetArray[index1] = new PackageVersionList.Asset(str2, numArray);
      }
      int length3 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.Resource[] resourceArray = length3 > 0 ? new PackageVersionList.Resource[length3] : (PackageVersionList.Resource[]) null;
      for (int index3 = 0; index3 < length3; ++index3)
      {
        string str3 = binaryReader.ReadEncryptedString(encryptBytes);
        string str4 = binaryReader.ReadEncryptedString(encryptBytes);
        string str5 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num2 = binaryReader.ReadByte();
        int num3 = binaryReader.Read7BitEncodedInt32();
        int num4 = binaryReader.ReadInt32();
        int length4 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length4 > 0 ? new int[length4] : (int[]) null;
        for (int index4 = 0; index4 < length4; ++index4)
          numArray[index4] = binaryReader.Read7BitEncodedInt32();
        resourceArray[index3] = new PackageVersionList.Resource(str3, str4, str5, num2, num3, num4, numArray);
      }
      int length5 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.ResourceGroup[] resourceGroupArray = length5 > 0 ? new PackageVersionList.ResourceGroup[length5] : (PackageVersionList.ResourceGroup[]) null;
      for (int index5 = 0; index5 < length5; ++index5)
      {
        string str6 = binaryReader.ReadEncryptedString(encryptBytes);
        int length6 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length6 > 0 ? new int[length6] : (int[]) null;
        for (int index6 = 0; index6 < length6; ++index6)
          numArray[index6] = binaryReader.Read7BitEncodedInt32();
        resourceGroupArray[index5] = new PackageVersionList.ResourceGroup(str6, numArray);
      }
      return new PackageVersionList(str1, num1, assetArray, resourceArray, (PackageVersionList.FileSystem[]) null, resourceGroupArray);
    }
  }

  public static PackageVersionList PackageVersionListDeserializeCallback_V2(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      string str1 = binaryReader.ReadEncryptedString(encryptBytes);
      int num1 = binaryReader.Read7BitEncodedInt32();
      int length1 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.Asset[] assetArray = length1 > 0 ? new PackageVersionList.Asset[length1] : (PackageVersionList.Asset[]) null;
      for (int index1 = 0; index1 < length1; ++index1)
      {
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        int length2 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length2 > 0 ? new int[length2] : (int[]) null;
        for (int index2 = 0; index2 < length2; ++index2)
          numArray[index2] = binaryReader.Read7BitEncodedInt32();
        assetArray[index1] = new PackageVersionList.Asset(str2, numArray);
      }
      int length3 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.Resource[] resourceArray = length3 > 0 ? new PackageVersionList.Resource[length3] : (PackageVersionList.Resource[]) null;
      for (int index3 = 0; index3 < length3; ++index3)
      {
        string str3 = binaryReader.ReadEncryptedString(encryptBytes);
        string str4 = binaryReader.ReadEncryptedString(encryptBytes);
        string str5 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num2 = binaryReader.ReadByte();
        int num3 = binaryReader.Read7BitEncodedInt32();
        int num4 = binaryReader.ReadInt32();
        int length4 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length4 > 0 ? new int[length4] : (int[]) null;
        for (int index4 = 0; index4 < length4; ++index4)
          numArray[index4] = binaryReader.Read7BitEncodedInt32();
        resourceArray[index3] = new PackageVersionList.Resource(str3, str4, str5, num2, num3, num4, numArray);
      }
      int length5 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.FileSystem[] fileSystemArray = length5 > 0 ? new PackageVersionList.FileSystem[length5] : (PackageVersionList.FileSystem[]) null;
      for (int index5 = 0; index5 < length5; ++index5)
      {
        string str6 = binaryReader.ReadEncryptedString(encryptBytes);
        int length6 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length6 > 0 ? new int[length6] : (int[]) null;
        for (int index6 = 0; index6 < length6; ++index6)
          numArray[index6] = binaryReader.Read7BitEncodedInt32();
        fileSystemArray[index5] = new PackageVersionList.FileSystem(str6, numArray);
      }
      int length7 = binaryReader.Read7BitEncodedInt32();
      PackageVersionList.ResourceGroup[] resourceGroupArray = length7 > 0 ? new PackageVersionList.ResourceGroup[length7] : (PackageVersionList.ResourceGroup[]) null;
      for (int index7 = 0; index7 < length7; ++index7)
      {
        string str7 = binaryReader.ReadEncryptedString(encryptBytes);
        int length8 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length8 > 0 ? new int[length8] : (int[]) null;
        for (int index8 = 0; index8 < length8; ++index8)
          numArray[index8] = binaryReader.Read7BitEncodedInt32();
        resourceGroupArray[index7] = new PackageVersionList.ResourceGroup(str7, numArray);
      }
      return new PackageVersionList(str1, num1, assetArray, resourceArray, fileSystemArray, resourceGroupArray);
    }
  }

  public static ResourcePackVersionList ResourcePackVersionListDeserializeCallback_V0(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      int num1 = binaryReader.ReadInt32();
      long num2 = binaryReader.ReadInt64();
      int num3 = binaryReader.ReadInt32();
      int length = binaryReader.Read7BitEncodedInt32();
      ResourcePackVersionList.Resource[] resourceArray = length > 0 ? new ResourcePackVersionList.Resource[length] : (ResourcePackVersionList.Resource[]) null;
      for (int index = 0; index < length; ++index)
      {
        string str1 = binaryReader.ReadEncryptedString(encryptBytes);
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        string str3 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num4 = binaryReader.ReadByte();
        long num5 = binaryReader.Read7BitEncodedInt64();
        int num6 = binaryReader.Read7BitEncodedInt32();
        int num7 = binaryReader.ReadInt32();
        int num8 = binaryReader.Read7BitEncodedInt32();
        int num9 = binaryReader.ReadInt32();
        resourceArray[index] = new ResourcePackVersionList.Resource(str1, str2, str3, num4, num5, num6, num7, num8, num9);
      }
      return new ResourcePackVersionList(num1, num2, num3, resourceArray);
    }
  }

  public static UpdatableVersionList UpdatableVersionListDeserializeCallback_V0(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      string str1 = binaryReader.ReadEncryptedString(encryptBytes);
      int num1 = binaryReader.ReadInt32();
      int capacity = binaryReader.ReadInt32();
      UpdatableVersionList.Asset[] assetArray = capacity > 0 ? new UpdatableVersionList.Asset[capacity] : (UpdatableVersionList.Asset[]) null;
      int length1 = binaryReader.ReadInt32();
      UpdatableVersionList.Resource[] resourceArray = length1 > 0 ? new UpdatableVersionList.Resource[length1] : (UpdatableVersionList.Resource[]) null;
      string[][] strArray1 = new string[length1][];
      List<KeyValuePair<string, string[]>> assetNameToDependencyAssetNames = new List<KeyValuePair<string, string[]>>(capacity);
      for (int index1 = 0; index1 < length1; ++index1)
      {
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        string str3 = binaryReader.ReadEncryptedString(encryptBytes);
        byte num2 = binaryReader.ReadByte();
        int num3 = binaryReader.ReadInt32();
        int num4 = binaryReader.ReadInt32();
        int num5 = binaryReader.ReadInt32();
        int num6 = binaryReader.ReadInt32();
        Utility.Converter.GetBytes(num4, BuiltinVersionListSerializer.s_CachedHashBytes);
        int length2 = binaryReader.ReadInt32();
        string[] strArray2 = length2 > 0 ? new string[length2] : (string[]) null;
        for (int index2 = 0; index2 < length2; ++index2)
        {
          strArray2[index2] = binaryReader.ReadEncryptedString(BuiltinVersionListSerializer.s_CachedHashBytes);
          int length3 = binaryReader.ReadInt32();
          string[] strArray3 = length3 > 0 ? new string[length3] : (string[]) null;
          for (int index3 = 0; index3 < length3; ++index3)
            strArray3[index3] = binaryReader.ReadEncryptedString(BuiltinVersionListSerializer.s_CachedHashBytes);
          assetNameToDependencyAssetNames.Add(new KeyValuePair<string, string[]>(strArray2[index2], strArray3));
        }
        strArray1[index1] = strArray2;
        resourceArray[index1] = new UpdatableVersionList.Resource(str2, str3, (string) null, num2, num3, num4, num5, num6, length2 > 0 ? new int[length2] : (int[]) null);
      }
      assetNameToDependencyAssetNames.Sort(new Comparison<KeyValuePair<string, string[]>>(BuiltinVersionListSerializer.AssetNameToDependencyAssetNamesComparer));
      Array.Clear((Array) BuiltinVersionListSerializer.s_CachedHashBytes, 0, 4);
      int num7 = 0;
      foreach (KeyValuePair<string, string[]> keyValuePair in assetNameToDependencyAssetNames)
      {
        if (keyValuePair.Value != null)
        {
          int[] numArray = new int[keyValuePair.Value.Length];
          for (int index = 0; index < keyValuePair.Value.Length; ++index)
            numArray[index] = BuiltinVersionListSerializer.GetAssetNameIndex(assetNameToDependencyAssetNames, keyValuePair.Value[index]);
          assetArray[num7++] = new UpdatableVersionList.Asset(keyValuePair.Key, numArray);
        }
        else
          assetArray[num7++] = new UpdatableVersionList.Asset(keyValuePair.Key, (int[]) null);
      }
      for (int index4 = 0; index4 < resourceArray.Length; ++index4)
      {
        int[] assetIndexes = (resourceArray[index4]).GetAssetIndexes();
        for (int index5 = 0; index5 < assetIndexes.Length; ++index5)
          assetIndexes[index5] = BuiltinVersionListSerializer.GetAssetNameIndex(assetNameToDependencyAssetNames, strArray1[index4][index5]);
      }
      int length4 = binaryReader.ReadInt32();
      UpdatableVersionList.ResourceGroup[] resourceGroupArray = length4 > 0 ? new UpdatableVersionList.ResourceGroup[length4] : (UpdatableVersionList.ResourceGroup[]) null;
      for (int index6 = 0; index6 < length4; ++index6)
      {
        string str4 = binaryReader.ReadEncryptedString(encryptBytes);
        int length5 = binaryReader.ReadInt32();
        int[] numArray = length5 > 0 ? new int[length5] : (int[]) null;
        for (int index7 = 0; index7 < length5; ++index7)
          numArray[index7] = (int) binaryReader.ReadUInt16();
        resourceGroupArray[index6] = new UpdatableVersionList.ResourceGroup(str4, numArray);
      }
      return new UpdatableVersionList(str1, num1, assetArray, resourceArray, (UpdatableVersionList.FileSystem[]) null, resourceGroupArray);
    }
  }

  public static UpdatableVersionList UpdatableVersionListDeserializeCallback_V1(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      string str1 = binaryReader.ReadEncryptedString(encryptBytes);
      int num1 = binaryReader.Read7BitEncodedInt32();
      int length1 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.Asset[] assetArray = length1 > 0 ? new UpdatableVersionList.Asset[length1] : (UpdatableVersionList.Asset[]) null;
      for (int index1 = 0; index1 < length1; ++index1)
      {
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        int length2 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length2 > 0 ? new int[length2] : (int[]) null;
        for (int index2 = 0; index2 < length2; ++index2)
          numArray[index2] = binaryReader.Read7BitEncodedInt32();
        assetArray[index1] = new UpdatableVersionList.Asset(str2, numArray);
      }
      int length3 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.Resource[] resourceArray = length3 > 0 ? new UpdatableVersionList.Resource[length3] : (UpdatableVersionList.Resource[]) null;
      for (int index3 = 0; index3 < length3; ++index3)
      {
        string str3 = binaryReader.ReadEncryptedString(encryptBytes);
        string str4 = binaryReader.ReadEncryptedString(encryptBytes);
        string str5 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num2 = binaryReader.ReadByte();
        int num3 = binaryReader.Read7BitEncodedInt32();
        int num4 = binaryReader.ReadInt32();
        int num5 = binaryReader.Read7BitEncodedInt32();
        int num6 = binaryReader.ReadInt32();
        int length4 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length4 > 0 ? new int[length4] : (int[]) null;
        for (int index4 = 0; index4 < length4; ++index4)
          numArray[index4] = binaryReader.Read7BitEncodedInt32();
        resourceArray[index3] = new UpdatableVersionList.Resource(str3, str4, str5, num2, num3, num4, num5, num6, numArray);
      }
      int length5 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.ResourceGroup[] resourceGroupArray = length5 > 0 ? new UpdatableVersionList.ResourceGroup[length5] : (UpdatableVersionList.ResourceGroup[]) null;
      for (int index5 = 0; index5 < length5; ++index5)
      {
        string str6 = binaryReader.ReadEncryptedString(encryptBytes);
        int length6 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length6 > 0 ? new int[length6] : (int[]) null;
        for (int index6 = 0; index6 < length6; ++index6)
          numArray[index6] = binaryReader.Read7BitEncodedInt32();
        resourceGroupArray[index5] = new UpdatableVersionList.ResourceGroup(str6, numArray);
      }
      return new UpdatableVersionList(str1, num1, assetArray, resourceArray, (UpdatableVersionList.FileSystem[]) null, resourceGroupArray);
    }
  }

  public static UpdatableVersionList UpdatableVersionListDeserializeCallback_V2(Stream stream)
  {
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      byte[] encryptBytes = binaryReader.ReadBytes(4);
      string str1 = binaryReader.ReadEncryptedString(encryptBytes);
      int num1 = binaryReader.Read7BitEncodedInt32();
      int length1 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.Asset[] assetArray = length1 > 0 ? new UpdatableVersionList.Asset[length1] : (UpdatableVersionList.Asset[]) null;
      for (int index1 = 0; index1 < length1; ++index1)
      {
        string str2 = binaryReader.ReadEncryptedString(encryptBytes);
        int length2 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length2 > 0 ? new int[length2] : (int[]) null;
        for (int index2 = 0; index2 < length2; ++index2)
          numArray[index2] = binaryReader.Read7BitEncodedInt32();
        assetArray[index1] = new UpdatableVersionList.Asset(str2, numArray);
      }
      int length3 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.Resource[] resourceArray = length3 > 0 ? new UpdatableVersionList.Resource[length3] : (UpdatableVersionList.Resource[]) null;
      for (int index3 = 0; index3 < length3; ++index3)
      {
        string str3 = binaryReader.ReadEncryptedString(encryptBytes);
        string str4 = binaryReader.ReadEncryptedString(encryptBytes);
        string str5 = binaryReader.ReadEncryptedString(encryptBytes) ?? "dat";
        byte num2 = binaryReader.ReadByte();
        int num3 = binaryReader.Read7BitEncodedInt32();
        int num4 = binaryReader.ReadInt32();
        int num5 = binaryReader.Read7BitEncodedInt32();
        int num6 = binaryReader.ReadInt32();
        int length4 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length4 > 0 ? new int[length4] : (int[]) null;
        for (int index4 = 0; index4 < length4; ++index4)
          numArray[index4] = binaryReader.Read7BitEncodedInt32();
        resourceArray[index3] = new UpdatableVersionList.Resource(str3, str4, str5, num2, num3, num4, num5, num6, numArray);
      }
      int length5 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.FileSystem[] fileSystemArray = length5 > 0 ? new UpdatableVersionList.FileSystem[length5] : (UpdatableVersionList.FileSystem[]) null;
      for (int index5 = 0; index5 < length5; ++index5)
      {
        string str6 = binaryReader.ReadEncryptedString(encryptBytes);
        int length6 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length6 > 0 ? new int[length6] : (int[]) null;
        for (int index6 = 0; index6 < length6; ++index6)
          numArray[index6] = binaryReader.Read7BitEncodedInt32();
        fileSystemArray[index5] = new UpdatableVersionList.FileSystem(str6, numArray);
      }
      int length7 = binaryReader.Read7BitEncodedInt32();
      UpdatableVersionList.ResourceGroup[] resourceGroupArray = length7 > 0 ? new UpdatableVersionList.ResourceGroup[length7] : (UpdatableVersionList.ResourceGroup[]) null;
      for (int index7 = 0; index7 < length7; ++index7)
      {
        string str7 = binaryReader.ReadEncryptedString(encryptBytes);
        int length8 = binaryReader.Read7BitEncodedInt32();
        int[] numArray = length8 > 0 ? new int[length8] : (int[]) null;
        for (int index8 = 0; index8 < length8; ++index8)
          numArray[index8] = binaryReader.Read7BitEncodedInt32();
        resourceGroupArray[index7] = new UpdatableVersionList.ResourceGroup(str7, numArray);
      }
      return new UpdatableVersionList(str1, num1, assetArray, resourceArray, fileSystemArray, resourceGroupArray);
    }
  }

  public static bool UpdatableVersionListTryGetValueCallback_V0(
    Stream stream,
    string key,
    out object value)
  {
    value = (object) null;
    if (key != "InternalResourceVersion")
      return false;
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      binaryReader.BaseStream.Position += 4L;
      byte num = binaryReader.ReadByte();
      binaryReader.BaseStream.Position += (long) num;
      value = (object) binaryReader.ReadInt32();
    }
    return true;
  }

  public static bool UpdatableVersionListTryGetValueCallback_V1_V2(
    Stream stream,
    string key,
    out object value)
  {
    value = (object) null;
    if (key != "InternalResourceVersion")
      return false;
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      binaryReader.BaseStream.Position += 4L;
      byte num = binaryReader.ReadByte();
      binaryReader.BaseStream.Position += (long) num;
      value = (object) binaryReader.Read7BitEncodedInt32();
    }
    return true;
  }
}
