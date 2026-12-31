using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.UnitTests.TestCases
{
    using SKIT.FlurlHttpClient.Internal;

    public partial class TestCase_ResponseDecryptionTests
    {
        // 此处的 RSA/SM2 证书/公钥/私钥是自签名生成的，仅供执行相关单元测试，不能用于调用微信 API。
        private const string RSA_CERTIFICATE = "-----BEGIN CERTIFICATE-----\nMIIFRzCCAy8CFDBQ9y4tzgPn7+SVV90jHRdmSa+9MA0GCSqGSIb3DQEBCwUAMGAx\nCzAJBgNVBAYTAkNOMREwDwYDVQQIDAhTaGFuZ2hhaTERMA8GA1UEBwwIU2hhbmdo\nYWkxDTALBgNVBAoMBFNLSVQxDTALBgNVBAsMBFNLSVQxDTALBgNVBAMMBFNLSVQw\nHhcNMjExMTI1MTgzNzQ4WhcNMjExMjI1MTgzNzQ4WjBgMQswCQYDVQQGEwJDTjER\nMA8GA1UECAwIU2hhbmdoYWkxETAPBgNVBAcMCFNoYW5naGFpMQ0wCwYDVQQKDART\nS0lUMQ0wCwYDVQQLDARTS0lUMQ0wCwYDVQQDDARTS0lUMIICIjANBgkqhkiG9w0B\nAQEFAAOCAg8AMIICCgKCAgEA52DszUZzPKPo1d9Hi5Hjlu7OINwADaeXifA4rvmJ\nJaA+jm4DCMwrAMzyS12EiW31xCAF8LZ/xkrFHO5CZgvK87Y+kY9DmhvNX6FVYsn4\nay7KER0zo87zqQjC+njUu1rYuKnio7MYb354PitwQ3SWNv2qTCbCNCXTN9pJXNhl\nCudWCEWrNrYc4/hKz3bqu1DjpY0oHuuKPk/iRr2TTUIAwahNkNQheQNB2a8hL7L2\nOG1Sn1vaDWe+5RJYlMRZ3NgYDTqoy8GMs+6q091MQMDlQ90jtW/JEoM5DUyI8zfQ\nfDLGnU7FuY0rrZ/+6OQT/o7ISf0OR5TISS0lqnDN3vVaph0ftDGRdGqJk2SJAHIo\nxp5gt410rfWS9kpSDFJs3Pvt4rtNZBYvkGD8obSm91brAkoX4+u1Y4p1qZpWJ4LI\nKw8oyeieqlLZtF/VGKOtKxe/IKn8GwoQJLx4dUGFOqM7HPwR9cyjMaC1o3V1NQG+\n1wD9TLtGh3WXUFJRYDmePaSp39GFPupTMlPRbD0RK80B6xv2rYTyYyd8s2LN6P6H\nh/nFIkc1rekIf9JhPy0WKzrXdmnfjSHKPxmz0WSYN8FxKasqcJhncOdhLTzzVEhj\n9xHSI8ejP2fJ4v+ARoD3GURPD9H7KMa7xmzRSAZ8A8LM3uvdJNhbKBwWqvo45ncz\n+7cCAwEAATANBgkqhkiG9w0BAQsFAAOCAgEAVTS6oMfDA3XTwEel0BvaXMCdo7yM\ns5ueM87151eywnPlConYDXeqhfF0OCSBnY2g7Fpmn+YAUoa/L+FNOx/gMC9QV/lP\nHhhAcWpiCRy52RX/IyTDxFD6OqtH0BaBtDTb+QBXZuFypMUkPy6EUYs5Cl9qYepy\nHcgGVomx7tcwWcvI4o/KZtj8hXC5wu/k4Y0GGUriTt8xmnJ+RTRedZ6hzAFVHtXm\n/YIT9Lc1IIYZuHVyCbX/HXwa0E4r8lghwZRg94HUvpbfabNA3obt5auwtJUfW1tK\n2ERgFrtBRBWf9EGb8TstXqksqYZ04U4OjLm/3ZJhSSYKNbriRLlSEzAlHikNVW+t\n6cTh+sasrGt/qNIRMs5PiipwmV/T3z1LbyoiU7fXZ4GqiWBnZARFC9KiPPTzLszh\nBKJGYHaC8wkGb3WfNWFBqVRfFL8kdME+shLB8/ETQ31gIFeudnW1QlujJ7ZSZtwz\nxT3HxzZIIbNEqLFP+d37kmuKjRmI4KWc+pKOUw9BOl4g/TJH6ySljSNs8LSDWwQY\n76Dsnr+ovz8ZVLNUCmedZCyumeJo2tLkJmsPo5GuMnXpL94mhqpCoUS4l4JbJl44\nT2lmqp1Ueoz+Qlkqyt2lj3heTv9bvB7NO9KHTsDy1hhWHOG1QyXzajyWETU+1XdW\nx1hGvYxtpQPLUE8=\n-----END CERTIFICATE-----";
        private const string RSA_PRIVATE_KEY = "-----BEGIN PRIVATE KEY-----\nMIIJQgIBADANBgkqhkiG9w0BAQEFAASCCSwwggkoAgEAAoICAQDnYOzNRnM8o+jV\n30eLkeOW7s4g3AANp5eJ8Diu+YkloD6ObgMIzCsAzPJLXYSJbfXEIAXwtn/GSsUc\n7kJmC8rztj6Rj0OaG81foVViyfhrLsoRHTOjzvOpCML6eNS7Wti4qeKjsxhvfng+\nK3BDdJY2/apMJsI0JdM32klc2GUK51YIRas2thzj+ErPduq7UOOljSge64o+T+JG\nvZNNQgDBqE2Q1CF5A0HZryEvsvY4bVKfW9oNZ77lEliUxFnc2BgNOqjLwYyz7qrT\n3UxAwOVD3SO1b8kSgzkNTIjzN9B8MsadTsW5jSutn/7o5BP+jshJ/Q5HlMhJLSWq\ncM3e9VqmHR+0MZF0aomTZIkAcijGnmC3jXSt9ZL2SlIMUmzc++3iu01kFi+QYPyh\ntKb3VusCShfj67VjinWpmlYngsgrDyjJ6J6qUtm0X9UYo60rF78gqfwbChAkvHh1\nQYU6ozsc/BH1zKMxoLWjdXU1Ab7XAP1Mu0aHdZdQUlFgOZ49pKnf0YU+6lMyU9Fs\nPRErzQHrG/athPJjJ3yzYs3o/oeH+cUiRzWt6Qh/0mE/LRYrOtd2ad+NIco/GbPR\nZJg3wXEpqypwmGdw52EtPPNUSGP3EdIjx6M/Z8ni/4BGgPcZRE8P0fsoxrvGbNFI\nBnwDwsze690k2FsoHBaq+jjmdzP7twIDAQABAoICAQDTJ+hT2eRWxfs6G39uhyBd\nYOhqonvF+llYgAsq2/3mgZw1XX6Va8Ye/+prDxhiVyB/8P2a1OI884V5xpKAEGkS\nCxKEwmreXFsL1+9VrZ5xKo0sGytCZh6F98IA1X7G0LyRojB8VniJX7CahAf6944S\n92KQBpsa/h4JjcN/4NgtoDsqZ3I+BurMvY6AUTUc51ApiG3B8hECluKYzm98hSyt\nj0viTUWS638QCzxNDJSZoGNTnX6c1z4mTZzbf2nHGsqwYAUlligzGS97FC1/tspE\nKa9p6G9m3qyVT3B4DkrM3YXWj8nwcT4YQLhgj60TlfiBVVjPyJ8T8Qi7yCCJRf6H\nd8/YT9Nh/uaHh9DUmgiN6SL2v7kRnfJ9+5nXfyxjC/jiJjMwoFvSzkWYNdz0AOiw\nqVFVAzIBvNS4he6blXlpxvi8vtx4Bkg86uwUlauKtUbtRxy7PaUYJ966dgvYH6oB\nEqRPXqSc0d4GaY+RS6LzcXmwLYmsXwZV+GwY9Q8Y445vuP20Ae/dc2l9R19Dp90U\nYWKU49QgXIrGqZ0vL4StWuy10Y3tpBdW12qBpVGwUIxMhY2dAR5nWrXnqbqXZ3KK\novWPPKj0+SUN/RKglzNjezkvJqcfTHWn32+wqjTzAivYIYZhFtYRje95OzGnjp3q\nVQm/hXZGWaJdNCmu94oFcQKCAQEA/iRxbMxY3ZC2E3VD9PzTatRWxJ0ZgR2ZvXQZ\nDZe+Ut1bzuKerPQIkGNDAqRjicYSS6QbtopNbVjyNpz7lJduXXohpTSDrWlIjfto\n/dQ8AFHOEeM2ynp/s+Q8/fzXAbgmBmgFpGOf/bYzDWuweQ9G29msJ7G8py+Lo5RH\nb6ZmhvkGVez4m3mR7B3fbRMO/K/4fyRRJm40Nc3aAk+UbnhL/Nl8nMRC+bkjJv0N\nG4Pf6Fhf99sqJR7EbS2B5p9C+m6Du9zVC/zmIhOSg7Cg6/VGLdSX/el7QgL9r8Ld\n71a1Bn4hTeWnRgkyyC2c/oiCx2GcLFMNXZECIqUNhpZDsaNz/wKCAQEA6RHiywU+\niVyRW28RP3UvoKhm0RqWH8kFJ6SjATi0QDTNUAOEtTOXAmyc9FuxkBQjoIi8qVby\nYwZF9YFXb1o823J4EafEKX1D9gGHeV22FlzhMSBOzf0KTi1R9IAJoIScBIyNyamZ\nKwAfa7bLCbxNBiQG3JYmQqI3OE6VFFM7uuIWvZHF26Rt8HLKYXtRzZ/phO3mJ4Ke\nyQYfl+yF5PWueGpLJAjNYI3E2TxxudQMtYkWDV6o8OJrQ66bnUcHMxi1XPNYDlBM\nAQsGHIN7+qYx5EY7fHK1kzChYOoORsqjGwj9SSEdnNTM3uB6PLXnJsoG0NTaaoVo\nW5rfnCPjI0gYSQKCAQBlMj24BOad0zGtLdSRiNrmfwbN44B0WUUOm1wefX3boSkd\niD+GvuVqGRxlwO+hvK0sUXx3gzqxf+lyta+3y1S3BBrBndeRBYtOff2glRIPToOv\nu7nlhkGzb/6ZZER4+sqpYmJcww7CB/rsLSVoDx04DcTvSWbFa7k+uZx4aNoKhL5x\nGJslzZK9YmfFFwGwvKFGfz+Q/fDsO7vDj8ya8GvRkwh7o+rHZWEJ9Vlyy2AtNIOC\nPlLZ1RaCIszG+EPDVJ4///8Vdu5sQz7kEUECs/ft5+ldwcrCzk4V3pJg6zXKEA9S\n5U9mI+OEsiUBdXodylBVlfyMdWFUSkTIgq0R3vQhAoIBABtLb+7st00o3REDKdbv\np1s+PYRBg9FHHmZtHnXXKSzXwi+bqd/6obWz+JGZZ2sDIMT9HnMKbqpwIqNEuXOd\n8sCUYEFZD1z4gYv+09m/wsJNsEWrje8LsjhDkHR8xiPZQ9g4iaZTSU/C3OslZhPG\nzJJqh68vml11V9gtQ8I0mSsirR0YRD6bvBBLsS3HXmYhUxyxK6H25xeNswd8uJV+\nvCb388LNkRe8oo/6RytHDRH5cu6v5kMHkR5FBY5eshYmz56KFQbgGnaIzvdp4owR\nCIi+PNsvJ9qL+Go8Ht3lf0J8RAVbbndeaHu1eDtB5kcho7izJL0S0Izhz0we28vW\n9pkCggEAbxVbSvo1zwI6rJ5V5hNA3mLfyQfZbdGa3DvsJNpYkkKfcDDCY0A5c87v\naIXJs+Mv2Ec/jNlQnIgrAavrM4Q8QxsBCfQREfb2GK9xZPINAZ9BZAyMcqO5FIUG\n2b5SKxXWVaFpt52CsKXQIIJUy3VI9lyvKNQc9xKIXarYiMyC9X4/tVmqZqIJwPZZ\nZqWeptNm5dyIGHbKsxIXdYBgD8TKb22nFaKbRX7dB11zGfs3o5rOftWWew7/ha3Q\nePN9vy8x0PXfKzBbWNgOwu/uv4uQF0mrhHb+sn6N2XSj3v20nJz562ropN3tI8oe\nhpUq0eKgdGHc2R4r57soRvGoGy2DtA==\n-----END PRIVATE KEY-----";
        private const string SM2_CERTIFICATE = "-----BEGIN CERTIFICATE-----\nMIICNzCCAdygAwIBAgIJAOWoGwJCnY0IMAoGCCqBHM9VAYN1MGcxCzAJBgNVBAYT\nAkNOMRAwDgYDVQQIDAdCZWlqaW5nMRAwDgYDVQQHDAdIYWlEaWFuMRMwEQYDVQQK\nDApHTUNlcnQub3JnMR8wHQYDVQQDDBZHTUNlcnQgR00gUm9vdCBDQSAtIDAxMB4X\nDTIyMTEwOTEzMTIyMFoXDTIzMTEwOTEzMTIyMFowSzEtMCsGA1UEAwwkU0tJVC5G\nbHVybEh0dHBDbGllbnQuV2VjaGF0LlRlbnBheVYzMQ0wCwYDVQQKDARTS0lUMQsw\nCQYDVQQGEwJDTjBZMBMGByqGSM49AgEGCCqBHM9VAYItA0IABMXP1hZc2zBzreRN\nZgOR9hklE01tw10RDUfj176EXcVoVOvITMENJ3HREQtDPlOfz8i1SXCQEwclYyxI\n2KcTdKqjgYwwgYkwDAYDVR0TAQH/BAIwADALBgNVHQ8EBAMCA/gwLAYJYIZIAYb4\nQgENBB8WHUdNQ2VydC5vcmcgU2lnbmVkIENlcnRpZmljYXRlMB0GA1UdDgQWBBRj\nIhoxmSgP84XT/scjkQNSWylMFTAfBgNVHSMEGDAWgBR/Wl47AIRZKg+YvqEObzmV\nQxBNBzAKBggqgRzPVQGDdQNJADBGAiEAnXykM0qDOWay2EMB6+c6YJ7h4n7Wbju7\nXuT5RkuM/3ICIQDAA3sLba/dQMhmKkCoJl31iZwYKz7NP+0aq6NhWDommQ==\n-----END CERTIFICATE-----";
        private const string SM2_PRIVATE_KEY = "-----BEGIN PRIVATE KEY-----\nMIGTAgEAMBMGByqGSM49AgEGCCqBHM9VAYItBHkwdwIBAQQg3WePog9R4UV/EVlk\nCw8YHu+rXC/imiB89jFmaAPeXz6gCgYIKoEcz1UBgi2hRANCAATFz9YWXNswc63k\nTWYDkfYZJRNNbcNdEQ1H49e+hF3FaFTryEzBDSdx0RELQz5Tn8/ItUlwkBMHJWMs\nSNinE3Sq\n-----END PRIVATE KEY-----";
        private const string MOCK_CERT_SN = "f2122a10319b84c2adbf83330411d7b3";
        private const string MOCK_PLAIN_STR = "U0tJVC5GbHVybEh0dHBDbGllbnQuV2VjaGF0LlRlbnBheVYz";

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /bill/sub-merchant-fundflowbill）")]
        public async Task TestDecryptResponseSensitiveProperty_GetBillSubMerchantFundflowBillResponse()
        {
            static Models.GetBillSubMerchantFundflowBillResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetBillSubMerchantFundflowBillResponse()
                {
                    BillList = new List<Models.GetBillSubMerchantFundflowBillResponse.Types.Bill>()
                    {
                        new Models.GetBillSubMerchantFundflowBillResponse.Types.Bill()
                        {
                            EncryptKey = encryptor.Invoke(MOCK_PLAIN_STR)
                        }
                    }
                });
            }

            static void AssertMocks(Models.GetBillSubMerchantFundflowBillResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.BillList![0].EncryptKey!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetBillSubMerchantFundflowBillRequest();
                    var response = await client.ExecuteGetBillSubMerchantFundflowBillAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetBillSubMerchantFundflowBillRequest();
                    var response = await client.ExecuteGetBillSubMerchantFundflowBillAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /brand/partner/card-member/user-cards）")]
        public async Task TestDecryptResponseSensitiveProperty_QueryBrandPartnerCardMemberUserCardsResponse()
        {
            static Models.QueryBrandPartnerCardMemberUserCardsResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.QueryBrandPartnerCardMemberUserCardsResponse()
                {
                    UserCardList = new List<Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard>()
                    {
                        new Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard()
                        {
                            MobileNumber = encryptor.Invoke(MOCK_PLAIN_STR),
                            UserInfo = new Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard.Types.UserInfo()
                            {
                                CommonFieldList = new List<Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard.Types.UserInfo.Types.CommonField>()
                                {
                                    new Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard.Types.UserInfo.Types.CommonField()
                                    {
                                        Value = encryptor.Invoke(MOCK_PLAIN_STR)
                                    }
                                },
                                CustomFieldList = new List<Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard.Types.UserInfo.Types.CustomField>()
                                {
                                    new Models.QueryBrandPartnerCardMemberUserCardsResponse.Types.UserCard.Types.UserInfo.Types.CustomField()
                                    {
                                        Values = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                                    }
                                }
                            }
                        }
                    }
                });
            }

            static void AssertMocks(Models.QueryBrandPartnerCardMemberUserCardsResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserCardList![0].MobileNumber);
                Assert.Equal(MOCK_PLAIN_STR, response.UserCardList![0].UserInfo!.CommonFieldList![0].Value);
                Assert.Equal(MOCK_PLAIN_STR, response.UserCardList![0].UserInfo!.CustomFieldList![0].Values![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.QueryBrandPartnerCardMemberUserCardsRequest();
                    var response = await client.ExecuteQueryBrandPartnerCardMemberUserCardsAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.QueryBrandPartnerCardMemberUserCardsRequest();
                    var response = await client.ExecuteQueryBrandPartnerCardMemberUserCardsAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /brand/partner/card-member/user-cards/{user_card_code}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetBrandPartnerCardMemberUserCardByUserCardCodeResponse()
        {
            static Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse()
                {
                    MobileNumber = encryptor.Invoke(MOCK_PLAIN_STR),
                    UserInfo = new Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse.Types.UserInfo()
                    {
                        CommonFieldList = new List<Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse.Types.UserInfo.Types.CommonField>()
                        {
                            new Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse.Types.UserInfo.Types.CommonField()
                            {
                                Value = encryptor.Invoke(MOCK_PLAIN_STR)
                            }
                        },
                        CustomFieldList = new List<Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse.Types.UserInfo.Types.CustomField>()
                        {
                            new Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse.Types.UserInfo.Types.CustomField()
                            {
                                Values = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                            }
                        }
                    }
                });
            }

            static void AssertMocks(Models.GetBrandPartnerCardMemberUserCardByUserCardCodeResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.MobileNumber);
                Assert.Equal(MOCK_PLAIN_STR, response.UserInfo!.CommonFieldList![0].Value);
                Assert.Equal(MOCK_PLAIN_STR, response.UserInfo!.CustomFieldList![0].Values![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetBrandPartnerCardMemberUserCardByUserCardCodeRequest() { UserCardCode = "TEST" };
                    var response = await client.ExecuteGetBrandPartnerCardMemberUserCardByUserCardCodeAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetBrandPartnerCardMemberUserCardByUserCardCodeRequest() { UserCardCode = "TEST" };
                    var response = await client.ExecuteGetBrandPartnerCardMemberUserCardByUserCardCodeAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /ecommerce/applyments/out-request-no/{out_request_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetEcommerceApplymentByOutRequestNumberResponse()
        {
            static Models.GetEcommerceApplymentByOutRequestNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetEcommerceApplymentByOutRequestNumberResponse()
                {
                    AccountValidation = new Models.GetEcommerceApplymentByOutRequestNumberResponse.Types.AccountValidation()
                    {
                        AccountName = encryptor.Invoke(MOCK_PLAIN_STR),
                        AccountNumber = encryptor.Invoke(MOCK_PLAIN_STR),
                        Deadline = DateTimeOffset.Now
                    }
                });
            }

            static void AssertMocks(Models.GetEcommerceApplymentByOutRequestNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.AccountValidation!.AccountName!);
                Assert.Equal(MOCK_PLAIN_STR, response.AccountValidation!.AccountNumber!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceApplymentByOutRequestNumberRequest() { OutRequestNumber = "TEST" };
                    var response = await client.ExecuteGetEcommerceApplymentByOutRequestNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceApplymentByOutRequestNumberRequest() { OutRequestNumber = "TEST" };
                    var response = await client.ExecuteGetEcommerceApplymentByOutRequestNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /ecommerce/bill/fundflowbill）")]
        public async Task TestDecryptResponseSensitiveProperty_GetEcommerceBillFundflowBillResponse()
        {
            static Models.GetEcommerceBillFundflowBillResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetEcommerceBillFundflowBillResponse()
                {
                    BillList = new List<Models.GetEcommerceBillFundflowBillResponse.Types.Bill>()
                    {
                        new Models.GetEcommerceBillFundflowBillResponse.Types.Bill()
                        {
                            EncryptKey = encryptor.Invoke(MOCK_PLAIN_STR)
                        }
                    }
                });
            }

            static void AssertMocks(Models.GetEcommerceBillFundflowBillResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.BillList![0].EncryptKey!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceBillFundflowBillRequest();
                    var response = await client.ExecuteGetEcommerceBillFundflowBillAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceBillFundflowBillRequest();
                    var response = await client.ExecuteGetEcommerceBillFundflowBillAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /ecommerce/mch-transfer/transfer-bills/out-bill-no/{out_bill_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetEcommerceMerchantTransferBillByOutBillNumberResponse()
        {
            static Models.GetEcommerceMerchantTransferBillByOutBillNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetEcommerceMerchantTransferBillByOutBillNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetEcommerceMerchantTransferBillByOutBillNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceMerchantTransferBillByOutBillNumberRequest() { OutBillNumber = "TEST" };
                    var response = await client.ExecuteGetEcommerceMerchantTransferBillByOutBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceMerchantTransferBillByOutBillNumberRequest() { OutBillNumber = "TEST" };
                    var response = await client.ExecuteGetEcommerceMerchantTransferBillByOutBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[POST] /ecommerce/mch-transfer/transfer-bills/transfer）")]
        public async Task TestDecryptResponseSensitiveProperty_CreateFundAppMerchantTransferBillTransferResponse()
        {
            static Models.CreateFundAppMerchantTransferBillTransferResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.CreateFundAppMerchantTransferBillTransferResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.CreateFundAppMerchantTransferBillTransferResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.CreateFundAppMerchantTransferBillTransferRequest();
                    var response = await client.ExecuteCreateFundAppMerchantTransferBillTransferAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.CreateFundAppMerchantTransferBillTransferRequest();
                    var response = await client.ExecuteCreateFundAppMerchantTransferBillTransferAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /ecommerce/mch-transfer/transfer-bills/transfer-bill-no/{transfer_bill_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetEcommerceMerchantTransferBillByTransferBillNumberResponse()
        {
            static Models.GetEcommerceMerchantTransferBillByTransferBillNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetEcommerceMerchantTransferBillByTransferBillNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetEcommerceMerchantTransferBillByTransferBillNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceMerchantTransferBillByTransferBillNumberRequest() { TransferBillNumber = "TEST" };
                    var response = await client.ExecuteGetEcommerceMerchantTransferBillByTransferBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetEcommerceMerchantTransferBillByTransferBillNumberRequest() { TransferBillNumber = "TEST" };
                    var response = await client.ExecuteGetEcommerceMerchantTransferBillByTransferBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /fund-app/mch-transfer/transfer-bills/out-bill-no/{out_bill_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetFundAppMerchantTransferBillByOutBillNumberResponse()
        {
            static Models.GetFundAppMerchantTransferBillByOutBillNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetFundAppMerchantTransferBillByOutBillNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetFundAppMerchantTransferBillByOutBillNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetFundAppMerchantTransferBillByOutBillNumberRequest() { OutBillNumber = "TEST" };
                    var response = await client.ExecuteGetFundAppMerchantTransferBillByOutBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetFundAppMerchantTransferBillByOutBillNumberRequest() { OutBillNumber = "TEST" };
                    var response = await client.ExecuteGetFundAppMerchantTransferBillByOutBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /fund-app/mch-transfer/transfer-to-qq-wallet-bills/{out_bill_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetFundAppMerchantTransferToQQWalletBillByOutBillNumberResponse()
        {
            static Models.GetFundAppMerchantTransferToQQWalletBillByOutBillNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetFundAppMerchantTransferToQQWalletBillByOutBillNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetFundAppMerchantTransferToQQWalletBillByOutBillNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetFundAppMerchantTransferToQQWalletBillByOutBillNumberRequest() { OutBillNumber = "TEST" };
                    var response = await client.ExecuteGetFundAppMerchantTransferToQQWalletBillByOutBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetFundAppMerchantTransferToQQWalletBillByOutBillNumberRequest() { OutBillNumber = "TEST" };
                    var response = await client.ExecuteGetFundAppMerchantTransferToQQWalletBillByOutBillNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /fund-app/brand-redpacket/brand-merchant-out-batches/{out_batch_no}/out-details/{out_detail_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberResponse()
        {
            static Models.GetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetFundAppBrandRedPacketBrandMerchantBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[POST] /inspolicymgr/deduct/policies）")]
        public async Task TestDecryptResponseSensitiveProperty_CreateInsurancePolicyManagerDeductPolicyResponse()
        {
            static Models.CreateInsurancePolicyManagerDeductPolicyResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.CreateInsurancePolicyManagerDeductPolicyResponse()
                {
                    InsuredNameList = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                });
            }

            static void AssertMocks(Models.CreateInsurancePolicyManagerDeductPolicyResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.InsuredNameList![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.CreateInsurancePolicyManagerDeductPolicyRequest();
                    var response = await client.ExecuteCreateInsurancePolicyManagerDeductPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.CreateInsurancePolicyManagerDeductPolicyRequest();
                    var response = await client.ExecuteCreateInsurancePolicyManagerDeductPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /inspolicymgr/deduct/policies/{out_insurance_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberResponse()
        {
            static Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberResponse()
                {
                    InsuredNameList = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                });
            }

            static void AssertMocks(Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.InsuredNameList![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteGetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteGetInsurancePolicyManagerDeductPolicyByOutInsuranceNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[PATCH] /inspolicymgr/deduct/policies/{out_insurance_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_UpdateInsurancePolicyManagerDeductPolicyResponse()
        {
            static Models.UpdateInsurancePolicyManagerDeductPolicyResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.UpdateInsurancePolicyManagerDeductPolicyResponse()
                {
                    InsuredNameList = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                });
            }

            static void AssertMocks(Models.UpdateInsurancePolicyManagerDeductPolicyResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.InsuredNameList![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.UpdateInsurancePolicyManagerDeductPolicyRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteUpdateInsurancePolicyManagerDeductPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.UpdateInsurancePolicyManagerDeductPolicyRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteUpdateInsurancePolicyManagerDeductPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[POST] /inspolicymgr/user-pay/policies）")]
        public async Task TestDecryptResponseSensitiveProperty_CreateInsurancePolicyManagerUserPayPolicyResponse()
        {
            static Models.CreateInsurancePolicyManagerUserPayPolicyResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.CreateInsurancePolicyManagerUserPayPolicyResponse()
                {
                    InsuredNameList = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                });
            }

            static void AssertMocks(Models.CreateInsurancePolicyManagerUserPayPolicyResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.InsuredNameList![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.CreateInsurancePolicyManagerUserPayPolicyRequest();
                    var response = await client.ExecuteCreateInsurancePolicyManagerUserPayPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.CreateInsurancePolicyManagerUserPayPolicyRequest();
                    var response = await client.ExecuteCreateInsurancePolicyManagerUserPayPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /inspolicymgr/user-pay/policies/{out_insurance_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberResponse()
        {
            static Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberResponse()
                {
                    InsuredNameList = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                });
            }

            static void AssertMocks(Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.InsuredNameList![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteGetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteGetInsurancePolicyManagerUserPayPolicyByOutInsuranceNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[PATCH] /inspolicymgr/user-pay/policies/{out_insurance_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_UpdateInsurancePolicyManagerUserPayPolicyResponse()
        {
            static Models.UpdateInsurancePolicyManagerUserPayPolicyResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.UpdateInsurancePolicyManagerUserPayPolicyResponse()
                {
                    InsuredNameList = new List<string>() { encryptor.Invoke(MOCK_PLAIN_STR) }
                });
            }

            static void AssertMocks(Models.UpdateInsurancePolicyManagerUserPayPolicyResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.InsuredNameList![0]);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.UpdateInsurancePolicyManagerUserPayPolicyRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteUpdateInsurancePolicyManagerUserPayPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = plain => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.UpdateInsurancePolicyManagerUserPayPolicyRequest() { OutInsuranceNumber = "TEST" };
                    var response = await client.ExecuteUpdateInsurancePolicyManagerUserPayPolicyAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /marketing/shopping-receipt/shoppingreceipts）")]
        public async Task TestDecryptResponseSensitiveProperty_UploadMarketingShoppingReceiptResponse()
        {
            static Models.UploadMarketingShoppingReceiptResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.UploadMarketingShoppingReceiptResponse()
                {
                    Receipt = new Models.UploadMarketingShoppingReceiptResponse.Types.Receipt()
                    {
                        MerchantContactInformation = new Models.UploadMarketingShoppingReceiptResponse.Types.Receipt.Types.MerchantContactInformation()
                        {
                            ConsultationPhoneNumber = encryptor.Invoke(MOCK_PLAIN_STR)
                        }
                    }
                });
            }

            static void AssertMocks(Models.UploadMarketingShoppingReceiptResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.Receipt!.MerchantContactInformation!.ConsultationPhoneNumber!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.UploadMarketingShoppingReceiptRequest();
                    var response = await client.ExecuteUploadMarketingShoppingReceiptAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.UploadMarketingShoppingReceiptRequest();
                    var response = await client.ExecuteUploadMarketingShoppingReceiptAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /merchant-service/complaints-v2）")]
        public async Task TestDecryptResponseSensitiveProperty_QueryMerchantServiceComplaintsResponse()
        {
            static Models.QueryMerchantServiceComplaintsResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.QueryMerchantServiceComplaintsResponse()
                {
                    ComplaintList = new List<Models.QueryMerchantServiceComplaintsResponse.Types.Complaint>()
                    {
                        new Models.QueryMerchantServiceComplaintsResponse.Types.Complaint()
                        {
                            PayerPhone = encryptor.Invoke(MOCK_PLAIN_STR)
                        }
                    }
                });
            }

            static void AssertMocks(Models.QueryMerchantServiceComplaintsResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.ComplaintList![0].PayerPhone!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.QueryMerchantServiceComplaintsRequest();
                    var response = await client.ExecuteQueryMerchantServiceComplaintsAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.QueryMerchantServiceComplaintsRequest();
                    var response = await client.ExecuteQueryMerchantServiceComplaintsAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /merchant-service/complaints-v2/{complaint_id}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetMerchantServiceComplaintByComplaintIdResponse()
        {
            static Models.GetMerchantServiceComplaintByComplaintIdResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetMerchantServiceComplaintByComplaintIdResponse()
                {
                    PayerPhone = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetMerchantServiceComplaintByComplaintIdResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.PayerPhone!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetMerchantServiceComplaintByComplaintIdRequest() { ComplaintId = "TEST" };
                    var response = await client.ExecuteGetMerchantServiceComplaintByComplaintIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetMerchantServiceComplaintByComplaintIdRequest() { ComplaintId = "TEST" };
                    var response = await client.ExecuteGetMerchantServiceComplaintByComplaintIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /new-tax-control-fapiao/fapiao-applications/{fapiao_apply_id}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetNewTaxControlFapiaoApplicationByFapiaoApplyId()
        {
            static Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdResponse()
                {
                    FapiaoList = new List<Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdResponse.Types.Fapiao>()
                    {
                        new Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdResponse.Types.Fapiao()
                        {
                            Buyer = new Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdResponse.Types.Fapiao.Types.Buyer()
                            {
                                UserMobileNumber = encryptor.Invoke(MOCK_PLAIN_STR),
                                UserEmail = encryptor.Invoke(MOCK_PLAIN_STR)
                            }
                        }
                    }
                });
            }

            static void AssertMocks(Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.FapiaoList![0]!.Buyer!.UserMobileNumber!);
                Assert.Equal(MOCK_PLAIN_STR, response.FapiaoList![0]!.Buyer!.UserEmail!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdRequest() { FapiaoApplyId = "TEST" };
                    var response = await client.ExecuteGetNewTaxControlFapiaoApplicationByFapiaoApplyIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetNewTaxControlFapiaoApplicationByFapiaoApplyIdRequest() { FapiaoApplyId = "TEST" };
                    var response = await client.ExecuteGetNewTaxControlFapiaoApplicationByFapiaoApplyIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /new-tax-control-fapiao/user-title）")]
        public async Task TestDecryptResponseSensitiveProperty_GetNewTaxControlFapiaoUserTitle()
        {
            static Models.GetNewTaxControlFapiaoUserTitleResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetNewTaxControlFapiaoUserTitleResponse()
                {
                    UserMobileNumber = encryptor.Invoke(MOCK_PLAIN_STR),
                    UserEmail = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetNewTaxControlFapiaoUserTitleResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserMobileNumber!);
                Assert.Equal(MOCK_PLAIN_STR, response.UserEmail!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetNewTaxControlFapiaoUserTitleRequest();
                    var response = await client.ExecuteGetNewTaxControlFapiaoUserTitleAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetNewTaxControlFapiaoUserTitleRequest();
                    var response = await client.ExecuteGetNewTaxControlFapiaoUserTitleAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /partner-transfer/batches/batch-id/{batch_id}/details/detail-id/{detail_id}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetPartnerTransferBatchDetailByDetailIdResponse()
        {
            static Models.GetPartnerTransferBatchDetailByDetailIdResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetPartnerTransferBatchDetailByDetailIdResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetPartnerTransferBatchDetailByDetailIdResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPartnerTransferBatchDetailByDetailIdRequest() { BatchId = "TEST", DetailId = "TEST" };
                    var response = await client.ExecuteGetPartnerTransferBatchDetailByDetailIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPartnerTransferBatchDetailByDetailIdRequest() { BatchId = "TEST", DetailId = "TEST" };
                    var response = await client.ExecuteGetPartnerTransferBatchDetailByDetailIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /partner-transfer/batches/out-batch-no/{out_batch_no}/details/out-detail-no/{out_detail_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetPartnerTransferBatchDetailByOutDetailNumberResponse()
        {
            static Models.GetPartnerTransferBatchDetailByOutDetailNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetPartnerTransferBatchDetailByOutDetailNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetPartnerTransferBatchDetailByOutDetailNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPartnerTransferBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetPartnerTransferBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPartnerTransferBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetPartnerTransferBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /payscore/merchant-bill）")]
        public async Task TestDecryptResponseSensitiveProperty_GetPayScoreMerchantBillResponse()
        {
            static Models.GetPayScoreMerchantBillResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetPayScoreMerchantBillResponse()
                {
                    BillList = new List<Models.GetPayScoreMerchantBillResponse.Types.Bill>()
                    {
                        new Models.GetPayScoreMerchantBillResponse.Types.Bill()
                        {
                            EncryptKey = encryptor.Invoke(MOCK_PLAIN_STR)
                        }
                    }
                });
            }

            static void AssertMocks(Models.GetPayScoreMerchantBillResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.BillList![0].EncryptKey!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPayScoreMerchantBillRequest();
                    var response = await client.ExecuteGetPayScoreMerchantBillAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPayScoreMerchantBillRequest();
                    var response = await client.ExecuteGetPayScoreMerchantBillAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /platsolution/insurance/mch-transfer/batches/batch-id/{batch_id}/details/detail-id/{detail_id}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdResponse()
        {
            static Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdRequest() { BatchId = "TEST", DetailId = "TEST" };
                    var response = await client.ExecuteGetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdRequest() { BatchId = "TEST", DetailId = "TEST" };
                    var response = await client.ExecuteGetPlatformSolutionInsuranceMerchantTransferBatchDetailByDetailIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /platsolution/insurance/mch-transfer/batches/out-batch-no/{out_batch_no}/details/out-detail-no/{out_detail_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberResponse()
        {
            static Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetPlatformSolutionInsuranceMerchantTransferBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /smartguide/guides）")]
        public async Task TestDecryptResponseSensitiveProperty_QuerySmartGuidesResponse()
        {
            static Models.QuerySmartGuidesResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.QuerySmartGuidesResponse()
                {
                    GuideList = new List<Models.QuerySmartGuidesResponse.Types.Guide>()
                    {
                        new Models.QuerySmartGuidesResponse.Types.Guide()
                        {
                            UserName = encryptor.Invoke(MOCK_PLAIN_STR),
                            UserMobileNumber = encryptor.Invoke(MOCK_PLAIN_STR)
                        }
                    }
                });
            }

            static void AssertMocks(Models.QuerySmartGuidesResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.GuideList![0].UserName!);
                Assert.Equal(MOCK_PLAIN_STR, response.GuideList![0].UserMobileNumber!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.QuerySmartGuidesRequest();
                    var response = await client.ExecuteQuerySmartGuidesAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.QuerySmartGuidesRequest();
                    var response = await client.ExecuteQuerySmartGuidesAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /transfer/batches/out-batch-no/{out_batch_no}/details/out-detail-no/{out_detail_no}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetTransferBatchDetailByOutDetailNumberResponse()
        {
            static Models.GetTransferBatchDetailByOutDetailNumberResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetTransferBatchDetailByOutDetailNumberResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetTransferBatchDetailByOutDetailNumberResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetTransferBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetTransferBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetTransferBatchDetailByOutDetailNumberRequest() { OutBatchNumber = "TEST", OutDetailNumber = "TEST" };
                    var response = await client.ExecuteGetTransferBatchDetailByOutDetailNumberAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }

        [Fact(DisplayName = "测试用例：解密响应中的敏感数据（[GET] /transfer/batches/batch-id/{batch_id}/details/detail-id/{detail_id}）")]
        public async Task TestDecryptResponseSensitiveProperty_GetTransferBatchDetailByDetailIdResponse()
        {
            static Models.GetTransferBatchDetailByDetailIdResponse GenerateMockResponseModel(Func<string, string> encryptor)
            {
                return SetMockResponseRawStatusAsOk(new Models.GetTransferBatchDetailByDetailIdResponse()
                {
                    UserName = encryptor.Invoke(MOCK_PLAIN_STR)
                });
            }

            static void AssertMocks(Models.GetTransferBatchDetailByDetailIdResponse response)
            {
                Assert.Equal(MOCK_PLAIN_STR, response.UserName!);
            }

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.RSAUtility.EncryptWithECBByCertificate(RSA_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseRSA(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseRSA(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetTransferBatchDetailByDetailIdRequest() { BatchId = "TEST", DetailId = "TEST" };
                    var response = await client.ExecuteGetTransferBatchDetailByDetailIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });

            Assert.Multiple(async () =>
            {
                Func<string, string> encryptor = (plain) => Utilities.SM2Utility.EncryptByCertificate(SM2_CERTIFICATE, plain)!;

                using (var client = CreateMockClientUseSM2(autoDecrypt: false))
                {
                    var response = GenerateMockResponseModel(encryptor);
                    client.DecryptResponseSensitiveProperty(response);
                    AssertMocks(response);
                }

                using (var client = CreateMockClientUseSM2(autoDecrypt: true, mockResponseContent: JsonSerializer.Serialize(GenerateMockResponseModel(encryptor))))
                {
                    var request = new Models.GetTransferBatchDetailByDetailIdRequest() { BatchId = "TEST", DetailId = "TEST" };
                    var response = await client.ExecuteGetTransferBatchDetailByDetailIdAsync(request, CompactTestContext.Current.CancellationToken);
                    AssertMocks(response);
                }
            });
        }
    }

    partial class TestCase_ResponseDecryptionTests
    {
        private sealed class MockHttpClient : HttpClient
        {
            public MockHttpClient(string? mockResponseContent)
                : base(new MockHttpMessageHandler(new HttpClientHandler(), mockResponseContent))
            {
            }
        }

        private sealed class MockHttpMessageHandler : DelegatingHandler
        {
            private readonly string? _mockResponseContent;

            public MockHttpMessageHandler(HttpMessageHandler innerHandler, string? mockResponseContent)
                : base(innerHandler)
            {
                _mockResponseContent = mockResponseContent;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                bool hasContent = !string.IsNullOrEmpty(_mockResponseContent);
                var resp = new HttpResponseMessage
                {
                    RequestMessage = request,
                    StatusCode = hasContent ? HttpStatusCode.OK : HttpStatusCode.NoContent,
                    Content = hasContent ? new StringContent(_mockResponseContent!, Encoding.UTF8) : new ByteArrayContent(Array.Empty<byte>()),
                };
                resp.Headers.TryAddWithoutValidation("Content-Length", hasContent ? Encoding.UTF8.GetBytes(_mockResponseContent!).Length.ToString() : (0).ToString());
                return Task.FromResult(resp);
            }
        }

        private static WechatTenpayClient CreateMockClientUseRSA(bool autoDecrypt, string? mockResponseContent = null)
        {
            var client = new WechatTenpayClient(new WechatTenpayClientOptions()
            {
                MerchantId = DateTimeOffset.Now.ToUnixTimeSeconds().ToString(),
                MerchantCertificateSerialNumber = MOCK_CERT_SN,
                MerchantCertificatePrivateKey = RSA_PRIVATE_KEY,
                MerchantV3Secret = "TEST",
                AutoDecryptResponseSensitiveProperty = autoDecrypt
            }, new MockHttpClient(mockResponseContent));
            return client;
        }

        private static WechatTenpayClient CreateMockClientUseSM2(bool autoDecrypt, string? mockResponseContent = null)
        {
            var httpClient = new HttpClient(new MockHttpMessageHandler(new HttpClientHandler(), mockResponseContent));
            var client = new WechatTenpayClient(new WechatTenpayClientOptions()
            {
                MerchantId = DateTimeOffset.Now.ToUnixTimeSeconds().ToString(),
                MerchantCertificateSerialNumber = MOCK_CERT_SN,
                MerchantCertificatePrivateKey = SM2_PRIVATE_KEY,
                MerchantV3Secret = "TEST",
                SignScheme = Constants.SignSchemes.WECHATPAY2_SM2_WITH_SM3,
                AutoDecryptResponseSensitiveProperty = autoDecrypt
            }, new MockHttpClient(mockResponseContent));
            return client;
        }

        private static T SetMockResponseRawStatusAsOk<T>(T response) where T : WechatTenpayResponse
        {
            var accessor = _UnsafeAccessor.VisitCommonResponse(response);
            accessor.RawStatus = (int)HttpStatusCode.OK;
            return response;
        }
    }
}
