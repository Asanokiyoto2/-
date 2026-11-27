
using UnityEngine;
using TMPro;

public class EnergyShieldStatusUI : MonoBehaviour
{
    [Header("ガード本体")]
    public EnergyShield energyShield;

    [Header("表示するテキスト")]
    public TMP_Text statusText;

    void Update()
    {
        if (energyShield == null || statusText == null)
            return;

        if (energyShield.IsActive)
        {
            statusText.text = "SPACE  ガード中";
            statusText.color = Color.cyan;
        }
        else if (energyShield.CooldownRemaining > 0f)
        {
            statusText.text =
                $"SPACE  再使用まで {energyShield.CooldownRemaining:F1} 秒";

            statusText.color = Color.red;
        }
        else
        {
            statusText.text = "SPACE  ガード READY";
            statusText.color = Color.green;
        }
    }
}

