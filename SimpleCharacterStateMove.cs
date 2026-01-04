using UnityEngine;

namespace SimpleUnityCharacter
{
    public class SimpleCharacterStateMove : SimpleCharacterState
    {
        public override void Enter(SimpleCharacter character)
        {
            character.PlayAnimation("Move");
        }

        public override void ChainUpdate(SimpleCharacter character, float deltaTime)
        {
            // 1. 이동 처리
            character.Move(deltaTime);

            // 2. 목적지 도달 확인
            if (character.IsArrived())
            {
                // 도착 시 Idle 상태로 전환
                character.ChangeState(SimpleCharacter.State.Idle);
            }
        }

        public override void Exit(SimpleCharacter character)
        {
            // 이동 종료 시 필요한 정리 작업
        }
    }
}
