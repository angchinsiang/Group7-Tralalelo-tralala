using UnityEditor;
using UnityEngine;

// 放在 Assets/Editor 下
class URPImportAutoConvert : AssetPostprocessor
{
    // 针对模型导入时生成的材质
    void OnPostprocessMaterial(Material material)
    {
        var urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        // 只有当材质是内置 Standard 或丢失时才替换，避免覆盖作者自定义的着色器
        var builtinStd = Shader.Find("Standard");
        if (material.shader == null || material.shader == builtinStd)
        {
            // 记录撤销
            Undo.RecordObject(material, "Auto set URP/Lit");
            material.shader = urpLit;

            // 尝试把常见颜色贴图迁移到 URP 的属性名
            if (material.HasProperty("_BaseMap") && material.HasProperty("_MainTex"))
                material.SetTexture("_BaseMap", material.GetTexture("_MainTex"));

            if (material.HasProperty("_BaseColor") && material.HasProperty("_Color"))
                material.SetColor("_BaseColor", material.GetColor("_Color"));

            EditorUtility.SetDirty(material);
        }
    }
}
