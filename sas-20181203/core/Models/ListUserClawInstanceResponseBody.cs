// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListUserClawInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The current page number. The value is echoed from the request. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The SasClaw instances. Each item represents a user instance.</para>
        /// </summary>
        [NameInMap("Instances")]
        [Validation(Required=false)]
        public List<ListUserClawInstanceResponseBodyInstances> Instances { get; set; }
        public class ListUserClawInstanceResponseBodyInstances : TeaModel {
            /// <summary>
            /// <para>A reserved field. This field is not populated in the list operation and is always empty. Only the masked value in the ApiKeyMasked field is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sk-demo****</para>
            /// </summary>
            [NameInMap("ApiKey")]
            [Validation(Required=false)]
            public string ApiKey { get; set; }

            /// <summary>
            /// <para>The masked API key. The format is **** followed by the last eight characters of the plaintext API key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>****abcd1234</para>
            /// </summary>
            [NameInMap("ApiKeyMasked")]
            [Validation(Required=false)]
            public string ApiKeyMasked { get; set; }

            /// <summary>
            /// <para>The unique ID of the instance. The value is a 32-character hexadecimal UUID without hyphens.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b7e2f9a4c1d84e6f9a0b3c5d7e8f1a2b</para>
            /// </summary>
            [NameInMap("ClawId")]
            [Validation(Required=false)]
            public string ClawId { get; set; }

            /// <summary>
            /// <para>The time when the instance was created. The value is a UNIX timestamp in milliseconds, represented as a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1636962328000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the instance. The default value is - when the instance is created. You can modify this value by calling the UpdateUserClaw operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-description</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The name of the model used by the instance. You can specify the model when you create the instance. If you leave this parameter empty, the default server model is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen-plus</para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>The name of the instance. The default value is Security Center SasClaw when the instance is created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Security Center SasClaw</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The region ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The specification label of the instance. The current value is 2C4G, which indicates 2 vCPUs and 4 GiB of memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2C4G</para>
            /// </summary>
            [NameInMap("SpecLabel")]
            [Validation(Required=false)]
            public string SpecLabel { get; set; }

            /// <summary>
            /// <para>The instance status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CREATING</b>: The instance is being created.</description></item>
            /// <item><description><b>RUNNING</b>: The instance is running.</description></item>
            /// <item><description><b>DELETING</b>: The instance is being deleted.</description></item>
            /// <item><description><b>CREATE_FAILED</b>: The instance failed to be created.</description></item>
            /// <item><description><b>DETETE_FAILED</b>: The instance failed to be deleted. This is the original spelling in the code.
            /// The list does not include instances in the DELETED state.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The chat access token of the instance. The value is a 32-character hexadecimal UUID without hyphens. The token is rotated on a regular basis. This is a sensitive field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9a8b7c6d5e4f3a2b1c0d9e8f7a6b****</para>
            /// </summary>
            [NameInMap("Token")]
            [Validation(Required=false)]
            public string Token { get; set; }

            /// <summary>
            /// <para>The access URL of the instance. The format is public EIP:8000. This value is populated after the instance enters the RUNNING state.</para>
            /// 
            /// <b>Example:</b>
            /// <para>116.12.XX.XX:8000</para>
            /// </summary>
            [NameInMap("Url")]
            [Validation(Required=false)]
            public string Url { get; set; }

            /// <summary>
            /// <para>The source CIDR block in the security group whitelist. This CIDR block is used to allow access to the instance from the source IP addresses. You can specify this parameter when you create the instance. Default value: an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.2.XX.XX</para>
            /// </summary>
            [NameInMap("WhiteIp")]
            [Validation(Required=false)]
            public string WhiteIp { get; set; }

        }

        /// <summary>
        /// <para>The number of entries per page. The value is echoed from the request. Default value: 20. The server does not currently paginate the list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request. This ID is generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32A73759-4C0F-4801-BE98-901223ACEE9A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of instances that meet the specified conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
