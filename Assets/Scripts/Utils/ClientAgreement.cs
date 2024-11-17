using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.BossRoom.Utils
{
    public class AgreementItem
    {
        public string Name;
        public string Url;
    }
    
    public class ClientAgreement
    {
        private static readonly Dictionary<string, AgreementItem> k_AgreementItems = new Dictionary<string, AgreementItem>
        {
            {
                "Tos", new AgreementItem
                {
                    Name = "服务协议",
                    Url = "https://uos.unity.cn/policy/tos"
                }
            },
            {
                "Privacy", new AgreementItem
                {
                    Name = "隐私政策",
                    Url = "https://uos.unity.cn/policy/privacy"
                }
            },
            {
                "ThirdParty", new AgreementItem
                {
                    Name = "第三方信息共享清单",
                    Url = "https://uos.unity.cn/policy/libraries-agora"
                }
            }
        };

        public static AgreementItem GetAgreement(string key)
        {
            return k_AgreementItems.TryGetValue(key, out var agreement) ? agreement : new AgreementItem();
        }
    }
}
