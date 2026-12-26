using Sandbox;
using System.Collections.Generic;

namespace ShadowsOfTheEmpire;

// One component on each SOTE world. A menu pickup or NPC on a Sandbox map
// never installs this. Preserve selection and charge across campaign travel.
public sealed class MapLoadout : Component
{
	readonly HashSet<PlayerController> equipped = new();
	readonly List<PlayerController> players = new();

	protected override void OnFixedUpdate()
	{
		if ( !Networking.IsHost || !MountedNpc.IsGameplay( Scene ) ) return;
		equipped.RemoveWhere( static pc => !pc.IsValid() );
		Scene.GetAll( players );
		foreach ( var pc in players )
		{
			if ( !pc.Active || pc.GetComponentInParent<IDamageable>() is not { Health: > 0 } )
			{
				equipped.Remove( pc );
				continue;
			}
			if ( equipped.Contains( pc ) || pc.GetComponentInParent<BaseInventoryComponent>() is not {} inventory ) continue;
			if ( PickupGrant.Find( inventory, 0 ).IsValid() || PickupGrant.Grant( inventory, 0 ).IsValid() )
				equipped.Add( pc );
		}
		players.Clear();
	}

	protected override void OnDisabled()
	{
		equipped.Clear();
		players.Clear();
	}
}
