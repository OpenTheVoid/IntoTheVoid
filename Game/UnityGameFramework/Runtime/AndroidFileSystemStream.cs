// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.AndroidFileSystemStream
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.FileSystem;
using System;
using System.IO;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class AndroidFileSystemStream : FileSystemStream
{
  private static readonly string SplitFlag = "!/assets/";
  private static readonly int SplitFlagLength = AndroidFileSystemStream.SplitFlag.Length;
  private static readonly AndroidJavaObject s_AssetManager = (AndroidJavaObject) null;
  private static readonly IntPtr s_InternalReadMethodId = IntPtr.Zero;
  private static readonly jvalue[] s_InternalReadArgs = (jvalue[]) null;
  private readonly AndroidJavaObject m_FileStream;
  private readonly IntPtr m_FileStreamRawObject;

  static AndroidFileSystemStream()
  {
    AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
    AndroidJavaObject androidJavaObject = androidJavaClass != null ? androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity") : throw new GameFrameworkException("Unity player is invalid.");
    AndroidFileSystemStream.s_AssetManager = (androidJavaObject != null ? androidJavaObject.Call<AndroidJavaObject>("getAssets", Array.Empty<object>()) : throw new GameFrameworkException("Current activity is invalid.")) ?? throw new GameFrameworkException("Asset manager is invalid.");
    IntPtr javaClass = AndroidJNI.FindClass("java/io/InputStream");
    AndroidFileSystemStream.s_InternalReadMethodId = AndroidJNIHelper.GetMethodID(javaClass, "read", "([BII)I");
    AndroidFileSystemStream.s_InternalReadArgs = new jvalue[3];
    AndroidJNI.DeleteLocalRef(javaClass);
    androidJavaObject.Dispose();
    androidJavaClass.Dispose();
  }

  public AndroidFileSystemStream(string fullPath, FileSystemAccess access, bool createNew)
  {
    if (string.IsNullOrEmpty(fullPath))
      throw new GameFrameworkException("Full path is invalid.");
    if (access != (FileSystemAccess)1)
      throw new GameFrameworkException (GameFramework.Utility.Text.Format<FileSystemAccess>("'{0}' is not supported in AndroidFileSystemStream.", access));
    if (createNew)
      throw new GameFrameworkException("Create new is not supported in AndroidFileSystemStream.");
    int num = fullPath.LastIndexOf(AndroidFileSystemStream.SplitFlag, StringComparison.Ordinal);
    if (num < 0)
      throw new GameFrameworkException("Can not find split flag in full path.");
    this.m_FileStream = this.InternalOpen(fullPath.Substring(num + AndroidFileSystemStream.SplitFlagLength));
    this.m_FileStreamRawObject = this.m_FileStream != null ? this.m_FileStream.GetRawObject() : throw new GameFrameworkException (GameFramework.Utility.Text.Format<string>("Open file '{0}' from Android asset manager failure.", fullPath));
  }

  protected override long Position
  {
    get
    {
      throw new GameFrameworkException("Get position is not supported in AndroidFileSystemStream.");
    }
    set => Seek(value, SeekOrigin.Begin);
  }

  protected override long Length => (long) this.InternalAvailable();

  protected override void SetLength(long length)
  {
    throw new GameFrameworkException("SetLength is not supported in AndroidFileSystemStream.");
  }

  protected override void Seek(long offset, SeekOrigin origin)
  {
    switch (origin)
    {
      case SeekOrigin.Begin:
        this.InternalReset();
        break;
      case SeekOrigin.End:
        Seek(Length + offset, SeekOrigin.Begin);
        return;
    }
    long num;
    for (; offset > 0L; offset -= num)
    {
      num = this.InternalSkip(offset);
      if (num < 0L)
        break;
    }
  }

  protected override int ReadByte() => this.InternalRead();

  protected override int Read(byte[] buffer, int startIndex, int length)
  {
    byte[] result = (byte[]) null;
    int length1 = this.InternalRead(length, out result);
    Array.Copy((Array) result, 0, (Array) buffer, startIndex, length1);
    return length1;
  }

  protected override void WriteByte(byte value)
  {
    throw new GameFrameworkException("WriteByte is not supported in AndroidFileSystemStream.");
  }

  protected override void Write(byte[] buffer, int startIndex, int length)
  {
    throw new GameFrameworkException("Write is not supported in AndroidFileSystemStream.");
  }

  protected override void Flush()
  {
    throw new GameFrameworkException("Flush is not supported in AndroidFileSystemStream.");
  }

  protected override void Close()
  {
    this.InternalClose();
    this.m_FileStream.Dispose();
  }

  private AndroidJavaObject InternalOpen(string fileName)
  {
    return AndroidFileSystemStream.s_AssetManager.Call<AndroidJavaObject>("open", new object[1]
    {
      (object) fileName
    });
  }

  private int InternalAvailable()
  {
    return this.m_FileStream.Call<int>("available", Array.Empty<object>());
  }

  private void InternalClose() => this.m_FileStream.Call("close", Array.Empty<object>());

  private int InternalRead() => this.m_FileStream.Call<int>("read", Array.Empty<object>());

  private int InternalRead(int length, out byte[] result)
  {
    IntPtr array = AndroidJNI.NewByteArray(length);
    int num1 = 0;
    int num2;
    for (int index = length; index > 0; index -= num2)
    {
      jvalue[] internalReadArgs1 = AndroidFileSystemStream.s_InternalReadArgs;
      jvalue jvalue1 = new jvalue();
      jvalue1.l = array;
      jvalue jvalue2 = jvalue1;
      internalReadArgs1[0] = jvalue2;
      jvalue[] internalReadArgs2 = AndroidFileSystemStream.s_InternalReadArgs;
      jvalue1 = new jvalue();
      jvalue1.i = num1;
      jvalue jvalue3 = jvalue1;
      internalReadArgs2[1] = jvalue3;
      jvalue[] internalReadArgs3 = AndroidFileSystemStream.s_InternalReadArgs;
      jvalue1 = new jvalue();
      jvalue1.i = index;
      jvalue jvalue4 = jvalue1;
      internalReadArgs3[2] = jvalue4;
      num2 = AndroidJNI.CallIntMethod(this.m_FileStreamRawObject, AndroidFileSystemStream.s_InternalReadMethodId, AndroidFileSystemStream.s_InternalReadArgs);
      if (num2 > 0)
        num1 += num2;
      else
        break;
    }
    result = AndroidJNI.FromByteArray(array);
    AndroidJNI.DeleteLocalRef(array);
    return num1;
  }

  private void InternalReset() => this.m_FileStream.Call("reset", Array.Empty<object>());

  private long InternalSkip(long offset)
  {
    return this.m_FileStream.Call<long>("skip", new object[1]
    {
      (object) offset
    });
  }
}
