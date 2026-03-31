using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Transparent : MonoBehaviour
{
    [SerializeField]
    private float TransparentDecaySpeed=1f;
    private SpriteRenderer[] _spriteRenderers;
    private MaterialPropertyBlock _propertyBlock; 
    private float _transparentFactor;
    private void Start()
    {
        _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        _propertyBlock = new MaterialPropertyBlock();
        
    }
    private void Update()
    {
        if(_transparentFactor<=0f)
        {
            return;
        }
        _transparentFactor=Mathf.Lerp(_transparentFactor, 0f, TransparentDecaySpeed * Time.deltaTime);
        if(_transparentFactor<0.01f)
        {
            _transparentFactor = 0f;
        }
        ApplyTransparentFactor();
    }
    public void Clear()
    {
        _transparentFactor = 1f;
        ApplyTransparentFactor();
    }
    private void ApplyTransparentFactor()
    {
        foreach(var spriteRenderer in _spriteRenderers)
        {
            spriteRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat("_TransparentFactor", _transparentFactor);
            spriteRenderer.SetPropertyBlock(_propertyBlock);
        }
    }
}
