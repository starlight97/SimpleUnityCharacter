using UnityEngine;

namespace SimpleUnityCharacter
{
    /// <summary>
    /// 영웅(Player) 캐릭터 구현 예시.
    /// SimpleCharacter를 상속받아 플레이어 특화 기능(입력, 마나 등)을 확장합니다.
    /// </summary>
    public class SimpleHero : SimpleCharacter
    {
        [Header("Hero Specific")]
        public float MaxMp;
        public float CurMp;

        public override void ChainUpdate(float deltaTime)
        {
            HandleInput();
            base.ChainUpdate(deltaTime);
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                // 공격 입력
                AttackInput();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                // 이동 입력 (Raycast etc.)
                // SetMoveTarget(...);
            }
        }

        private void AttackInput()
        {
            // 영웅만의 공격 로직 혹은 스킬 사용
            Debug.Log("[SimpleHero] Player Input: Attack");
            ChangeState(State.Attack);
        }

        // 영웅 특화 상태 초기화
        protected override void InitStates()
        {
            base.InitStates();
            // 예시: 영웅만 사용하는 스킬 상태 추가
            // _states.Add(State.Skill, new SimpleHeroState_Skill());
            
            // 또는 기본 공격 상태를 영웅 전용으로 교체
            // _states[State.Attack] = new SimpleHeroState_Attack();
        }

        // 영웅 특화 메서드
        public void RecoverMp(float amount)
        {
            CurMp = Mathf.Min(CurMp + amount, MaxMp);
        }
    }
}
