using UnityEngine;
using WeightlessWayfare.EntityStates;

namespace WeightlessWayfare.EntityStates.GameController
{
    public class GameSetupState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            Debug.Log("STATE: Game Setup");
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            outer.SetNextState(new GamePlayState());
        }
    }
}
