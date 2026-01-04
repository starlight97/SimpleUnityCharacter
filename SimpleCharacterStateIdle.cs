using UnityEngine;

namespace SimpleUnityCharacter
{
    public class SimpleCharacterStateIdle : SimpleCharacterState
    {
        public override void Enter(SimpleCharacter character)
        {
            character.PlayAnimation("Idle");
        }

        public override void ChainUpdate(SimpleCharacter character, float deltaTime)
        {
            // Idle 로직: 주변 적 탐색 등
        }

        public override void Exit(SimpleCharacter character)
        {
        }
    }
}
