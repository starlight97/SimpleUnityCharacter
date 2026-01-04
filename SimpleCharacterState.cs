namespace SimpleUnityCharacter
{
    /// <summary>
    /// 캐릭터 상태의 기본형 (State Pattern)
    /// 모든 상태는 이 클래스를 상속받아 구현합니다.
    /// </summary>
    public abstract class SimpleCharacterState
    {
        /// <summary>
        /// 상태 진입 시 호출
        /// </summary>
        public abstract void Enter(SimpleCharacter character);

        /// <summary>
        /// 매 프레임 호출 (Update)
        /// </summary>
        public abstract void ChainUpdate(SimpleCharacter character, float deltaTime);

        /// <summary>
        /// 상태 종료 시 호출
        /// </summary>
        public abstract void Exit(SimpleCharacter character);

        /// <summary>
        /// 데미지 피격 시 처리 (선택적 구현)
        /// </summary>
        public virtual void OnHit(SimpleCharacter character, float damage)
        {
            // 기본 동작: 피격 애니메이션 재생 등
        }
    }
}
