// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class CreateDefenseResourceShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of specified header fields.</para>
        /// <remarks>
        /// <para>When XffStatus is set to 1, the first IP address in the specified header field is used as the originating IP address of the client to prevent XFF spoofing. If multiple headers are specified, the system attempts to obtain the originating IP address from the headers in sequence. If the first header does not contain an IP address, the system checks the second header, and so on. If no IP address is found in any of the specified headers, the first IP address in the X-Forwarded-For header is used. When XffStatus is set to 1, the first IP address is obtained.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("CustomHeaders")]
        [Validation(Required=false)]
        public string CustomHeadersShrink { get; set; }

        /// <summary>
        /// <para>The description of the protected object. The description can be up to 128 characters in length and can contain Chinese characters, English letters, digits, half-width spaces, underscores (_), colons (:), periods (.), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>ResourceTest</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The detailed parameters of the protected object, formatted as a JSON string constructed from a series of parameters.</para>
        /// <remarks>
        /// <para>The specific parameters vary based on the specified <b>cloud service</b> (<b>Product</b>) and <b>protection mode</b> (<b>Pattern</b>). For more information, see <b>Detail parameter description for protected objects</b>.</para>
        /// </remarks>
        /// <remarks>
        /// <para>Notice: When <b>Product</b> is set to <b>ecs</b>, <b>clb4</b>, <b>clb7</b>, or <b>nlb</b>, domain names added to WAF in regions in the Chinese mainland must have an ICP filing.</notice></para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;domain&quot;: &quot;zhhclb4test096-05111.test.com&quot;}</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public string Detail { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable dry run mode. If this parameter is not specified, a normal request is sent. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Performs a dry run. The system only checks whether the request meets the execution conditions and does not perform the specified operation. If the dry run fails, the corresponding error code is returned. If the dry run succeeds, the error code Defense.Control.DryRunOperation is returned.</description></item>
        /// <item><description><b>false</b>: Sends a normal request. The specified operation is performed after the check succeeds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query the ID of the WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_v3prepaid_public_cn-4xl*******</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the account to which the protected object belongs in a multi-account scenario. By default, the protected object belongs to the WAF administrator account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123221XXX</para>
        /// </summary>
        [NameInMap("OwnerUserId")]
        [Validation(Required=false)]
        public string OwnerUserId { get; set; }

        /// <summary>
        /// <para>The protection mode of the protected object. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>domain</b>: domain name mode.</para>
        /// </description></item>
        /// <item><description><para><b>multi_service</b>: hybrid cloud service mode.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>Only the following combinations are supported: When <b>Product</b> is set to <b>alb</b>, <b>ecs</b>, <b>clb4</b>, <b>clb7</b>, or <b>nlb</b>, <b>Pattern</b> must be set to <b>domain</b>. When <b>Product</b> is set to <b>waf</b>, <b>Pattern</b> must be set to <b>multi_service</b>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>domain</para>
        /// </summary>
        [NameInMap("Pattern")]
        [Validation(Required=false)]
        public string Pattern { get; set; }

        /// <summary>
        /// <para>The name of the cloud service. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>alb</b>: ALB.</para>
        /// </description></item>
        /// <item><description><para><b>ecs</b>: ECS.</para>
        /// </description></item>
        /// <item><description><para><b>clb4</b>: CLB Layer 4.</para>
        /// </description></item>
        /// <item><description><para><b>clb7</b>: CLB Layer 7.</para>
        /// </description></item>
        /// <item><description><para><b>nlb</b>: NLB.</para>
        /// </description></item>
        /// <item><description><para><b>waf</b>: WAF.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("Product")]
        [Validation(Required=false)]
        public string Product { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The name of the protected object.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Only protected objects in hybrid cloud service mode support custom protected object names.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>abctest.com</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public string Resource { get; set; }

        /// <summary>
        /// <para>The name of the protection group to which the protected object is added. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testGroup</para>
        /// </summary>
        [NameInMap("ResourceGroup")]
        [Validation(Required=false)]
        public string ResourceGroup { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm***q</para>
        /// </summary>
        [NameInMap("ResourceManagerResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceManagerResourceGroupId { get; set; }

        /// <summary>
        /// <para>The source of the protected object. Valid value:</para>
        /// <list type="bullet">
        /// <item><description><b>custom</b>: custom.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("ResourceOrigin")]
        [Validation(Required=false)]
        public string ResourceOrigin { get; set; }

        /// <summary>
        /// <para>The list of tags. You can add up to 20 tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateDefenseResourceShrinkRequestTag> Tag { get; set; }
        public class CreateDefenseResourceShrinkRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demoTagKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TagValue1</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable the X-Forwarded-For (XFF) proxy for the protected object. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: disabled (default).</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: enabled.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("XffStatus")]
        [Validation(Required=false)]
        public int? XffStatus { get; set; }

    }

}
