using UnityEngine;
using UnityEngine.EventSystems;

public sealed class LightQuestSoundContext : MonoBehaviour,IPointerClickHandler
{
    public LightQuestManager manager;
    public void OnPointerClick(PointerEventData pointer) {
        if(pointer.button==PointerEventData.InputButton.Right && manager!=null) manager.ToggleMusicVolumePanel(0);
    }
}
