// Decompiled with JetBrains decompiler
// Type: Protos.AnnouncementInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AnnouncementInfo : 
  IMessage<AnnouncementInfo>,
  IMessage,
  IEquatable<AnnouncementInfo>,
  IDeepCloneable<AnnouncementInfo>
{
  private static readonly MessageParser<AnnouncementInfo> _parser = new MessageParser<AnnouncementInfo>((Func<AnnouncementInfo>) (() => new AnnouncementInfo()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int TitleFieldNumber = 2;
  private string title_ = "";
  public const int ContentFieldNumber = 3;
  private string content_ = "";
  public const int VersionFieldNumber = 4;
  private string version_ = "";
  public const int SendTimestampFieldNumber = 5;
  private long sendTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<AnnouncementInfo> Parser => AnnouncementInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[179];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AnnouncementInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AnnouncementInfo()
  {
  }

  [DebuggerNonUserCode]
  public AnnouncementInfo(AnnouncementInfo other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.title_ = other.title_;
    this.content_ = other.content_;
    this.version_ = other.version_;
    this.sendTimestamp_ = other.sendTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AnnouncementInfo Clone() => new AnnouncementInfo(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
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
  public string Version
  {
    get => this.version_;
    set => this.version_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long SendTimestamp
  {
    get => this.sendTimestamp_;
    set => this.sendTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AnnouncementInfo);

  [DebuggerNonUserCode]
  public bool Equals(AnnouncementInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && !(this.Title != other.Title) && !(this.Content != other.Content) && !(this.Version != other.Version) && this.SendTimestamp == other.SendTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SeqID != 0)
      hashCode ^= this.SeqID.GetHashCode();
    if (this.Title.Length != 0)
      hashCode ^= this.Title.GetHashCode();
    if (this.Content.Length != 0)
      hashCode ^= this.Content.GetHashCode();
    if (this.Version.Length != 0)
      hashCode ^= this.Version.GetHashCode();
    if (this.SendTimestamp != 0L)
      hashCode ^= this.SendTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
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
    if (this.Version.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Version);
    }
    if (this.SendTimestamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.SendTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.Title.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Content);
    if (this.Version.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Version);
    if (this.SendTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SendTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AnnouncementInfo other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.Title.Length != 0)
      this.Title = other.Title;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    if (other.Version.Length != 0)
      this.Version = other.Version;
    if (other.SendTimestamp != 0L)
      this.SendTimestamp = other.SendTimestamp;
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
          this.SeqID = input.ReadInt32();
          continue;
        case 18:
          this.Title = input.ReadString();
          continue;
        case 26:
          this.Content = input.ReadString();
          continue;
        case 34:
          this.Version = input.ReadString();
          continue;
        case 40:
          this.SendTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
