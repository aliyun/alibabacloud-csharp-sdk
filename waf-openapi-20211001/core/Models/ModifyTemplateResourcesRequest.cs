// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class ModifyTemplateResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the protection assets to bind. Specify the value in the [&quot;XX1&quot;,&quot;XX2&quot;,...] format.</para>
        /// </summary>
        [NameInMap("BindAssets")]
        [Validation(Required=false)]
        public List<string> BindAssets { get; set; }

        /// <summary>
        /// <para>The protection object groups to bind. Specify the value in the [<b>&quot;group1&quot;,&quot;group2&quot;,...</b>] format.</para>
        /// </summary>
        [NameInMap("BindResourceGroups")]
        [Validation(Required=false)]
        public List<string> BindResourceGroups { get; set; }

        /// <summary>
        /// <para>The protection objects to bind. Specify the value in the [<b>&quot;XX1&quot;,&quot;XX2&quot;,...</b>] format.</para>
        /// </summary>
        [NameInMap("BindResources")]
        [Validation(Required=false)]
        public List<string> BindResources { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. If you do not specify this parameter, idempotence is not verified. The client generates the token value and ensures that it is unique across different requests. Use a UUID. The token must be 1 to 64 characters in length and can contain only letters, digits, and hyphens (-). It is case-sensitive.</para>
        /// <list type="bullet">
        /// <item><description><para>When you retry a request, use the same <b>ClientToken</b> and keep other business request parameters unchanged.</para>
        /// </description></item>
        /// <item><description><para>Within the idempotence validity period, if the original request is successfully executed, a repeated request returns the business result of the original request.</para>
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
        /// <para>Specifies whether to enable the dry-run mode. If you do not specify this parameter, a normal request is initiated. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: initiates a dry-run request. The system only checks whether the request meets the execution conditions and does not perform the operations specified in the request. If the dry run fails, the system returns the corresponding error code. If the dry run succeeds, the system returns the Defense.Control.DryRunOperation error code.</description></item>
        /// <item><description><b>false</b>: initiates a normal request. If the check succeeds, the system performs the operations specified in the request.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>Instance ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query instance ID of the WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_cdnsdf3****</para>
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
        /// <para>The ID of the protection template.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2291</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public long? TemplateId { get; set; }

        /// <summary>
        /// <para>The IDs of the protection assets to unbind. Specify the value in the [&quot;XX1&quot;,&quot;XX2&quot;,...] format.</para>
        /// </summary>
        [NameInMap("UnbindAssets")]
        [Validation(Required=false)]
        public List<string> UnbindAssets { get; set; }

        /// <summary>
        /// <para>The protection object groups to unbind. Specify the value in the [<b>&quot;group1&quot;,&quot;group2&quot;,...</b>] format.</para>
        /// </summary>
        [NameInMap("UnbindResourceGroups")]
        [Validation(Required=false)]
        public List<string> UnbindResourceGroups { get; set; }

        /// <summary>
        /// <para>The protection objects to unbind. Specify the value in the [<b>&quot;XX1&quot;,&quot;XX2&quot;,...</b>] format.</para>
        /// </summary>
        [NameInMap("UnbindResources")]
        [Validation(Required=false)]
        public List<string> UnbindResources { get; set; }

    }

}
