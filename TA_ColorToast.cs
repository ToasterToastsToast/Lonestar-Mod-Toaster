using System.Collections.Generic;
using Tool.Database;
using UnityEngine.Events;

public class TA_ColorToast : TalentSkill, IProcessInitedPre
{
	public override void InitNormalSkill()
	{
		base.InitNormalSkill();
		Singleton<EventCenter>.Instance().AddEventListener(EventName.processInitedPre, (UnityAction)((IProcessInitedPre)this).OnProcessInitedPre);
	}

	public override void RemoveNormalSkill()
	{
		base.RemoveNormalSkill();
		Singleton<EventCenter>.Instance().RemoveEventListener(EventName.processInitedPre, (UnityAction)((IProcessInitedPre)this).OnProcessInitedPre);
	}

	public void OnProcessInitedPre()
	{
		List<PowerColorWeight> list = new List<PowerColorWeight>(Singleton<ShipDatasManager>.Instance().currentPlayerShipData.powerColorWeights);
		foreach (PowerColorWeight item in list)
		{
			Singleton<ShipDatasManager>.Instance().currentPlayerShipData.RemovePowerColorWeight(item);
		}
		Singleton<ShipDatasManager>.Instance().currentPlayerShipData.AddPowerColorWeight(PowerColor.Purple);
		Singleton<ShipDatasManager>.Instance().currentPlayerShipData.AddPowerColorWeight(PowerColor.Purple);
	}
}