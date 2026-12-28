using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldown : MonoBehaviour
{
    [System.Serializable]
    public class Ability
    {
        public string abilityName;
        public float cooldown = 3f;
        public Button button;
        public Text buttonText;
        public Color effectColor = Color.white;
        [HideInInspector] public bool isCoolingDown;
    }

    public Renderer targetRenderer;
    public Ability[] abilities;

    private Color originalColor;
    private Coroutine colorRoutine;

    private void Start()
    {
        if (targetRenderer != null)
            originalColor = targetRenderer.material.color;

        for (int i = 0; i < abilities.Length; i++)
        {
            int index = i;
            if (abilities[index].button != null)
                abilities[index].button.onClick.AddListener(() => UseAbility(index));
        }
    }

    public void UseAbility(int index)
    {
        if (index < 0 || index >= abilities.Length)
            return;

        Ability ability = abilities[index];
        if (ability.isCoolingDown)
            return;

        ApplyEffect(ability.effectColor);
        StartCoroutine(CooldownRoutine(index));
    }

    private void ApplyEffect(Color color)
    {
        if (targetRenderer == null)
            return;

        targetRenderer.material.color = color;
        if (colorRoutine != null)
            StopCoroutine(colorRoutine);
        colorRoutine = StartCoroutine(ReturnToOriginalColor());
    }

    private IEnumerator ReturnToOriginalColor()
    {
        yield return new WaitForSeconds(1f);
        if (targetRenderer != null)
            targetRenderer.material.color = originalColor;
    }

    private IEnumerator CooldownRoutine(int index)
    {
        Ability ability = abilities[index];
        ability.isCoolingDown = true;
        if (ability.button != null)
            ability.button.interactable = false;

        float timeLeft = ability.cooldown;
        while (timeLeft > 0f)
        {
            if (ability.buttonText != null)
                ability.buttonText.text = ability.abilityName + " (" + timeLeft.ToString("0.0") + ")";

            yield return new WaitForSeconds(0.1f);
            timeLeft -= 0.1f;
        }

        ability.isCoolingDown = false;
        if (ability.button != null)
            ability.button.interactable = true;
        if (ability.buttonText != null)
            ability.buttonText.text = ability.abilityName;
    }
}
