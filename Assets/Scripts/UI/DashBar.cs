using UnityEngine;
using UnityEngine.UI;

public class DashBar : MonoBehaviour
{
    [SerializeField] private Player_Movement player_Movement;
    [SerializeField] private Slider slider;

    private void Update()
    {
        float asdf = player_Movement.D_time / player_Movement.dashCooldown;
        slider.value = asdf == 0 ? 1 : asdf;
    }
}
