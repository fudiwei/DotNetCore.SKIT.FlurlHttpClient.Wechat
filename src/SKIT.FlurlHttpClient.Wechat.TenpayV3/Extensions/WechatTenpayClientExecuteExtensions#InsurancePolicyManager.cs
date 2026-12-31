namespace SKIT.FlurlHttpClient.Wechat.TenpayV3
{
    public static partial class WechatTenpayClientExecuteExtensions
    {
        #region Benefits
        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/policies/{out_insurance_no}/benefits/batch-set 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4026576879 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.BatchSetInsurancePolicyManagerPolicyBenefitsResponse> ExecuteBatchSetInsurancePolicyManagerPolicyBenefitsAsync(this WechatTenpayClient client, Models.BatchSetInsurancePolicyManagerPolicyBenefitsRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "policies", request.OutInsuranceNumber!, "benefits", "batch-set");

            return await client.SendFlurlRequestAsJsonAsync<Models.BatchSetInsurancePolicyManagerPolicyBenefitsResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /inspolicymgr/policies/{out_insurance_no}/benefits 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4026576879 ]]>
        /// </para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4026576898-curl.md ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.QueryInsurancePolicyManagerPolicyBenefitsResponse> ExecuteQueryInsurancePolicyManagerPolicyBenefitsAsync(this WechatTenpayClient client, Models.QueryInsurancePolicyManagerPolicyBenefitsRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "inspolicymgr", "policies", request.OutInsuranceNumber!, "benefits")
                .SetQueryParam("offset", request.Offset)
                .SetQueryParam("limit", request.Limit);

            return await client.SendFlurlRequestAsJsonAsync<Models.QueryInsurancePolicyManagerPolicyBenefitsResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        #endregion

        #region Deduct
        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/deduct/authorizations 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4016617408 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreateInsurancePolicyManagerDeductAuthorizationResponse> ExecuteCreateInsurancePolicyManagerDeductAuthorizationAsync(this WechatTenpayClient client, Models.CreateInsurancePolicyManagerDeductAuthorizationRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "deduct", "authorizations");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreateInsurancePolicyManagerDeductAuthorizationResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /inspolicymgr/deduct/authorizations/{out_insurance_no} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4016617415 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.GetInsurancePolicyManagerDeductAuthorizationByOutInsuranceNumberResponse> ExecuteGetInsurancePolicyManagerDeductAuthorizationByOutInsuranceNumberAsync(this WechatTenpayClient client, Models.GetInsurancePolicyManagerDeductAuthorizationByOutInsuranceNumberRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "inspolicymgr", "deduct", "authorizations", request.OutInsuranceNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.GetInsurancePolicyManagerDeductAuthorizationByOutInsuranceNumberResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/deduct/policies 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4016617421 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreateInsurancePolicyManagerDeductPolicyResponse> ExecuteCreateInsurancePolicyManagerDeductPolicyAsync(this WechatTenpayClient client, Models.CreateInsurancePolicyManagerDeductPolicyRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "deduct", "policies");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreateInsurancePolicyManagerDeductPolicyResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /inspolicymgr/deduct/policies/{out_insurance_no} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4016617422 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberResponse> ExecuteGetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberAsync(this WechatTenpayClient client, Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "inspolicymgr", "deduct", "policies", request.OutInsuranceNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [PATCH] /inspolicymgr/deduct/policies/{out_insurance_no} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4016617424 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.UpdateInsurancePolicyManagerDeductPolicyResponse> ExecuteUpdateInsurancePolicyManagerDeductPolicyAsync(this WechatTenpayClient client, Models.UpdateInsurancePolicyManagerDeductPolicyRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, new HttpMethod("PATCH"), "inspolicymgr", "deduct", "policies", request.OutInsuranceNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.UpdateInsurancePolicyManagerDeductPolicyResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/deduct/policies/{out_insurance_no}/bind-contract 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4018576450 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.BindInsurancePolicyManagerDeductPolicyContractResponse> ExecuteBindInsurancePolicyManagerDeductPolicyContractAsync(this WechatTenpayClient client, Models.BindInsurancePolicyManagerDeductPolicyContractRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "deduct", "policies", request.OutInsuranceNumber!, "bind-contract");

            return await client.SendFlurlRequestAsJsonAsync<Models.BindInsurancePolicyManagerDeductPolicyContractResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/deduct/authorizations/cross-merchant 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4071816605 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreateInsurancePolicyManagerDeductAuthorizationCrossMerchantResponse> ExecuteCreateInsurancePolicyManagerDeductAuthorizationCrossMerchantAsync(this WechatTenpayClient client, Models.CreateInsurancePolicyManagerDeductAuthorizationCrossMerchantRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "deduct", "authorizations", "cross-merchant");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreateInsurancePolicyManagerDeductAuthorizationCrossMerchantResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/deduct/policies/{out_insurance_no}/cross-merchant-bind-contract 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4069997277 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.BindInsurancePolicyManagerDeductPolicyContractCrossMerchantResponse> ExecuteBindInsurancePolicyManagerDeductPolicyContractCrossMerchantAsync(this WechatTenpayClient client, Models.BindInsurancePolicyManagerDeductPolicyContractCrossMerchantRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "deduct", "policies", request.OutInsuranceNumber!, "cross-merchant-bind-contract");

            return await client.SendFlurlRequestAsJsonAsync<Models.BindInsurancePolicyManagerDeductPolicyContractCrossMerchantResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        #endregion

        #region UserPay
        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/user-pay/authorizations 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4022137642 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreateInsurancePolicyManagerUserPayAuthorizationResponse> ExecuteCreateInsurancePolicyManagerUserPayAuthorizationAsync(this WechatTenpayClient client, Models.CreateInsurancePolicyManagerUserPayAuthorizationRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "user-pay", "authorizations");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreateInsurancePolicyManagerUserPayAuthorizationResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /inspolicymgr/user-pay/authorizations/{out_insurance_no} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4022137673 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.GetInsurancePolicyManagerUserPayAuthorizationByOutInsuranceNumberResponse> ExecuteGetInsurancePolicyManagerUserPayAuthorizationByOutInsuranceNumberAsync(this WechatTenpayClient client, Models.GetInsurancePolicyManagerUserPayAuthorizationByOutInsuranceNumberRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "inspolicymgr", "user-pay", "authorizations", request.OutInsuranceNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.GetInsurancePolicyManagerUserPayAuthorizationByOutInsuranceNumberResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [POST] /inspolicymgr/user-pay/policies 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4022137693 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.CreateInsurancePolicyManagerUserPayPolicyResponse> ExecuteCreateInsurancePolicyManagerUserPayPolicyAsync(this WechatTenpayClient client, Models.CreateInsurancePolicyManagerUserPayPolicyRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Post, "inspolicymgr", "user-pay", "policies");

            return await client.SendFlurlRequestAsJsonAsync<Models.CreateInsurancePolicyManagerUserPayPolicyResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [GET] /inspolicymgr/user-pay/policies/{out_insurance_no} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4022137710 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberResponse> ExecuteGetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberAsync(this WechatTenpayClient client, Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, HttpMethod.Get, "inspolicymgr", "user-pay", "policies", request.OutInsuranceNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>异步调用 [PATCH] /inspolicymgr/user-pay/policies/{out_insurance_no} 接口。</para>
        /// <para>
        /// REF: <br/>
        /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4022137717 ]]>
        /// </para>
        /// </summary>
        /// <param name="client"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Models.UpdateInsurancePolicyManagerUserPayPolicyResponse> ExecuteUpdateInsurancePolicyManagerUserPayPolicyAsync(this WechatTenpayClient client, Models.UpdateInsurancePolicyManagerUserPayPolicyRequest request, CancellationToken cancellationToken = default)
        {
            if (client is null) throw new ArgumentNullException(nameof(client));
            if (request is null) throw new ArgumentNullException(nameof(request));

            Utilities.HttpRequestGuard.AgainstEmptyPathVariable(request.OutInsuranceNumber, "out_insurance_no");

            IFlurlRequest flurlReq = client
                .CreateFlurlRequest(request, new HttpMethod("PATCH"), "inspolicymgr", "user-pay", "policies", request.OutInsuranceNumber!);

            return await client.SendFlurlRequestAsJsonAsync<Models.UpdateInsurancePolicyManagerUserPayPolicyResponse>(flurlReq, data: request, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        #endregion
    }
}
