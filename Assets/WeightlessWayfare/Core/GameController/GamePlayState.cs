using UnityEngine;
using WeightlessWayfare.EntityStates;

namespace WeightlessWayfare.EntityStates.GameController
{
    public class GamePlayState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            Debug.Log("STATE: Game Play");
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }
    }
}
