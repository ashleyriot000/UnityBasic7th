using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class DestroyCounter : MonoBehaviour
{
    public Text countText;
    public int count = 0;

    public string fileName = "count.dat";

    void Start()
    {
        LoadCount();

        if(countText == null)
            countText = GetComponent<Text>();

        if (countText != null)
            countText.text = count.ToString("D6");
    }

    public void AddCount()
    {
        countText.text = (++count).ToString("D6");
        SaveCount();
    }
    /// <summary>
    /// 파괴 횟수 불러오기
    /// </summary>
    private void LoadCount()
    {
        string path = Path.Combine(Application.dataPath, fileName);
        if (!File.Exists(path))
            return;

        count = int.Parse(File.ReadAllText(path));

    }
    /// <summary>
    /// 파괴횟수 저장하기
    /// </summary>
    private void SaveCount()
    {
        string path = Path.Combine(Application.dataPath, fileName);
        File.WriteAllText(path, count.ToString());
    }

}
