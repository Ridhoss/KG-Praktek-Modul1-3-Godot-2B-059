namespace Godot;

using Godot;
using System;

public partial class ButtonBack : Button
{
	private void _on_btn_backkarya_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Karyas.tscn");
	}
}
