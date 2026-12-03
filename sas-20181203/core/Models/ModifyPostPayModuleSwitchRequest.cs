// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyPostPayModuleSwitchRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. Different requests must use different tokens. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-0016e04115b</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to only precheck the request. Valid values: true (only prechecks the request and does not perform the actual operation) and false (performs the actual operation).</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The switch configurations for the EDR module.</para>
        /// </summary>
        [NameInMap("EdrModuleSwitch")]
        [Validation(Required=false)]
        public ModifyPostPayModuleSwitchRequestEdrModuleSwitch EdrModuleSwitch { get; set; }
        public class ModifyPostPayModuleSwitchRequestEdrModuleSwitch : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable automatic binding of new assets to EDR. Valid values: 0 (disabled) and 1 (enabled).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AutoBind")]
            [Validation(Required=false)]
            public int? AutoBind { get; set; }

            /// <summary>
            /// <para>The authorized quota for EDR hosts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("EDR_HOST_USAGE")]
            [Validation(Required=false)]
            public long? EDR_HOST_USAGE { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to use the free trial. Default value: false. You cannot modify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("FreeTrial")]
        [Validation(Required=false)]
        public bool? FreeTrial { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically bind new assets to host and container protection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disabled</description></item>
        /// <item><description><b>1</b>: enabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PostPaidHostAutoBind")]
        [Validation(Required=false)]
        public int? PostPaidHostAutoBind { get; set; }

        /// <summary>
        /// <para>The edition to which new assets are automatically bound for host and container protection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Free Edition </description></item>
        /// <item><description><b>3</b>: Enterprise Edition</description></item>
        /// <item><description><b>5</b>: Premium Edition</description></item>
        /// <item><description><b>6</b>: Anti-virus Edition    </description></item>
        /// <item><description><b>7</b>: Ultimate Edition</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("PostPaidHostAutoBindVersion")]
        [Validation(Required=false)]
        public int? PostPaidHostAutoBindVersion { get; set; }

        /// <summary>
        /// <para>The pay-as-you-go instance ID. This parameter is required.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeVersionConfig~~">DescribeVersionConfig</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>postpay-sas-**</para>
        /// </summary>
        [NameInMap("PostPayInstanceId")]
        [Validation(Required=false)]
        public string PostPayInstanceId { get; set; }

        /// <summary>
        /// <para>The switch status of pay-as-you-go modules. The value is a JSON string. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Key:<list type="bullet">
        /// <item><description><b>VUL</b>: vulnerability fixing module</description></item>
        /// <item><description><b>CSPM</b>: cloud security posture management module</description></item>
        /// <item><description><b>AGENTLESS</b>: agentless detection module</description></item>
        /// <item><description><b>SERVERLESS</b>: serverless security module</description></item>
        /// <item><description><b>CTDR</b>: threat analysis and response module</description></item>
        /// <item><description><b>POST_HOST</b>: host and container security module</description></item>
        /// <item><description><b>SDK</b>: malicious file detection SDK module</description></item>
        /// <item><description><b>RASP</b>: application protection module</description></item>
        /// <item><description><b>CTDR_STORAGE</b>: log management module</description></item>
        /// <item><description><b>ANTI_RANSOMWARE</b>: anti-ransomware management</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Value: 0 indicates disabled, and 1 indicates enabled.</description></item>
        /// </list>
        /// <remarks>
        /// <para>The values of modules that are not specified remain unchanged.</para>
        /// </remarks>
        /// <para><notice>This parameter has the same meaning as the PostPayModuleSwitchObj parameter. If both parameters are specified, the value of PostPayModuleSwitch takes precedence.</notice></para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;VUL&quot;:1,&quot;CSPM&quot;:0}</para>
        /// </summary>
        [NameInMap("PostPayModuleSwitch")]
        [Validation(Required=false)]
        public string PostPayModuleSwitch { get; set; }

        /// <summary>
        /// <para>The switches of pay-as-you-go modules.</para>
        /// <remarks>
        /// <para>Notice: This parameter has the same meaning as the PostPayModuleSwitch parameter. If both parameters are specified, the value of PostPayModuleSwitch takes precedence.</notice></para>
        /// </remarks>
        /// </summary>
        [NameInMap("PostPayModuleSwitchObj")]
        [Validation(Required=false)]
        public ModifyPostPayModuleSwitchRequestPostPayModuleSwitchObj PostPayModuleSwitchObj { get; set; }
        public class ModifyPostPayModuleSwitchRequestPostPayModuleSwitchObj : TeaModel {
            /// <summary>
            /// <para>The agentless detection module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Agentless")]
            [Validation(Required=false)]
            public int? Agentless { get; set; }

            /// <summary>
            /// <para>The AI digital human module.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AiDigital")]
            [Validation(Required=false)]
            public int? AiDigital { get; set; }

            /// <summary>
            /// <para>The anti-ransomware module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AntiRansomware")]
            [Validation(Required=false)]
            public int? AntiRansomware { get; set; }

            /// <summary>
            /// <para>The basic service module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// <remarks>
            /// <para>Notice: You cannot manually modify the switch of the basic service module. If any other module is in the enabling status, this module is in the enabling status. If all other modules are shutdown, this module is shutdown.</notice></para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BasicService")]
            [Validation(Required=false)]
            public int? BasicService { get; set; }

            /// <summary>
            /// <para>The cloud security configuration check module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Cspm")]
            [Validation(Required=false)]
            public int? Cspm { get; set; }

            /// <summary>
            /// <para>The Agentic cloud security configuration check module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CspmInstance")]
            [Validation(Required=false)]
            public int? CspmInstance { get; set; }

            /// <summary>
            /// <para>The threat analysis and response module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Ctdr")]
            [Validation(Required=false)]
            public int? Ctdr { get; set; }

            /// <summary>
            /// <para>The log management module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CtdrStorage")]
            [Validation(Required=false)]
            public int? CtdrStorage { get; set; }

            /// <summary>
            /// <para>The image scan module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ImageScan")]
            [Validation(Required=false)]
            public int? ImageScan { get; set; }

            /// <summary>
            /// <para>The host and container security module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PostHost")]
            [Validation(Required=false)]
            public int? PostHost { get; set; }

            /// <summary>
            /// <para>The application protection module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Rasp")]
            [Validation(Required=false)]
            public int? Rasp { get; set; }

            /// <summary>
            /// <para>The malicious file detection SDK module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Sdk")]
            [Validation(Required=false)]
            public int? Sdk { get; set; }

            /// <summary>
            /// <para>The serverless security module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Serverless")]
            [Validation(Required=false)]
            public int? Serverless { get; set; }

            /// <summary>
            /// <para>The vulnerability fixing module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Vul")]
            [Validation(Required=false)]
            public int? Vul { get; set; }

            /// <summary>
            /// <para>The file tamper-proofing module. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("WebLock")]
            [Validation(Required=false)]
            public int? WebLock { get; set; }

        }

    }

}
