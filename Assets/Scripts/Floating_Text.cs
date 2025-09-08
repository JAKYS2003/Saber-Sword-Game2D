//using UnityEngine;

//public class NewMonoBehaviourScript : MonoBehaviour
//{
//    [SerializeField] private TextMesh TextMesh;
//    private void Start()
//    {
//        int number = Random.Range(1, 101);
//        TextMesh.text = number.ToString();
//        TextMesh.color = Color.red;
//    }

//}
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMesh textMesh;
    [SerializeField] private float destroyTime = 1.5f;
    [SerializeField] private Vector3 offset = new Vector3(0, 1, 0);
    [SerializeField] private Color damageColor = Color.red;

    public void SetDamageText(int damage)
    {
        textMesh.text = "-" + damage.ToString();
        textMesh.color = damageColor;
        transform.position += offset;
        Destroy(gameObject, destroyTime);
    }
}
