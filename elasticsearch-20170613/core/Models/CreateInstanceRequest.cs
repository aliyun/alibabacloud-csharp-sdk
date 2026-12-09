// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class CreateInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The configuration of the client node.</para>
        /// </summary>
        [NameInMap("clientNodeConfiguration")]
        [Validation(Required=false)]
        public ClientNodeConfiguration ClientNodeConfiguration { get; set; }

        /// <summary>
        /// <para>The name of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>es</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The configuration of the elastic node.</para>
        /// </summary>
        [NameInMap("elasticDataNodeConfiguration")]
        [Validation(Required=false)]
        public ElasticDataNodeConfiguration ElasticDataNodeConfiguration { get; set; }

        /// <summary>
        /// <para>The access password of the instance. The password must be 8 to 32 characters in length and contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters. Special characters include !@#$%^&amp;*()_+-=.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Es_password</para>
        /// </summary>
        [NameInMap("esAdminPassword")]
        [Validation(Required=false)]
        public string EsAdminPassword { get; set; }

        /// <summary>
        /// <para>The version of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>8.5.1_with_X-Pack</description></item>
        /// <item><description>7.10_with_X-Pack</description></item>
        /// <item><description>6.7_with_X-Pack</description></item>
        /// <item><description>7.7_with_X-Pack</description></item>
        /// <item><description>6.8_with_X-Pack</description></item>
        /// <item><description>6.3_with_X-Pack</description></item>
        /// <item><description>5.6_with_X-Pack</description></item>
        /// <item><description>5.5.3_with_X-Pack</description></item>
        /// </list>
        /// <remarks>
        /// <para>The preceding versions may not include all versions supported by Elasticsearch instances. To view the actually supported versions, call the <a href="https://help.aliyun.com/document_detail/254099.html">GetRegionConfiguration</a> operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5.5.3_with_X-Pack</para>
        /// </summary>
        [NameInMap("esVersion")]
        [Validation(Required=false)]
        public string EsVersion { get; set; }

        /// <summary>
        /// <para>The configuration of the index node. This parameter is supported only for instances that use the AI engine.</para>
        /// </summary>
        [NameInMap("indexNodeConfiguration")]
        [Validation(Required=false)]
        public IndexNodeConfiguration IndexNodeConfiguration { get; set; }

        /// <summary>
        /// <para>The edition type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>x-pack: creates a Commercial Edition instance or an Advanced Edition instance with Indexing Service and OpenStore disabled.</description></item>
        /// <item><description>IS: creates an Advanced Edition instance with Indexing Service or OpenStore enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>advanced</para>
        /// </summary>
        [NameInMap("instanceCategory")]
        [Validation(Required=false)]
        public string InstanceCategory { get; set; }

        /// <summary>
        /// <para>The configuration of the Kibana node.</para>
        /// <remarks>
        /// <para>We strongly recommend that you enable the Kibana node.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("kibanaConfiguration")]
        [Validation(Required=false)]
        public KibanaNodeConfiguration KibanaConfiguration { get; set; }

        /// <summary>
        /// <para>The configuration of the dedicated master node.</para>
        /// <remarks>
        /// <para>In the China (Beijing), China (Shanghai), China (Hangzhou), and China (Shenzhen) regions, when you call the createInstance operation to create an instance with a next-generation cloud disk-based dedicated master node, you must specify the instance family with the <c>.new</c> suffix, such as elasticsearch.sn1ne.large.new.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("masterConfiguration")]
        [Validation(Required=false)]
        public MasterNodeConfiguration MasterConfiguration { get; set; }

        /// <summary>
        /// <para>The network configuration.</para>
        /// <remarks>
        /// <para>You cannot specify an IP address whitelist when creating an instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("networkConfig")]
        [Validation(Required=false)]
        public NetworkConfig NetworkConfig { get; set; }

        /// <summary>
        /// <para>The number of data nodes. Valid values: 2 to 50.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("nodeAmount")]
        [Validation(Required=false)]
        public int? NodeAmount { get; set; }

        /// <summary>
        /// <para>The configuration of the data node.</para>
        /// <remarks>
        /// <para>In the China (Beijing), China (Shanghai), China (Hangzhou), and China (Shenzhen) regions, when you call the createInstance operation to create an instance with a next-generation cloud disk-based data node, you must specify the instance family with the <c>.new</c> suffix, such as elasticsearch.sn1ne.large.new.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("nodeSpec")]
        [Validation(Required=false)]
        public NodeSpec NodeSpec { get; set; }

        /// <summary>
        /// <para>The billing details of the subscription instance. This parameter is required when you create a subscription instance.</para>
        /// </summary>
        [NameInMap("paymentInfo")]
        [Validation(Required=false)]
        public PaymentInfo PaymentInfo { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>postpaid: pay-as-you-go billing method</description></item>
        /// <item><description>prepaid: subscription</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>postpaid</para>
        /// </summary>
        [NameInMap("paymentType")]
        [Validation(Required=false)]
        public string PaymentType { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aekzu7tsu4n****</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The configuration of the search node. This parameter is supported only for instances that use the AI engine.</para>
        /// </summary>
        [NameInMap("searchNodeConfiguration")]
        [Validation(Required=false)]
        public SearchNodeConfiguration SearchNodeConfiguration { get; set; }

        /// <summary>
        /// <para>The instance label group.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<CreateInstanceRequestTags> Tags { get; set; }
        public class CreateInstanceRequestTags : TeaModel {
            /// <summary>
            /// <para>The key of the tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KeyTest</para>
            /// </summary>
            [NameInMap("tagKey")]
            [Validation(Required=false)]
            public string TagKey { get; set; }

            /// <summary>
            /// <para>The value of the tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KeyValue</para>
            /// </summary>
            [NameInMap("tagValue")]
            [Validation(Required=false)]
            public string TagValue { get; set; }

        }

        /// <summary>
        /// <para>The configuration of the warm data node.</para>
        /// </summary>
        [NameInMap("warmNodeConfiguration")]
        [Validation(Required=false)]
        public WarmNodeConfiguration WarmNodeConfiguration { get; set; }

        /// <summary>
        /// <para>The number of zones for the instance. Valid values: 1, 2, and 3. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("zoneCount")]
        [Validation(Required=false)]
        public int? ZoneCount { get; set; }

        /// <summary>
        /// <para>Ensures the idempotence of the request. The value is generated by the client and must be unique across different requests. The value can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
