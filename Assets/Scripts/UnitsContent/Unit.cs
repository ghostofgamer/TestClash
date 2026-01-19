using UnityEngine;

namespace UnitsContent
{
    public class Unit : MonoBehaviour
    {
        [SerializeField] private TeamLabel _teamLabel;
        [SerializeField] private UnitInitializer _unitInitializer;
        [SerializeField] private float _distanceAttack = 1.3f;

        private UnitStats _stats;
        private UnitHealth _health;
        private Unit _target;
        private float _attackTimer;
        private bool _canAttack = false;

        public int Team { get; private set; }
        public UnitInitializer UnitInitializer => _unitInitializer;

        private void Update()
        {
            if (!_canAttack)
                return;

            if (_target == null || !_target.IsAlive())
                _target = TargetSelector.FindClosestEnemy(this);

            if (_target == null)
                return;

            float distance = Vector3.Distance(transform.position, _target.transform.position);

            if (distance > _distanceAttack)
                MoveToTarget();
            else
                Attack();
        }

        public void EnableCombat()
        {
            _canAttack = true;
        }

        public void InitStats(UnitStats stats)
        {
            _stats = stats;

            if (_health == null)
                _health = GetComponent<UnitHealth>();

            _health.Init(_stats.HP);

            _health.OnDeath -= Die;
            _health.OnDeath += Die;
        }

        public UnitStats GetStats() => _stats;

        public void SetTeam(int team)
        {
            this.Team = team;
            _teamLabel.Init(team + 1);
        }

        public bool IsAlive()
        {
            return _health.CurrentHP > 0;
        }

        public void ApplyMorale(float morale, float minMultiplier, float maxMultiplier)
        {
            _stats.Speed = _stats.BaseSpeed * Mathf.Lerp(minMultiplier, maxMultiplier, morale);
            _stats.ATK = _stats.BaseATK * Mathf.Lerp(minMultiplier, maxMultiplier, morale);

            var moraleComponent = GetComponent<UnitMorale>();

            if (moraleComponent != null)
            {
                moraleComponent.Morale = morale;
                moraleComponent.UpdateVisual();
            }
        }

        private void MoveToTarget()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _target.transform.position,
                _stats.Speed * Time.deltaTime
            );
        }

        private void Attack()
        {
            _attackTimer += Time.deltaTime;

            if (_attackTimer >= _stats.AttackSpeed)
            {
                _attackTimer = 0;
                _target.TakeDamage(_stats.ATK);
            }
        }

        private void TakeDamage(float dmg)
        {
            _health.TakeDamage(dmg);
        }

        private void Die()
        {
            _health.OnDeath -= Die;
            gameObject.SetActive(false);
        }
    }
}