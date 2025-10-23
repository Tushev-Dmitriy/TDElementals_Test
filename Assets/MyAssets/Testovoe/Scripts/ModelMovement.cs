using UnityEngine;

public class ModelMovement : MonoBehaviour
{
    [SerializeField] private Animator _animController;
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _runDuration = 2f;
    [SerializeField] private float _attackDuration = 1f;

    private bool _isRunning = false;

    private void Start()
    {
        StartCoroutine(PlaySequence());
    }

    private System.Collections.IEnumerator PlaySequence()
    {
        _isRunning = true;
        _animController.SetTrigger("Run");

        float runTime = 0f;
        while (runTime < _runDuration)
        {
            MoveForward();
            runTime += Time.deltaTime;
            yield return null;
        }

        _isRunning = false;
        _animController.ResetTrigger("Run");
        _animController.SetTrigger("Attack");
        yield return new WaitForSeconds(_attackDuration);

        _animController.ResetTrigger("Attack");
        _animController.SetTrigger("Idle");
    }

    private void MoveForward()
    {
        Vector3 movement = Vector3.forward * _speed * Time.deltaTime;
        transform.Translate(movement, Space.World);
    }
}
