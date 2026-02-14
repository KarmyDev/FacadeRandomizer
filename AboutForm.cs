using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FacadeRandomizer;

public partial class AboutForm : Form
{
	public AboutForm()
	{
		InitializeComponent();
		this.CenterToScreen();
	}
}

partial class AboutForm
{
	/// <summary>
	///  Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer? components = null;

	/// <summary>
	///  Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null))
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>
	///  Required method for Designer support - do not modify
	///  the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.ClientSize = new System.Drawing.Size(400, 220);
		this.Text = "About FacadeRandomizer...";
		this.MinimumSize = new Size(400, 220);
	
		this.FormBorderStyle = FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;

		Label text = new()
		{
			Text =
			"FacadeRandomizer, a program that shuffles resources" + Environment.NewLine +
			"of an app named 'Facade'." + Environment.NewLine +
			"" + Environment.NewLine +
			"Made by KarmyDev." + Environment.NewLine +
			"Released under MIT License" + Environment.NewLine +
			"",
			Top = 20,
			Left = 10,
			Width = 400,
			Height = 120
		};
		this.Controls.Add(text);
	
		LinkLabel url = new()
		{
			Text = "Gihtub repository",
			Top = text.Top + text.Height,
			Left = 10,
			Width = 300
		};
		url.LinkClicked += (_, s) => { Process.Start(new ProcessStartInfo("https://github.com/KarmyDev/FacadeRandomizer/") { UseShellExecute = true }); };
		this.Controls.Add(url);
	}

	#endregion
}