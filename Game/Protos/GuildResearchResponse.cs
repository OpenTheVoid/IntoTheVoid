// Decompiled with JetBrains decompiler
// Type: Protos.GuildResearchResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildResearchResponse : 
  IMessage<GuildResearchResponse>,
  IMessage,
  IEquatable<GuildResearchResponse>,
  IDeepCloneable<GuildResearchResponse>
{
  private static readonly MessageParser<GuildResearchResponse> _parser = new MessageParser<GuildResearchResponse>((Func<GuildResearchResponse>) (() => new GuildResearchResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int TypeFieldNumber = 2;
  private int type_;
  public const int InfoFieldNumber = 3;
  private GuildResearchInfo info_;
  public const int GuildItemListFieldNumber = 4;
  private static readonly FieldCodec<GuildItem> _repeated_guildItemList_codec = FieldCodec.ForMessage<GuildItem>(34U, GuildItem.Parser);
  private readonly RepeatedField<GuildItem> guildItemList_ = new RepeatedField<GuildItem>();
  public const int UpdateInfoFieldNumber = 5;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildResearchResponse> Parser => GuildResearchResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[56];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildResearchResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildResearchResponse()
  {
  }

  [DebuggerNonUserCode]
  public GuildResearchResponse(GuildResearchResponse other)
    : this()
  {
    this.id_ = other.id_;
    this.type_ = other.type_;
    this.info_ = other.info_ != null ? other.info_.Clone() : (GuildResearchInfo) null;
    this.guildItemList_ = other.guildItemList_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildResearchResponse Clone() => new GuildResearchResponse(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public GuildResearchInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildItem> GuildItemList => this.guildItemList_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildResearchResponse);

  [DebuggerNonUserCode]
  public bool Equals(GuildResearchResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.Type == other.Type && object.Equals((object) this.Info, (object) other.Info) && this.guildItemList_.Equals(other.guildItemList_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Id != 0)
    {
      int num3 = num1;
      num2 = this.Id;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.Type != 0)
    {
      int num4 = num1;
      num2 = this.Type;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.info_ != null)
      num1 ^= this.Info.GetHashCode();
    int hashCode1 = num1 ^ this.guildItemList_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Type);
    }
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Info);
    }
    this.guildItemList_.WriteTo(output, GuildResearchResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Id != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    if (this.Type != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.info_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    int size = num + this.guildItemList_.CalculateSize(GuildResearchResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildResearchResponse other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new GuildResearchInfo();
      this.Info.MergeFrom(other.Info);
    }
    this.guildItemList_.Add((IEnumerable<GuildItem>) other.guildItemList_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.Id = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Type = input.ReadInt32();
          continue;
        case 26:
          if (this.info_ == null)
            this.Info = new GuildResearchInfo();
          input.ReadMessage((IMessage) this.Info);
          continue;
        case 34:
          this.guildItemList_.AddEntriesFrom(input, GuildResearchResponse._repeated_guildItemList_codec);
          continue;
        case 42:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
