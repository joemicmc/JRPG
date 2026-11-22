using JRPG.Core.Data;
using System.Drawing;

namespace JRPG.Core.Views;

public interface ITween
{
	Task MoveTo(Point position, float duration, Easing easing);
}
