using System.Collections;
using UnityEngine;

namespace Game.Gameplay
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] Vector3 _rotate;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public IEnumerator Start()
        {
            while (true)
            {
                _rb.MoveRotation(_rb.rotation * Quaternion.Euler(_rotate * Time.fixedDeltaTime));

                yield return new WaitForFixedUpdate();
            }
        }
    }
}