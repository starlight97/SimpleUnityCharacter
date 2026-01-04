using UnityEngine;

namespace SimpleUnityCharacter
{
    /// <summary>
    /// 몬스터(Mob) 캐릭터 구현 예시.
    /// SimpleCharacter를 상속받아 AI 동작, 어그로 시스템 등을 확장합니다.
    /// </summary>
    public class SimpleMob : SimpleCharacter
    {
        [Header("Mob Specific")]
        public float AggroRange = 5.0f;
        public SimpleCharacter CurrentAggroTarget;

        // 몬스터는 매 프레임 AI 판단 로직이 추가됨
        public override void ChainUpdate(float deltaTime)
        {
            // 예시: 주기적으로 타겟 탐색
            if (CurrentAggroTarget == null)
            {
                DetectTarget();
            }
            else
            {
                // 타겟이 있으면 추격하거나 공격 범위 체크
                float dist = Vector3.Distance(transform.position, CurrentAggroTarget.transform.position);
                if (dist > AggroRange * 1.5f)
                {
                    // 추격 포기
                    CurrentAggroTarget = null;
                    ChangeState(State.Idle);
                }
                else if (dist <= Data.AttackRange)
                {
                    ChangeState(State.Attack);
                }
                else
                {
                    SetMoveTarget(CurrentAggroTarget.transform.position);
                }
            }
            // 부모 로직(상태 업데이트) 실행
            base.ChainUpdate(deltaTime);
        }

        private void DetectTarget()
        {
            // 주변 플레이어 검색 로직 (가상)
            // Collider[] hits = Physics.OverlapSphere(transform.position, AggroRange);
            // ...
        }

        protected override void InitStates()
        {
            base.InitStates();
            // 몬스터는 기본 대기 상태를 다른 동작으로 바꿀 수 있음
            // _states[State.Idle] = new SimpleMobState_Patrol();
        }

        // 몬스터 특화 피격 처리 (오버라이드 예시)
        public override void PerformAttack()
        {
            base.PerformAttack();
            Debug.Log("[SimpleMob] 몬스터 으르렁 소리 재생");
        }
    }
}
