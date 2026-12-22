// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeInstanceInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the WAF instance.</para>
        /// </summary>
        [NameInMap("InstanceInfo")]
        [Validation(Required=false)]
        public DescribeInstanceInfoResponseBodyInstanceInfo InstanceInfo { get; set; }
        public class DescribeInstanceInfoResponseBodyInstanceInfo : TeaModel {
            /// <summary>
            /// <para>The expiration time of the WAF instance. The value is a UNIX timestamp. Unit: seconds.</para>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1512921600</para>
            /// </summary>
            [NameInMap("EndDate")]
            [Validation(Required=false)]
            public long? EndDate { get; set; }

            /// <summary>
            /// <para>Indicates whether the WAF instance has an overdue payment. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: The instance has an overdue payment.</description></item>
            /// <item><description><b>1</b>: The instance does not have an overdue payment.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InDebt")]
            [Validation(Required=false)]
            public int? InDebt { get; set; }

            /// <summary>
            /// <para>The ID of the WAF instance.</para>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>waf-cn-tl32ast****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The activation status of the WAF instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No WAF instance is activated within the current Alibaba Cloud account.</description></item>
            /// <item><description><b>1</b>: A WAF subscription instance is active within the current Alibaba Cloud account.
            /// &lt;props=&quot;china&quot;&gt;- <b>2</b>: A WAF instance that uses the pay-as-you-go billing method is active within the current Alibaba Cloud account.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PayType")]
            [Validation(Required=false)]
            public int? PayType { get; set; }

            /// <summary>
            /// <para>The region of the WAF instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>cn</b>: the Chinese mainland.</description></item>
            /// <item><description><b>cn-hongkong</b>: outside the Chinese mainland.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The available days of the trial WAF instance.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>Trial</b> is set to <b>1</b>, which indicates that a trial WAF instance is active.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RemainDay")]
            [Validation(Required=false)]
            public int? RemainDay { get; set; }

            /// <summary>
            /// <para>Indicates whether the WAF instance has expired. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: The instance has expired.</description></item>
            /// <item><description><b>1</b>: The instance has not expired.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>&lt;props=&quot;china&quot;&gt;The billing method of the WAF instance. Valid values:
            /// &lt;props=&quot;china&quot;&gt;- <b>Subscription</b>: subscription.
            /// &lt;props=&quot;china&quot;&gt;- <b>PayAsYouGo</b>: pay-as-you-go billing method.</para>
            /// <para>&lt;props=&quot;intl&quot;&gt;The billing method of the WAF instance. The value is fixed to <b>Subscription</b>, which indicates the subscription billing method.</para>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>Subscription</para>
            /// </summary>
            [NameInMap("SubscriptionType")]
            [Validation(Required=false)]
            public string SubscriptionType { get; set; }

            /// <summary>
            /// <para>Indicates whether a trial WAF instance is activated within the current Alibaba Cloud account. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No.</description></item>
            /// <item><description><b>1</b>: Yes.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when a trial WAF instance is activated within the current Alibaba Cloud account.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Trial")]
            [Validation(Required=false)]
            public int? Trial { get; set; }

            /// <summary>
            /// <para>The edition of the WAF instance. Valid values:</para>
            /// <para>&lt;props=&quot;china&quot;&gt;- <b>version_3</b>: Premium Edition in the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_4</b>: Business Edition in the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_5</b>: Ultimate Edition in the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_exclusive_cluster</b>: Virtual Exclusive Cluster Edition in the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_hybrid_cloud_standard</b>: Hybrid Cloud WAF in the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_pro_asia</b>: Premium Edition outside the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_business_asia</b>: Business Edition outside the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_enterprise_asia</b>: Ultimate Edition outside the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_exclusive_cluster_asia</b>: Virtual Exclusive Cluster Edition outside the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_hybrid_cloud_standard_asia</b>: Hybrid Cloud WAF outside the Chinese mainland.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_elastic_bill</b>: pay-as-you-go billing method edition.
            /// &lt;props=&quot;china&quot;&gt;- <b>version_elastic_bill_new</b>: pay-as-you-go billing method 2.0 edition.</para>
            /// <para>&lt;props=&quot;china&quot;&gt;If the returned value of the version parameter is not in the preceding list, confirm that you are using an Alibaba Cloud account on the Alibaba Cloud China site. </para>
            /// <para>&lt;props=&quot;intl&quot;&gt;- <b>version_pro_china</b>: Premium Edition in the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_business_china</b>: Business Edition in the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_enterprise_china</b>: Ultimate Edition in the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_exclusive_china</b>: Virtual Exclusive Cluster Edition in the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_hybrid_cloud_standard_china</b>: Hybrid Cloud WAF in the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_pro</b>: Premium Edition outside the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_business</b>: Business Edition outside the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_enterprise</b>: Ultimate Edition outside the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_exclusive</b>: Virtual Exclusive Cluster Edition outside the Chinese mainland.
            /// &lt;props=&quot;intl&quot;&gt;- <b>version_hybrid_cloud_standard</b>: Hybrid Cloud WAF outside the Chinese mainland.</para>
            /// <para>&lt;props=&quot;intl&quot;&gt;If the returned value of the version parameter is not in the preceding list, confirm that you are using an Alibaba Cloud account on the Alibaba Cloud International site.</para>
            /// <remarks>
            /// <para>This parameter is not returned when <b>PayType</b> is set to <b>0</b>, which indicates that no WAF instance is activated.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>version_3</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-6B19160D5EB0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
