// Decompiled with JetBrains decompiler
// Type: Protos.SearchGuildInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SearchGuildInfoRequest : 
  IMessage<SearchGuildInfoRequest>,
  IMessage,
  IEquatable<SearchGuildInfoRequest>,
  IDeepCloneable<SearchGuildInfoRequest>
{
  private static readonly MessageParser<SearchGuildInfoRequest> _parser = new MessageParser<SearchGuildInfoRequest>((Func<SearchGuildInfoRequest>) (() => new SearchGuildInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NameFieldNumber = 1;
  private string name_ = "";
  public const int GuildIDFieldNumber = 2;
  private int guildID_;
  public const int JoinTypeFieldNumber = 3;
  private int joinType_;
  public const int PolicyFieldNumber = 4;
  private int policy_;
  public const int ScaleLvFieldNumber = 5;
  private int scaleLv_;
  public const int PageFieldNumber = 6;
  private int page_;

  [DebuggerNonUserCode]
  public static MessageParser<SearchGuildInfoRequest> Parser => SearchGuildInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchGuildInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchGuildInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public SearchGuildInfoRequest(SearchGuildInfoRequest other)
    : this()
  {
    this.name_ = other.name_;
    this.guildID_ = other.guildID_;
    this.joinType_ = other.joinType_;
    this.policy_ = other.policy_;
    this.scaleLv_ = other.scaleLv_;
    this.page_ = other.page_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchGuildInfoRequest Clone() => new SearchGuildInfoRequest(this);

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int GuildID
  {
    get => this.guildID_;
    set => this.guildID_ = value;
  }

  [DebuggerNonUserCode]
  public int JoinType
  {
    get => this.joinType_;
    set => this.joinType_ = value;
  }

  [DebuggerNonUserCode]
  public int Policy
  {
    get => this.policy_;
    set => this.policy_ = value;
  }

  [DebuggerNonUserCode]
  public int ScaleLv
  {
    get => this.scaleLv_;
    set => this.scaleLv_ = value;
  }

  [DebuggerNonUserCode]
  public int Page
  {
    get => this.page_;
    set => this.page_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SearchGuildInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(SearchGuildInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Name != other.Name) && this.GuildID == other.GuildID && this.JoinType == other.JoinType && this.Policy == other.Policy && this.ScaleLv == other.ScaleLv && this.Page == other.Page && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Name.Length != 0)
      hashCode ^= this.Name.GetHashCode();
    if (this.GuildID != 0)
      hashCode ^= this.GuildID.GetHashCode();
    if (this.JoinType != 0)
      hashCode ^= this.JoinType.GetHashCode();
    if (this.Policy != 0)
      hashCode ^= this.Policy.GetHashCode();
    if (this.ScaleLv != 0)
      hashCode ^= this.ScaleLv.GetHashCode();
    if (this.Page != 0)
      hashCode ^= this.Page.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Name);
    }
    if (this.GuildID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.GuildID);
    }
    if (this.JoinType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.JoinType);
    }
    if (this.Policy != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Policy);
    }
    if (this.ScaleLv != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.ScaleLv);
    }
    if (this.Page != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Page);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.GuildID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GuildID);
    if (this.JoinType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.JoinType);
    if (this.Policy != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Policy);
    if (this.ScaleLv != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ScaleLv);
    if (this.Page != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Page);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchGuildInfoRequest other)
  {
    if (other == null)
      return;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.GuildID != 0)
      this.GuildID = other.GuildID;
    if (other.JoinType != 0)
      this.JoinType = other.JoinType;
    if (other.Policy != 0)
      this.Policy = other.Policy;
    if (other.ScaleLv != 0)
      this.ScaleLv = other.ScaleLv;
    if (other.Page != 0)
      this.Page = other.Page;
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
          this.Name = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.GuildID = input.ReadInt32();
          continue;
        case 24:
          this.JoinType = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Policy = input.ReadInt32();
          continue;
        case 40:
          this.ScaleLv = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.Page = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
