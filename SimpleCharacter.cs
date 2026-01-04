using System.Collections.Generic;
using UnityEngine;

namespace SimpleUnityCharacter
{
    /// <summary>
    /// 캐릭터의 기본 동작을 관리하는 메인 클래스.
    /// State Pattern을 사용하여 상태별 로직을 분리하였습니다.
    /// </summary>
    public class SimpleCharacter : MonoBehaviour
    {
        public enum State
        {
            Idle,
            Move,
            Attack,
            Die
        }

        #region Fields & Properties

        [Header("Settings")]
        [SerializeField] private SimpleCharacterData _data;

        // State Machine
        protected Dictionary<State, SimpleCharacterState> _states = new Dictionary<State, SimpleCharacterState>();
        protected SimpleCharacterState _currentState;
        
        // Runtime Data
        public SimpleCharacter Target { get; private set; }
        private Vector3 _moveDestPos;

        public SimpleCharacterData Data => _data;

        #endregion

        #region Lifecycle Methods (Manual Control)
        
        /// <summary>
        /// Awake/Start 대체. 생성 및 초기화 시 호출
        /// </summary>
        public virtual void Init()
        {
            InitStates();
            // 초기 상태 진입
            ChangeState(State.Idle);
        }

        /// <summary>
        /// Update 대체. 매 프레임 외부(Manager 등)에서 호출
        /// </summary>
        public virtual void ChainUpdate(float deltaTime)
        {
            // 현재 상태의 Update 로직 실행
            _currentState?.ChainUpdate(this, deltaTime);
        }

        /// <summary>
        /// Destroy 대체. 해제 및 종료 시 호출
        /// </summary>
        public virtual void Clear()
        {
            _currentState?.Exit(this);
            _states.Clear();
        }

        #endregion

        #region State Machine

        protected virtual void InitStates()
        {
            // 기본 상태 등록 (상속받는 클래스에서 오버라이드하여 재정의하거나 추가 가능)
            _states.Add(State.Idle, new SimpleCharacterStateIdle()); 
            _states.Add(State.Move, new SimpleCharacterStateMove());
            _states.Add(State.Attack, new SimpleCharacterStateAttack());
        }

        public void ChangeState(State newState)
        {
            if (!_states.TryGetValue(newState, out var nextState))
            {
                Debug.LogError($"State not found: {newState}");
                return;
            }

            if (_currentState == nextState)
            {
                return;
            }

            _currentState?.Exit(this);
            _currentState = nextState;
            _currentState.Enter(this);

            Debug.Log($"State Changed: {newState}");
        }

        #endregion

        #region Actions (Called by States)

        public void Move(float deltaTime)
        {
            var dir = (_moveDestPos - transform.position).normalized;
            transform.position += dir * _data.MoveSpeed * deltaTime;
            LookAt(_moveDestPos);
        }

        public bool IsArrived()
        {
            return Vector3.Distance(transform.position, _moveDestPos) < 0.1f;
        }

        public void SetMoveTarget(Vector3 pos)
        {
            _moveDestPos = pos;
            ChangeState(State.Move);
        }

        public virtual void PerformAttack()
        {
            if (Target != null)
            {
                Debug.Log($"{_data.Name} attacks {Target.name} for {_data.Atk} damage!");
                // Target.TakeDamage(_data.Atk);
            }
        }

        public void PlayAnimation(string animName)
        {
            // Animator.Play(animName); // 실제 구현 시 Animator 사용
            Debug.Log($"[{_data.Name}] Animation: {animName}");
        }

        public void LookAt(Vector3 targetPos)
        {
            if (targetPos.x < transform.position.x)
                transform.localScale = new Vector3(-1, 1, 1);
            else
                transform.localScale = new Vector3(1, 1, 1);
        }

        #endregion
    }
}
