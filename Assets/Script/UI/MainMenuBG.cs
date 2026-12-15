using UnityEngine;

public class MainMenuBG : MonoBehaviour
{
    public Renderer bgRenderer;
    public float speed;

    // Update is called once per frame
    void Update() =>
    bgRenderer.material.mainTextureOffset =
    new Vector2(0, Time.time * speed);
}
