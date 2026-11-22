using System.Drawing;

namespace JRPG.Core.Views;

public interface IButtonModel
{
	string Text { get; set; }

	Action Click { get; set; }

	Point Position { get; set; }
}
