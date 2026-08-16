using UnityEngine;

public class Credit : MonoBehaviour
{
    [Header("Cài đặt Link mặc định")]
    [SerializeField] private string facebookLink = "https://www.facebook.com/ngo.le.loc.viet/";

    public void OpenURL() => Application.OpenURL(facebookLink);

}
