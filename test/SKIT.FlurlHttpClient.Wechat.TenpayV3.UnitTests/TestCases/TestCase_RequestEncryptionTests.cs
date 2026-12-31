using System.Net;
using System.Net.Http;

namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.UnitTests.TestCases
{
    using SKIT.FlurlHttpClient.Primitives;

    public partial class TestCase_RequestEncryptionTests
    {
        // 此处的 RSA/SM2 证书/公钥/私钥是自签名生成的，仅供执行相关单元测试，不能用于调用微信 API。
        private const string RSA_CERTIFICATE = "-----BEGIN CERTIFICATE-----\nMIIFRzCCAy8CFDBQ9y4tzgPn7+SVV90jHRdmSa+9MA0GCSqGSIb3DQEBCwUAMGAx\nCzAJBgNVBAYTAkNOMREwDwYDVQQIDAhTaGFuZ2hhaTERMA8GA1UEBwwIU2hhbmdo\nYWkxDTALBgNVBAoMBFNLSVQxDTALBgNVBAsMBFNLSVQxDTALBgNVBAMMBFNLSVQw\nHhcNMjExMTI1MTgzNzQ4WhcNMjExMjI1MTgzNzQ4WjBgMQswCQYDVQQGEwJDTjER\nMA8GA1UECAwIU2hhbmdoYWkxETAPBgNVBAcMCFNoYW5naGFpMQ0wCwYDVQQKDART\nS0lUMQ0wCwYDVQQLDARTS0lUMQ0wCwYDVQQDDARTS0lUMIICIjANBgkqhkiG9w0B\nAQEFAAOCAg8AMIICCgKCAgEA52DszUZzPKPo1d9Hi5Hjlu7OINwADaeXifA4rvmJ\nJaA+jm4DCMwrAMzyS12EiW31xCAF8LZ/xkrFHO5CZgvK87Y+kY9DmhvNX6FVYsn4\nay7KER0zo87zqQjC+njUu1rYuKnio7MYb354PitwQ3SWNv2qTCbCNCXTN9pJXNhl\nCudWCEWrNrYc4/hKz3bqu1DjpY0oHuuKPk/iRr2TTUIAwahNkNQheQNB2a8hL7L2\nOG1Sn1vaDWe+5RJYlMRZ3NgYDTqoy8GMs+6q091MQMDlQ90jtW/JEoM5DUyI8zfQ\nfDLGnU7FuY0rrZ/+6OQT/o7ISf0OR5TISS0lqnDN3vVaph0ftDGRdGqJk2SJAHIo\nxp5gt410rfWS9kpSDFJs3Pvt4rtNZBYvkGD8obSm91brAkoX4+u1Y4p1qZpWJ4LI\nKw8oyeieqlLZtF/VGKOtKxe/IKn8GwoQJLx4dUGFOqM7HPwR9cyjMaC1o3V1NQG+\n1wD9TLtGh3WXUFJRYDmePaSp39GFPupTMlPRbD0RK80B6xv2rYTyYyd8s2LN6P6H\nh/nFIkc1rekIf9JhPy0WKzrXdmnfjSHKPxmz0WSYN8FxKasqcJhncOdhLTzzVEhj\n9xHSI8ejP2fJ4v+ARoD3GURPD9H7KMa7xmzRSAZ8A8LM3uvdJNhbKBwWqvo45ncz\n+7cCAwEAATANBgkqhkiG9w0BAQsFAAOCAgEAVTS6oMfDA3XTwEel0BvaXMCdo7yM\ns5ueM87151eywnPlConYDXeqhfF0OCSBnY2g7Fpmn+YAUoa/L+FNOx/gMC9QV/lP\nHhhAcWpiCRy52RX/IyTDxFD6OqtH0BaBtDTb+QBXZuFypMUkPy6EUYs5Cl9qYepy\nHcgGVomx7tcwWcvI4o/KZtj8hXC5wu/k4Y0GGUriTt8xmnJ+RTRedZ6hzAFVHtXm\n/YIT9Lc1IIYZuHVyCbX/HXwa0E4r8lghwZRg94HUvpbfabNA3obt5auwtJUfW1tK\n2ERgFrtBRBWf9EGb8TstXqksqYZ04U4OjLm/3ZJhSSYKNbriRLlSEzAlHikNVW+t\n6cTh+sasrGt/qNIRMs5PiipwmV/T3z1LbyoiU7fXZ4GqiWBnZARFC9KiPPTzLszh\nBKJGYHaC8wkGb3WfNWFBqVRfFL8kdME+shLB8/ETQ31gIFeudnW1QlujJ7ZSZtwz\nxT3HxzZIIbNEqLFP+d37kmuKjRmI4KWc+pKOUw9BOl4g/TJH6ySljSNs8LSDWwQY\n76Dsnr+ovz8ZVLNUCmedZCyumeJo2tLkJmsPo5GuMnXpL94mhqpCoUS4l4JbJl44\nT2lmqp1Ueoz+Qlkqyt2lj3heTv9bvB7NO9KHTsDy1hhWHOG1QyXzajyWETU+1XdW\nx1hGvYxtpQPLUE8=\n-----END CERTIFICATE-----";
        private const string RSA_PRIVATE_KEY = "-----BEGIN PRIVATE KEY-----\nMIIJQgIBADANBgkqhkiG9w0BAQEFAASCCSwwggkoAgEAAoICAQDnYOzNRnM8o+jV\n30eLkeOW7s4g3AANp5eJ8Diu+YkloD6ObgMIzCsAzPJLXYSJbfXEIAXwtn/GSsUc\n7kJmC8rztj6Rj0OaG81foVViyfhrLsoRHTOjzvOpCML6eNS7Wti4qeKjsxhvfng+\nK3BDdJY2/apMJsI0JdM32klc2GUK51YIRas2thzj+ErPduq7UOOljSge64o+T+JG\nvZNNQgDBqE2Q1CF5A0HZryEvsvY4bVKfW9oNZ77lEliUxFnc2BgNOqjLwYyz7qrT\n3UxAwOVD3SO1b8kSgzkNTIjzN9B8MsadTsW5jSutn/7o5BP+jshJ/Q5HlMhJLSWq\ncM3e9VqmHR+0MZF0aomTZIkAcijGnmC3jXSt9ZL2SlIMUmzc++3iu01kFi+QYPyh\ntKb3VusCShfj67VjinWpmlYngsgrDyjJ6J6qUtm0X9UYo60rF78gqfwbChAkvHh1\nQYU6ozsc/BH1zKMxoLWjdXU1Ab7XAP1Mu0aHdZdQUlFgOZ49pKnf0YU+6lMyU9Fs\nPRErzQHrG/athPJjJ3yzYs3o/oeH+cUiRzWt6Qh/0mE/LRYrOtd2ad+NIco/GbPR\nZJg3wXEpqypwmGdw52EtPPNUSGP3EdIjx6M/Z8ni/4BGgPcZRE8P0fsoxrvGbNFI\nBnwDwsze690k2FsoHBaq+jjmdzP7twIDAQABAoICAQDTJ+hT2eRWxfs6G39uhyBd\nYOhqonvF+llYgAsq2/3mgZw1XX6Va8Ye/+prDxhiVyB/8P2a1OI884V5xpKAEGkS\nCxKEwmreXFsL1+9VrZ5xKo0sGytCZh6F98IA1X7G0LyRojB8VniJX7CahAf6944S\n92KQBpsa/h4JjcN/4NgtoDsqZ3I+BurMvY6AUTUc51ApiG3B8hECluKYzm98hSyt\nj0viTUWS638QCzxNDJSZoGNTnX6c1z4mTZzbf2nHGsqwYAUlligzGS97FC1/tspE\nKa9p6G9m3qyVT3B4DkrM3YXWj8nwcT4YQLhgj60TlfiBVVjPyJ8T8Qi7yCCJRf6H\nd8/YT9Nh/uaHh9DUmgiN6SL2v7kRnfJ9+5nXfyxjC/jiJjMwoFvSzkWYNdz0AOiw\nqVFVAzIBvNS4he6blXlpxvi8vtx4Bkg86uwUlauKtUbtRxy7PaUYJ966dgvYH6oB\nEqRPXqSc0d4GaY+RS6LzcXmwLYmsXwZV+GwY9Q8Y445vuP20Ae/dc2l9R19Dp90U\nYWKU49QgXIrGqZ0vL4StWuy10Y3tpBdW12qBpVGwUIxMhY2dAR5nWrXnqbqXZ3KK\novWPPKj0+SUN/RKglzNjezkvJqcfTHWn32+wqjTzAivYIYZhFtYRje95OzGnjp3q\nVQm/hXZGWaJdNCmu94oFcQKCAQEA/iRxbMxY3ZC2E3VD9PzTatRWxJ0ZgR2ZvXQZ\nDZe+Ut1bzuKerPQIkGNDAqRjicYSS6QbtopNbVjyNpz7lJduXXohpTSDrWlIjfto\n/dQ8AFHOEeM2ynp/s+Q8/fzXAbgmBmgFpGOf/bYzDWuweQ9G29msJ7G8py+Lo5RH\nb6ZmhvkGVez4m3mR7B3fbRMO/K/4fyRRJm40Nc3aAk+UbnhL/Nl8nMRC+bkjJv0N\nG4Pf6Fhf99sqJR7EbS2B5p9C+m6Du9zVC/zmIhOSg7Cg6/VGLdSX/el7QgL9r8Ld\n71a1Bn4hTeWnRgkyyC2c/oiCx2GcLFMNXZECIqUNhpZDsaNz/wKCAQEA6RHiywU+\niVyRW28RP3UvoKhm0RqWH8kFJ6SjATi0QDTNUAOEtTOXAmyc9FuxkBQjoIi8qVby\nYwZF9YFXb1o823J4EafEKX1D9gGHeV22FlzhMSBOzf0KTi1R9IAJoIScBIyNyamZ\nKwAfa7bLCbxNBiQG3JYmQqI3OE6VFFM7uuIWvZHF26Rt8HLKYXtRzZ/phO3mJ4Ke\nyQYfl+yF5PWueGpLJAjNYI3E2TxxudQMtYkWDV6o8OJrQ66bnUcHMxi1XPNYDlBM\nAQsGHIN7+qYx5EY7fHK1kzChYOoORsqjGwj9SSEdnNTM3uB6PLXnJsoG0NTaaoVo\nW5rfnCPjI0gYSQKCAQBlMj24BOad0zGtLdSRiNrmfwbN44B0WUUOm1wefX3boSkd\niD+GvuVqGRxlwO+hvK0sUXx3gzqxf+lyta+3y1S3BBrBndeRBYtOff2glRIPToOv\nu7nlhkGzb/6ZZER4+sqpYmJcww7CB/rsLSVoDx04DcTvSWbFa7k+uZx4aNoKhL5x\nGJslzZK9YmfFFwGwvKFGfz+Q/fDsO7vDj8ya8GvRkwh7o+rHZWEJ9Vlyy2AtNIOC\nPlLZ1RaCIszG+EPDVJ4///8Vdu5sQz7kEUECs/ft5+ldwcrCzk4V3pJg6zXKEA9S\n5U9mI+OEsiUBdXodylBVlfyMdWFUSkTIgq0R3vQhAoIBABtLb+7st00o3REDKdbv\np1s+PYRBg9FHHmZtHnXXKSzXwi+bqd/6obWz+JGZZ2sDIMT9HnMKbqpwIqNEuXOd\n8sCUYEFZD1z4gYv+09m/wsJNsEWrje8LsjhDkHR8xiPZQ9g4iaZTSU/C3OslZhPG\nzJJqh68vml11V9gtQ8I0mSsirR0YRD6bvBBLsS3HXmYhUxyxK6H25xeNswd8uJV+\nvCb388LNkRe8oo/6RytHDRH5cu6v5kMHkR5FBY5eshYmz56KFQbgGnaIzvdp4owR\nCIi+PNsvJ9qL+Go8Ht3lf0J8RAVbbndeaHu1eDtB5kcho7izJL0S0Izhz0we28vW\n9pkCggEAbxVbSvo1zwI6rJ5V5hNA3mLfyQfZbdGa3DvsJNpYkkKfcDDCY0A5c87v\naIXJs+Mv2Ec/jNlQnIgrAavrM4Q8QxsBCfQREfb2GK9xZPINAZ9BZAyMcqO5FIUG\n2b5SKxXWVaFpt52CsKXQIIJUy3VI9lyvKNQc9xKIXarYiMyC9X4/tVmqZqIJwPZZ\nZqWeptNm5dyIGHbKsxIXdYBgD8TKb22nFaKbRX7dB11zGfs3o5rOftWWew7/ha3Q\nePN9vy8x0PXfKzBbWNgOwu/uv4uQF0mrhHb+sn6N2XSj3v20nJz562ropN3tI8oe\nhpUq0eKgdGHc2R4r57soRvGoGy2DtA==\n-----END PRIVATE KEY-----";
        private const string SM2_CERTIFICATE = "-----BEGIN CERTIFICATE-----\nMIICNzCCAdygAwIBAgIJAOWoGwJCnY0IMAoGCCqBHM9VAYN1MGcxCzAJBgNVBAYT\nAkNOMRAwDgYDVQQIDAdCZWlqaW5nMRAwDgYDVQQHDAdIYWlEaWFuMRMwEQYDVQQK\nDApHTUNlcnQub3JnMR8wHQYDVQQDDBZHTUNlcnQgR00gUm9vdCBDQSAtIDAxMB4X\nDTIyMTEwOTEzMTIyMFoXDTIzMTEwOTEzMTIyMFowSzEtMCsGA1UEAwwkU0tJVC5G\nbHVybEh0dHBDbGllbnQuV2VjaGF0LlRlbnBheVYzMQ0wCwYDVQQKDARTS0lUMQsw\nCQYDVQQGEwJDTjBZMBMGByqGSM49AgEGCCqBHM9VAYItA0IABMXP1hZc2zBzreRN\nZgOR9hklE01tw10RDUfj176EXcVoVOvITMENJ3HREQtDPlOfz8i1SXCQEwclYyxI\n2KcTdKqjgYwwgYkwDAYDVR0TAQH/BAIwADALBgNVHQ8EBAMCA/gwLAYJYIZIAYb4\nQgENBB8WHUdNQ2VydC5vcmcgU2lnbmVkIENlcnRpZmljYXRlMB0GA1UdDgQWBBRj\nIhoxmSgP84XT/scjkQNSWylMFTAfBgNVHSMEGDAWgBR/Wl47AIRZKg+YvqEObzmV\nQxBNBzAKBggqgRzPVQGDdQNJADBGAiEAnXykM0qDOWay2EMB6+c6YJ7h4n7Wbju7\nXuT5RkuM/3ICIQDAA3sLba/dQMhmKkCoJl31iZwYKz7NP+0aq6NhWDommQ==\n-----END CERTIFICATE-----";
        private const string SM2_PRIVATE_KEY = "-----BEGIN PRIVATE KEY-----\nMIGTAgEAMBMGByqGSM49AgEGCCqBHM9VAYItBHkwdwIBAQQg3WePog9R4UV/EVlk\nCw8YHu+rXC/imiB89jFmaAPeXz6gCgYIKoEcz1UBgi2hRANCAATFz9YWXNswc63k\nTWYDkfYZJRNNbcNdEQ1H49e+hF3FaFTryEzBDSdx0RELQz5Tn8/ItUlwkBMHJWMs\nSNinE3Sq\n-----END PRIVATE KEY-----";
        private const string MOCK_CERT_SN = "f2122a10319b84c2adbf83330411d7b3";
        private const string MOCK_PLAIN_STR = "U0tJVC5GbHVybEh0dHBDbGllbnQuV2VjaGF0LlRlbnBheVYz";

        private static readonly (string Name, Func<bool, WechatTenpayClient> ClientFactory, Func<string, string> Decryptor) TestEncrptionRSA =
            ("RSA", CreateMockClientUseRSA, cipher => Utilities.RSAUtility.DecryptWithECB(RSA_PRIVATE_KEY, (EncodedString)cipher)!);
        private static readonly (string Name, Func<bool, WechatTenpayClient> ClientFactory, Func<string, string> Decryptor) TestEncrptionSM2 =
            ("SM2", CreateMockClientUseSM2, cipher => Utilities.SM2Utility.Decrypt(SM2_PRIVATE_KEY, (EncodedString)cipher)!);

        private static async Task TestRequestEncryptionAsync<TRequest>(
            (string Name, Func<bool, WechatTenpayClient> ClientFactory, Func<string, string> Decryptor) encryption,
            Func<WechatTenpayClient, TRequest, CancellationToken, Task> executorFn,
            Func<TRequest> requestModelMockFn,
            params Func<TRequest, string>[] requestProperyGetterFns)
            where TRequest : WechatTenpayRequest
        {
            Assert.NotNull(requestModelMockFn);
            Assert.NotEmpty(requestProperyGetterFns);

            foreach (bool autoEncrypt in new[] { false, true })
            {
                using var client = encryption.ClientFactory(autoEncrypt);
                var request = requestModelMockFn();
                if (autoEncrypt)
                    await executorFn(client, request, CompactTestContext.Current.CancellationToken);
                else
                    await client.EncryptRequestSensitivePropertyAsync(request, CompactTestContext.Current.CancellationToken);

                Assert.Equal(MOCK_CERT_SN, request.WechatpaySerialNumber!, ignoreCase: true);
                foreach (var getterFn in requestProperyGetterFns)
                {
                    string? cipherStr = getterFn(request);
                    Assert.NotEqual(MOCK_PLAIN_STR, cipherStr);
                    Assert.Equal(MOCK_PLAIN_STR, encryption.Decryptor(cipherStr));
                }
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /apply4sub/sub_merchants/{sub_mchid}/modify-settlement）")]
        public async Task TestEncryptRequestSensitiveProperty_ModifyApplyForSubMerchantSettlementRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteModifyApplyForSubMerchantSettlementAsync,
                    static () => new Models.ModifyApplyForSubMerchantSettlementRequest()
                    {
                        SubMerchantId = "TEST",
                        AccountName = MOCK_PLAIN_STR,
                        AccountNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.AccountName!,
                    static (request) => request.AccountNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /apply4subject/applyment）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateApplyForSubjectApplymentRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateApplyForSubjectApplymentAsync,
                    static () => new Models.CreateApplyForSubjectApplymentRequest()
                    {
                        Contact = new Models.CreateApplyForSubjectApplymentRequest.Types.Contact()
                        {
                            ContactName = MOCK_PLAIN_STR,
                            IdNumber = MOCK_PLAIN_STR,
                            MobileNumber = MOCK_PLAIN_STR
                        },
                        Identification = new Models.CreateApplyForSubjectApplymentRequest.Types.Identification()
                        {
                            IdName = MOCK_PLAIN_STR,
                            IdNumber = MOCK_PLAIN_STR,
                            IdAddress = MOCK_PLAIN_STR
                        },
#pragma warning disable CS0618
                        UBOList = new List<Models.CreateApplyForSubjectApplymentRequest.Types.UBO>()
                        {
                            new Models.CreateApplyForSubjectApplymentRequest.Types.UBO()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR,
                                IdAddress = MOCK_PLAIN_STR
                            }
                        }
#pragma warning restore CS0618
                    },
                    static (request) => request.Contact!.ContactName!,
                    static (request) => request.Contact!.IdNumber!,
                    static (request) => request.Contact!.MobileNumber!,
                    static (request) => request.Identification!.IdName!,
                    static (request) => request.Identification!.IdNumber!,
                    static (request) => request.Identification!.IdAddress!,
#pragma warning disable CS0618
                    static (request) => request.UBOList![0].IdName!,
                    static (request) => request.UBOList![0].IdNumber!,
                    static (request) => request.UBOList![0].IdAddress!
#pragma warning restore CS0618
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /applyment4sub/applyment）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateApplyForSubMerchantApplymentRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateApplyForSubMerchantApplymentAsync,
                    static () => new Models.CreateApplyForSubMerchantApplymentRequest()
                    {
                        Contact = new Models.CreateApplyForSubMerchantApplymentRequest.Types.Contact()
                        {
                            ContactName = MOCK_PLAIN_STR,
                            IdNumber = MOCK_PLAIN_STR,
                            MobileNumber = MOCK_PLAIN_STR,
                            Email = MOCK_PLAIN_STR
                        },
                        Subject = new Models.CreateApplyForSubMerchantApplymentRequest.Types.Subject()
                        {
                            Identity = new Models.CreateApplyForSubMerchantApplymentRequest.Types.Subject.Types.Identity()
                            {
                                IdCard = new Models.CreateApplyForSubMerchantApplymentRequest.Types.Subject.Types.Identity.Types.IdCard()
                                {
                                    IdCardName = MOCK_PLAIN_STR,
                                    IdCardNumber = MOCK_PLAIN_STR,
                                    IdCardAddress = MOCK_PLAIN_STR
                                },
                                IdDocument = new Models.CreateApplyForSubMerchantApplymentRequest.Types.Subject.Types.Identity.Types.IdDocument()
                                {
                                    IdDocumentName = MOCK_PLAIN_STR,
                                    IdDocumentNumber = MOCK_PLAIN_STR,
                                    IdDocumentAddress = MOCK_PLAIN_STR
                                }
                            },
                            UBOList = new List<Models.CreateApplyForSubMerchantApplymentRequest.Types.Subject.Types.UBO>()
                            {
                                new Models.CreateApplyForSubMerchantApplymentRequest.Types.Subject.Types.UBO()
                                {
                                    IdName = MOCK_PLAIN_STR,
                                    IdNumber = MOCK_PLAIN_STR,
                                    IdAddress = MOCK_PLAIN_STR
                                }
                            }
                        },
                        BankAccount = new Models.CreateApplyForSubMerchantApplymentRequest.Types.BankAccount()
                        {
                            AccountName = MOCK_PLAIN_STR,
                            AccountNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Contact!.ContactName!,
                    static (request) => request.Contact!.IdNumber!,
                    static (request) => request.Contact!.MobileNumber!,
                    static (request) => request.Contact!.Email!,
                    static (request) => request.Subject!.Identity!.IdCard!.IdCardName!,
                    static (request) => request.Subject!.Identity!.IdCard!.IdCardNumber!,
                    static (request) => request.Subject!.Identity!.IdCard!.IdCardAddress!,
                    static (request) => request.Subject!.Identity!.IdDocument!.IdDocumentName!,
                    static (request) => request.Subject!.Identity!.IdDocument!.IdDocumentNumber!,
                    static (request) => request.Subject!.Identity!.IdDocument!.IdDocumentAddress!,
                    static (request) => request.Subject!.UBOList![0].IdName!,
                    static (request) => request.Subject!.UBOList![0].IdNumber!,
                    static (request) => request.Subject!.UBOList![0].IdAddress!,
                    static (request) => request.BankAccount!.AccountName!,
                    static (request) => request.BankAccount!.AccountNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /bank-transfer/batches）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateBankTransferBatchRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteBankExtensions.ExecuteCreateBankTransferBatchAsync,
                    static () => new Models.CreateBankTransferBatchRequest()
                    {
                        TransferDetailList = new List<Models.CreateBankTransferBatchRequest.Types.TransferDetail>()
                        {
                            new Models.CreateBankTransferBatchRequest.Types.TransferDetail()
                            {
                                UserName = MOCK_PLAIN_STR,
                                UserIdCardNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.TransferDetailList![0].UserName!,
                    static (request) => request.TransferDetailList![0].UserIdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /brand/applyments）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateBrandApplymentRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateBrandApplymentAsync,
                    static () => new Models.CreateBrandApplymentRequest()
                    {
                        Administrator = new Models.CreateBrandApplymentRequest.Types.Administrator()
                        {
                            AdminName = MOCK_PLAIN_STR,
                            IdCardNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Administrator!.AdminName!,
                    static (request) => request.Administrator!.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[PATCH] /brand/partner/card-member/user-cards/{user_card_code}）")]
        public async Task TestEncryptRequestSensitiveProperty_UpdateBrandPartnerCardMemberUserCardRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteUpdateBrandPartnerCardMemberUserCardAsync,
                    static () => new Models.UpdateBrandPartnerCardMemberUserCardRequest()
                    {
                        UserCardCode = "TEST",
                        MobileNumber = MOCK_PLAIN_STR,
                        UserInfo = new Models.UpdateBrandPartnerCardMemberUserCardRequest.Types.UserInfo()
                        {
                            CommonFieldList = new List<Models.UpdateBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CommonField>()
                            {
                                new Models.UpdateBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CommonField()
                                {
                                    Value = MOCK_PLAIN_STR
                                }
                            },
                            CustomFieldList = new List<Models.UpdateBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CustomField>()
                            {
                                new Models.UpdateBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CustomField()
                                {
                                    Values = new List<string>() { MOCK_PLAIN_STR }
                                }
                            }
                        }
                    },
                    static (request) => request.MobileNumber!,
                    static (request) => request.UserInfo!.CommonFieldList![0].Value!,
                    static (request) => request.UserInfo!.CustomFieldList![0].Values![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /brand/partner/card-member/user-cards/{user_card_code}/confirm）")]
        public async Task TestEncryptRequestSensitiveProperty_ConfirmBrandPartnerCardMemberUserCardRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteConfirmBrandPartnerCardMemberUserCardAsync,
                    static () => new Models.ConfirmBrandPartnerCardMemberUserCardRequest()
                    {
                        UserCardCode = "TEST",
                        MobileNumber = MOCK_PLAIN_STR,
                        UserInfo = new Models.ConfirmBrandPartnerCardMemberUserCardRequest.Types.UserInfo()
                        {
                            CommonFieldList = new List<Models.ConfirmBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CommonField>()
                            {
                                new Models.ConfirmBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CommonField()
                                {
                                    Value = MOCK_PLAIN_STR
                                }
                            },
                            CustomFieldList = new List<Models.ConfirmBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CustomField>()
                            {
                                new Models.ConfirmBrandPartnerCardMemberUserCardRequest.Types.UserInfo.Types.CustomField()
                                {
                                    Values = new List<string>() { MOCK_PLAIN_STR }
                                }
                            }
                        }
                    },
                    static (request) => request.MobileNumber!,
                    static (request) => request.UserInfo!.CommonFieldList![0].Value!,
                    static (request) => request.UserInfo!.CustomFieldList![0].Values![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /brand/partner/card-member/user-cards/import-by-openid）")]
        public async Task TestEncryptRequestSensitiveProperty_ImportBrandPartnerCardMemberUserCardByOpenIdRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteImportBrandPartnerCardMemberUserCardByOpenIdAsync,
                    static () => new Models.ImportBrandPartnerCardMemberUserCardByOpenIdRequest()
                    {
                        MobileNumber = MOCK_PLAIN_STR,
                        UserInfo = new Models.ImportBrandPartnerCardMemberUserCardByOpenIdRequest.Types.UserInfo()
                        {
                            CommonFieldList = new List<Models.ImportBrandPartnerCardMemberUserCardByOpenIdRequest.Types.UserInfo.Types.CommonField>()
                            {
                                new Models.ImportBrandPartnerCardMemberUserCardByOpenIdRequest.Types.UserInfo.Types.CommonField()
                                {
                                    Value = MOCK_PLAIN_STR
                                }
                            },
                            CustomFieldList = new List<Models.ImportBrandPartnerCardMemberUserCardByOpenIdRequest.Types.UserInfo.Types.CustomField>()
                            {
                                new Models.ImportBrandPartnerCardMemberUserCardByOpenIdRequest.Types.UserInfo.Types.CustomField()
                                {
                                    Values = new List<string>() { MOCK_PLAIN_STR }
                                }
                            }
                        }
                    },
                    static (request) => request.MobileNumber!,
                    static (request) => request.UserInfo!.CommonFieldList![0].Value!,
                    static (request) => request.UserInfo!.CustomFieldList![0].Values![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /brand/profitsharing/orders）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateBrandProfitSharingOrderRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateBrandProfitSharingOrderAsync,
                    static () => new Models.CreateBrandProfitSharingOrderRequest()
                    {
                        ReceiverList = new List<Models.CreateBrandProfitSharingOrderRequest.Types.Receiver>()
                        {
                            new Models.CreateBrandProfitSharingOrderRequest.Types.Receiver()
                            {
                                Name = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.ReceiverList![0].Name!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[GET] /capital/capitallhh/banks/search-banks-by-bank-account）")]
        public async Task TestEncryptRequestSensitiveProperty_QueryCapitalBanksByBankAccountRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteQueryCapitalBanksByBankAccountAsync,
                    static () => new Models.QueryCapitalBanksByBankAccountRequest()
                    {
                        AccountNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.AccountNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /combine-transactions/app）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateCombineTransactionAppRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateCombineTransactionAppAsync,
                    static () => new Models.CreateCombineTransactionAppRequest()
                    {
                        CombinePayer = new Models.CreateCombineTransactionAppRequest.Types.Payer()
                        {
                            Identity = new Models.CreateCombineTransactionAppRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.CombinePayer!.Identity!.IdName!,
                    static (request) => request.CombinePayer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /combine-transactions/h5）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateCombineTransactionH5Request()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateCombineTransactionH5Async,
                    static () => new Models.CreateCombineTransactionH5Request()
                    {
                        CombinePayer = new Models.CreateCombineTransactionH5Request.Types.Payer()
                        {
                            Identity = new Models.CreateCombineTransactionH5Request.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.CombinePayer!.Identity!.IdName!,
                    static (request) => request.CombinePayer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /combine-transactions/jsapi）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateCombineTransactionJsapiRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateCombineTransactionJsapiAsync,
                    static () => new Models.CreateCombineTransactionJsapiRequest()
                    {
                        CombinePayer = new Models.CreateCombineTransactionJsapiRequest.Types.Payer()
                        {
                            Identity = new Models.CreateCombineTransactionJsapiRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.CombinePayer!.Identity!.IdName!,
                    static (request) => request.CombinePayer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /combine-transactions/miniprogram）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateCombineTransactionMiniProgramRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateCombineTransactionMiniProgramAsync,
                    static () => new Models.CreateCombineTransactionMiniProgramRequest()
                    {
                        CombinePayer = new Models.CreateCombineTransactionMiniProgramRequest.Types.Payer()
                        {
                            Identity = new Models.CreateCombineTransactionMiniProgramRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.CombinePayer!.Identity!.IdName!,
                    static (request) => request.CombinePayer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /combine-transactions/native）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateCombineTransactionNativeRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateCombineTransactionNativeAsync,
                    static () => new Models.CreateCombineTransactionNativeRequest()
                    {
                        CombinePayer = new Models.CreateCombineTransactionNativeRequest.Types.Payer()
                        {
                            Identity = new Models.CreateCombineTransactionNativeRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.CombinePayer!.Identity!.IdName!,
                    static (request) => request.CombinePayer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /ecommerce/account/apply-cancel-withdraw）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateEcommerceAccountCancelWithdrawApplicationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateEcommerceAccountCancelWithdrawApplicationAsync,
                    static () => new Models.CreateEcommerceAccountCancelWithdrawApplicationRequest()
                    {
                        Payee = new Models.CreateEcommerceAccountCancelWithdrawApplicationRequest.Types.Payee()
                        {
                            BankAccount = new Models.CreateEcommerceAccountCancelWithdrawApplicationRequest.Types.Payee.Types.BankAccount()
                            {
                                AccountName = MOCK_PLAIN_STR,
                                AccountNumber = MOCK_PLAIN_STR
                            },
                            Identify = new Models.CreateEcommerceAccountCancelWithdrawApplicationRequest.Types.Payee.Types.Identify()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payee!.BankAccount!.AccountName!,
                    static (request) => request.Payee!.BankAccount!.AccountNumber!,
                    static (request) => request.Payee!.Identify!.IdName!,
                    static (request) => request.Payee!.Identify!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /ecommerce/applyments）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateEcommerceApplymentRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateEcommerceApplymentAsync,
                    static () => new Models.CreateEcommerceApplymentRequest()
                    {
                        Contact = new Models.CreateEcommerceApplymentRequest.Types.Contact()
                        {
                            ContactName = MOCK_PLAIN_STR,
                            IdNumber = MOCK_PLAIN_STR,
                            MobileNumber = MOCK_PLAIN_STR,
                            Email = MOCK_PLAIN_STR
                        },
                        IdCard = new Models.CreateEcommerceApplymentRequest.Types.IdCard()
                        {
                            IdCardName = MOCK_PLAIN_STR,
                            IdCardNumber = MOCK_PLAIN_STR,
                            IdCardAddress = MOCK_PLAIN_STR
                        },
                        IdDocument = new Models.CreateEcommerceApplymentRequest.Types.IdDocument()
                        {
                            IdDocumentName = MOCK_PLAIN_STR,
                            IdDocumentNumber = MOCK_PLAIN_STR,
                            IdDocumentAddress = MOCK_PLAIN_STR
                        },
                        UBOList = new List<Models.CreateEcommerceApplymentRequest.Types.UBO>()
                        {
                            new Models.CreateEcommerceApplymentRequest.Types.UBO()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR,
                                IdAddress = MOCK_PLAIN_STR
                            }
                        },
                        BankAccount = new Models.CreateEcommerceApplymentRequest.Types.BankAccount()
                        {
                            AccountName = MOCK_PLAIN_STR,
                            AccountNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Contact!.ContactName!,
                    static (request) => request.Contact!.IdNumber!,
                    static (request) => request.Contact!.MobileNumber!,
                    static (request) => request.Contact!.Email!,
                    static (request) => request.IdCard!.IdCardName!,
                    static (request) => request.IdCard!.IdCardNumber!,
                    static (request) => request.IdCard!.IdCardAddress!,
                    static (request) => request.IdDocument!.IdDocumentName!,
                    static (request) => request.IdDocument!.IdDocumentNumber!,
                    static (request) => request.IdDocument!.IdDocumentAddress!,
                    static (request) => request.UBOList![0].IdName!,
                    static (request) => request.UBOList![0].IdNumber!,
                    static (request) => request.UBOList![0].IdAddress!,
                    static (request) => request.BankAccount!.AccountName!,
                    static (request) => request.BankAccount!.AccountNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /ecommerce/mch-transfer/transfer-bills）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateEcommerceMerchantTransferBillRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateEcommerceMerchantTransferBillAsync,
                    static () => new Models.CreateEcommerceMerchantTransferBillRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /ecommerce/profitsharing/orders）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateEcommerceProfitSharingOrderRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateEcommerceProfitSharingOrderAsync,
                    static () => new Models.CreateEcommerceProfitSharingOrderRequest()
                    {
                        ReceiverList = new List<Models.CreateEcommerceProfitSharingOrderRequest.Types.Receiver>()
                        {
                            new Models.CreateEcommerceProfitSharingOrderRequest.Types.Receiver()
                            {
                                Name = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.ReceiverList![0].Name!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /ecommerce/profitsharing/receivers/add）")]
        public async Task TestEncryptRequestSensitiveProperty_AddEcommerceProfitSharingReceiverRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteAddEcommerceProfitSharingReceiverAsync,
                    static () => new Models.AddEcommerceProfitSharingReceiverRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /ecommerce/refunds/{refund_id}/apply-abnormal-refund）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateEcommerceAbnormalRefundApplyRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateEcommerceAbnormalRefundApplyAsync,
                    static () => new Models.CreateEcommerceAbnormalRefundApplyRequest()
                    {
                        RefundId = "TEST",
                        BankAccountNumber = MOCK_PLAIN_STR,
                        RealName = MOCK_PLAIN_STR
                    },
                    static (request) => request.BankAccountNumber!,
                    static (request) => request.RealName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[GET] /ecommerce/subject-sub-merchants）")]
        public async Task TestEncryptRequestSensitiveProperty_QueryEcommerceSubjectSubMerchantsRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteQueryEcommerceSubjectSubMerchantsAsync,
                    static () => new Models.QueryEcommerceSubjectSubMerchantsRequest()
                    {
                        CertificateNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.CertificateNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /eduschoolpay/contracts/presign）")]
        public async Task TestEncryptRequestSensitiveProperty_PresignEducationSchoolPayContractRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecutePresignEducationSchoolPayContractAsync,
                    static () => new Models.PresignEducationSchoolPayContractRequest()
                    {
                        Identity = new Models.PresignEducationSchoolPayContractRequest.Types.Identity()
                        {
                            RealName = MOCK_PLAIN_STR,
                            CredentialNumber = MOCK_PLAIN_STR
                        },
                        BankCard = new Models.PresignEducationSchoolPayContractRequest.Types.BankCard()
                        {
                            BankCardNumber = MOCK_PLAIN_STR,
                            MobileNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Identity!.RealName!,
                    static (request) => request.Identity!.CredentialNumber!,
                    static (request) => request.BankCard!.BankCardNumber!,
                    static (request) => request.BankCard!.MobileNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /fund-app/mch-transfer/transfer-bills）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateFundAppMerchantTransferBillRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateFundAppMerchantTransferBillAsync,
                    static () => new Models.CreateFundAppMerchantTransferBillRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /fund-app/mch-transfer/transfer-bills/pre-transfer-with-authorization）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateFundAppMerchantTransferBillPreTransferWithAuthorizationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateFundAppMerchantTransferBillPreTransferWithAuthorizationAsync,
                    static () => new Models.CreateFundAppMerchantTransferBillPreTransferWithAuthorizationRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /fund-app/mch-transfer/transfer-bills/transfer）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateFundAppMerchantTransferBillTransferRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateFundAppMerchantTransferBillTransferAsync,
                    static () => new Models.CreateFundAppMerchantTransferBillTransferRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /fund-app/mch-transfer/transfer-to-qq-wallet-bills）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateFundAppMerchantTransferToQQWalletBillRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateFundAppMerchantTransferToQQWalletBillAsync,
                    static () => new Models.CreateFundAppMerchantTransferToQQWalletBillRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /fund-app/brand-redpacket/brand-merchant-batches）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateFundAppBrandRedPacketBrandMerchantBatchRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateFundAppBrandRedPacketBrandMerchantBatchAsync,
                    static () => new Models.CreateFundAppBrandRedPacketBrandMerchantBatchRequest()
                    {
                        TransferDetailList = new List<Models.CreateFundAppBrandRedPacketBrandMerchantBatchRequest.Types.TransferDetail>()
                        {
                            new Models.CreateFundAppBrandRedPacketBrandMerchantBatchRequest.Types.TransferDetail()
                            {
                                UserName = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.TransferDetailList![0].UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /inspolicymgr/deduct/policies）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateInsurancePolicyManagerDeductPolicyRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateInsurancePolicyManagerDeductPolicyAsync,
                    static () => new Models.CreateInsurancePolicyManagerDeductPolicyRequest()
                    {
                        InsuredNameList = new List<string>() { MOCK_PLAIN_STR }
                    },
                    static (request) => request.InsuredNameList![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[PATCH] /inspolicymgr/deduct/policies/{out_insurance_no}）")]
        public async Task TestEncryptRequestSensitiveProperty_UpdateInsurancePolicyManagerDeductPolicyRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteUpdateInsurancePolicyManagerDeductPolicyAsync,
                    static () => new Models.UpdateInsurancePolicyManagerDeductPolicyRequest()
                    {
                        OutInsuranceNumber = "TEST",
                        InsuredNameList = new List<string>() { MOCK_PLAIN_STR }
                    },
                    static (request) => request.InsuredNameList![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /inspolicymgr/user-pay/policies）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateInsurancePolicyManagerUserPayPolicyRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateInsurancePolicyManagerUserPayPolicyAsync,
                    static () => new Models.CreateInsurancePolicyManagerUserPayPolicyRequest()
                    {
                        InsuredNameList = new List<string>() { MOCK_PLAIN_STR }
                    },
                    static (request) => request.InsuredNameList![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[PATCH] /inspolicymgr/user-pay/policies/{out_insurance_no}）")]
        public async Task TestEncryptRequestSensitiveProperty_UpdateInsurancePolicyManagerUserPayPolicyRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteUpdateInsurancePolicyManagerUserPayPolicyAsync,
                    static () => new Models.UpdateInsurancePolicyManagerUserPayPolicyRequest()
                    {
                        OutInsuranceNumber = "TEST",
                        InsuredNameList = new List<string>() { MOCK_PLAIN_STR }
                    },
                    static (request) => request.InsuredNameList![0]!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /marketing/membercard-open/cards/{card_id}/phone-membercard/import）")]
        public async Task TestEncryptRequestSensitiveProperty_ImportMarketingMemberCardOpenCardPhoneRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteImportMarketingMemberCardOpenCardPhoneAsync,
                    static () => new Models.ImportMarketingMemberCardOpenCardPhoneRequest()
                    {
                        CardId = "TEST",
                        MobileNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.MobileNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /marketing/shopping-receipt/shoppingreceipts）")]
        public async Task TestEncryptRequestSensitiveProperty_UploadMarketingShoppingReceiptRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteUploadMarketingShoppingReceiptAsync,
                    static () => new Models.UploadMarketingShoppingReceiptRequest()
                    {
                        MerchantContactInformation = new Models.UploadMarketingShoppingReceiptRequest.Types.MerchantContactInformation()
                        {
                            ConsultationPhoneNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.MerchantContactInformation!.ConsultationPhoneNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /mch_operate/risk/withdrawl-apply）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateMerchantOperateRiskWithdrawlApplyRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteBankExtensions.ExecuteCreateMerchantOperateRiskWithdrawlApplyAsync,
                    static () => new Models.CreateMerchantOperateRiskWithdrawlApplyRequest()
                    {
                        Payee = new Models.CreateMerchantOperateRiskWithdrawlApplyRequest.Types.Payee()
                        {
                            BankAccount = new Models.CreateMerchantOperateRiskWithdrawlApplyRequest.Types.Payee.Types.BankAccount()
                            {
                                AccountName = MOCK_PLAIN_STR,
                                AccountNumber = MOCK_PLAIN_STR
                            },
                            Identity = new Models.CreateMerchantOperateRiskWithdrawlApplyRequest.Types.Payee.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR,
                            }
                        }
                    },
                    static (request) => request.Payee!.BankAccount!.AccountName!,
                    static (request) => request.Payee!.BankAccount!.AccountNumber!,
                    static (request) => request.Payee!.Identity!.IdName!,
                    static (request) => request.Payee!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /mchalterapply/mchcontactalterapplyment）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateMerchantAlterApplyMerchantContactAlterApplymentRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateMerchantAlterApplyMerchantContactAlterApplymentAsync,
                    static () => new Models.CreateMerchantAlterApplyMerchantContactAlterApplymentRequest()
                    {
                        Contact = new Models.CreateMerchantAlterApplyMerchantContactAlterApplymentRequest.Types.Contact()
                        {
                            ContactName = MOCK_PLAIN_STR,
                            IdNumber = MOCK_PLAIN_STR,
                            MobileNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Contact!.ContactName!,
                    static (request) => request.Contact!.IdNumber!,
                    static (request) => request.Contact!.MobileNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /mchalterapply/mchsubjectalterapplyment）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateMerchantAlterApplyMerchantSubjectAlterApplymentRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateMerchantAlterApplyMerchantSubjectAlterApplymentAsync,
                    static () => new Models.CreateMerchantAlterApplyMerchantSubjectAlterApplymentRequest()
                    {
                        LegalPerson = new Models.CreateMerchantAlterApplyMerchantSubjectAlterApplymentRequest.Types.LegalPerson()
                        {
                            IdName = MOCK_PLAIN_STR,
                            IdNumber = MOCK_PLAIN_STR,
                            IdAddress = MOCK_PLAIN_STR
                        },
                        UBOList = new List<Models.CreateMerchantAlterApplyMerchantSubjectAlterApplymentRequest.Types.UBO>()
                        {
                            new Models.CreateMerchantAlterApplyMerchantSubjectAlterApplymentRequest.Types.UBO()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR,
                                IdAddress = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.LegalPerson!.IdName!,
                    static (request) => request.LegalPerson!.IdNumber!,
                    static (request) => request.LegalPerson!.IdAddress!,
                    static (request) => request.UBOList![0].IdName!,
                    static (request) => request.UBOList![0].IdNumber!,
                    static (request) => request.UBOList![0].IdAddress!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /med-ins/orders）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateMedicalInsuranceOrderRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateMedicalInsuranceOrderAsync,
                    static () => new Models.CreateMedicalInsuranceOrderRequest()
                    {
                        Payer = new Models.CreateMedicalInsuranceOrderRequest.Types.Payer()
                        {
                            Name = MOCK_PLAIN_STR,
                            IdDigest = MOCK_PLAIN_STR
                        },
                        Relative = new Models.CreateMedicalInsuranceOrderRequest.Types.Relative()
                        {
                            Name = MOCK_PLAIN_STR,
                            IdDigest = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Payer!.Name!,
                    static (request) => request.Payer!.IdDigest!,
                    static (request) => request.Relative!.Name!,
                    static (request) => request.Relative!.IdDigest!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /merchant-risk-manage/report-trade-union-information）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateMerchantRiskManageTradeUnionInformationReportRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreateMerchantRiskManageTradeUnionInformationReportAsync,
                    static () => new Models.CreateMerchantRiskManageTradeUnionInformationReportRequest()
                    {
                        PhoneNumber = MOCK_PLAIN_STR,
                        IdCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.PhoneNumber!,
                    static (request) => request.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /multiuse/users/{openid}/coupons）")]
        public async Task TestEncryptRequestSensitiveProperty_SendMultiuseUserCouponRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteSendMultiuseUserCouponAsync,
                    static () => new Models.SendMultiuseUserCouponRequest()
                    {
                        OpenId = "TEST",
                        UserName = MOCK_PLAIN_STR,
                        IdCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!,
                    static (request) => request.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiao-applications）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateNewTaxControlFapiaoApplicationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateNewTaxControlFapiaoApplicationAsync,
                    static () => new Models.CreateNewTaxControlFapiaoApplicationRequest()
                    {
                        Buyer = new Models.CreateNewTaxControlFapiaoApplicationRequest.Types.Buyer()
                        {
                            UserMobileNumber = MOCK_PLAIN_STR,
                            UserEmail = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Buyer!.UserMobileNumber!,
                    static (request) => request.Buyer!.UserEmail!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiao-applications/{fapiao_apply_id}/insert-cards）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateNewTaxControlFapiaoApplicationCardRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateNewTaxControlFapiaoApplicationCardAsync,
                    static () => new Models.CreateNewTaxControlFapiaoApplicationCardRequest()
                    {
                        FapiaoApplyId = "TEST",
                        Buyer = new Models.CreateNewTaxControlFapiaoApplicationCardRequest.Types.Buyer()
                        {
                            UserMobileNumber = MOCK_PLAIN_STR,
                            UserEmail = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Buyer!.UserMobileNumber!,
                    static (request) => request.Buyer!.UserEmail!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiao-applications/issue-general）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateNewTaxControlFapiaoApplicationIssueGeneralRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateNewTaxControlFapiaoApplicationIssueGeneralAsync,
                    static () => new Models.CreateNewTaxControlFapiaoApplicationIssueGeneralRequest()
                    {
                        Buyer = new Models.CreateNewTaxControlFapiaoApplicationIssueGeneralRequest.Types.Buyer()
                        {
                            UserMobileNumber = MOCK_PLAIN_STR,
                            UserEmail = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Buyer!.UserMobileNumber!,
                    static (request) => request.Buyer!.UserEmail!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiao-applications/issue-passenger-transport）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateNewTaxControlFapiaoApplicationIssuePassengerTransportAsync,
                    static () => new Models.CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest()
                    {
                        Buyer = new Models.CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest.Types.Buyer()
                        {
                            UserMobileNumber = MOCK_PLAIN_STR,
                            UserEmail = MOCK_PLAIN_STR
                        },
                        FapiaoInfo = new Models.CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest.Types.FapiaoInfo()
                        {
                            ItemList = new List<Models.CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest.Types.FapiaoInfo.Types.Item>()
                            {
                                new Models.CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest.Types.FapiaoInfo.Types.Item()
                                {
                                    PassengerInformation = new Models.CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest.Types.FapiaoInfo.Types.Item.Types.PassengerInformation()
                                    {
                                        CertificateNumber = MOCK_PLAIN_STR,
                                    }
                                }
                            }
                        }
                    },
                    static (request) => request.Buyer!.UserMobileNumber!,
                    static (request) => request.Buyer!.UserEmail!,
                    static (request) => request.FapiaoInfo!.ItemList![0].PassengerInformation!.CertificateNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiao-applications/issue-refined-oil）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateNewTaxControlFapiaoApplicationIssueRefinedOilRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateNewTaxControlFapiaoApplicationIssueRefinedOilAsync,
                    static () => new Models.CreateNewTaxControlFapiaoApplicationIssueRefinedOilRequest()
                    {
                        Buyer = new Models.CreateNewTaxControlFapiaoApplicationIssueRefinedOilRequest.Types.Buyer()
                        {
                            UserMobileNumber = MOCK_PLAIN_STR,
                            UserEmail = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.Buyer!.UserMobileNumber!,
                    static (request) => request.Buyer!.UserEmail!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiao-applications/real-estate-leasing）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateNewTaxControlFapiaoApplicationRealEstateLeasingAsync,
                    static () => new Models.CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest()
                    {
                        Buyer = new Models.CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest.Types.Buyer()
                        {
                            UserMobileNumber = MOCK_PLAIN_STR,
                            UserEmail = MOCK_PLAIN_STR
                        },
                        FapiaoInfo = new Models.CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest.Types.FapiaoInfo()
                        {
                            ItemList = new List<Models.CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest.Types.FapiaoInfo.Types.Item>()
                            {
                                new Models.CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest.Types.FapiaoInfo.Types.Item()
                                {
                                    RealEstateLeasingInformation = new Models.CreateNewTaxControlFapiaoApplicationRealEstateLeasingRequest.Types.FapiaoInfo.Types.Item.Types.RealEstateLeasingInformation()
                                    {
                                        CertificateNumber = MOCK_PLAIN_STR,
                                    }
                                }
                            }
                        }
                    },
                    static (request) => request.Buyer!.UserMobileNumber!,
                    static (request) => request.Buyer!.UserEmail!,
                    static (request) => request.FapiaoInfo!.ItemList![0].RealEstateLeasingInformation!.CertificateNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /new-tax-control-fapiao/fapiaomerchant/getspinviteurl）")]
        public async Task TestEncryptRequestSensitiveProperty_GetNewTaxControlFapiaoMerchantServicePartnerInviteUrlRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteGetNewTaxControlFapiaoMerchantServicePartnerInviteUrlAsync,
                    static () => new Models.GetNewTaxControlFapiaoMerchantServicePartnerInviteUrlRequest()
                    {
                        OperateUser = MOCK_PLAIN_STR
                    },
                    static (request) => request.OperateUser!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /papay/insurance-sign/contracts/pre-entrust-sign/h5）")]
        public async Task TestEncryptRequestSensitiveProperty_PresignPAPayInsuranceSignContractEntrustH5Request()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecutePresignPAPayInsuranceSignContractEntrustH5Async,
                    static () => new Models.PresignPAPayInsuranceSignContractEntrustH5Request()
                    {
                        RealIdentity = new Models.PresignPAPayInsuranceSignContractEntrustH5Request.Types.RealIdentity()
                        {
                            RealName = MOCK_PLAIN_STR,
                            IdCardNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.RealIdentity!.RealName!,
                    static (request) => request.RealIdentity!.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /papay/insurance-sign/contracts/pre-entrust-sign/jsapi）")]
        public async Task TestEncryptRequestSensitiveProperty_PresignPAPayInsuranceSignContractEntrustJsapiRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecutePresignPAPayInsuranceSignContractEntrustJsapiAsync,
                    static () => new Models.PresignPAPayInsuranceSignContractEntrustJsapiRequest()
                    {
                        RealIdentity = new Models.PresignPAPayInsuranceSignContractEntrustJsapiRequest.Types.RealIdentity()
                        {
                            RealName = MOCK_PLAIN_STR,
                            IdCardNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.RealIdentity!.RealName!,
                    static (request) => request.RealIdentity!.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /papay/insurance-sign/contracts/pre-entrust-sign/mini-program）")]
        public async Task TestEncryptRequestSensitiveProperty_PresignPAPayInsuranceSignContractEntrustMiniProgramRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecutePresignPAPayInsuranceSignContractEntrustMiniProgramAsync,
                    static () => new Models.PresignPAPayInsuranceSignContractEntrustMiniProgramRequest()
                    {
                        RealIdentity = new Models.PresignPAPayInsuranceSignContractEntrustMiniProgramRequest.Types.RealIdentity()
                        {
                            RealName = MOCK_PLAIN_STR,
                            IdCardNumber = MOCK_PLAIN_STR
                        }
                    },
                    static (request) => request.RealIdentity!.RealName!,
                    static (request) => request.RealIdentity!.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /partner-transfer/batches）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePartnerTransferBatchRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreatePartnerTransferBatchAsync,
                    static () => new Models.CreatePartnerTransferBatchRequest()
                    {
                        TransferDetailList = new List<Models.CreatePartnerTransferBatchRequest.Types.TransferDetail>()
                        {
                            new Models.CreatePartnerTransferBatchRequest.Types.TransferDetail()
                            {
                                UserName = MOCK_PLAIN_STR,
                                UserIdCardNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.TransferDetailList![0].UserName!,
                    static (request) => request.TransferDetailList![0].UserIdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/partner/transactions/app）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayPartnerTransactionAppRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreatePayPartnerTransactionAppAsync,
                    static () => new Models.CreatePayPartnerTransactionAppRequest()
                    {
                        Payer = new Models.CreatePayPartnerTransactionAppRequest.Types.Payer()
                        {
                            Identity = new Models.CreatePayPartnerTransactionAppRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/partner/transactions/h5）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayPartnerTransactionH5Request()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreatePayPartnerTransactionH5Async,
                    static () => new Models.CreatePayPartnerTransactionH5Request()
                    {
                        Payer = new Models.CreatePayPartnerTransactionH5Request.Types.Payer()
                        {
                            Identity = new Models.CreatePayPartnerTransactionH5Request.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/partner/transactions/jsapi）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayPartnerTransactionJsapiRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreatePayPartnerTransactionJsapiAsync,
                    static () => new Models.CreatePayPartnerTransactionJsapiRequest()
                    {
                        Payer = new Models.CreatePayPartnerTransactionJsapiRequest.Types.Payer()
                        {
                            Identity = new Models.CreatePayPartnerTransactionJsapiRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/partner/transactions/native）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayPartnerTransactionNativeRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteCreatePayPartnerTransactionNativeAsync,
                    static () => new Models.CreatePayPartnerTransactionNativeRequest()
                    {
                        Payer = new Models.CreatePayPartnerTransactionNativeRequest.Types.Payer()
                        {
                            Identity = new Models.CreatePayPartnerTransactionNativeRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/transactions/app）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayTransactionAppRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreatePayTransactionAppAsync,
                    static () => new Models.CreatePayTransactionAppRequest()
                    {
                        Payer = new Models.CreatePayTransactionAppRequest.Types.Payer()
                        {
                            Identity = new Models.CreatePayTransactionAppRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/transactions/h5）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayTransactionH5Request()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreatePayTransactionH5Async,
                    static () => new Models.CreatePayTransactionH5Request()
                    {
                        Payer = new Models.CreatePayTransactionH5Request.Types.Payer()
                        {
                            Identity = new Models.CreatePayTransactionH5Request.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/transactions/jsapi）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayTransactionJsapiRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreatePayTransactionJsapiAsync,
                    static () => new Models.CreatePayTransactionJsapiRequest()
                    {
                        Payer = new Models.CreatePayTransactionJsapiRequest.Types.Payer()
                        {
                            Identity = new Models.CreatePayTransactionJsapiRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /pay/transactions/native）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayTransactionNativeRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreatePayTransactionNativeAsync,
                    static () => new Models.CreatePayTransactionNativeRequest()
                    {
                        Payer = new Models.CreatePayTransactionNativeRequest.Types.Payer()
                        {
                            Identity = new Models.CreatePayTransactionNativeRequest.Types.Payer.Types.Identity()
                            {
                                IdName = MOCK_PLAIN_STR,
                                IdNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.Payer!.Identity!.IdName!,
                    static (request) => request.Payer!.Identity!.IdNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /payroll-card/authentications/pre-order-with-auth）")]
        public async Task TestEncryptRequestSensitiveProperty_PreorderPayrollCardAuthenticationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecutePreorderPayrollCardAuthenticationAsync,
                    static () => new Models.PreorderPayrollCardAuthenticationRequest()
                    {
                        UserName = MOCK_PLAIN_STR,
                        IdCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!,
                    static (request) => request.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /payroll-card/tokens）")]
        public async Task TestEncryptRequestSensitiveProperty_CreatePayrollCardTokenRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreatePayrollCardTokenAsync,
                    static () => new Models.CreatePayrollCardTokenRequest()
                    {
                        UserName = MOCK_PLAIN_STR,
                        IdCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!,
                    static (request) => request.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /payroll-card/wesure/token-validations）")]
        public async Task TestEncryptRequestSensitiveProperty_GetPayrollCardWesureTokenValidationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteGetPayrollCardWesureTokenValidationAsync,
                    static () => new Models.GetPayrollCardWesureTokenValidationRequest()
                    {
                        UserName = MOCK_PLAIN_STR,
                        IdCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!,
                    static (request) => request.IdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /platsolution/insurance/mch-transfer/reservation/apply）")]
        public async Task TestEncryptRequestSensitiveProperty_ApplyPlatformSolutionInsuranceMerchantTransferReservationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteApplyPlatformSolutionInsuranceMerchantTransferReservationAsync,
                    static () => new Models.ApplyPlatformSolutionInsuranceMerchantTransferReservationRequest()
                    {
                        UserName = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /profitsharing/orders）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateProfitSharingOrderRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateProfitSharingOrderAsync,
                    static () => new Models.CreateProfitSharingOrderRequest()
                    {
                        ReceiverList = new List<Models.CreateProfitSharingOrderRequest.Types.Receiver>()
                        {
                            new Models.CreateProfitSharingOrderRequest.Types.Receiver()
                            {
                                Name = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.ReceiverList![0].Name!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /profitsharing/receivers/add）")]
        public async Task TestEncryptRequestSensitiveProperty_AddProfitSharingReceiverRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteAddProfitSharingReceiverAsync,
                    static () => new Models.AddProfitSharingReceiverRequest()
                    {
                        Name = MOCK_PLAIN_STR
                    },
                    static (request) => request.Name!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /realname/verify）")]
        public async Task TestEncryptRequestSensitiveProperty_GetRealNameVerificationRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteGetRealNameVerificationAsync,
                    static () => new Models.GetRealNameVerificationRequest()
                    {
                        CredentialId = MOCK_PLAIN_STR,
                        CredentialName = MOCK_PLAIN_STR
                    },
                    static (request) => request.CredentialId!,
                    static (request) => request.CredentialName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /refund/domestic/refunds/{refund_id}/apply-abnormal-refund）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateRefundDomesticAbnormalRefundApply()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateRefundDomesticAbnormalRefundApplyAsync,
                    static () => new Models.CreateRefundDomesticAbnormalRefundApplyRequest()
                    {
                        RefundId = "TEST",
                        BankAccountNumber = MOCK_PLAIN_STR,
                        RealName = MOCK_PLAIN_STR
                    },
                    static (request) => request.BankAccountNumber!,
                    static (request) => request.RealName!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /security/echo）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateSecurityEchoRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateSecurityEchoAsync,
                    static () => new Models.CreateSecurityEchoRequest()
                    {
                        EncryptedEchoMessage = MOCK_PLAIN_STR
                    },
                    static (request) => request.EncryptedEchoMessage!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /smartguide/guides）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateSmartGuideRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateSmartGuideAsync,
                    static () => new Models.CreateSmartGuideRequest()
                    {
                        UserName = MOCK_PLAIN_STR,
                        UserMobileNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!,
                    static (request) => request.UserMobileNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[GET] /smartguide/guides）")]
        public async Task TestEncryptRequestSensitiveProperty_QuerySmartGuidesRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteQuerySmartGuidesAsync,
                    static () => new Models.QuerySmartGuidesRequest()
                    {
                        UserMobileNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserMobileNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[PATCH] /smartguide/guides/{guide_id}）")]
        public async Task TestEncryptRequestSensitiveProperty_UpdateSmartGuideRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteUpdateSmartGuideAsync,
                    static () => new Models.UpdateSmartGuideRequest()
                    {
                        GuideId = "TEST",
                        UserName = MOCK_PLAIN_STR,
                        UserMobileNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.UserName!,
                    static (request) => request.UserMobileNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /taxi-invoice/driver/update-driver）")]
        public async Task TestEncryptRequestSensitiveProperty_UpdateTaxiInvoiceDriverRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecutePartnerExtensions.ExecuteUpdateTaxiInvoiceDriverAsync,
                    static () => new Models.UpdateTaxiInvoiceDriverRequest()
                    {
                        DriverName = MOCK_PLAIN_STR,
                        DriverIdCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.DriverName!,
                    static (request) => request.DriverIdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /transfer/batches）")]
        public async Task TestEncryptRequestSensitiveProperty_CreateTransferBatchRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecuteCreateTransferBatchAsync,
                    static () => new Models.CreateTransferBatchRequest()
                    {
                        TransferDetailList = new List<Models.CreateTransferBatchRequest.Types.TransferDetail>()
                        {
                            new Models.CreateTransferBatchRequest.Types.TransferDetail()
                            {
                                UserName = MOCK_PLAIN_STR,
                                UserIdCardNumber = MOCK_PLAIN_STR
                            }
                        }
                    },
                    static (request) => request.TransferDetailList![0].UserName!,
                    static (request) => request.TransferDetailList![0].UserIdCardNumber!
                );
            }
        }

        [Fact(DisplayName = "测试用例：加密请求中的敏感数据（[POST] /vehicle/etc/preopen）")]
        public async Task TestEncryptRequestSensitiveProperty_PreopenVehicleETCRequest()
        {
            foreach (var encrption in new[] { TestEncrptionRSA, TestEncrptionSM2 })
            {
                await TestRequestEncryptionAsync(
                    encrption,
                    WechatTenpayClientExecuteExtensions.ExecutePreopenVehicleETCAsync,
                    static () => new Models.PreopenVehicleETCRequest()
                    {
                        Identify = new Models.PreopenVehicleETCRequest.Types.Identify()
                        {
                            RealName = MOCK_PLAIN_STR,
                            CredentialNumber = MOCK_PLAIN_STR
                        },
                        BankCardNumber = MOCK_PLAIN_STR
                    },
                    static (request) => request.Identify!.RealName!,
                    static (request) => request.Identify!.CredentialNumber!,
                    static (request) => request.BankCardNumber!
                );
            }
        }
    }

    partial class TestCase_RequestEncryptionTests
    {
        private sealed class MockHttpClient : HttpClient
        {
            public MockHttpClient()
                : base(new MockHttpMessageHandler(new HttpClientHandler()))
            {
            }
        }

        private sealed class MockHttpMessageHandler : DelegatingHandler
        {
            public MockHttpMessageHandler(HttpMessageHandler innerHandler)
                : base(innerHandler)
            {
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var resp = new HttpResponseMessage
                {
                    RequestMessage = request,
                    StatusCode = HttpStatusCode.NoContent,
                    Content = new ByteArrayContent(Array.Empty<byte>()),
                };
                return Task.FromResult(resp);
            }
        }

        private static WechatTenpayClient CreateMockClientUseRSA(bool autoEncrypt)
        {
            var manager = new Settings.InMemoryCertificateManager();
            manager.AddEntry(new Settings.CertificateEntry(
                algorithmType: Settings.CertificateEntry.ALGORITHM_TYPE_RSA,
                serialNumber: "MOCK1",
                certificate: "-----BEGIN CERTIFICATE----------END CERTIFICATE-----",
                effectiveTime: DateTimeOffset.Now.AddSeconds(-1),
                expireTime: DateTimeOffset.Now.AddSeconds(-1)
            ));
            manager.AddEntry(new Settings.CertificateEntry(
                algorithmType: Settings.CertificateEntry.ALGORITHM_TYPE_RSA,
                serialNumber: MOCK_CERT_SN,
                certificate: RSA_CERTIFICATE,
                effectiveTime: DateTimeOffset.MinValue, // 为便于测试，直接使用最小值、而非实际证书的生效时间
                expireTime: DateTimeOffset.MaxValue     // 为便于测试，直接使用最大值、而非实际证书的过期时间
            ));
            manager.AddEntry(new Settings.CertificateEntry(
                algorithmType: Settings.CertificateEntry.ALGORITHM_TYPE_RSA,
                serialNumber: "MOCK2",
                certificate: "-----BEGIN CERTIFICATE----------END CERTIFICATE-----",
                effectiveTime: DateTimeOffset.Now.AddSeconds(-1),
                expireTime: DateTimeOffset.Now.AddSeconds(-1)
            ));

            var client = new WechatTenpayClient(new WechatTenpayClientOptions()
            {
                MerchantId = DateTimeOffset.Now.ToUnixTimeSeconds().ToString(),
                MerchantCertificateSerialNumber = MOCK_CERT_SN,
                MerchantCertificatePrivateKey = RSA_PRIVATE_KEY,
                MerchantV3Secret = "TEST",
                PlatformCertificateManager = manager,
                AutoEncryptRequestSensitiveProperty = autoEncrypt
            }, new MockHttpClient());
            return client;
        }

        private static WechatTenpayClient CreateMockClientUseSM2(bool autoEncrypt)
        {
            var manager = new Settings.InMemoryCertificateManager();
            manager.AddEntry(new Settings.CertificateEntry(
                algorithmType: Settings.CertificateEntry.ALGORITHM_TYPE_SM2,
                serialNumber: "MOCK1",
                certificate: "-----BEGIN CERTIFICATE----------END CERTIFICATE-----",
                effectiveTime: DateTimeOffset.Now.AddSeconds(-1),
                expireTime: DateTimeOffset.Now.AddSeconds(-1)
            ));
            manager.AddEntry(new Settings.CertificateEntry(
                algorithmType: Settings.CertificateEntry.ALGORITHM_TYPE_SM2,
                serialNumber: MOCK_CERT_SN,
                certificate: SM2_CERTIFICATE,
                effectiveTime: DateTimeOffset.MinValue, // 为便于测试，直接使用最小值、而非实际证书的生效时间
                expireTime: DateTimeOffset.MaxValue     // 为便于测试，直接使用最大值、而非实际证书的过期时间
            ));
            manager.AddEntry(new Settings.CertificateEntry(
                algorithmType: Settings.CertificateEntry.ALGORITHM_TYPE_SM2,
                serialNumber: "MOCK2",
                certificate: "-----BEGIN CERTIFICATE----------END CERTIFICATE-----",
                effectiveTime: DateTimeOffset.Now.AddSeconds(-1),
                expireTime: DateTimeOffset.Now.AddSeconds(-1)
            ));

            var client = new WechatTenpayClient(new WechatTenpayClientOptions()
            {
                MerchantId = DateTimeOffset.Now.ToUnixTimeSeconds().ToString(),
                MerchantCertificateSerialNumber = MOCK_CERT_SN,
                MerchantCertificatePrivateKey = SM2_PRIVATE_KEY,
                MerchantV3Secret = "TEST",
                SignScheme = Constants.SignSchemes.WECHATPAY2_SM2_WITH_SM3,
                PlatformCertificateManager = manager,
                AutoEncryptRequestSensitiveProperty = autoEncrypt
            }, new MockHttpClient());
            return client;
        }
    }
}
