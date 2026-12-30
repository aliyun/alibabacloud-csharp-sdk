// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class ModifyDefenseRuleStatusRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. If you do not specify this parameter, idempotence is not verified. You can use the client to generate the value, but you must ensure that it is unique among different requests. We recommend that you use a UUID. The token must be 1 to 64 characters in length, and can contain only letters, digits, and hyphens (-). It is case-sensitive.</para>
        /// <list type="bullet">
        /// <item><description><para>When you retry a request, use the same <b>ClientToken</b> and keep other business request parameters unchanged.</para>
        /// </description></item>
        /// <item><description><para>Within the idempotence validity period, if the original request has been successfully executed, a repeated request returns the business result of the original request.</para>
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
        /// <para>The type of the protection rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template</para>
        /// </summary>
        [NameInMap("DefenseType")]
        [Validation(Required=false)]
        public string DefenseType { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the dry run mode. If you do not specify this parameter, a normal request is sent. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: Sends a dry run request. The system only checks whether the request meets the execution conditions and does not perform the operation specified by the request. If the dry run fails, the corresponding error code is returned. If the dry run succeeds, the Defense.Control.DryRunOperation error code is returned.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: Sends a normal request. If the check succeeds, the operation specified by the request is performed.</para>
        /// </description></item>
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
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query instance ID of the current WAF instance.</para>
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
        /// <item><description><para><b>cn-hangzhou</b>: The Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: Outside the Chinese mainland.</para>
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
        /// <para>The protected object or protected group. This parameter is used for protection rules whose <b>DefenseType</b> is <b>resource</b>. Specify the name of the protected object or protected group based on <b>ResourceType</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>resource-api-example</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public string Resource { get; set; }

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
        /// <para>The type of the protected target. This parameter is applicable to rules whose <b>DefenseType</b> is <b>resource</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>single (default)</b>: A single protected object.</description></item>
        /// <item><description><b>group</b>: A protected group.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>single</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The ID of the protection rule to be modified.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/461426.html">DescribeDefenseRules</a> operation to query the ID of the protection rule. You can create a protection rule by calling the <a href="https://help.aliyun.com/document_detail/461421.html">CreateDefenseRule</a> operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20002615</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

        /// <summary>
        /// <para>The target status of the protection rule. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Disabled.  </description></item>
        /// <item><description><b>1</b>: Enabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RuleStatus")]
        [Validation(Required=false)]
        public int? RuleStatus { get; set; }

        /// <summary>
        /// <para>The ID of the protection rule template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7239</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public long? TemplateId { get; set; }

    }

}
