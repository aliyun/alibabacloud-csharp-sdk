// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeDnsGtmInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of GTM instances.</para>
        /// </summary>
        [NameInMap("GtmInstances")]
        [Validation(Required=false)]
        public List<DescribeDnsGtmInstancesResponseBodyGtmInstances> GtmInstances { get; set; }
        public class DescribeDnsGtmInstancesResponseBodyGtmInstances : TeaModel {
            /// <summary>
            /// <para>The configuration information of the instance.</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public DescribeDnsGtmInstancesResponseBodyGtmInstancesConfig Config { get; set; }
            public class DescribeDnsGtmInstancesResponseBodyGtmInstancesConfig : TeaModel {
                /// <summary>
                /// <para>The alert notification methods.</para>
                /// </summary>
                [NameInMap("AlertConfig")]
                [Validation(Required=false)]
                public List<DescribeDnsGtmInstancesResponseBodyGtmInstancesConfigAlertConfig> AlertConfig { get; set; }
                public class DescribeDnsGtmInstancesResponseBodyGtmInstancesConfigAlertConfig : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether DingTalk alert notifications are configured. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: configured.</description></item>
                    /// <item><description>false or null: not configured.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("DingtalkNotice")]
                    [Validation(Required=false)]
                    public string DingtalkNotice { get; set; }

                    /// <summary>
                    /// <para>Specifies whether email notifications are configured. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: configured.</description></item>
                    /// <item><description>false or null: not configured.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("EmailNotice")]
                    [Validation(Required=false)]
                    public string EmailNotice { get; set; }

                    /// <summary>
                    /// <para>The alert event type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ADDR_ALERT: address unavailable</description></item>
                    /// <item><description>ADDR_RESUME: address recovered</description></item>
                    /// <item><description>ADDR_POOL_GROUP_UNAVAILABLE: address pool group unavailable</description></item>
                    /// <item><description>ADDR_POOL_GROUP_AVAILABLE: address pool group recovered</description></item>
                    /// <item><description>ACCESS_STRATEGY_POOL_GROUP_SWITCH: primary and secondary address pool switchover</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ADDR_ALERT</para>
                    /// </summary>
                    [NameInMap("NoticeType")]
                    [Validation(Required=false)]
                    public string NoticeType { get; set; }

                    /// <summary>
                    /// <para>Specifies whether SMS notifications are configured. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: configured.</description></item>
                    /// <item><description>false or null: not configured.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("SmsNotice")]
                    [Validation(Required=false)]
                    public string SmsNotice { get; set; }

                }

                /// <summary>
                /// <para>The alert group. The value is a JSON array of strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;test1&quot;,&quot;test2&quot;]</para>
                /// </summary>
                [NameInMap("AlertGroup")]
                [Validation(Required=false)]
                public string AlertGroup { get; set; }

                /// <summary>
                /// <para>The CNAME access domain name type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PUBLIC: public network.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PUBLIC</para>
                /// </summary>
                [NameInMap("CnameType")]
                [Validation(Required=false)]
                public string CnameType { get; set; }

                /// <summary>
                /// <para>The name of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>instanceTest</para>
                /// </summary>
                [NameInMap("InstanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>The public CNAME access mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CUSTOM: custom.</description></item>
                /// <item><description>SYSTEM_ASSIGN: system-assigned. This feature is disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CUSTOM</para>
                /// </summary>
                [NameInMap("PublicCnameMode")]
                [Validation(Required=false)]
                public string PublicCnameMode { get; set; }

                /// <summary>
                /// <para>The hostname for public network access.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test.rr</para>
                /// </summary>
                [NameInMap("PublicRr")]
                [Validation(Required=false)]
                public string PublicRr { get; set; }

                /// <summary>
                /// <para>The public business domain name of the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dns-example.top</para>
                /// </summary>
                [NameInMap("PublicUserDomainName")]
                [Validation(Required=false)]
                public string PublicUserDomainName { get; set; }

                /// <summary>
                /// <para>The domain name for public network access.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gtm-cn-wwo3a3hbz**.dns-example.top</para>
                /// </summary>
                [NameInMap("PublicZoneName")]
                [Validation(Required=false)]
                public string PublicZoneName { get; set; }

                /// <summary>
                /// <para>The access policy mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>LATENCY: latency-based.</description></item>
                /// <item><description>GEO: geolocation-based.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>GEO</para>
                /// </summary>
                [NameInMap("StrategyMode")]
                [Validation(Required=false)]
                public string StrategyMode { get; set; }

                /// <summary>
                /// <para>The global time-to-live (TTL).</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("Ttl")]
                [Validation(Required=false)]
                public int? Ttl { get; set; }

            }

            /// <summary>
            /// <para>The creation time of the instance. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-14T06:58Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The creation timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1602658709000</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The time when the instance expires. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-14T06:58Z</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>The UNIX timestamp of the time when the instance expires.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1602658709000</para>
            /// </summary>
            [NameInMap("ExpireTimestamp")]
            [Validation(Required=false)]
            public long? ExpireTimestamp { get; set; }

            /// <summary>
            /// <para>The ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gtm-cn-wwo3a3hbz**</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The billing method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Subscription: subscription.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Subscription</para>
            /// </summary>
            [NameInMap("PaymentType")]
            [Validation(Required=false)]
            public string PaymentType { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>resourceGroupid123</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The total number of SMS notifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SmsQuota")]
            [Validation(Required=false)]
            public int? SmsQuota { get; set; }

            /// <summary>
            /// <para>The total number of probe tasks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TaskQuota")]
            [Validation(Required=false)]
            public int? TaskQuota { get; set; }

            /// <summary>
            /// <para>The used quota.</para>
            /// </summary>
            [NameInMap("UsedQuota")]
            [Validation(Required=false)]
            public DescribeDnsGtmInstancesResponseBodyGtmInstancesUsedQuota UsedQuota { get; set; }
            public class DescribeDnsGtmInstancesResponseBodyGtmInstancesUsedQuota : TeaModel {
                /// <summary>
                /// <para>The total number of sent DingTalk messages.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("DingtalkUsedCount")]
                [Validation(Required=false)]
                public int? DingtalkUsedCount { get; set; }

                /// <summary>
                /// <para>The total number of sent emails.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("EmailUsedCount")]
                [Validation(Required=false)]
                public int? EmailUsedCount { get; set; }

                /// <summary>
                /// <para>The total number of sent SMS messages.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("SmsUsedCount")]
                [Validation(Required=false)]
                public int? SmsUsedCount { get; set; }

                /// <summary>
                /// <para>The number of created probe tasks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("TaskUsedCount")]
                [Validation(Required=false)]
                public int? TaskUsedCount { get; set; }

            }

            /// <summary>
            /// <para>The version of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>standard</para>
            /// </summary>
            [NameInMap("VersionCode")]
            [Validation(Required=false)]
            public string VersionCode { get; set; }

        }

        /// <summary>
        /// <para>The number of the current page. Pages start from <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in a paging query. Maximum value: 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>84314904-D047-4176-A0EC-256D7F68C7F5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalItems")]
        [Validation(Required=false)]
        public int? TotalItems { get; set; }

        /// <summary>
        /// <para>The total number of pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("TotalPages")]
        [Validation(Required=false)]
        public int? TotalPages { get; set; }

    }

}
