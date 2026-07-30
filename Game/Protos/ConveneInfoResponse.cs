// Decompiled with JetBrains decompiler
// Type: Protos.ConveneInfoResponse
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

public sealed class ConveneInfoResponse : 
  IMessage<ConveneInfoResponse>,
  IMessage,
  IEquatable<ConveneInfoResponse>,
  IDeepCloneable<ConveneInfoResponse>
{
  private static readonly MessageParser<ConveneInfoResponse> _parser = new MessageParser<ConveneInfoResponse>((Func<ConveneInfoResponse>) (() => new ConveneInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MyInviteCodeFieldNumber = 1;
  private string myInviteCode_ = "";
  public const int CalledUsersFieldNumber = 2;
  private static readonly MapField<string, CalledUserInfo>.Codec _map_calledUsers_codec = new MapField<string, CalledUserInfo>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForMessage<CalledUserInfo>(18U, CalledUserInfo.Parser), 18U);
  private readonly MapField<string, CalledUserInfo> calledUsers_ = new MapField<string, CalledUserInfo>();
  public const int MissionIDsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_missionIDs_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> missionIDs_ = new RepeatedField<int>();
  public const int MissionDataFieldNumber = 4;
  private static readonly FieldCodec<Protos.MissionData> _repeated_missionData_codec = FieldCodec.ForMessage<Protos.MissionData>(34U, Protos.MissionData.Parser);
  private readonly RepeatedField<Protos.MissionData> missionData_ = new RepeatedField<Protos.MissionData>();
  public const int ConveneFlagFieldNumber = 5;
  private int conveneFlag_;
  public const int ConvenerUIDFieldNumber = 6;
  private string convenerUID_ = "";
  public const int ConvenerNameFieldNumber = 7;
  private string convenerName_ = "";
  public const int ConvenerIconFieldNumber = 8;
  private string convenerIcon_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ConveneInfoResponse> Parser => ConveneInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ConveneInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ConveneInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ConveneInfoResponse(ConveneInfoResponse other)
    : this()
  {
    this.myInviteCode_ = other.myInviteCode_;
    this.calledUsers_ = other.calledUsers_.Clone();
    this.missionIDs_ = other.missionIDs_.Clone();
    this.missionData_ = other.missionData_.Clone();
    this.conveneFlag_ = other.conveneFlag_;
    this.convenerUID_ = other.convenerUID_;
    this.convenerName_ = other.convenerName_;
    this.convenerIcon_ = other.convenerIcon_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ConveneInfoResponse Clone() => new ConveneInfoResponse(this);

  [DebuggerNonUserCode]
  public string MyInviteCode
  {
    get => this.myInviteCode_;
    set => this.myInviteCode_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<string, CalledUserInfo> CalledUsers => this.calledUsers_;

  [DebuggerNonUserCode]
  public RepeatedField<int> MissionIDs => this.missionIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.MissionData> MissionData => this.missionData_;

  [DebuggerNonUserCode]
  public int ConveneFlag
  {
    get => this.conveneFlag_;
    set => this.conveneFlag_ = value;
  }

  [DebuggerNonUserCode]
  public string ConvenerUID
  {
    get => this.convenerUID_;
    set => this.convenerUID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string ConvenerName
  {
    get => this.convenerName_;
    set => this.convenerName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string ConvenerIcon
  {
    get => this.convenerIcon_;
    set => this.convenerIcon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ConveneInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ConveneInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.MyInviteCode != other.MyInviteCode) && this.CalledUsers.Equals(other.CalledUsers) && this.missionIDs_.Equals(other.missionIDs_) && this.missionData_.Equals(other.missionData_) && this.ConveneFlag == other.ConveneFlag && !(this.ConvenerUID != other.ConvenerUID) && !(this.ConvenerName != other.ConvenerName) && !(this.ConvenerIcon != other.ConvenerIcon) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.MyInviteCode.Length != 0)
      num ^= this.MyInviteCode.GetHashCode();
    int hashCode = num ^ this.CalledUsers.GetHashCode() ^ this.missionIDs_.GetHashCode() ^ this.missionData_.GetHashCode();
    if (this.ConveneFlag != 0)
      hashCode ^= this.ConveneFlag.GetHashCode();
    if (this.ConvenerUID.Length != 0)
      hashCode ^= this.ConvenerUID.GetHashCode();
    if (this.ConvenerName.Length != 0)
      hashCode ^= this.ConvenerName.GetHashCode();
    if (this.ConvenerIcon.Length != 0)
      hashCode ^= this.ConvenerIcon.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MyInviteCode.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.MyInviteCode);
    }
    this.calledUsers_.WriteTo(output, ConveneInfoResponse._map_calledUsers_codec);
    this.missionIDs_.WriteTo(output, ConveneInfoResponse._repeated_missionIDs_codec);
    this.missionData_.WriteTo(output, ConveneInfoResponse._repeated_missionData_codec);
    if (this.ConveneFlag != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.ConveneFlag);
    }
    if (this.ConvenerUID.Length != 0)
    {
      output.WriteRawTag((byte) 50);
      output.WriteString(this.ConvenerUID);
    }
    if (this.ConvenerName.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.ConvenerName);
    }
    if (this.ConvenerIcon.Length != 0)
    {
      output.WriteRawTag((byte) 66);
      output.WriteString(this.ConvenerIcon);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.MyInviteCode.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.MyInviteCode);
    int size = num + this.calledUsers_.CalculateSize(ConveneInfoResponse._map_calledUsers_codec) + this.missionIDs_.CalculateSize(ConveneInfoResponse._repeated_missionIDs_codec) + this.missionData_.CalculateSize(ConveneInfoResponse._repeated_missionData_codec);
    if (this.ConveneFlag != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ConveneFlag);
    if (this.ConvenerUID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ConvenerUID);
    if (this.ConvenerName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ConvenerName);
    if (this.ConvenerIcon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ConvenerIcon);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ConveneInfoResponse other)
  {
    if (other == null)
      return;
    if (other.MyInviteCode.Length != 0)
      this.MyInviteCode = other.MyInviteCode;
    this.calledUsers_.Add((IDictionary<string, CalledUserInfo>) other.calledUsers_);
    this.missionIDs_.Add((IEnumerable<int>) other.missionIDs_);
    this.missionData_.Add((IEnumerable<Protos.MissionData>) other.missionData_);
    if (other.ConveneFlag != 0)
      this.ConveneFlag = other.ConveneFlag;
    if (other.ConvenerUID.Length != 0)
      this.ConvenerUID = other.ConvenerUID;
    if (other.ConvenerName.Length != 0)
      this.ConvenerName = other.ConvenerName;
    if (other.ConvenerIcon.Length != 0)
      this.ConvenerIcon = other.ConvenerIcon;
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
          this.MyInviteCode = input.ReadString();
          continue;
        case 18:
          this.calledUsers_.AddEntriesFrom(input, ConveneInfoResponse._map_calledUsers_codec);
          continue;
        case 24:
        case 26:
          this.missionIDs_.AddEntriesFrom(input, ConveneInfoResponse._repeated_missionIDs_codec);
          continue;
        case 34:
          this.missionData_.AddEntriesFrom(input, ConveneInfoResponse._repeated_missionData_codec);
          continue;
        case 40:
          this.ConveneFlag = input.ReadInt32();
          continue;
        case 50:
          this.ConvenerUID = input.ReadString();
          continue;
        case 58:
          this.ConvenerName = input.ReadString();
          continue;
        case 66:
          this.ConvenerIcon = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
