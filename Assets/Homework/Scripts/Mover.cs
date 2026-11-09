using System.Collections;
using UnityEngine;

namespace Game.Gameplay
{
    public class Mover : MonoBehaviour
    {
        [SerializeField] private Vector3 _start;
        [SerializeField] private Vector3 _end;

        [SerializeField] private float _delay;
        [SerializeField] private float _speed;

        private Rigidbody _rb;

        private bool _move;


        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private IEnumerator Start()
        {
            while (true)
            {
                yield return Move(_start, _end);
                yield return new WaitForSeconds(_delay);
                yield return Move(_end, _start);
                yield return new WaitForSeconds(_delay);
            }
        }


        private IEnumerator Move(Vector3 from, Vector3 to)
        {
            _rb.position = from;
            while (Vector3.Distance(_rb.position, to) > 0.1f)
            {
                _rb.MovePosition(
                    Vector3.MoveTowards(
                        _rb.position,
                        to,
                        _speed * Time.fixedDeltaTime
                    )
                );

                yield return new WaitForFixedUpdate();
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(_start, _end);
        }
    }
}