// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class SendCardSmsRequest : TeaModel {
        /// <summary>
        /// <para>The card short message objects.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SendCardSms</para>
        /// </summary>
        [NameInMap("CardObjects")]
        [Validation(Required=false)]
        public List<SendCardSmsRequestCardObjects> CardObjects { get; set; }
        public class SendCardSmsRequestCardObjects : TeaModel {
            /// <summary>
            /// <para>The redirect URL when rendering fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://alibaba.com">https://alibaba.com</a></para>
            /// </summary>
            [NameInMap("customUrl")]
            [Validation(Required=false)]
            public string CustomUrl { get; set; }

            /// <summary>
            /// <para>The dynamic parameters. Dynamic parameter variables do not require ${}.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;param3&quot;:&quot;John3&quot;,&quot;param1&quot;:&quot;John&quot;,&quot;param2&quot;:&quot;John2&quot;}</para>
            /// </summary>
            [NameInMap("dyncParams")]
            [Validation(Required=false)]
            public string DyncParams { get; set; }

            /// <summary>
            /// <para>The phone number that receives the card short message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1390000****</para>
            /// </summary>
            [NameInMap("mobile")]
            [Validation(Required=false)]
            public string Mobile { get; set; }

        }

        /// <summary>
        /// <para>The card short message template code. Select an approved card short message template code on the <a href="https://dysms.console.aliyun.com/domestic/card">Template management</a> page under <b>Card SMS</b> in the console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CARD_SMS_70</para>
        /// </summary>
        [NameInMap("CardTemplateCode")]
        [Validation(Required=false)]
        public string CardTemplateCode { get; set; }

        /// <summary>
        /// <para>The template code for the fallback digital short message. This parameter is required when <b>FallbackType</b> is set to <b>DIGITALSMS</b> for falling back to a digital short message.</para>
        /// <para>You can view the digital short message template list on the <a href="https://dysms.console.aliyun.com/domestic/digit">Template management</a> page under <b>Digital SMS</b> in the console.</para>
        /// <remarks>
        /// <para>The template must have been added and passed the review.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DIGITAL_SMS_31359****</para>
        /// </summary>
        [NameInMap("DigitalTemplateCode")]
        [Validation(Required=false)]
        public string DigitalTemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the template variables in the fallback digital short message template. This parameter is required when the digital short message template specified by <b>DigitalTemplateCode</b> contains variables.</para>
        /// <remarks>
        /// <para>If the JSON string needs to contain line breaks, follow the standard JSON protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;msg&quot;,&quot;xxxd&quot;}</para>
        /// </summary>
        [NameInMap("DigitalTemplateParam")]
        [Validation(Required=false)]
        public string DigitalTemplateParam { get; set; }

        /// <summary>
        /// <para>The fallback type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SMS</b>: falls back to a text short message for phone numbers that do not support card short messages.</description></item>
        /// <item><description><b>DIGITALSMS</b>: falls back to a digital short message for phone numbers that do not support card short messages.</description></item>
        /// <item><description><b>NONE</b>: no fallback.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS</para>
        /// </summary>
        [NameInMap("FallbackType")]
        [Validation(Required=false)]
        public string FallbackType { get; set; }

        /// <summary>
        /// <para>The ID reserved for the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>38d76c9b-4a9a-4c89-afae-61fd8e0e****</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        /// <summary>
        /// <para>The SMS signature name. You can call the <a href="https://help.aliyun.com/document_detail/419282.html">QuerySmsSignList</a> operation to query the signatures that are created for the current account or view the signature list in the <a href="https://dysms.console.aliyun.com/domestic/text/sign">SMS console</a>.</para>
        /// <remarks>
        /// <para>The signature must have passed the review.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>China Telecom.</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The template code for the fallback text short message. This parameter is required when <b>FallbackType</b> is set to <b>SMS</b> for falling back to a text short message.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> operation to query the templates that are created for the current account or view the template list in the <a href="https://dysms.console.aliyun.com/domestic/text/template">SMS console</a>.</para>
        /// <remarks>
        /// <para>The template must have been added and passed the review.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_48068****</para>
        /// </summary>
        [NameInMap("SmsTemplateCode")]
        [Validation(Required=false)]
        public string SmsTemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the template variables in the fallback text short message template. This parameter is required when the text short message template specified by <b>SmsTemplateCode</b> contains variables.</para>
        /// <remarks>
        /// <para>If the JSON string needs to contain line breaks, follow the standard JSON protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;jifen&quot;:&quot;points&quot;}</para>
        /// </summary>
        [NameInMap("SmsTemplateParam")]
        [Validation(Required=false)]
        public string SmsTemplateParam { get; set; }

        /// <summary>
        /// <para>The uplink short message extension code. Uplink short messages are messages sent to a telecommunications service provider to subscribe to a service, complete a query, or handle a business. Uplink short messages are charged based on the standard SMS rates of the carrier.</para>
        /// <remarks>
        /// <para>Ignore this field if you do not have the preceding requirements.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SmsUpExtendCode")]
        [Validation(Required=false)]
        public string SmsUpExtendCode { get; set; }

        /// <summary>
        /// <para>The template code for custom message content.</para>
        /// <para>Custom content is delivered to the terminal in the format of the selected text short message template plus the card parsing link. Log on to the <a href="https://dysms.console.aliyun.com/overview">SMS console</a>, select <b>Domestic Messages</b> or <b>International/Hong Kong, Macao, and Taiwan Messages</b>, and view the <b>Template CODE</b> on the <b>Template Management</b> tab.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The template code must have been added and passed the review. When sending international/Hong Kong, Macao, and Taiwan messages, use the corresponding international/Hong Kong, Macao, and Taiwan SMS template.</description></item>
        /// <item><description>Example: If the selected text short message template content is &quot;You have a message to check&quot; and the card parsing link is <c>1*.cn/2**d</c>, the final delivered content is <c>You have a message to check 1*.cn/2**d</c>. Test and control the character count before sending.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_2322****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the template variables in the custom message content template. This parameter is required when the SMS template specified by <b>TemplateCode</b> contains variables.</para>
        /// <remarks>
        /// <para>If the JSON string needs to contain line breaks, follow the standard JSON protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;code&quot;: &quot;1111&quot;
        /// }</para>
        /// </summary>
        [NameInMap("TemplateParam")]
        [Validation(Required=false)]
        public string TemplateParam { get; set; }

    }

}
