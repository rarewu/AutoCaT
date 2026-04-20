using System;

namespace AutoCaT.UI.TopArea
{
    public class TopAreaBusinessContextSnapshot
    {
        public string OperatorName { get; set; }
        public string ProductModel { get; set; }
        public string ProductStatus { get; set; }
    }

    public interface ITopAreaBusinessContextSource
    {
        TopAreaBusinessContextSnapshot GetContext();
    }

    /// <summary>
    /// 默认业务上下文来源。用于尚未接入 MES/工单系统时的占位。
    /// </summary>
    public class DefaultTopAreaBusinessContextSource : ITopAreaBusinessContextSource
    {
        public TopAreaBusinessContextSnapshot GetContext()
        {
            return new TopAreaBusinessContextSnapshot
            {
                OperatorName = "--",
                ProductModel = "--",
                ProductStatus = "--"
            };
        }
    }
}
