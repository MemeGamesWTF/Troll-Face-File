using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class BasePlayer : MonoBehaviour
{
    [Header("Vertical Oscillation Settings")]
    [Tooltip("Speed of the up/down movement")]
    public float speed = 1f;
    [Tooltip("Minimum Y position")]
    public float minY = -2f;
    [Tooltip("Maximum Y position")]
    public float maxY = 2f;

    private Vector3 _startPos;
    private int direction = 1; // +1 = up, -1 = down

    public GameObject[] Coin;
    public GameObject[] ChildCoin1;
    public GameObject[] ChildCoin2;
    private int currentCoinIndex = 0;

    public AudioSource CoinAudio;
    public Animator animator;
    public Animator animator2;

    public ParticleSystem partical;
    public ParticleSystem expartical;

    [Tooltip("Duration of the shake in seconds")]
    public float shakeDuration = 0.2f;
    [Tooltip("Magnitude of shake movement")]
    public float shakeMagnitude = 0.1f;

    public Transform camTransform;
    private Vector3 camOriginalPos;


    void Start()
    {
        // Cache starting XZ and force initial Y to minY
        _startPos = transform.position;
        transform.position = new Vector3(_startPos.x, minY, _startPos.z);

        // Cache camera
        camTransform = Camera.main.transform;
        camOriginalPos = camTransform.localPosition;

    }

    void Update()
    {
        if (!GameManager.Instance.GameState)
            return;
        if (!GameManager.Instance.GameState)
            return;

        // --- Input flips direction ---
        if (Input.GetMouseButtonDown(0))
        {
            direction *= -1;
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            // only act on the moment the finger touches the screen
            if (touch.phase == TouchPhase.Began)
            {
                direction *= 1;
            }
        }

       

        // --- Move vertically ---
        float newY = transform.position.y + direction * speed * Time.deltaTime;

        // --- Clamp & auto?flip at bounds ---
        if (newY > maxY)
        {
            newY = maxY;
            direction = -1;
        }
        else if (newY < minY)
        {
            newY = minY;
            direction = 1;
        }

        // Apply position
        transform.position = new Vector3(_startPos.x, newY, _startPos.z);

        // ... any other per?frame logic ...
        //UPDATE LOGIC
    }

    private void ActivateNextCoin()
    {
        // 1) Deactivate all main coins
        foreach (var c in Coin) c.SetActive(false);

        // 2) Remember which index we're activating
        int activateIndex = currentCoinIndex;

        // 3) Activate that coin
        Coin[activateIndex].SetActive(true);

        // 4) Advance for next time
        currentCoinIndex = (currentCoinIndex + 1) % Coin.Length;

        // 5) Activate one random child of that specific coin
        ActivateRandomChildOf(activateIndex);
    }


    public void GameOver()
    {
        GameManager.Instance.GameOVer();
    }

    public void Reset()
    {
        transform.position = new Vector3(_startPos.x, minY, _startPos.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Coin"))
        {
            partical.Play();
            CoinAudio.Play();
            GameManager.Instance.AddScore();

            // Optional: disable collected coin
            collision.gameObject.SetActive(false);

            // Activate the next coin in the cycle
            ActivateNextCoin();
        }

       


        if (collision.gameObject.CompareTag("Enemy"))
        {
            expartical.Play();
            StartCoroutine(ShakeCamera(shakeDuration, shakeMagnitude));
            GameManager.Instance.GameOVer();
        }


    }

    private void ActivateRandomChildOf(int coinIndex)
    {
        // pick the correct child-array based on coinIndex
        GameObject[] pool;
        switch (coinIndex)
        {
            case 0: pool = ChildCoin1; break;
            case 1: pool = ChildCoin2; break;
            // case 2: pool = ChildCoin3; break;
            // …and so on if you add more
            default:
                return; // no children defined for this coin
        }

        // first deactivate all in that pool
        foreach (var c in pool) c.SetActive(false);

        // if pool is empty, bail
        if (pool.Length == 0) return;

        // pick one at random & activate
        int idx = Random.Range(0, pool.Length);
        pool[idx].SetActive(true);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bottom"))
        {
            animator.SetBool("isPlay", true);
            StartCoroutine(ResetPlayBoolAfter());
        }

        if (collision.gameObject.CompareTag("Top"))
        {
            animator2.SetBool("isPlay", true);
            StartCoroutine(ResetPlayBoolAfter2());
        }
    }

    private IEnumerator ResetPlayBoolAfter()
    {
        yield return new WaitForSeconds(0.3f);
        animator.SetBool("isPlay", false);
    }
    
    private IEnumerator ResetPlayBoolAfter2()
    {
        yield return new WaitForSeconds(0.3f);
        animator2.SetBool("isPlay", false);
    }

    private IEnumerator ShakeCamera(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float offsetX = (Random.value * 2f - 1f) * magnitude;
            float offsetY = (Random.value * 2f - 1f) * magnitude;
            camTransform.localPosition = camOriginalPos + new Vector3(offsetX, offsetY, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }
        camTransform.localPosition = camOriginalPos;
    }




}
