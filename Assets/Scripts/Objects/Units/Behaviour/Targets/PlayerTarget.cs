using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public class PlayerTarget : Target
    {
        private Player _player;

        public PlayerTarget(Player player)
        {
            _player = player;
        }

        public override bool IsValid()
        {
            return _player.Stats.IsAlive();
        }

        public override Vector2 Point()
        {
            return _player.transform.position;
        }

        public override Tile Tile()
        {
            return _player.CurrentTile;
        }
    }
}