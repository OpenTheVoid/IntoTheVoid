// Decompiled with JetBrains decompiler
// Type: FileStreamDecryption
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using System.IO;
using UnityEngine;
using YooAsset;

#nullable disable
internal class FileStreamDecryption : IDecryptionServices
{
  AssetBundle IDecryptionServices.LoadAssetBundle(
    DecryptFileInfo fileInfo,
    out Stream managedStream)
  {
    BundleStream bundleStream = new BundleStream(fileInfo.FileLoadPath, FileMode.Open, FileAccess.Read, FileShare.Read);
    managedStream = (Stream) bundleStream;
    return AssetBundle.LoadFromStream((Stream) bundleStream, fileInfo.ConentCRC, FileStreamDecryption.GetManagedReadBufferSize());
  }

  AssetBundleCreateRequest IDecryptionServices.LoadAssetBundleAsync(
    DecryptFileInfo fileInfo,
    out Stream managedStream)
  {
    BundleStream bundleStream = new BundleStream(fileInfo.FileLoadPath, FileMode.Open, FileAccess.Read, FileShare.Read);
    managedStream = (Stream) bundleStream;
    return AssetBundle.LoadFromStreamAsync((Stream) bundleStream, fileInfo.ConentCRC, FileStreamDecryption.GetManagedReadBufferSize());
  }

  private static uint GetManagedReadBufferSize() => 1024 /*0x0400*/;
}
