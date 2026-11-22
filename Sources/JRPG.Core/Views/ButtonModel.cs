using System.Drawing;

namespace JRPG.Core.Views;

public class ButtonModel : IButtonModel
{
	public string Text { get; set; }

	public Action Click { get; set; }

	public Point Position { get; set; }
}
