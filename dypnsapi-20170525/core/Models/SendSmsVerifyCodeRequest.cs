// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class SendSmsVerifyCodeRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically replace the signature and retry. This feature is enabled by default. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>1: Enable automatic retry. After this feature is enabled, if the carrier returns a clear failure status within the validity period of the verification code, Alibaba Cloud tries to use other methods to send the verification code to improve the delivery success rate. Other methods include but are not limited to retrying through other carriers and replacing the signature.</para>
        /// </description></item>
        /// <item><description><para>0: Disable automatic retry.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AutoRetry")]
        [Validation(Required=false)]
        public long? AutoRetry { get; set; }

        /// <summary>
        /// <para>The length of the verification code. Valid values: 4 to 8. Default value: 4.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("CodeLength")]
        [Validation(Required=false)]
        public long? CodeLength { get; set; }

        /// <summary>
        /// <para>The type of the generated verification code. This parameter is required when a placeholder is passed for the TemplateParam parameter. The system generates the verification code based on the specified rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Digits only (default).</description></item>
        /// <item><description>2: Uppercase letters only.</description></item>
        /// <item><description>3: Lowercase letters only.</description></item>
        /// <item><description>4: Mixed uppercase and lowercase letters.</description></item>
        /// <item><description>5: Mixed digits and uppercase letters.</description></item>
        /// <item><description>6: Mixed digits and lowercase letters.</description></item>
        /// <item><description>7: Mixed digits, uppercase letters, and lowercase letters.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CodeType")]
        [Validation(Required=false)]
        public long? CodeType { get; set; }

        /// <summary>
        /// <para>The country code of the phone number. Default value: 86. Currently, only domestic phone numbers are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>86</para>
        /// </summary>
        [NameInMap("CountryCode")]
        [Validation(Required=false)]
        public string CountryCode { get; set; }

        /// <summary>
        /// <para>The verification rule that specifies how to handle old verification codes when duplicate verification codes are sent to the same phone number in the same scenario within the validity period. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>1: Overwrite (default). The old verification code becomes invalid.</para>
        /// </description></item>
        /// <item><description><para>2: Retain. Multiple verification codes remain valid and can be verified within their validity periods.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DuplicatePolicy")]
        [Validation(Required=false)]
        public long? DuplicatePolicy { get; set; }

        /// <summary>
        /// <para>The time interval for sending verification codes. Unit: seconds. This parameter is used for frequency control. Default value: 60.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Interval")]
        [Validation(Required=false)]
        public long? Interval { get; set; }

        /// <summary>
        /// <para>The external serial number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>External serial number (pass-through)</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The phone number of the SMS recipient.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>130****0000</para>
        /// </summary>
        [NameInMap("PhoneNumber")]
        [Validation(Required=false)]
        public string PhoneNumber { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the verification code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Return the verification code.</description></item>
        /// <item><description><b>false</b>: Do not return the verification code.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ReturnVerifyCode")]
        [Validation(Required=false)]
        public bool? ReturnVerifyCode { get; set; }

        /// <summary>
        /// <para>The scheme name. If you do not specify this parameter, the default value &quot;Default Scheme&quot; is used. The name can be up to 20 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test scheme</para>
        /// </summary>
        [NameInMap("SchemeName")]
        [Validation(Required=false)]
        public string SchemeName { get; set; }

        /// <summary>
        /// <para>The signature name. Custom signatures are not supported. Use a complimentary signature provided by the system. You can select the signature to be delivered on the <a href="https://dypns.console.aliyun.com/smsCertParamsConfig/sign">Complimentary Signature Configuration</a> page.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hengchuanglianzhong</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The extension code for upstream SMS messages. Upstream SMS messages are sent to communication service providers to customize services, complete queries, or handle business operations. These messages are charged based on the standard SMS rates of carriers.</para>
        /// <remarks>
        /// <para>The extension code is automatically generated by the system when a signature is created and cannot be manually specified. Ignore this field unless you have special requirements. To use this field, contact your account manager.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1213123</para>
        /// </summary>
        [NameInMap("SmsUpExtendCode")]
        [Validation(Required=false)]
        public string SmsUpExtendCode { get; set; }

        /// <summary>
        /// <para>The SMS template code. If you select a complimentary signature for the <c>SignName</c> parameter, you must use a complimentary template to send the SMS. You can select a template that suits your business scenario on the <a href="https://dypns.console.aliyun.com/smsCertParamsConfig/template">Complimentary Template Configuration</a> page.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100001</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The SMS template parameters. You can pass values for the verification code position in two ways:</para>
        /// <list type="bullet">
        /// <item><description>Use &quot;##code##&quot; as a placeholder and specify the verification code generation rule by using the CodeType parameter.</description></item>
        /// <item><description>Pass a specific verification code value to send it directly to the recipient.</description></item>
        /// </list>
        /// <para>Example: If the template content is &quot;Your verification code is ${code}. It is valid for ${min} minutes. Do not disclose it to others.&quot;.
        /// <notice>Replace code in the preceding text with the actual parameter name in your applied verification code template.</notice></para>
        /// <list type="bullet">
        /// <item><description><para>You can pass <c>{&quot;code&quot;:&quot;##code##&quot;,&quot;min&quot;:&quot;5&quot;}</c> for this field to let the system generate a verification code based on the rule.</para>
        /// </description></item>
        /// <item><description><para>Alternatively, you can pass a specific verification code value such as <c>{&quot;code&quot;:&quot;123456&quot;,&quot;min&quot;:&quot;5&quot;}</c>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>For <c>{&quot;code&quot;:&quot;##code##&quot;,&quot;min&quot;:&quot;5&quot;}</c>, the verification code is dynamically generated by the API and can be verified by Alibaba Cloud API operations.</description></item>
        /// <item><description>For <c>{&quot;code&quot;:&quot;123456&quot;,&quot;min&quot;:&quot;5&quot;}</c>, the verification code is configured by the user and not dynamically generated by the API. Alibaba Cloud API operations cannot verify it.</description></item>
        /// </list>
        /// </remarks>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you need to include line breaks in the JSON string, handle them according to the standard JSON protocol.</description></item>
        /// <item><description>For template variable specifications, refer to <a href="https://help.aliyun.com/document_detail/108253.html">SMS template specifications</a>.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;code&quot;:&quot;##code##&quot;,&quot;min&quot;:&quot;5&quot;}</para>
        /// </summary>
        [NameInMap("TemplateParam")]
        [Validation(Required=false)]
        public string TemplateParam { get; set; }

        /// <summary>
        /// <para>The validity period of the verification code. Unit: seconds. Default value: 300.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("ValidTime")]
        [Validation(Required=false)]
        public long? ValidTime { get; set; }

    }

}
