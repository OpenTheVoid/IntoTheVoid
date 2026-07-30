// Decompiled with JetBrains decompiler
// Type: HTTPTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using UnityEngine;

#nullable disable
public class HTTPTool
{
  private static readonly Encoding DEFAULTENCODE = Encoding.UTF8;

  public static void Upload_Request_Thread(string url, string file, CallBack<string> callBack = null)
  {
    NameValueCollection nameValueCollection = new NameValueCollection();
    new Thread(new ThreadStart(new HTTPTool.UpLoadThread()
    {
      url = url,
      files = new string[1]{ file },
      data = nameValueCollection,
      encoding = HTTPTool.DEFAULTENCODE,
      callBack = callBack
    }.Upload_Request)).Start();
  }

  public class UpLoadThread
  {
    public string url;
    public string[] files;
    public NameValueCollection data;
    public Encoding encoding;
    public CallBack<string> callBack;

    public void Upload_Request()
    {
      Debug.Log((object) ("Upload_Request " + this.url));
      try
      {
        string str = "---------------------------" + DateTime.Now.Ticks.ToString("x");
        byte[] bytes1 = Encoding.ASCII.GetBytes($"\r\n--{str}\r\n");
        byte[] bytes2 = Encoding.ASCII.GetBytes($"\r\n--{str}--\r\n");
        HttpWebRequest httpWebRequest = (HttpWebRequest) WebRequest.Create(this.url);
        httpWebRequest.ContentType = "multipart/form-data; boundary=" + str;
        httpWebRequest.Method = "POST";
        httpWebRequest.KeepAlive = true;
        httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
        httpWebRequest.Expect = (string) null;
        using (Stream requestStream = httpWebRequest.GetRequestStream())
        {
          string format1 = "Content-Disposition: form-data; name=\"{0}\"\r\n\r\n{1}";
          if (this.data != null)
          {
            foreach (string key in this.data.Keys)
            {
              requestStream.Write(bytes1, 0, bytes1.Length);
              byte[] bytes3 = this.encoding.GetBytes(string.Format(format1, (object) key, (object) this.data[key]));
              requestStream.Write(bytes3, 0, bytes3.Length);
            }
          }
          string format2 = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\nContent-Type: text/plain\r\n\r\n";
          byte[] buffer = new byte[4096 /*0x1000*/];
          for (int index = 0; index < this.files.Length; ++index)
          {
            requestStream.Write(bytes1, 0, bytes1.Length);
            byte[] bytes4 = this.encoding.GetBytes(string.Format(format2, (object) "file", (object) Path.GetFileName(this.files[index])));
            requestStream.Write(bytes4, 0, bytes4.Length);
            using (FileStream fileStream = new FileStream(this.files[index], FileMode.Open, FileAccess.Read))
            {
              int count;
              while ((count = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                requestStream.Write(buffer, 0, count);
            }
          }
          requestStream.Write(bytes2, 0, bytes2.Length);
        }
        using (StreamReader streamReader = new StreamReader(httpWebRequest.GetResponse().GetResponseStream()))
        {
          string end = streamReader.ReadToEnd();
          if (end == "ok")
          {
            Debug.Log((object) $"{this.files[0]} 上传完成 {end}");
            if (this.callBack == null)
              return;
            this.callBack($"{this.files[0]}上传完成 {end}");
          }
          else
          {
            Debug.Log((object) $"{this.files[0]}上传失败 {end}");
            if (this.callBack == null)
              return;
            this.callBack($"{this.files[0]}上传失败 {end}");
          }
        }
      }
      catch (Exception ex)
      {
        Debug.Log((object) $"{this.files[0]}上传失败 \n{ex.ToString()}");
        if (this.callBack == null)
          return;
        this.callBack($"{this.files[0]}上传失败 \n{ex.ToString()}");
      }
    }
  }
}
