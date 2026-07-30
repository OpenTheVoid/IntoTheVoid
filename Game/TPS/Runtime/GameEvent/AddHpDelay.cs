// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.AddHpDelay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;

using Opsive.Shared.Events;

using System;

using TPSData;



#nullable disable
namespace TPS.RunTime.GameEvent;

public class AddHpDelay : IResurgenceAddHp
{
    private CoroutineHandle? timer;
    private BeUnit _beUnit;

    public int ResurgenceOnHpChange(BeUnit beUnit, IResurgenceData data)
    {
        this._beUnit = beUnit;
        if (!this.timer.HasValue)
        {
            IResurgenceAddHp.OnResurgence(beUnit, data.State);
            Opsive.Shared.Events.EventHandler.ExecuteEvent((object)beUnit, "OnResurgenceStart");
            float precisionLevel = (float)BeUnitAttrExFunc.GetPrecisionFactor(BeUnitAttrExFunc.GetAttributeValueType(2));
            this.timer = new CoroutineHandle?(Timing.CallDelayed(data.ResurgenceTimer, (Action)(() =>
            {
                beUnit.SetAttrValue(AttributeType.CurHp, (float)((double)beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false) * (double)data.ResurgenceHp + (double)data.LockHp / (double)precisionLevel));
                this.OnResurgenceComplete(beUnit, data);
            })));
        }
        return data.LockHp;
    }

    public void OnResurgenceComplete(BeUnit beUnit, IResurgenceData data)
    {
        IResurgenceAddHp.OnResurgence(beUnit, ResurgenceState.Complete);
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object)beUnit, nameof(OnResurgenceComplete));
        if (this.timer.HasValue)
            Timing.KillCoroutines(this.timer.Value);
        this.timer = new CoroutineHandle?();
    }

    public void Stop(IResurgenceData data)
    {
        if (this._beUnit == null)
            return;
        this._beUnit.SetAttrValue(AttributeType.CurHp, (float)data.LockHp);
    }

    public bool CheckHp(int value, IResurgenceData data) => value > data.LockHp;
}