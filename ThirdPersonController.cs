using UnityEngine;

namespace HeroTrust.Core
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Refs")]
        public Transform cameraPivot;          // rotates yaw+pitch
        public Transform cameraTransform;      // Main Camera
        public Transform modelRoot;            // your visible model (nice). Optional.

        [Header("Move")]
        public float moveSpeed = 5.5f;
        public float sprintSpeed = 8.0f;
        public float turnSmooth = 14f;

        [Header("Jump/Gravity")]
        public float jumpHeight = 1.2f;
        public float gravity = -18f;

        [Header("Mouse")]
        public float sensX = 2.0f;
        public float sensY = 2.0f;
        public bool invertMouseX = false;
        public bool invertMouseY = false;

        [Header("Camera Limits")]
        public float pitchMin = -35f;   // вниз
        public float pitchMax = 70f;    // вверх
        public float overheadStop = 80f; // стоп “над головой” (не даём уйти выше)

        [Header("Camera/Character Link")]
        public bool lockCharacterToCamera = true; // DEFAULT ON (как ты хочешь)
        public KeyCode toggleLockKey = KeyCode.V; // временно для теста (потом в настройки)

        private CharacterController cc;
        private Vector3 velocity;
        private float pitch;
        private float yaw; // camera yaw around player

        private void Awake()
        {
            cc = GetComponent<CharacterController>();

            if (!cameraTransform && Camera.main) cameraTransform = Camera.main.transform;
            if (!cameraPivot) cameraPivot = transform;

            // Инициализация yaw по текущему повороту pivot (чтобы не дёргалось)
            yaw = cameraPivot.eulerAngles.y;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleLockKey))
                lockCharacterToCamera = !lockCharacterToCamera;

            Look();
            Move();
        }

        private void Look()
        {
            float mx = Input.GetAxisRaw("Mouse X") * sensX;
            float my = Input.GetAxisRaw("Mouse Y") * sensY;

            if (invertMouseX) mx = -mx;
            if (invertMouseY) my = -my;

            pitch += my * sensY;

            // ограничение по вертикали + “не переваливать”
            float upperLimit = Mathf.Min(pitchMax, overheadStop);
            pitch = Mathf.Clamp(pitch, pitchMin, upperLimit);

            if (cameraPivot)
                cameraPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);

            // Если привязка включена — можно быстро разворачивать персонажа вместе с камерой (удобно в бою)
            if (lockCharacterToCamera)
            {
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
        }

        private void Move()
        {
            if (cc.isGrounded && velocity.y < 0f)
                velocity.y = -2f;

            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");

            // Deadzone на случай дрифта устройств
            if (Mathf.Abs(x) < 0.1f) x = 0f;
            if (Mathf.Abs(z) < 0.1f) z = 0f;

            Vector3 input = new Vector3(x, 0f, z);
            float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

            // Движение относительно камеры (yaw)
            Vector3 camForward = cameraPivot ? cameraPivot.forward : transform.forward;
            Vector3 camRight   = cameraPivot ? cameraPivot.right   : transform.right;
            camForward.y = 0f; camRight.y = 0f;
            camForward.Normalize(); camRight.Normalize();

            Vector3 moveDir = new Vector3(input.x, 0, input.y);
            if (moveDir.sqrMagnitude > 0.001f)
{
            float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg + yaw;
            if (!lockCharacterToCamera)
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, targetAngle, 0), Time.deltaTime * turnSmooth);
}

            cc.Move(moveDir * speed * Time.deltaTime);
            
            // Если привязка выключена — персонаж поворачивается только когда идёт движение
            if (!lockCharacterToCamera && moveDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSmooth);
            }

            if (cc.isGrounded && Input.GetKeyDown(KeyCode.Space))
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            velocity.y += gravity * Time.deltaTime;
            cc.Move(velocity * Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}