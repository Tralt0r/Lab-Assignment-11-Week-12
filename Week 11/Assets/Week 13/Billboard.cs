using UnityEngine;

public class Billboard : MonoBehaviour {

    public string imageUrl;

    private void Start() {
        WebImageLoader.Instance.GetWebImage(imageUrl, tex => {
            GetComponent<Renderer>().material.mainTexture = tex;
        });
    }
}