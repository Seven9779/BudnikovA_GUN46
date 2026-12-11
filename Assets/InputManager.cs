using Zenject;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class InputManager : MonoBehaviour
{
    private Controls _controls;
    private float _time;
    
    [SerializeField] private Image _restartImage;
    [SerializeField] private float _restartDuration = 1f;
    public event Action UndoPressed;
    public event Action RedoPressed;


    [Inject]
    public void Construct(Controls controls)
    {
        _controls = controls;
    }
    
    private void Update()
    {
        if (!_controls.Game.Restart.IsPressed())
            return;

        _time += Time.deltaTime;
        _restartImage.fillAmount = _time / _restartDuration;

        if (_time >= _restartDuration)
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }

    private void OnEnable()
    {
        _controls.Enable();

        _controls.Game.Restart.started += OnRestartStarted;
        _controls.Game.Restart.canceled += OnRestartCanceled;
        _controls.Game.Undo.performed += OnUndo;
        _controls.Game.Redo.performed += OnRedo;

        _restartImage.fillAmount = 0;
        _restartImage.transform.parent.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        _controls.Game.Restart.started -= OnRestartStarted;
        _controls.Game.Restart.canceled -= OnRestartCanceled;
        _controls.Game.Undo.performed -= OnUndo;
        _controls.Game.Redo.performed -= OnRedo;

        _controls.Disable();
    }

    private void OnUndo(InputAction.CallbackContext _) => UndoPressed?.Invoke();
    private void OnRedo(InputAction.CallbackContext _) => RedoPressed?.Invoke();
    
    private void OnRestartStarted(InputAction.CallbackContext context)
    {
        _time = 0f;
        _restartImage.transform.parent.gameObject.SetActive(true);
    }

    private void OnRestartCanceled(InputAction.CallbackContext context)
    {
        _time = 0f;
        _restartImage.fillAmount = 0f;
        _restartImage.transform.parent.gameObject.SetActive(false);
    }
}
