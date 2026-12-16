using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public LayerMask allowLayer;        //허용할 레이어 
    public string allowTag;             //허용할 태그
    public string allowName;            //허용할 이름
    public int sceneNumber;             //전환하고 싶은 씬번호
    
    private void OnTriggerEnter(Collider other)
    {
        //허용한 레이어가 아닌 다른 레이어를 가진 게임오브젝트는 무시.
        if ((allowLayer.value & 1 << other.gameObject.layer) == 0)
            return;

        //허용한 태그가 입력되어 있으면서 태그가 다른 게임오브젝트는 무시.
        if (!string.IsNullOrEmpty(allowTag) && !allowTag.Equals(other.gameObject.tag))
            return;


        //허용한 이름이 입력되어 있으면서 이름이 포함되지 않은 다른 게임오브젝트는 무시.
        if (!string.IsNullOrEmpty(allowName) && !other.gameObject.name.Contains(allowName))
            return;

        SceneManager.LoadScene(sceneNumber);
    }

}
