using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TextureUtility : MonoBehaviour {

#if UNITY_EDITOR
	[MenuItem("Utility/Textures/Convert White to Transparent")]
	public static void ConvertWhiteToTransparent() {

		if (Selection.activeObject is Texture2D) {
			Texture2D texture = Selection.activeObject as Texture2D;
			Color32[] colors = texture.GetPixels32();

			for (int i = 0; i < colors.Length; ++i) {
				if (colors[i] == Color.white) {
					colors[i] = new Color(0, 0, 0, 0);
				}
			}

			texture.SetPixels32(colors);
			texture.Apply();
			AssetDatabase.SaveAssets();

		}
	}
#endif
}