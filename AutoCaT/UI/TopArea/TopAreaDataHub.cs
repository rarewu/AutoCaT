namespace AutoCaT.UI.TopArea
{
    /// <summary>
    /// 聚合顶部区域展示所需上下文，避免 FormMain 承担业务拼装逻辑。
    /// </summary>
    public class TopAreaDataHub
    {
        public TopAreaWidgetContext BuildContext(
            TopAreaConfigRoot configRoot,
            TopAreaRealtimeSnapshot snapshot,
            TopAreaBusinessContextSnapshot businessContext)
        {
            return new TopAreaWidgetContext
            {
                IsCapturing = snapshot != null && snapshot.IsCapturing,
                RealtimeDataCount = snapshot?.RealtimeDataCount ?? 0,
                CanConnected = snapshot != null && snapshot.CanConnected,
                ProcessName = string.IsNullOrWhiteSpace(snapshot?.CurrentProcessName)
                    ? (configRoot?.ActiveProcessName ?? "默认工序")
                    : snapshot.CurrentProcessName,
                NextProcessNames = snapshot?.NextProcessNames ?? string.Empty,
                ProcessStepText = snapshot?.ProcessStepText ?? string.Empty,
                OperatorName = businessContext?.OperatorName ?? "--",
                ProductModel = businessContext?.ProductModel ?? "--",
                ProductStatus = businessContext?.ProductStatus ?? "--",
                PowerStatus = snapshot?.PowerStatus ?? "离线",
                PowerVoltage = snapshot?.PowerVoltage ?? "--",
                PowerCurrent = snapshot?.PowerCurrent ?? "--",
                TurntableConnected = snapshot?.TurntableConnected ?? "未连接",
                OuterFrameSpeed = snapshot?.OuterFrameSpeed ?? "--",
                OuterFramePosition = snapshot?.OuterFramePosition ?? "--",
                InnerFrameSpeed = snapshot?.InnerFrameSpeed ?? "--",
                InnerFramePosition = snapshot?.InnerFramePosition ?? "--",
                // 兼容旧模板字段
                TurntableStatus = snapshot?.TurntableStatus ?? "未连接",
                TurntableSpeed = snapshot?.TurntableSpeed ?? "--",
                TurntablePosition = snapshot?.TurntablePosition ?? "--",
                CountdownText = snapshot?.CountdownText ?? "--:--:--"
            };
        }
    }
}
