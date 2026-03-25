using UnityEngine;
using System.Collections;

public class Character : MonoBehaviour
{
    public ObservableProperty<int> trust { get; private set; }

    [SerializeField] private int maxTrust = 1000;

    private void Awake()
    {
        trust = new ObservableProperty<int>(50);
    }

    private void Start()
    {
        StartCoroutine(StartChanges());
    }

    public void Increase(int amount)
    {
        if (trust.Value + amount > maxTrust)
        {
            trust.Value = maxTrust;
            return;
        }
        trust.Value += amount;
    }

    public void Decrease(int amount)
    {
        if (trust.Value - amount < 0)
        {
            trust.Value = 0;
            return;
        }
        trust.Value -= amount;
    }

    IEnumerator StartChanges()
    {
        while(true)
        {
            yield return new WaitForSeconds(Random.Range(1,5));
            Increase(2);
        }
    }
}