using UnityEngine;

public class NoticeManager : MonoBehaviour
{
    public GameObject noticeInfo;

    void Start()
    {
        noticeInfo.SetActive(false);
    }

    public void ToggleNotice()
    {
        noticeInfo.SetActive(!noticeInfo.activeSelf);
    }
}