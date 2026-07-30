// Decompiled with JetBrains decompiler
// Type: Protos.Announcement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class Announcement : 
  IMessage<Announcement>,
  IMessage,
  IEquatable<Announcement>,
  IDeepCloneable<Announcement>
{
  private static readonly MessageParser<Announcement> _parser = new MessageParser<Announcement>((Func<Announcement>) (() => new Announcement()));
  private UnknownFieldSet _unknownFields;
  public const int AnnouncementIDFieldNumber = 1;
  private int announcementID_;
  public const int TitleFieldNumber = 2;
  private string title_ = "";
  public const int ContentFieldNumber = 3;
  private string content_ = "";
  public const int SendTimestampFieldNumber = 4;
  private long sendTimestamp_;
  public const int ExpireTimestampFieldNumber = 5;
  private long expireTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<Announcement> Parser => Announcement._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[177];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => Announcement.Descriptor;
  }

  [DebuggerNonUserCode]
  public Announcement()
  {
  }

  [DebuggerNonUserCode]
  public Announcement(Announcement other)
    : this()
  {
    this.announcementID_ = other.announcementID_;
    this.title_ = other.title_;
    this.content_ = other.content_;
    this.sendTimestamp_ = other.sendTimestamp_;
    this.expireTimestamp_ = other.expireTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public Announcement Clone() => new Announcement(this);

  [DebuggerNonUserCode]
  public int AnnouncementID
  {
    get => this.announcementID_;
    set => this.announcementID_ = value;
  }

  [DebuggerNonUserCode]
  public string Title
  {
    get => this.title_;
    set => this.title_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Content
  {
    get => this.content_;
    set => this.content_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long SendTimestamp
  {
    get => this.sendTimestamp_;
    set => this.sendTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long ExpireTimestamp
  {
    get => this.expireTimestamp_;
    set => this.expireTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as Announcement);

  [DebuggerNonUserCode]
  public bool Equals(Announcement other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AnnouncementID == other.AnnouncementID && !(this.Title != other.Title) && !(this.Content != other.Content) && this.SendTimestamp == other.SendTimestamp && this.ExpireTimestamp == other.ExpireTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.AnnouncementID != 0)
      hashCode1 ^= this.AnnouncementID.GetHashCode();
    if (this.Title.Length != 0)
      hashCode1 ^= this.Title.GetHashCode();
    if (this.Content.Length != 0)
      hashCode1 ^= this.Content.GetHashCode();
    long num1;
    if (this.SendTimestamp != 0L)
    {
      int num2 = hashCode1;
      num1 = this.SendTimestamp;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ExpireTimestamp != 0L)
    {
      int num3 = hashCode1;
      num1 = this.ExpireTimestamp;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AnnouncementID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.AnnouncementID);
    }
    if (this.Title.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Title);
    }
    if (this.Content.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Content);
    }
    if (this.SendTimestamp != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.SendTimestamp);
    }
    if (this.ExpireTimestamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.ExpireTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.AnnouncementID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AnnouncementID);
    if (this.Title.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Content);
    if (this.SendTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SendTimestamp);
    if (this.ExpireTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ExpireTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(Announcement other)
  {
    if (other == null)
      return;
    if (other.AnnouncementID != 0)
      this.AnnouncementID = other.AnnouncementID;
    if (other.Title.Length != 0)
      this.Title = other.Title;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    if (other.SendTimestamp != 0L)
      this.SendTimestamp = other.SendTimestamp;
    if (other.ExpireTimestamp != 0L)
      this.ExpireTimestamp = other.ExpireTimestamp;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.AnnouncementID = input.ReadInt32();
          continue;
        case 18:
          this.Title = input.ReadString();
          continue;
        case 26:
          this.Content = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.SendTimestamp = input.ReadInt64();
          continue;
        case 40:
          this.ExpireTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
