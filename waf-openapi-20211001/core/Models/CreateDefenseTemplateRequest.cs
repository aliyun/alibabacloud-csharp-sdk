// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class CreateDefenseTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. If you do not specify this parameter, idempotence is not verified. You can use the client to generate the value, and you must ensure that the value is unique among different requests. Use a UUID. The token must be 1 to 64 characters in length, and can contain only English letters, digits, and hyphens (-). The token is case-sensitive.</para>
        /// <list type="bullet">
        /// <item><description><para>When you retry a request, use the same <b>ClientToken</b> and keep other business request parameters unchanged.</para>
        /// </description></item>
        /// <item><description><para>Within the idempotence validity period, if the original request is successfully executed, a repeated request returns the business result of the original request.</para>
        /// </description></item>
        /// <item><description><para>If the original request is being processed, the <b>IdempotentRequestInProgress</b> error is returned. Try again later.</para>
        /// </description></item>
        /// <item><description><para>If you use the same <b>ClientToken</b> but different business request parameters, the <b>IdempotentParameterMismatch</b> error is returned.</para>
        /// </description></item>
        /// <item><description><para>The idempotence record of a successful request is valid for <b>10</b> minutes. A repeated request may be re-executed after the validity period expires.</para>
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
        /// <para>The protection scenario. For more information, see the <b>DefenseScene</b> parameter in <a href="https://help.aliyun.com/document_detail/461421.html">CreateDefenseRule</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_group</para>
        /// </summary>
        [NameInMap("DefenseScene")]
        [Validation(Required=false)]
        public string DefenseScene { get; set; }

        /// <summary>
        /// <para>The sub-scenario of security protection template. This parameter is required only when security protection scenario (<b>DefenseScene</b>) is <b>bot_manager</b> or <b>apisec_shield</b>. You do not need to specify this parameter for other protection scenarios.</para>
        /// <para>When <b>DefenseScene</b> is set to <b>bot_manager</b> (Bot Management), valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>web</b>: web scenario template.</description></item>
        /// <item><description><b>app</b>: app scenario template.</description></item>
        /// <item><description><b>bot_custom_acl</b>: advanced custom rule template.</description></item>
        /// </list>
        /// <para>When <b>DefenseScene</b> is set to <b>apisec_shield</b> (API Security Shield), valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>sensimask</b>: sensitive data masking template.</description></item>
        /// <item><description><b>swagger</b>: API contract validation template.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>web</para>
        /// </summary>
        [NameInMap("DefenseSubScene")]
        [Validation(Required=false)]
        public string DefenseSubScene { get; set; }

        /// <summary>
        /// <para>The description of the protection template to be created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The detailed template information. The value is a JSON string. Different key-value pairs indicate different attributes of the protected object. For more information, see the Detail parameter description.</para>
        /// <remarks>
        /// <para>This parameter applies only to the new basic protection (<b>waf_base</b>) and new Bot Management (<b>bot_manager</b>) scenarios. This parameter is required for the new Bot Management (<b>bot_manager</b>) scenario.</para>
        /// </remarks>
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
        /// <item><description><para><b>true</b>: A dry run request is initiated to check whether the request meets the execution conditions without performing the specified operation. If the dry run fails, the corresponding error code is returned. If the dry run succeeds, the error code Defense.Control.DryRunOperation is returned.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: A normal request is initiated. The specified operation is performed after the check succeeds.</para>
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
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query the ID of the WAF instance.</para>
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
        /// <para>The name of the protection template to be created. The name must be 1 to 255 characters in length, and can contain Chinese characters, English letters, digits, underscores (_), periods (.), and hyphens (-).</para>
        /// <remarks>
        /// <para>Template names for the same protection scenario (<b>DefenseScene</b>) must be unique.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test221</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The source of the protection template to be created. Set the value to <b>custom</b>, which indicates user-defined.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("TemplateOrigin")]
        [Validation(Required=false)]
        public string TemplateOrigin { get; set; }

        /// <summary>
        /// <para>The status of the protection template to be created. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disabled.</description></item>
        /// <item><description><b>1</b>: enabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TemplateStatus")]
        [Validation(Required=false)]
        public int? TemplateStatus { get; set; }

        /// <summary>
        /// <para>The type of the protection template to be created. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>user_default</b>: user default protection.</description></item>
        /// <item><description><b>user_custom</b>: user custom protection.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user_default</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public string TemplateType { get; set; }

        /// <summary>
        /// <para>The protected object groups to be unbound when you create a default protection template. Use the [<b>&quot;group1&quot;,&quot;group2&quot;,...</b>] format.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when you create a <b>default template</b> (set <b>TemplateType</b> to <b>user_default</b>).</para>
        /// </remarks>
        /// </summary>
        [NameInMap("UnbindResourceGroups")]
        [Validation(Required=false)]
        public List<string> UnbindResourceGroups { get; set; }

        /// <summary>
        /// <para>The protected objects to be unbound when you create a default protection template. Use the [<b>&quot;XX1&quot;,&quot;XX2&quot;,...</b>] format.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when you create a <b>default template</b> (set <b>TemplateType</b> to <b>user_default</b>).</para>
        /// </remarks>
        /// </summary>
        [NameInMap("UnbindResources")]
        [Validation(Required=false)]
        public List<string> UnbindResources { get; set; }

    }

}
