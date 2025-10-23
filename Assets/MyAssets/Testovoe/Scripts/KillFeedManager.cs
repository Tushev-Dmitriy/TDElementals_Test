using Mirror;
using UnityEngine;
using UnityEngine.UI;

public class KillFeedManager : NetworkBehaviour
{
    public static KillFeedManager Instance;

    [SerializeField] private GameObject killFeedItemPrefab;
    [SerializeField] private float killFeedDuration = 5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        Instance = this;
    }

    [ClientRpc]
    public void RpcShowKill(Sprite killerIcon, Sprite victimIcon)
    {
        GameObject item = Instantiate(killFeedItemPrefab, transform);

        var icons = item.GetComponentsInChildren<Image>();
        if (icons.Length >= 2)
        {
            icons[0].sprite = killerIcon;
            icons[1].sprite = victimIcon;
        }

        Destroy(item, killFeedDuration);
    }
}
