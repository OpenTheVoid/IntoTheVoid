// Decompiled with JetBrains decompiler
// Type: Protos.GuildPointRankData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildPointRankData : 
  IMessage<GuildPointRankData>,
  IMessage,
  IEquatable<GuildPointRankData>,
  IDeepCloneable<GuildPointRankData>
{
  private static readonly MessageParser<GuildPointRankData> _parser = new MessageParser<GuildPointRankData>((Func<GuildPointRankData>) (() => new GuildPointRankData()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int NameFieldNumber = 2;
  private string name_ = "";
  public const int ValueFieldNumber = 3;
  private int value_;
  public const int IconFieldNumber = 4;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 5;
  private string iconFrame_ = "";
  public const int RankFieldNumber = 6;
  private int rank_;
  public const int PositionFieldNumber = 7;
  private GuildPositionType position_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildPointRankData> Parser => GuildPointRankData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[47];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildPointRankData.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildPointRankData()
  {
  }

  [DebuggerNonUserCode]
  public GuildPointRankData(GuildPointRankData other)
    : this()
  {
    this.uID_ = other.uID_;
    this.name_ = other.name_;
    this.value_ = other.value_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.rank_ = other.rank_;
    this.position_ = other.position_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildPointRankData Clone() => new GuildPointRankData(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Value
  {
    get => this.value_;
    set => this.value_ = value;
  }

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string IconFrame
  {
    get => this.iconFrame_;
    set => this.iconFrame_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public GuildPositionType Position
  {
    get => this.position_;
    set => this.position_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildPointRankData);

  [DebuggerNonUserCode]
  public bool Equals(GuildPointRankData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && !(this.Name != other.Name) && this.Value == other.Value && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && this.Rank == other.Rank && this.Position == other.Position && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.Name.Length != 0)
      hashCode ^= this.Name.GetHashCode();
    if (this.Value != 0)
      hashCode ^= this.Value.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode ^= this.IconFrame.GetHashCode();
    if (this.Rank != 0)
      hashCode ^= this.Rank.GetHashCode();
    if (this.Position != GuildPositionType.InvalidPos)
      hashCode ^= this.Position.GetHashCode();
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
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Name);
    }
    if (this.Value != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Value);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.IconFrame);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Rank);
    }
    if (this.Position != GuildPositionType.InvalidPos)
    {
      output.WriteRawTag((byte) 56);
      output.WriteEnum((int) this.Position);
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
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.Value != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Value);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.Rank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this.Position != GuildPositionType.InvalidPos)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Position);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildPointRankData other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.Value != 0)
      this.Value = other.Value;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Position != GuildPositionType.InvalidPos)
      this.Position = other.Position;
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
        case 18:
          this.Name = input.ReadString();
          continue;
        case 24:
          this.Value = input.ReadInt32();
          continue;
        case 34:
          this.Icon = input.ReadString();
          continue;
        case 42:
          this.IconFrame = input.ReadString();
          continue;
        case 48 /*0x30*/:
          this.Rank = input.ReadInt32();
          continue;
        case 56:
          this.Position = (GuildPositionType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
