namespace SimpleUnityCharacter
{
    public class SimpleCharacterStateAttack : SimpleCharacterState
    {
        private float _attackTimer;
        private bool _hasAttacked;

        public override void Enter(SimpleCharacter character)
        {
            character.PlayAnimation("Attack");
            _attackTimer = 0f;
            _hasAttacked = false;
        }

        public override void ChainUpdate(SimpleCharacter character, float deltaTime)
        {
            // 공격 대상을 바라봄
            if (character.Target != null)
            {
                character.LookAt(character.Target.transform.position);
            }

            _attackTimer += deltaTime;

            // 특정 타이밍에 데미지 적용 (예: 0.5초)
            if (!_hasAttacked && _attackTimer >= 0.5f)
            {
                character.PerformAttack();
                _hasAttacked = true;
            }

            // 애니메이션 종료 체크 (가정)
            if (_attackTimer >= 1.0f) 
            {
                character.ChangeState(SimpleCharacter.State.Idle);
            }
        }

        public override void Exit(SimpleCharacter character)
        {
            _attackTimer = 0f;
        }
    }
}
