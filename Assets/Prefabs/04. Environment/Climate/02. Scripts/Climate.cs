using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class Climate : MonoBehaviour
{
    [SerializeField] Animator _animator;
    public void Start()
    {
    }
    public async void UpdateClimate(int Int_Index)
    {
        _animator.SetInteger("Type", Int_Index); 
        _animator.speed = 0f;
        _animator.Update(0.01f);
        _animator.speed = 1f;
    }
}
