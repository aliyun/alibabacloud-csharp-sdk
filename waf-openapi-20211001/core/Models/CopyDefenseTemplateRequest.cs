// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class CopyDefenseTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. If you do not specify this parameter, idempotence is not verified. The client generates the token value and ensures that it is unique across different requests. We recommend that you use a UUID. The token must be 1 to 64 characters in length and can contain only letters, digits, and hyphens (-). The token is case-sensitive.</para>
        /// <list type="bullet">
        /// <item><description><para>When you retry a request, use the same <b>ClientToken</b> and keep other business request parameters unchanged.</para>
        /// </description></item>
        /// <item><description><para>Within the idempotence validity period, if the original request was successfully executed, a repeated request returns the business result of the original request.</para>
        /// </description></item>
        /// <item><description><para>If the original request is being processed, the <b>IdempotentRequestInProgress</b> error is returned. Try again later.</para>
        /// </description></item>
        /// <item><description><para>If you use the same <b>ClientToken</b> but specify different business request parameters, the <b>IdempotentParameterMismatch</b> error is returned.</para>
        /// </description></item>
        /// <item><description><para>The idempotence record of a successful request is valid for <b>10</b> minutes. After the validity period expires, a repeated request may be executed again.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the dry run mode. If you do not specify this parameter, a normal request is initiated. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: A dry run request is initiated. The system only checks whether the request meets the execution conditions and does not perform the specified operation. If the dry run fails, the corresponding error code is returned. If the dry run succeeds, the Defense.Control.DryRunOperation error code is returned.</description></item>
        /// <item><description><b>false</b>: A normal request is initiated. If the check succeeds, the specified operation is performed.</description></item>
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
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> to view the ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_v2_public_cn-lbj****x10g</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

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
        /// <para>The ID of the Alibaba Cloud resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm***q</para>
        /// </summary>
        [NameInMap("ResourceManagerResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceManagerResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the protection rule template to copy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public long? TemplateId { get; set; }

    }

}
