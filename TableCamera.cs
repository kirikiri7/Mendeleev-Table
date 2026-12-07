using UnityEngine;

public class TableCamera : MonoBehaviour
{
    [SerializeField] private ElementSearch searchController;
    [Header("Управление")]
    public float moveSpeed = 10f;
    public float smoothTime = 0.2f;
    [Header("Ограничения движения")]
    [SerializeField] private Vector2 minBounds = new Vector2(-20f, -10f);
    [SerializeField] private Vector2 maxBounds = new Vector2(20f, 10f);
    public bool invertHorizontal = false;

    [Header("Фокус (Зум)")]
    public float zoomDistance = 5f; 
    public float defaultZ = -15f;   
    public KeyCode resetKey = KeyCode.Z; 

    private Vector3 _targetPosition;
    private Vector3 _velocity = Vector3.zero;
    private Vector3 _startPosition;

    void Start()
    {
        _targetPosition = transform.position;
        _startPosition = transform.position;
    }

    void Update()
    {
        HandleInput();
        transform.position = Vector3.SmoothDamp(transform.position, _targetPosition, ref _velocity, smoothTime);
        if (Input.GetKeyDown(KeyCode.Z))
        {
            ResetCameraPosition();
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (searchController != null)
            {
                searchController.ClearSearch();
            }
            else
            {
                ResetCameraPosition();
            }
        }
        _targetPosition.x = Mathf.Clamp(_targetPosition.x, minBounds.x, maxBounds.x);
        _targetPosition.y = Mathf.Clamp(_targetPosition.y, minBounds.y, maxBounds.y);
    }
    public void ResetCameraPosition()
    {
        _targetPosition = _startPosition;
        _velocity = Vector3.zero;
    }


    void HandleInput()
    {
        if (Input.GetKeyDown(resetKey))
        {
            _targetPosition = new Vector3(_targetPosition.x, _targetPosition.y, defaultZ);
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (Mathf.Abs(h) > 0.05f || Mathf.Abs(v) > 0.05f)
        {
            if (invertHorizontal) h = -h;

            Vector3 moveDir = (transform.right * h + transform.up * v);
            _targetPosition += moveDir * moveSpeed * Time.deltaTime;
        }
    }

    public void FocusOnElement(Transform targetElement)
    {
        _velocity = Vector3.zero;
        _targetPosition = targetElement.position - (transform.forward * zoomDistance);
    }
}