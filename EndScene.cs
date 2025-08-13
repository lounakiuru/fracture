using UnityEngine;

public class EndScene : MonoBehaviour
{
    [SerializeField] private SpriteRenderer TitleDarkSpriteRenderer;
    [SerializeField] private SpriteRenderer TitleSpriteRenderer;
    [SerializeField] private Camera selfCamera;
    [SerializeField] private SpriteRenderer comic;
    [SerializeField] private SpriteRenderer comicback;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private int tick = 0;
    [SerializeField] private int durationTillTitle;
    [SerializeField] private float cameraMinZoom;
    [SerializeField] private float cameraMaxZoom;
    private float zoomPerTick;

    private void Start()
    {
    //zoomPerTick = (cameraMaxZoom - cameraMinZoom) / durationTillTitle- 120;
    }

    private void FixedUpdate()
    {
        tick = tick + 1;
        if (tick >= durationTillTitle)
        {
            ShowTitle();
        }
        else if (tick == 180)
        {
            hideComic();
        }
        //else if(tick > 120)
        //    selfCamera.orthographicSize = tick * zoomPerTick;
        //}
    }

    public void ShowTitle()
    {
        TitleSpriteRenderer.enabled = true;
        TitleDarkSpriteRenderer.enabled = true;
        
    }
    public void hideComic()
    {
        comic.enabled = false;
        comicback.enabled = false;
        //selfCamera.orthographicSize = (tick-120) * zoomPerTick;
    }
}
