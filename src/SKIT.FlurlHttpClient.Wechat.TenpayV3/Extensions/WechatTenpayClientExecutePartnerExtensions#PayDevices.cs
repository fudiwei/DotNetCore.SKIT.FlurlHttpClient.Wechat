namespace SKIT.FlurlHttpClient.Wechat.TenpayV3
{
    public static partial class WechatTenpayClientExecutePartnerExtensions
    {
        #region OpenScenarioSpeaker
        /// <summary>
        /// <para>异步调用 [POST] /pay-devices/open-scenario-speaker/{device_sn}/bind 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://docs.qq.com/doc/p/104fa2cfd02a4ae89e79e0402b12f738e933c698 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.BindPayDeviceOpenScenarioSpeakerResponse> ExecuteBindPayDeviceOpenScenarioSpeakerAsync(this WechatTenpayClient client, Models.BindPayDeviceOpenScenarioSpeakerRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.DeviceSerialNumber, "device_sn");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "pay-devices", "open-scenario-speaker", request.DeviceSerialNumber!, "bind");

            return await client.SendFlurlRequestAsJsonAsync<Models.BindPayDeviceOpenScenarioSpeakerResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /pay-devices/open-scenario-speaker/{device_sn}/unbind 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://docs.qq.com/doc/p/104fa2cfd02a4ae89e79e0402b12f738e933c698 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.UnbindPayDeviceOpenScenarioSpeakerResponse> ExecuteUnbindPayDeviceOpenScenarioSpeakerAsync(this WechatTenpayClient client, Models.UnbindPayDeviceOpenScenarioSpeakerRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.DeviceSerialNumber, "device_sn");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "pay-devices", "open-scenario-speaker", request.DeviceSerialNumber!, "unbind");

            return await client.SendFlurlRequestAsJsonAsync<Models.UnbindPayDeviceOpenScenarioSpeakerResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /pay-devices/open-scenario-speaker/{device_sn} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://docs.qq.com/doc/p/104fa2cfd02a4ae89e79e0402b12f738e933c698 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.GetPayDeviceOpenScenarioSpeakerByDeviceSerialNumberResponse> ExecuteGetPayDeviceOpenScenarioSpeakerByDeviceSerialNumberAsync(this WechatTenpayClient client, Models.GetPayDeviceOpenScenarioSpeakerByDeviceSerialNumberRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.DeviceSerialNumber, "device_sn");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "pay-devices", "open-scenario-speaker", request.DeviceSerialNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.GetPayDeviceOpenScenarioSpeakerByDeviceSerialNumberResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /pay-devices/open-scenario-speaker/{device_sn}/prebind 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://docs.qq.com/doc/p/104fa2cfd02a4ae89e79e0402b12f738e933c698 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.PrebindPayDeviceOpenScenarioSpeakerResponse> ExecutePrebindPayDeviceOpenScenarioSpeakerAsync(this WechatTenpayClient client, Models.PrebindPayDeviceOpenScenarioSpeakerRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.DeviceSerialNumber, "device_sn");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "pay-devices", "open-scenario-speaker", request.DeviceSerialNumber!, "prebind");

            return await client.SendFlurlRequestAsJsonAsync<Models.PrebindPayDeviceOpenScenarioSpeakerResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /pay-devices/open-scenario-speakerorder/{transaction_id}/report 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://docs.qq.com/doc/p/104fa2cfd02a4ae89e79e0402b12f738e933c698 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreatePayDeviceOpenScenarioSpeakerOrderReportResponse> ExecuteCreatePayDeviceOpenScenarioSpeakerOrderReportAsync(this WechatTenpayClient client, Models.CreatePayDeviceOpenScenarioSpeakerOrderReportRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.TransactionId, "transaction_id");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "pay-devices", "open-scenario-speakerorder", request.TransactionId!, "report");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreatePayDeviceOpenScenarioSpeakerOrderReportResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        #endregion

        #region Printers
        /// <summary>
        /// <para>异步调用 [POST] /pay-devices/printers/{device_id}/print-orders 接口。</para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreatePayDevicePrinterPrintOrderResponse> ExecuteCreatePayDevicePrinterPrintOrderAsync(this WechatTenpayClient client, Models.CreatePayDevicePrinterPrintOrderRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.DeviceId, "device_id");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "pay-devices", "printers", request.DeviceId!, "print-orders");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreatePayDevicePrinterPrintOrderResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /pay-devices/printers/{device_id}/print-orders/{print_order_no} 接口。</para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.GetPayDevicePrinterPrintOrderByPrintOrderNumberResponse> ExecuteGetPayDevicePrinterPrintOrderByPrintOrderNumberAsync(this WechatTenpayClient client, Models.GetPayDevicePrinterPrintOrderByPrintOrderNumberRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.DeviceId, "device_id");
            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.PrintOrderNumber, "print_order_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "pay-devices", "printers", request.DeviceId!, "print-orders", request.PrintOrderNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.GetPayDevicePrinterPrintOrderByPrintOrderNumberResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        #endregion
    }
}
