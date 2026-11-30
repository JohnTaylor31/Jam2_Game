using UnityEngine;

public class Paralax_Controller : MonoBehaviour
{
    Transform cam; //Main Camera
    Vector3 canStartPosition;
    float distance;

    GameObject[] backgrounds;
    Material[] mat;
    float[] backSpeed;

    float furtherBack;

    [Range(0.001f, 0.05f)]
    public float paralaxSpeed;

    void Start()
    {
        cam = Camera.main.transform;
        canStartPosition = cam.position;

        int backCount = transform.childCount;
        mat = new Material[backCount];
        backSpeed = new float[backCount];
        backgrounds = new GameObject[backCount];

        for(int i = 0; i < backCount; i++)
        {
            backgrounds [i] = transform.GetChild(i).gameObject;
            mat[i] = backgrounds[i].GetComponent<Renderer>().material;

        }

        backSpeedCaculation(backCount);
    }

    void backSpeedCaculation(int backCount)
    {
        for(int i = 0; i < backCount; i++)
        {
            if ((backgrounds[i].transform.position.z - cam.position.z) > furtherBack)
            {
                furtherBack = backgrounds[i].transform.position.z - cam.position.z;
            }
        }

        for (int i = 0; i < backCount; i++)
        {
            backSpeed[i] = 1 - (backgrounds[i].transform.position.z - cam.position.z);
        }
    }

    private void LateUpdate()
    {
        distance = cam.position.x - canStartPosition.x;
        transform.position = new Vector3(cam.position.x, cam.position.y, 0);

        for(int i = 0; i < backgrounds.Length; i++)
        {
            float speed = backSpeed[i] * paralaxSpeed;
            mat[i].SetTextureOffset("_MainTex", new Vector2(distance, 0) * speed);
        }
    }
}
