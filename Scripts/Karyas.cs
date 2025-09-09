using Godot;
using System;

public partial class Karyas : Control
{
	private void _on_btn_karya_1_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Karya1.tscn");
	}
	
	private void _on_btn_karya_2_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Karya2.tscn");
	}
	
	private void _on_btn_karya_3_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Karya3.tscn");
	}
	
	private void _on_btn_back_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Welcome.tscn");
	}
	
	private void _on_btn_karya_4_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/quiz.tscn");
	}
}
