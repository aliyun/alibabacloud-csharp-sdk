// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class ModifyDefenseTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, and you must ensure that the value is unique among different requests. Use a UUID. The client token must be 1 to 64 characters in length, and can contain only English letters, digits, and hyphens (-). It is case-sensitive.</para>
        /// <list type="bullet">
        /// <item><description><para>When you retry a request, use the same <b>ClientToken</b> and keep other business request parameters unchanged.</para>
        /// </description></item>
        /// <item><description><para>Within the idempotence validity period, if the original request has been successfully executed, a repeated request returns the business result of the original request.</para>
        /// </description></item>
        /// <item><description><para>If the original request is being processed, the <b>IdempotentRequestInProgress</b> error is returned. Try again later.</para>
        /// </description></item>
        /// <item><description><para>If you use the same ClientToken but the business request parameters are different, the <b>IdempotentParameterMismatch</b> error is returned.</para>
        /// </description></item>
        /// <item><description><para>The idempotence record of a successful request is valid for <b>10</b> minutes. After the validity period expires, repeated requests may be executed again.</para>
        /// </description></item>
        /// <item><description><para>If you do not specify this parameter, idempotence check is not performed.</para>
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
        /// <para>The description of the protection template to be modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The detailed template information. For more information, see the Detail parameter in <a href="https://help.aliyun.com/document_detail/461613.html">CreateDefenseTemplate</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;trafficFeature&quot;:&quot;{&quot;global&quot;:0,&quot;excludeStatus&quot;:1,&quot;conditions&quot;:[{&quot;key&quot;:&quot;URL&quot;,&quot;opValue&quot;:&quot;not-contain&quot;,&quot;values&quot;:&quot;test&quot;}]}&quot;}</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public string Detail { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the dry run mode. If you do not specify this parameter, a normal request is initiated. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: initiates a dry run request to check whether the request meets the execution conditions without performing the specified operations. If the dry run fails, the corresponding error code is returned. If the dry run succeeds, the Defense.Control.DryRunOperation error code is returned.</description></item>
        /// <item><description><b>false</b>: initiates a normal request. If the check succeeds, the specified operations are performed.</description></item>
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
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query the ID of the current WAF instance.</para>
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
        /// <para>The ID of the protection template to be modified.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7392</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public long? TemplateId { get; set; }

        /// <summary>
        /// <para>The name of the protection template to be modified. The name must be 1 to 255 characters in length, and can contain Chinese characters, English letters, digits, underscores (_), periods (.), and hyphens (-).</para>
        /// <remarks>
        /// <para>The names of templates for the same protection scenario (<b>DefenseScene</b>) must be unique.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

    }

}
