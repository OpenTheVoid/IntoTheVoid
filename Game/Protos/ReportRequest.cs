// Decompiled with JetBrains decompiler
// Type: Protos.ReportRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReportRequest : 
  IMessage<ReportRequest>,
  IMessage,
  IEquatable<ReportRequest>,
  IDeepCloneable<ReportRequest>
{
  private static readonly MessageParser<ReportRequest> _parser = new MessageParser<ReportRequest>((Func<ReportRequest>) (() => new ReportRequest()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int TypeFieldNumber = 2;
  private ReportType type_;
  public const int ContentFieldNumber = 3;
  private string content_ = "";
  public const int DescriptionFieldNumber = 4;
  private string description_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ReportRequest> Parser => ReportRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReportRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReportRequest()
  {
  }

  [DebuggerNonUserCode]
  public ReportRequest(ReportRequest other)
    : this()
  {
    this.uID_ = other.uID_;
    this.type_ = other.type_;
    this.content_ = other.content_;
    this.description_ = other.description_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReportRequest Clone() => new ReportRequest(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public ReportType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string Content
  {
    get => this.content_;
    set => this.content_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Description
  {
    get => this.description_;
    set => this.description_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReportRequest);

  [DebuggerNonUserCode]
  public bool Equals(ReportRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.Type == other.Type && !(this.Content != other.Content) && !(this.Description != other.Description) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.Type != ReportType.InvalidReport)
      hashCode ^= this.Type.GetHashCode();
    if (this.Content.Length != 0)
      hashCode ^= this.Content.GetHashCode();
    if (this.Description.Length != 0)
      hashCode ^= this.Description.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    if (this.Type != ReportType.InvalidReport)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Type);
    }
    if (this.Content.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Content);
    }
    if (this.Description.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Description);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.Type != ReportType.InvalidReport)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Content);
    if (this.Description.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Description);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReportRequest other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Type != ReportType.InvalidReport)
      this.Type = other.Type;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    if (other.Description.Length != 0)
      this.Description = other.Description;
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
        case 10:
          this.UID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.Type = (ReportType) input.ReadEnum();
          continue;
        case 26:
          this.Content = input.ReadString();
          continue;
        case 34:
          this.Description = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
