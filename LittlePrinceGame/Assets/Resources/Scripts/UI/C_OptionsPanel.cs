using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class C_OptionsPanel : MonoBehaviour
{
    [SerializeField] private RectTransform m_MyRectTransform;
    [Header("MapAndInfo Panel Settings")]
    [SerializeField] private Vector2 m_Map_UnActivePos;
    [SerializeField] private Vector2 m_Map_ActivePos;
    [SerializeField] private float m_Map_MoveDuration;
    [SerializeField] private bool m_Map_IsActive;
    [Header("Settings Panel Settings")]
    [SerializeField] private Vector2 m_Set_UnActivePos;
    [SerializeField] private Vector2 m_Set_ActivePos;
    [SerializeField] private float m_Set_MoveDuration;
    [SerializeField] private bool m_Set_IsActive;
    [Header("References")]
    [SerializeField] private Button m_InvisReturnBtn;
    private Coroutine m_CurrentMoveCoroutine;

    public void EventActivatePanel(bool NewActive)
    {
        if (NewActive != m_Map_IsActive)
        {
            m_Map_IsActive = NewActive;
            Vector2 targetPos = NewActive ? m_Map_ActivePos : m_Map_UnActivePos;
            StartMoveCouritine(targetPos);
        }
    }
    public void EventActivateSettingsPanel(bool NewActive)
    {
        if (NewActive != m_Set_IsActive)
        {
            m_Set_IsActive = NewActive;
            Vector2 targetPos = NewActive ? m_Set_ActivePos : m_Set_UnActivePos;
            StartMoveSettingsCourotine(targetPos);
        }
    }
    public void IncreaseSizeOfReturnInvisBtn(bool isTrue)
    {
        if (isTrue)
        {
            m_InvisReturnBtn.transform.localScale = Vector3.one * 500f;
        }
        else
        {
            m_InvisReturnBtn.transform.localScale = Vector3.one;
        }
    }
    public void EventReturnPanel()
    {
        m_Set_IsActive = false;
        m_Map_IsActive = false;
        Vector2 targetPos = m_Map_UnActivePos;
        IncreaseSizeOfReturnInvisBtn(m_Map_IsActive);
        StartMoveCouritine(targetPos);
        C_SoundManager.A_PlaySFX?.Invoke(SFXTypes.Click, 1f);
    }
    public void EventFlipFlipPanel()
    {
        m_Map_IsActive = !m_Map_IsActive;
        Vector2 targetPos = m_Map_IsActive ? m_Map_ActivePos : m_Map_UnActivePos;
        IncreaseSizeOfReturnInvisBtn(m_Map_IsActive);
        StartMoveCouritine(targetPos);
        C_SoundManager.A_PlaySFX?.Invoke(SFXTypes.Click, 1f);

        Debug.Log("Cambio estado de menu a:" + m_Map_IsActive);
    }
    public void EventSettingsFlipPanel()
    {
        m_Set_IsActive = !m_Set_IsActive;
        Vector2 targetPos = m_Set_IsActive ? m_Set_ActivePos : m_Set_UnActivePos;
        IncreaseSizeOfReturnInvisBtn(m_Set_IsActive);
        StartMoveSettingsCourotine(targetPos);
        C_SoundManager.A_PlaySFX?.Invoke(SFXTypes.Click, 1f);
        Debug.Log("Cambio estado de menu a:" + m_Set_IsActive);
    }

    private void StartMoveCouritine(Vector2 target)
    {
        if (m_CurrentMoveCoroutine != null)
            StopCoroutine(m_CurrentMoveCoroutine);

        m_CurrentMoveCoroutine = StartCoroutine(MoveOverTime(target, m_Map_MoveDuration));
    }
    private void StartMoveSettingsCourotine(Vector2 target)
    {
        if (m_CurrentMoveCoroutine != null)
            StopCoroutine(m_CurrentMoveCoroutine);
        m_CurrentMoveCoroutine = StartCoroutine(MoveOverTime(target, m_Set_MoveDuration));
    }
    private IEnumerator MoveOverTime(Vector2 target, float time)
    {
        Vector2 startPosition = m_MyRectTransform.anchoredPosition;
        float elapsedTime = 0f;

        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / time;
            t = Mathf.Clamp01(t);

            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            m_MyRectTransform.anchoredPosition = Vector2.Lerp(startPosition, target, easedT);
            yield return null;
        }
        m_MyRectTransform.anchoredPosition = target;
        m_CurrentMoveCoroutine = null;
    }
}
