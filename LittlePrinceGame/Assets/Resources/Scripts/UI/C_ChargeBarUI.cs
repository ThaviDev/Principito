using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class C_ChargeBarUI : MonoBehaviour
{
    [SerializeField] private C_PlayerLaunchController m_Launch;
    [SerializeField] private Image m_Fill;
    [SerializeField] private CanvasGroup m_Group;
    [SerializeField] private float m_FadeSpeed = 8f;
    [SerializeField] private TextMeshProUGUI m_ChargeText;

    private void Update()
    {
        if (m_Launch == null) return;

        bool charging = m_Launch.IsPreparing;

        float targetAlpha = m_Launch.CurrentLaunchForceNormalized;

        // Aparición depende de la fuerza de lanzamiento
        if (charging)
        {
            m_Group.alpha = Mathf.MoveTowards(
                m_Group.alpha,
                targetAlpha,
                m_FadeSpeed * Time.deltaTime
                );
            m_ChargeText.text = Mathf.RoundToInt(m_Launch.CurrentLaunchForceNormalized * 100f).ToString() + "%";
        }
        else
        {
            m_Group.alpha = Mathf.MoveTowards(
                m_Group.alpha,
                0f,
                m_FadeSpeed * Time.deltaTime
                );
            m_ChargeText.text = "";
            /*
            // Aparición/desaparición suave
            m_Group.alpha = Mathf.MoveTowards(
                m_Group.alpha,
                charging ? 1f : 0f,
                m_FadeSpeed * Time.deltaTime
                );
            */

            if (charging)
            {
                m_Fill.fillAmount = m_Launch.CurrentLaunchForceNormalized;
                m_ChargeText.text = Mathf.RoundToInt(m_Launch.CurrentLaunchForceNormalized * 100f).ToString() + "%";
            }
        }
    }
}