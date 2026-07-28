using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MossShellFurController : MonoBehaviour
{

    [Header("Shell Objects")]
    public Renderer[] shellRenderers;

    [Header("Shell Settings")]
    public int ShellCount =8;

    private MaterialPropertyBlock block;

    private static readonly int ShellIndexID = Shader.PropertyToID("_ShellIndex");
    private static readonly int ShellCountID = Shader.PropertyToID("_ShellCount");

    public void awake()
    {
        ApplyShellSettings();
    }

    private void OnValidate()
    {
        ApplyShellSettings();
    }

    public void ApplyShellSettings()
    {
        if (shellRenderers == null)
            return;

        if (block == null)
            block = new MaterialPropertyBlock();

        for (int i = 0; i < shellRenderers.Length; i++)
        {
            Renderer r = shellRenderers[i];
            if (r == null)
                continue;

            r.GetPropertyBlock(block);

            // ShellIndex 从 1 开始，因为 0 留给 Base 模型
            block.SetFloat(ShellIndexID, i + 1);
            block.SetFloat(ShellCountID, ShellCount);

            r.SetPropertyBlock(block);
        }
    }
}
