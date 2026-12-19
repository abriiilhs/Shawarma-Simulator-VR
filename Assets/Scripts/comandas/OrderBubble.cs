using System.Collections;
using TMPro;
using UnityEngine;

public class OrderBubble : MonoBehaviour
{
    [SerializeField] GameObject bubble;      // el Image "Bubble"
    [SerializeField] TMP_Text orderText;     // el "OrderText"
    [SerializeField] bool faceCamera = true;
    [SerializeField] float autoHideSeconds = 0f; // 0 = no se oculta solo

    Transform cam;
    Coroutine hideRoutine;

    void Awake()
    {
        if (Camera.main) cam = Camera.main.transform;
        Hide();
    }

    void LateUpdate()
    {
        if (!faceCamera || cam == null || !bubble.activeSelf) return;

        Vector3 dir = transform.position - cam.position;
        dir.y = 0f; // solo gira en horizontal
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    public void Show(string message)
    {
        orderText.text = message;
        bubble.SetActive(true);

        if (hideRoutine != null) StopCoroutine(hideRoutine);
        if (autoHideSeconds > 0f) hideRoutine = StartCoroutine(HideAfter());
    }

    public void Hide() => bubble.SetActive(false);

    IEnumerator HideAfter()
    {
        yield return new WaitForSeconds(autoHideSeconds);
        Hide();
    }
}