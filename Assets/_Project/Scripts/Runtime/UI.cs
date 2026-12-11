using System.Collections;
using UnityEngine;

public class PanelControll : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform mainCamera;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform settingsPoint;
    [SerializeField] private float transitionDuration = 0.8f;

    [Header("Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject graphicsPanel;
    [SerializeField] private GameObject languagePanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject selectGame;
    [SerializeField] private GameObject devPanel;
    [SerializeField] private GameObject accoutPanel;

    private Coroutine transitionCoroutine;

    private void Start()
    {
        mainCamera.SetPositionAndRotation(
            startPoint.position,
            startPoint.rotation
        );

        ShowPanel(startPanel);
    }

    private void ShowPanel(GameObject target)
    {
        startPanel.SetActive(target == startPanel);
        settingsPanel.SetActive(target == settingsPanel);
        graphicsPanel.SetActive(target == graphicsPanel);
        languagePanel.SetActive(target == languagePanel);
        audioPanel.SetActive(target == audioPanel);
        controlsPanel.SetActive(target == controlsPanel);
        selectGame.SetActive(target == selectGame);
        devPanel.SetActive(target == devPanel);
        accoutPanel.SetActive(target == accoutPanel);
    }

    public void OpenStart()
    {
        ShowPanel(startPanel);
        MoveCamera(startPoint);
    }

    public void OpenSettings()
    {
        ShowPanel(settingsPanel);
        MoveCamera(settingsPoint);
    }

    public void OpenGraphics()
    {
        ShowPanel(graphicsPanel);
    }

    public void OpenLanguage()
    {
        ShowPanel(languagePanel);
    }

    public void OpenAudio()
    {
        ShowPanel(audioPanel);
    }

    public void OpenControls()
    {
        ShowPanel(controlsPanel);
    }

    public void OpenSelectGame()
    {
        ShowPanel(selectGame);
    }

    public void OpenDev()
    {
        ShowPanel(devPanel);
    }

    public void OpenAccount()
    {
        ShowPanel(accoutPanel);
    }

    private void MoveCamera(Transform target)
    {
        if (mainCamera == null || target == null)
            return;

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(MoveCameraCoroutine(target));
    }

    private IEnumerator MoveCameraCoroutine(Transform target)
    {
        Vector3 startPosition = mainCamera.position;
        Quaternion startRotation = mainCamera.rotation;
        float elapsedTime = 0f;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, elapsedTime / transitionDuration
            );

            mainCamera.position = Vector3.Lerp(
                startPosition, target.position, t
            );

            mainCamera.rotation = Quaternion.Slerp(
                startRotation, target.rotation, t
            );

            yield return null;
        }

        mainCamera.SetPositionAndRotation(
            target.position,
            target.rotation
        );

        transitionCoroutine = null;
    }
}