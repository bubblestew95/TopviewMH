using UnityEngine;

namespace TopviewMH.Player
{
    public class PlayerMovementModule
    {
        #region Public, Serialized Fields

        #endregion

        #region Private Fields

        private PlayerManager _playerManager = null;

        private Rigidbody _rigidbody = null;

        private Vector3 _moveDirection = Vector3.zero;

        #endregion

        #region Properties

        public Vector3 MoveDirection
        {
            get { return _moveDirection; }
            set
            {
                _moveDirection.x = value.x;
                _moveDirection.z = value.y;
            }
        }

        #endregion

        #region Public Methods

        public void Init(PlayerManager _manager)
        {
            _playerManager = _manager;
            _rigidbody = _playerManager.GetComponent<Rigidbody>();
        }

        public void MovePlayer()
        {
            Vector3 movement = _rigidbody.position + _moveDirection * _playerManager.DataModule.PlayerDefaultData.moveSpeed * Time.fixedDeltaTime;
            _rigidbody.MovePosition(movement);

            Debug.Log(movement);
        }

        public void LookAt(Vector3 lookDirection)
        {
            if (lookDirection.sqrMagnitude > 0.01f)
            {
                Vector3 lookDir = new Vector3(lookDirection.x, 0f, lookDirection.z);
                _rigidbody.rotation = Quaternion.LookRotation(lookDir);
            }
        }

        #endregion

        #region Private Methods



        #endregion
    }
}

