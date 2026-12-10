// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class CreateInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure idempotence. The server checks whether a request with the same client token has been sent. If such a request exists, the server directly returns the result of the last call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>JASIOFKVNVIXXXXXX</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The logistics address for the order. This parameter is generally valid only for orders of physical products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cityCode&quot;:&quot;330100&quot;,&quot;cityName&quot;:&quot;Hangzhou&quot;,&quot;contactName&quot;:&quot;Test&quot;,&quot;countryCode&quot;:&quot;&quot;,&quot;districtName&quot;:&quot;Puyan Subdistrict&quot;,&quot;email&quot;:&quot;**@example.com&quot;,&quot;mobilePhone&quot;:&quot;153564848844&quot;,&quot;phone&quot;:&quot;1234567&quot;,&quot;provCode&quot;:&quot;330000&quot;,&quot;provName&quot;:&quot;Zhejiang Province&quot;,&quot;streetCode&quot;:&quot;33010610&quot;,&quot;streetName&quot;:&quot;Zhuantang&quot;,&quot;zipCode&quot;:&quot;0000&quot;}</para>
        /// </summary>
        [NameInMap("Logistics")]
        [Validation(Required=false)]
        public string Logistics { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The list of modules. You can call the <b>DescribePricingModule</b> operation to query the modules.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/96469.html">DescribePricingModule</a> operation to obtain the Module parameter.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("Parameter")]
        [Validation(Required=false)]
        public List<CreateInstanceRequestParameter> Parameter { get; set; }
        public class CreateInstanceRequestParameter : TeaModel {
            /// <summary>
            /// <para>The code of the nth module property. Valid values of n: 1 to 100. If multiple module property parameters exist, concatenate the parameters in the format of n=1,2,3...n.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InstanceType</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The value of the nth module property. Valid values of n: 1 to 100.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>disk</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The subscription period. Unit: months. For products billed by year, enter a multiple of 12.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public int? Period { get; set; }

        /// <summary>
        /// <para>The unit of the subscription period.</para>
        /// <list type="bullet">
        /// <item><description><para>PricingCycle=1: The unit is years.</para>
        /// </description></item>
        /// <item><description><para>PricingCycle=2: The unit is months.</para>
        /// </description></item>
        /// <item><description><para>PricingCycle=3: The unit is days.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: PricingCycle=2.</para>
        /// <para>This parameter is applicable only to specific product types, such as ddos_originpre_public_cn, ddosDip, ddoscoo, ddos_originpre_public_intl, ddosDip_intl, and ddoscoo_intl.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PricingCycle")]
        [Validation(Required=false)]
        public long? PricingCycle { get; set; }

        /// <summary>
        /// <para>The product code. You can call the <b>QueryProductList</b> operation to query the product code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cdn</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The product type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cdn</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        /// <summary>
        /// <para>The auto-renewal cycle. Unit: months.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>RenewalStatus</b> is set to <b>AutoRenewal</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("RenewPeriod")]
        [Validation(Required=false)]
        public int? RenewPeriod { get; set; }

        /// <summary>
        /// <para>The auto-renewal status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AutoRenewal: Auto-renewal is enabled.</description></item>
        /// <item><description>ManualRenewal: Manual renewal is enabled.</description></item>
        /// </list>
        /// <para>Default value: ManualRenewal.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ManualRenewal</para>
        /// </summary>
        [NameInMap("RenewalStatus")]
        [Validation(Required=false)]
        public string RenewalStatus { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Subscription: subscription</description></item>
        /// <item><description>PayAsYouGo: pay-as-you-go</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Subscription</para>
        /// </summary>
        [NameInMap("SubscriptionType")]
        [Validation(Required=false)]
        public string SubscriptionType { get; set; }

    }

}
