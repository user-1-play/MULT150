using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    public float speed = .5f;
    Renderer textureRenderer;
    float offset;
    // Start is called before the first frame update
    void Start()
    {
        textureRenderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        offset += Time.deltaTime * speed;
        if(offset > 1)
        {
            offset -= 1;
        }
        textureRenderer.material.mainTextureOffset = new UnityEngine.Vector2(0, offset);
    }
}
