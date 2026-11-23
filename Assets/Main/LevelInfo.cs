
using UnityEngine;

[AddComponentMenu("")]
public class LevelInfo
{
    public static LevelInfo Instance { get; private set; } = new LevelInfo();

    public string levelname;

	public int FoundItems { get; private set; }
    public int TotalItems { get; private set; }

    public float current_time;
	public float total_time;

	public int skill;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterItem()
    {
        FoundItems++;
    }

    public void AddTotalItems()
    {
        TotalItems++;
    }
}
