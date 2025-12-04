using System;
using System.Globalization;
using Pug.UnityExtensions;
using PugMod;
using UnityEngine;
using Object = UnityEngine.Object;

public class Main : IMod {
	public const string Version = "1.0.0";
	public const string InternalName = "CustomizableMapBackground";
	public const string DisplayName = "Customizable Map Background";

	private const float DefaultOpacity = 0.985f;
	private const string DefaultColor = "#000000";
	
	public void EarlyInit() {
		Debug.Log($"[{DisplayName}]: Mod version: {Version}");
	}

	public void Init() {
		var opacity = RegisterAndGet("Map", "Opacity", DefaultOpacity, value => value);
		Debug.Log($"[{DisplayName}]: Override opacity = {opacity}");

		var color = RegisterAndGet("Map", "Color", DefaultColor, value => DeserializeColor(value) ?? DeserializeColor(DefaultColor)!.Value);
		Debug.Log($"[{DisplayName}]: Override color = {SerializeColor(color)}");

		Manager.ui.mapUI.miniMapBackground.color = color.ColorWithNewAlpha(opacity);
		Manager.ui.mapUI.largeMapBackground.color = Manager.ui.mapUI.miniMapBackground.color;
	}

	public void Shutdown() { }

	public void ModObjectLoaded(Object obj) { }

	public void Update() { }

	private static TDeserialized RegisterAndGet<TSerialized, TDeserialized>(string section, string key, TSerialized defaultValue, Func<TSerialized, TDeserialized> parser) {
		return parser(API.Config.Register(InternalName, section, "", key, defaultValue).Value);
	}
	
	private static Color? DeserializeColor(string color, bool allowAlpha = false) {
		if (string.IsNullOrEmpty(color) || color.Length < 7)
			return null;
		
		color = color.Replace("#", "");

		return new Color(
			byte.Parse(color.Substring(0, 2), NumberStyles.HexNumber) / 255f,
			byte.Parse(color.Substring(2, 2), NumberStyles.HexNumber) / 255f,
			byte.Parse(color.Substring(4, 2), NumberStyles.HexNumber) / 255f,
			allowAlpha && color.Length >= 8 ? byte.Parse(color.Substring(6, 2), NumberStyles.HexNumber) / 255f : 1f
		);
	}
		
	private static string SerializeColor(Color color, bool allowAlpha = false) {
		var r = (byte) (color.r * 255f);
		var g = (byte) (color.g * 255f);
		var b = (byte) (color.b * 255f);
		var a = (byte) (color.a * 255f);
			
		var result = $"#{r:X2}{g:X2}{b:X2}";
		if (allowAlpha && a != 255)
			result += $"{a:X2}";
			
		return result.ToLower();
	}
}
