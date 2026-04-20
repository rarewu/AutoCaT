using System.Collections.Generic;

namespace AutoCaT.UI.TopArea.Controls
{
    public interface ITopAreaWidget
    {
        void BindContext(TopAreaWidgetContext context);

        void ApplyOptions(Dictionary<string, string> options);
    }
}
